// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management;
using Azure.Generator.Management.Primitives;
using Azure.Generator.Management.Utilities;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Azure.Generator.Management.Visitors;
using Azure.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Simplification;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.EmitterRpc;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.SourceInput;
using Microsoft.TypeSpec.Generator.Statements;
using NUnit.Framework;
using System.ClientModel.Primitives;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.Text.Json;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Mgmt.Tests
{
    internal class FlattenedCompatibilityTests
    {
        [TestCase("nullable-enum")]
        [TestCase("empty-custom-owner")]
        [TestCase("polymorphic-owner")]
        public void ManagementProjectionPreservesIndependentWireLeaves(string shape)
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json;
            var state = InputFactory.StringEnum("ProjectionState", [("Ready", "ready")], isExtensible: true);
            var inner = InputFactory.Model("ProjectionProperties", usage: usage, properties:
                [InputFactory.Property("description", InputPrimitiveType.String),
                 .. shape == "nullable-enum" ? new[] { InputFactory.Property("state", new InputNullableType(state)),
                     InputFactory.Property("items", InputFactory.Array(InputPrimitiveType.String)) } : Array.Empty<InputModelProperty>()]);
            var wrapper = InputFactory.Property("properties", inner);
            if (shape != "polymorphic-owner")
            {
                Flatten(wrapper);
            }
            var parent = shape == "polymorphic-owner" ? InputFactory.Model("ProjectionBase", usage: usage,
                properties: [InputFactory.Property("kind", InputPrimitiveType.String, isRequired: true, isDiscriminator: true)]) : null;
            var input = InputFactory.Model("Projection", usage: usage, properties: [wrapper], baseModel: parent,
                discriminatedKind: shape == "polymorphic-owner" ? "projection" : null);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => parent == null ? [input, inner] : [input, inner, parent],
                inputEnums: () => [state], configurationJson: """{"package-name":"Samples"}""");
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            if (shape == "empty-custom-owner")
            {
                ManagementMockHelpers.SetCustomCodeView(model, new ContractView(model.Name));
            }
            Visit(model);
            var projected = model.Properties.OfType<FlattenedPropertyProvider>().Single(p => p.Path[^1].Name == "Description");
            var assembly = Compile(plugin.Object, includeFactory: true);
            var factory = assembly.GetType("Samples.SamplesModelFactory")!.GetMethods().Single(m => m.Name == "Projection");
            var values = factory.GetParameters().Select(p => p.Name == projected.AsParameter.Name ? (object)"caller" : null).ToArray();
            var instance = factory.Invoke(null, values)!;
            Assert.That(instance.GetType().GetProperty(projected.Name)!.GetValue(instance), Is.EqualTo("caller"));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("W")));
            Assert.That(json.RootElement.GetProperty("properties").GetProperty("description").GetString(), Is.EqualTo("caller"));
            if (shape == "nullable-enum")
            {
                var fresh = Activator.CreateInstance(instance.GetType())!;
                var items = (IList<string>)fresh.GetType().GetProperty("Items")!.GetValue(fresh)!;
                fresh.GetType().GetProperty(projected.Name)!.SetValue(fresh, "sibling");
                using var populated = JsonDocument.Parse(ModelReaderWriter.Write(fresh, new ModelReaderWriterOptions("W")));
                Assert.That(populated.RootElement.GetProperty("properties").GetProperty("description").GetString(), Is.EqualTo("sibling"));
                Assert.That(items, Is.Empty);
            }
        }

        [Test]
        public void ExplicitMixedInheritedLeavesPreservePublicConstructorAndFactory()
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json;
            var parent = InputFactory.Model("QuotaBase", usage: usage, properties:
                [InputFactory.Property("label", InputPrimitiveType.String, isRequired: true),
                 InputFactory.Property("count", InputPrimitiveType.Int32)]);
            var inner = InputFactory.Model("QuotaDetails", usage: usage, baseModel: parent, properties:
                [InputFactory.Property("items", InputFactory.Array(InputPrimitiveType.String), isRequired: true),
                 InputFactory.Property("status", InputPrimitiveType.String, isReadOnly: true)]);
            var wrapper = InputFactory.Property("properties", inner, isRequired: true);
            Flatten(wrapper);
            var input = InputFactory.Model("Quota", usage: usage, properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner, parent], configurationJson: """{"package-name":"Samples"}""");
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            Assert.That(model.Properties.Select(p => p.Name), Is.SupersetOf(new[] { "Label", "Count", "Items", "Status" }));
            var assembly = Compile(plugin.Object, includeFactory: true);
            var type = assembly.GetType("Samples.Models.Quota")!;
            var constructor = type.GetConstructor([typeof(IEnumerable<string>), typeof(string)]);
            Assert.That(constructor, Is.Not.Null, "Required inherited leaves remain public constructor arguments.");
            var factory = assembly.GetType("Samples.SamplesModelFactory")!.GetMethods().Single(m => m.Name == "Quota");
            Assert.That(factory.GetParameters().Select(p => p.Name), Is.EquivalentTo(new[] { "items", "status", "label", "count" }));
            var args = factory.GetParameters().Select(p => p.Name switch
            {
                "items" => (object)new[] { "one" },
                "label" => "caller",
                "count" => 7,
                "status" => "ready",
                _ => null
            }).ToArray();
            var instance = factory.Invoke(null, args)!;
            Assert.That(type.GetProperty("Label")!.GetValue(instance), Is.EqualTo("caller"));
            Assert.That(type.GetProperty("Count")!.GetValue(instance), Is.EqualTo(7));
            Assert.That(type.GetProperty("Status")!.GetValue(instance), Is.EqualTo("ready"));
            Assert.That((IList<string>)type.GetProperty("Items")!.GetValue(instance)!, Is.EqualTo(new[] { "one" }));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("W")));
            Assert.That(json.RootElement.GetProperty("properties").GetProperty("label").GetString(), Is.EqualTo("caller"));
        }

        [Test]
        public void ExplicitThreeLevelInheritancePreservesPublicConstructorAndFactory()
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json;
            // Faithful BarSettingsResource.flattenedNestedProperty hierarchy from bar.tsp.
            var deepest = InputFactory.Model("DeepQuotaProperties", usage: usage, properties:
                [InputFactory.Property("innerProp1", InputPrimitiveType.Int32),
                 InputFactory.Property("innerProp2", InputPrimitiveType.String, isRequired: true)]);
            var middle = InputFactory.Model("MiddleQuotaProperties", usage: usage, baseModel: deepest, properties:
                [InputFactory.Property("middleProp1", InputPrimitiveType.Int32, isRequired: true),
                 InputFactory.Property("middleProp2", new InputDictionaryType("dictionary", InputPrimitiveType.String, InputPrimitiveType.String), isRequired: true)]);
            var inner = InputFactory.Model("NestedQuotaProperties", usage: usage, baseModel: middle, properties:
                [InputFactory.Property("prop1", InputFactory.Array(InputPrimitiveType.String), isRequired: true),
                 InputFactory.Property("prop2", InputPrimitiveType.Int32, isRequired: true)]);
            var wrapper = InputFactory.Property("flattenedNestedProperty", inner, isRequired: true);
            Flatten(wrapper);
            var input = InputFactory.Model("ThreeLevelQuota", usage: usage, properties:
                [InputFactory.Property("propertyLeft", InputPrimitiveType.String, isRequired: true),
                 InputFactory.Property("anotherPropertyLeft", InputPrimitiveType.String, isRequired: true), wrapper,
                 InputFactory.Property("discriminatorProperty", InputPrimitiveType.String, isRequired: true)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner, middle, deepest], configurationJson: """{"package-name":"Samples"}""");
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            var assembly = Compile(plugin.Object, includeFactory: true);
            var type = assembly.GetType("Samples.Models.ThreeLevelQuota")!;
            var constructor = type.GetConstructor([typeof(string), typeof(string), typeof(string), typeof(int),
                typeof(IDictionary<string, string>), typeof(IEnumerable<string>), typeof(int), typeof(string)]);
            Assert.That(constructor, Is.Not.Null, "The original three-level flattened constructor's ordered CLR types must survive.");
            Assert.That(constructor!.GetParameters().Select(p => p.Name), Is.EqualTo(new[]
                { "propertyLeft", "anotherPropertyLeft", "innerProp2", "middleProp1", "middleProp2", "prop1", "prop2", "discriminatorProperty" }));
            var dictionary = new Dictionary<string, string> { ["key"] = "dictionary" };
            var instance = constructor.Invoke(["left", "another", "deep", 17, dictionary, new[] { "list" }, 29, "independent"]);
            var factory = assembly.GetType("Samples.SamplesModelFactory")!.GetMethods().Single(m => m.Name == "ThreeLevelQuota");
            Assert.That(factory.GetParameters().Select(p => p.Name), Is.EqualTo(new[]
                { "propertyLeft", "anotherPropertyLeft", "innerProp1", "innerProp2", "middleProp1", "middleProp2", "prop1", "prop2", "discriminatorProperty" }));
            Assert.That(factory.GetParameters().All(p => p.HasDefaultValue), Is.True);
            var factoryInstance = factory.Invoke(null, ["left", "another", 11, "deep", 17, dictionary, new[] { "list" }, 29, "independent"]);
            foreach (var value in new[] { instance, factoryInstance! })
            {
                Assert.That(type.GetProperty("InnerProp2")!.GetValue(value), Is.EqualTo("deep"));
                Assert.That(type.GetProperty("MiddleProp1")!.GetValue(value), Is.EqualTo(17));
                Assert.That((IDictionary<string, string>)type.GetProperty("MiddleProp2")!.GetValue(value)!, Is.EqualTo(dictionary));
                Assert.That((IList<string>)type.GetProperty("Prop1")!.GetValue(value)!, Is.EqualTo(new[] { "list" }));
                Assert.That(type.GetProperty("Prop2")!.GetValue(value), Is.EqualTo(29));
                Assert.That(type.GetProperty("DiscriminatorProperty")!.GetValue(value), Is.EqualTo("independent"));
                using var json = JsonDocument.Parse(ModelReaderWriter.Write(value, new ModelReaderWriterOptions("W")));
                var nested = json.RootElement.GetProperty("flattenedNestedProperty");
                Assert.That(nested.GetProperty("innerProp2").GetString(), Is.EqualTo("deep"));
                Assert.That(nested.GetProperty("middleProp1").GetInt32(), Is.EqualTo(17));
                Assert.That(nested.GetProperty("middleProp2").GetProperty("key").GetString(), Is.EqualTo("dictionary"));
                Assert.That(nested.GetProperty("prop1")[0].GetString(), Is.EqualTo("list"));
                Assert.That(nested.GetProperty("prop2").GetInt32(), Is.EqualTo(29));
                Assert.That(json.RootElement.TryGetProperty("innerProp2", out _), Is.False);
            }
            Assert.That(type.GetProperty("InnerProp1")!.GetValue(factoryInstance), Is.EqualTo(11));
        }

        [Test]
        public void SafeReadOnlyCollectionPreservesFactoryAndGetter()
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Output | InputModelTypeUsage.Json;
            var inner = InputFactory.Model("HistoricalData", usage: usage, properties:
                [InputFactory.Property("values", InputFactory.Array(InputPrimitiveType.Int64), isReadOnly: true)]);
            var wrapper = InputFactory.Property("prediction", inner);
            var input = InputFactory.Model("Forecast", usage: usage, properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner], configurationJson: """{"package-name":"Samples"}""");
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            Assert.That(model.Properties.Any(p => p.Name == "PredictionValues"), Is.True);
            var assembly = Compile(plugin.Object, includeFactory: true);
            var factory = assembly.GetType("Samples.SamplesModelFactory")!.GetMethods().Single(m => m.Name == "Forecast");
            Assert.That(factory.GetParameters().Select(p => p.Name), Is.EqualTo(new[] { "predictionValues" }));
            var instance = factory.Invoke(null, [new long[] { 3, 9 }])!;
            var property = instance.GetType().GetProperty("PredictionValues")!;
            Assert.That(property.SetMethod, Is.Null);
            Assert.That((IReadOnlyList<long>)property.GetValue(instance)!, Is.EqualTo(new long[] { 3, 9 }));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void OptionalMutableCollectionGetterPreservesCallerMutation(bool readOnlyWrapper)
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json;
            var inner = InputFactory.Model("Applications", usage: usage, properties:
                [InputFactory.Property("items", InputFactory.Array(InputPrimitiveType.String))]);
            var input = InputFactory.Model("VirtualMachine", usage: usage, properties:
                [InputFactory.Property("profile", inner, isReadOnly: readOnlyWrapper)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner], configurationJson: """{"package-name":"Samples"}""");
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            Assert.That(model.Properties.Any(p => p.Name == "Items"), Is.True);
            var type = Compile(plugin.Object, includeFactory: true).GetType("Samples.Models.VirtualMachine")!;
            var instance = Activator.CreateInstance(type)!;
            using var before = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("W")));
            Assert.That(before.RootElement.TryGetProperty("profile", out _), Is.False);
            var property = type.GetProperty("Items")!;
            var values = (IList<string>?)property.GetValue(instance);
            Assert.That(values, Is.Not.Null, "The existing public collection getter is usable without assigning wire storage.");
            Assert.That(property.GetValue(instance), Is.SameAs(values));
            values!.Add("caller");
            // Read-only wrapper state is excluded from requests, but retained in persistence.
            using var after = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions(readOnlyWrapper ? "J" : "W")));
            Assert.That(after.RootElement.GetProperty("profile").GetProperty("items")[0].GetString(), Is.EqualTo("caller"));
        }

        // Regression for #63717: a required, getter-only outer wrapper must not
        // hide the mutable collection exposed by the inner model's lazy getter.
        [Test]
        public void RequiredGetterOnlyWrapperPreservesMutableFlattenedCollection()
        {
            var resourceId = InputFactory.Primitive.String("armResourceIdentifier", "Azure.Core.armResourceIdentifier");
            const InputModelTypeUsage usage = InputModelTypeUsage.Input | InputModelTypeUsage.Json;
            var requestProperties = InputFactory.Model("ReprotectRequestProperties", usage: usage, properties:
                [InputFactory.Property("selectedResourceIds", InputFactory.Array(resourceId))]);
            var reprotectContent = InputFactory.Model("ReprotectContent", usage: usage, properties:
                [InputFactory.Property("reprotectRequestProperties", requestProperties)]);
            var wrapper = InputFactory.Property("reprotectProperties", reprotectContent, isRequired: true);
            Flatten(wrapper);
            var input = InputFactory.Model("DrillRunReprotectContent", usage: usage, properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, reprotectContent, requestProperties]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);

            var internalWrapper = model.Properties.Single(p => p.Name == "ReprotectProperties");
            Assert.That(internalWrapper.WireInfo!.IsRequired, Is.True);
            Assert.That(internalWrapper.Body.HasSetter, Is.False,
                "The regression requires a wrapper that callers cannot assign.");

            var assembly = Compile(plugin.Object);
            const string collectionName = "ReprotectRequestSelectedResourceIds";
            var innerType = assembly.GetType("Samples.Models.ReprotectContent")!;
            var inner = Activator.CreateInstance(innerType)!;
            Assert.That(innerType.GetProperty(collectionName)!.GetValue(inner), Is.Not.Null,
                "The inner model already exposes a usable lazy-initialized collection.");

            var outerType = assembly.GetType("Samples.Models.DrillRunReprotectContent")!;
            var outer = Activator.CreateInstance(outerType)!;
            var collectionProperty = outerType.GetProperty(collectionName)!;
            Assert.That(collectionProperty.SetMethod, Is.Null);
            var ids = (IList<ResourceIdentifier>?)collectionProperty.GetValue(outer);
            Assert.That(ids, Is.Not.Null,
                "Public parameterless construction must expose a mutable collection, not null.");
            var id = new ResourceIdentifier("/subscriptions/sub/resourceGroups/rg/providers/Test/widgets/a");
            ids!.Add(id);
            Assert.That(collectionProperty.GetValue(outer), Is.SameAs(ids));

            using var json = JsonDocument.Parse(ModelReaderWriter.Write(outer, new ModelReaderWriterOptions("W")));
            var serializedIds = json.RootElement.GetProperty("reprotectProperties")
                .GetProperty("reprotectRequestProperties").GetProperty("selectedResourceIds");
            Assert.That(serializedIds.GetArrayLength(), Is.EqualTo(1));
            Assert.That(serializedIds[0].GetString(), Is.EqualTo(id.ToString()));
        }

        [Test]
        public void CollectionWrapperInitializerPreservesOptionalAndSerializationStates([Values] bool wrapperRequired)
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Input | InputModelTypeUsage.Json;
            var requestProperties = InputFactory.Model("ReprotectRequestProperties", usage: usage, properties:
                [InputFactory.Property("selectedResourceIds", InputFactory.Array(InputPrimitiveType.String))]);
            var reprotectContent = InputFactory.Model("ReprotectContent", usage: usage, properties:
                [InputFactory.Property("reprotectRequestProperties", requestProperties)]);
            var wrapper = InputFactory.Property("reprotectProperties", reprotectContent, isRequired: wrapperRequired);
            Flatten(wrapper);
            var input = InputFactory.Model("DrillRunReprotectContent", usage: usage, properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, reprotectContent, requestProperties]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);

            var wrapperBody = (AutoPropertyBody)model.Properties.Single(p => p.Name == "ReprotectProperties").Body;
            Assert.That(wrapperBody.InitializationExpression is not null, Is.EqualTo(wrapperRequired));
            var assembly = Compile(plugin.Object);
            var outerType = assembly.GetType("Samples.Models.DrillRunReprotectContent")!;
            var innerType = assembly.GetType("Samples.Models.ReprotectContent")!;
            var wrapperProperty = outerType.GetProperty("ReprotectProperties", BindingFlags.Instance | BindingFlags.NonPublic)!;
            if (!wrapperRequired)
            {
                var publiclyConstructed = Activator.CreateInstance(outerType)!;
                Assert.That(wrapperProperty.GetValue(publiclyConstructed), Is.Null);
                using var json = JsonDocument.Parse(ModelReaderWriter.Write(publiclyConstructed, new ModelReaderWriterOptions("W")));
                Assert.That(json.RootElement.TryGetProperty("reprotectProperties", out _), Is.False,
                    "The fix must not materialize an absent optional wrapper.");
            }

            // The full constructor used by deserialization must retain its supplied
            // wrapper state, including null, rather than the public-construction default.
            var fullConstructor = outerType.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null,
                [innerType, typeof(IDictionary<string, BinaryData>)], null)!;
            Assert.That(fullConstructor, Is.Not.Null);
            var absent = fullConstructor.Invoke([null, null]);
            Assert.That(wrapperProperty.GetValue(absent), Is.Null);
            if (wrapperRequired)
            {
                Assert.That(outerType.GetProperty("ReprotectRequestSelectedResourceIds")!.GetValue(absent), Is.Null);
            }

            var inner = Activator.CreateInstance(innerType)!;
            var ids = (IList<string>)innerType.GetProperty("ReprotectRequestSelectedResourceIds")!.GetValue(inner)!;
            ids.Add("selected-resource");
            var populated = fullConstructor.Invoke([inner, null]);
            Assert.That(wrapperProperty.GetValue(populated), Is.SameAs(inner));
            using var populatedJson = JsonDocument.Parse(ModelReaderWriter.Write(populated, new ModelReaderWriterOptions("W")));
            Assert.That(populatedJson.RootElement.GetProperty("reprotectProperties")
                .GetProperty("reprotectRequestProperties").GetProperty("selectedResourceIds")[0].GetString(),
                Is.EqualTo("selected-resource"));
        }

        [Test]
        public void RequiredCollectionWrapperSupportsDirectFlattening(
            [Values] bool safeFlatten, [Values] bool dictionary)
        {
            var (plugin, model) = CreateCollectionWrapperModel(safeFlatten, dictionary, wrapperRequired: true);
            Visit(model);
            var wrapper = model.Properties.Single(p => p.Name == "CollectionProperties");
            Assert.That(wrapper.Body.HasSetter, Is.False);
            Assert.That(((AutoPropertyBody)wrapper.Body).InitializationExpression, Is.Not.Null);
            Assert.That(model.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                .Signature.Parameters, Is.Empty);

            var type = Compile(plugin.Object).GetType("Samples.Models.CollectionContent")!;
            var instance = Activator.CreateInstance(type)!;
            var property = type.GetProperty(safeFlatten ? "CollectionItems" : "Items")!;
            var collection = property.GetValue(instance);
            Assert.That(collection, Is.Not.Null);
            Assert.That(property.SetMethod, Is.Null);
            if (dictionary)
            {
                ((IDictionary<string, string>)collection!).Add("key", "value");
            }
            else
            {
                ((IList<string>)collection!).Add("value");
            }
            Assert.That(property.GetValue(instance), Is.SameAs(collection));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("W")));
            var items = json.RootElement.GetProperty("collectionProperties").GetProperty("items");
            Assert.That(dictionary ? items.GetProperty("key").GetString() : items[0].GetString(), Is.EqualTo("value"));
        }

        [Test]
        public void CollectionWrapperJsonReaderPreservesWireState(
            [Values] bool safeFlatten, [Values] bool dictionary, [Values] bool wrapperRequired)
        {
            var (plugin, model) = CreateCollectionWrapperModel(safeFlatten, dictionary, wrapperRequired);
            Visit(model);
            var type = Compile(plugin.Object).GetType("Samples.Models.CollectionContent")!;
            var wrapper = type.GetProperty("CollectionProperties", BindingFlags.Instance | BindingFlags.NonPublic)!;
            var collection = type.GetProperty(safeFlatten ? "CollectionItems" : "Items")!;
            var options = new ModelReaderWriterOptions("J");
            var populated = dictionary
                ? """{"collectionProperties":{"items":{"key":"value"}}}"""
                : """{"collectionProperties":{"items":["value"]}}""";
            foreach (var payload in new[] { "{}", """{"collectionProperties":null}""", """{"collectionProperties":{}}""", populated })
            {
                var instance = ModelReaderWriter.Read(new BinaryData(payload), type, options)!;
                using var inputJson = JsonDocument.Parse(payload);
                var hasWrapper = inputJson.RootElement.TryGetProperty("collectionProperties", out var inputWrapper)
                    && inputWrapper.ValueKind != JsonValueKind.Null;
                Assert.That(wrapper.GetValue(instance) is not null, Is.EqualTo(hasWrapper), payload);
                if (hasWrapper)
                {
                    var value = collection.GetValue(instance);
                    Assert.That(value, Is.Not.Null, payload);
                    var expectedCount = payload == populated ? 1 : 0;
                    Assert.That(dictionary ? ((IDictionary<string, string>)value!).Count : ((IList<string>)value!).Count,
                        Is.EqualTo(expectedCount), payload);
                }
                else if (wrapperRequired)
                {
                    Assert.That(collection.GetValue(instance), Is.Null,
                        "Reading an absent required wrapper must retain the existing deserialization state.");
                }

                using var output = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("W")));
                var hasOutputWrapper = output.RootElement.TryGetProperty("collectionProperties", out var outputWrapper);
                Assert.That(hasOutputWrapper, Is.EqualTo(hasWrapper || wrapperRequired), payload);
                if (!hasWrapper && wrapperRequired)
                {
                    Assert.That(outputWrapper.ValueKind, Is.EqualTo(JsonValueKind.Null), payload);
                }
                else if (hasWrapper)
                {
                    Assert.That(outputWrapper.TryGetProperty("items", out var items), Is.EqualTo(payload == populated), payload);
                    if (payload == populated)
                    {
                        Assert.That(dictionary ? items.GetProperty("key").GetString() : items[0].GetString(), Is.EqualTo("value"));
                    }
                }
            }
        }

        [Test]
        public void PreservesHistoricalLeafType(
            [Values] bool safeFlatten, [Values] bool previouslyNullable, [Values] bool wrapperRequired, [Values] bool leafRequired)
        {
            var propertyName = safeFlatten ? "CapacitySize" : "Size";
            var (plugin, model, inner) = CreateCapacityModel(safeFlatten, wrapperRequired, leafRequired);
            var previous = new ContractView(model.Name);
            previous.ContractProperties =
            [
                new PropertyProvider(null, MethodSignatureModifiers.Public,
                    new CSharpType(typeof(long), isNullable: previouslyNullable), propertyName,
                    new AutoPropertyBody(true), previous)
            ];
            ModelTestHelper.SetLastContractView(model, previous);

            Visit(model);

            var property = model.Properties.Single(p => p.Name == propertyName);
            Assert.That(property.Type, Is.EqualTo(new CSharpType(typeof(long), isNullable: previouslyNullable)));
            Assert.That(inner.Properties.Single(p => p.Name == "Size").Type.IsNullable, Is.EqualTo(!leafRequired),
                "Preserving the public API must not change the wire property's requiredness.");
            var text = plugin.Object.GetWriter(model).Write().Content;
            Assert.That(text, previouslyNullable || leafRequired
                ? Does.Not.Contain("Capacity.Size.GetValueOrDefault()")
                : Does.Contain("Capacity.Size.GetValueOrDefault()"));

            var type = Compile(plugin.Object).GetType("Samples.Models.CapacityModel")!;
            var instance = Activator.CreateInstance(type, nonPublic: true)!;
            var leaf = type.GetProperty(propertyName)!;
            Assert.That(leaf.GetValue(instance), Is.EqualTo(previouslyNullable ? null : (object)0L),
                "An absent wrapper must be readable without changing its wire state.");
            Assert.That(type.GetProperty("Capacity", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(instance), Is.Null);
            if (!wrapperRequired)
            {
                using var absent = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("W")));
                Assert.That(absent.RootElement.TryGetProperty("capacity", out _), Is.False);
            }
            foreach (var value in new[] { 0L, long.MinValue, long.MaxValue, 37L })
            {
                leaf.SetValue(instance, value);
                Assert.That(leaf.GetValue(instance), Is.EqualTo(value));
                using var json = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("J")));
                Assert.That(json.RootElement.GetProperty("capacity").GetProperty("size").GetInt64(), Is.EqualTo(value));
            }
            var roundTrip = ModelReaderWriter.Read(new BinaryData("""{"capacity":{"size":19}}"""), type, new ModelReaderWriterOptions("J"));
            Assert.That(leaf.GetValue(roundTrip), Is.EqualTo(19L));
            if (!leafRequired)
            {
                var omitted = ModelReaderWriter.Read(new BinaryData("""{"capacity":{}}"""), type, new ModelReaderWriterOptions("J"));
                Assert.That(leaf.GetValue(omitted), Is.EqualTo(previouslyNullable ? null : (object)0L));
                using var absentLeaf = JsonDocument.Parse(ModelReaderWriter.Write(omitted!, new ModelReaderWriterOptions("W")));
                Assert.That(absentLeaf.RootElement.GetProperty("capacity").TryGetProperty("size", out _), Is.False);
            }
            if (previouslyNullable && !leafRequired)
            {
                leaf.SetValue(instance, null);
                Assert.That(leaf.GetValue(instance), Is.Null);
                using var cleared = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("W")));
                Assert.That(cleared.RootElement.GetProperty("capacity").TryGetProperty("size", out _), Is.False);
            }
            else if (previouslyNullable)
            {
                leaf.SetValue(instance, null);
                Assert.That(leaf.GetValue(instance), Is.EqualTo(safeFlatten ? null : (object)37L),
                    "Keep existing null-setter semantics for required wire leaves: safe flatten clears its wrapper; explicit flatten preserves siblings.");
            }
        }

        [Test]
        public void RestoredConstructorPreservesExactTypesAndValues([Values] bool previouslyNullable, [Values] bool wrapperRequired)
        {
            var oldType = previouslyNullable ? "long?" : "long";
            var sku = InputFactory.Model("CapacitySku", properties:
            [
                InputFactory.Property("name", InputPrimitiveType.String, isRequired: true),
                InputFactory.Property("tier", InputPrimitiveType.String)
            ]);
            var properties = InputFactory.Model("CapacityProperties", properties:
            [
                InputFactory.Property("sku", sku, isRequired: true),
                InputFactory.Property("baseSizeTiB", InputPrimitiveType.Int64),
                InputFactory.Property("extendedCapacitySizeTiB", InputPrimitiveType.Int64)
            ]);
            var wrapper = InputFactory.Property("properties", properties, isRequired: wrapperRequired);
            Flatten(wrapper);
            var input = InputFactory.Model("CapacityData", properties:
            [
                InputFactory.Property("location", InputFactory.Primitive.String("azureLocation", "Azure.Core.azureLocation"), isRequired: true),
                wrapper
            ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, properties, sku],
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", $$"""
                    namespace Samples.Models
                    {
                        public partial class CapacityData
                        {
                            public CapacityData(Azure.Core.AzureLocation location, CapacitySku sku, {{oldType}} baseSizeTiB, {{oldType}} extendedCapacitySizeTiB) { }
                            public Azure.Core.AzureLocation Location { get; set; }
                            public CapacitySku Sku { get; set; }
                            public {{oldType}} BaseSizeTiB { get; set; }
                            public {{oldType}} ExtendedCapacitySizeTiB { get; set; }
                        }
                        public partial class CapacitySku { }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            var skuProvider = plugin.Object.TypeFactory.CreateModel(sku)!;
            Visit(model);
            ManagementMockHelpers.ProcessTypeForBackCompatibility(model);

            var constructors = model.Constructors.Where(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)).ToArray();
            Assert.That(constructors.Any(c => c.Signature.Parameters.Count == (wrapperRequired ? 2 : 1)), Is.True);
            var compatibility = constructors.Single(c => c.Signature.Parameters.Count == 4);
            Assert.That(compatibility.Signature.Parameters.Select(p => p.Type),
                Is.EqualTo(new CSharpType[] { typeof(AzureLocation), skuProvider.Type,
                    new(typeof(long), isNullable: previouslyNullable), new(typeof(long), isNullable: previouslyNullable) }),
                "Parameter count alone does not establish binary compatibility.");
            Assert.That(compatibility.Signature.Initializer!.IsBase, Is.False);
            Assert.That(compatibility.Signature.Initializer.Arguments.Select(a => a.ToDisplayString()),
                Is.EqualTo(wrapperRequired ? new[] { "location", "sku" } : new[] { "location" }));
            var body = compatibility.BodyStatements!.ToDisplayString();
            Assert.That(body, Does.Contain("BaseSizeTiB = baseSizeTiB"));
            Assert.That(body, Does.Contain("ExtendedCapacitySizeTiB = extendedCapacitySizeTiB"));

            var assembly = Compile(plugin.Object);
            var type = assembly.GetType("Samples.Models.CapacityData")!;
            var skuType = assembly.GetType("Samples.Models.CapacitySku")!;
            var skuInstance = Activator.CreateInstance(skuType, ["Premium"])!;
            var valueType = previouslyNullable ? typeof(long?) : typeof(long);
            var constructor = type.GetConstructor([typeof(AzureLocation), skuType, valueType, valueType]);
            Assert.That(constructor, Is.Not.Null);
            var instance = constructor!.Invoke([AzureLocation.WestUS, skuInstance, 23L, 41L]);
            Assert.That(type.GetProperty("Location")!.GetValue(instance), Is.EqualTo(AzureLocation.WestUS));
            Assert.That(type.GetProperty("Sku")!.GetValue(instance), Is.SameAs(skuInstance));
            Assert.That(type.GetProperty("BaseSizeTiB")!.GetValue(instance), Is.EqualTo(23L));
            Assert.That(type.GetProperty("ExtendedCapacitySizeTiB")!.GetValue(instance), Is.EqualTo(41L));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("J")));
            Assert.That(json.RootElement.GetProperty("properties").GetProperty("baseSizeTiB").GetInt64(), Is.EqualTo(23L));
            Assert.That(json.RootElement.GetProperty("properties").GetProperty("extendedCapacitySizeTiB").GetInt64(), Is.EqualTo(41L));
            if (previouslyNullable)
            {
                var omitted = constructor.Invoke([AzureLocation.WestUS, skuInstance, null, null]);
                Assert.That(type.GetProperty("BaseSizeTiB")!.GetValue(omitted), Is.Null);
                Assert.That(type.GetProperty("ExtendedCapacitySizeTiB")!.GetValue(omitted), Is.Null);
            }
        }

        [Test]
        public void SafeFlattenRestoresExactConstructor([Values] bool previouslyNullable, [Values] bool wrapperRequired)
        {
            var oldType = previouslyNullable ? "long?" : "long";
            var inner = InputFactory.Model("CapacityProperties", properties: [InputFactory.Property("size", InputPrimitiveType.Int64)]);
            var input = InputFactory.Model("CapacityModel", properties:
            [
                InputFactory.Property("location", InputPrimitiveType.String, isRequired: true),
                InputFactory.Property("capacity", inner, isRequired: wrapperRequired)
            ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner],
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", $$"""
                    namespace Samples.Models
                    {
                        public partial class CapacityModel
                        {
                            public CapacityModel(string location, {{oldType}} capacitySize) { }
                            public string Location { get; set; }
                            public {{oldType}} CapacitySize { get; set; }
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            ManagementMockHelpers.ProcessTypeForBackCompatibility(model);
            var type = Compile(plugin.Object).GetType("Samples.Models.CapacityModel")!;
            var constructor = type.GetConstructor([typeof(string), previouslyNullable ? typeof(long?) : typeof(long)]);
            Assert.That(constructor, Is.Not.Null);
            var instance = constructor!.Invoke(["westus", 31L]);
            Assert.That(type.GetProperty("Location")!.GetValue(instance), Is.EqualTo("westus"));
            Assert.That(type.GetProperty("CapacitySize")!.GetValue(instance), Is.EqualTo(31L));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(instance, new ModelReaderWriterOptions("J")));
            Assert.That(json.RootElement.GetProperty("capacity").GetProperty("size").GetInt64(), Is.EqualTo(31L));
        }

        [Test]
        public void MixedHistoricalConstructorNullabilityPreservesAvailableSignatures(
            [Values] bool safeFlatten, [Values] bool wrapperRequired, [Values] bool nullableFirst,
            [Values("none", "custom", "partial-custom", "baseline", "baseline-nullable")] string resolution)
        {
            var name = safeFlatten ? "CapacitySize" : "Size";
            var parameterName = safeFlatten ? "capacitySize" : "size";
            var nonNullableConstructor = $"public CapacityModel(string location, long {parameterName}) {{ }}";
            var nullableConstructor = $"public CapacityModel(string location, long? {parameterName}) {{ }}";
            var inner = InputFactory.Model("CapacityProperties", properties: [InputFactory.Property("size", InputPrimitiveType.Int64)]);
            var wrapper = InputFactory.Property("capacity", inner, isRequired: wrapperRequired);
            if (!safeFlatten)
            {
                Flatten(wrapper);
            }
            var input = InputFactory.Model("CapacityModel", properties:
            [
                InputFactory.Property("location", InputPrimitiveType.String, isRequired: true),
                wrapper
            ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, inner],
                apiCompatBaseline: resolution is "baseline" or "baseline-nullable" ? ApiCompatBaseline.Parse(
                    [$"MembersMustExist : Member 'Samples.Models.CapacityModel..ctor(System.String, {(resolution == "baseline" ? "System.Int64" : "System.Nullable<System.Int64>")})' does not exist in the implementation but it does exist in the contract."]) : null,
                customizationSources: resolution is "custom" or "partial-custom"
                    ? [$$"""
                        namespace Samples.Models
                        {
                            public partial class CapacityModel
                            {
                                public CapacityModel(string location, long {{parameterName}}) : this(location)
                                {
                                    {{name}} = {{parameterName}};
                                }
                                {{(resolution == "custom" ? $"public CapacityModel(string location, long? {parameterName}) : this(location) {{ {name} = {parameterName}; }}" : "")}}
                            }
                        }
                        """]
                    : null,
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", $$"""
                    namespace Samples.Models
                    {
                        public partial class CapacityModel
                        {
                            {{(nullableFirst ? nullableConstructor : nonNullableConstructor)}}
                            {{(nullableFirst ? nonNullableConstructor : nullableConstructor)}}
                            public string Location { get; set; }
                            public long? {{name}} { get; set; }
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            using var diagnostics = CaptureDiagnostics(plugin);
            Visit(model);
            ManagementMockHelpers.ProcessTypeForBackCompatibility(model);
            _ = plugin.Object.GetWriter(model).Write();

            var constructors = model.Constructors.Concat(model.CustomCodeView?.Constructors ?? [])
                .Where(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)
                    && c.Signature.Parameters.Count == 2).ToArray();
            Assert.That(constructors.Any(c => c.Signature.Parameters[1].Type.Equals(new CSharpType(typeof(long?)))), Is.EqualTo(resolution is not ("partial-custom" or "baseline-nullable")));
            Assert.That(constructors.Any(c => c.Signature.Parameters[1].Type.Equals(new CSharpType(typeof(long)))), Is.EqualTo(resolution is not "baseline"));
            if (resolution == "none")
            {
                var type = Compile(plugin.Object).GetType("Samples.Models.CapacityModel")!;
                foreach (object? value in new object?[] { null, 31L })
                {
                    var instance = type.GetConstructor([typeof(string), typeof(long?)])!.Invoke(["westus", value]);
                    Assert.That(type.GetProperty(name)!.GetValue(instance), Is.EqualTo(value));
                }
                var nonNullableInstance = type.GetConstructor([typeof(string), typeof(long)])!.Invoke(["westus", 31L]);
                Assert.That(type.GetProperty(name)!.GetValue(nonNullableInstance), Is.EqualTo(31L));
            }
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""));
        }

        [Test]
        public void HistoricalOverloadRestorationPreservesInitializerBinding(
            [Values] bool customInitializer, [Values] bool ambiguousTargets)
        {
            var defaultArgument = ambiguousTargets ? "default(long?)" : "default";
            var customization = customInitializer ? $$"""
                namespace Samples.Models
                {
                    public partial class CapacityModel
                    {
                        public CapacityModel() : this({{defaultArgument}}) { }
                    }
                }
                """ : null;
            var inner = InputFactory.Model("CapacityProperties", properties:
                [InputFactory.Property("size", InputPrimitiveType.Int64, isRequired: customInitializer)]);
            var wrapper = InputFactory.Property("capacity",
                customInitializer ? new InputNullableType(inner) : inner,
                isRequired: customInitializer);
            Flatten(wrapper);
            var input = InputFactory.Model("CapacityModel", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner],
                customizationSources: customization is null ? null : [customization]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);

            var original = model.Constructors.ToArray();
            var constructors = original.Where(c => !customInitializer || c.Signature.Parameters.Count != 0).ToList();
            if (!customInitializer)
            {
                var parameterless = constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)
                    && c.Signature.Parameters.Count == 0);
                var signature = parameterless.Signature;
                ValueExpression argument = ambiguousTargets ? new CastExpression(Default, typeof(long?)) : Default;
                parameterless.Update(signature: new ConstructorSignature(signature.Type, signature.Description,
                    signature.Modifiers, signature.Parameters, signature.Attributes, new ConstructorInitializer(false, [argument])));
            }
            var size = new ParameterProvider("size", $"", typeof(long?));
            if (!constructors.Any(constructor => constructor.Signature.Parameters is [var parameter] &&
                parameter.Type.Equals(new CSharpType(typeof(long?)))))
            {
                constructors.Add(new ConstructorProvider(
                    new ConstructorSignature(model.Type, null, MethodSignatureModifiers.Public, [size]),
                    new ExpressionStatement(new AssignmentExpression(new MemberExpression(This, "Size"), size)), model));
            }
            if (ambiguousTargets)
            {
                constructors.Add(new ConstructorProvider(
                    new ConstructorSignature(model.Type, null, MethodSignatureModifiers.Public,
                        [new ParameterProvider("other", $"", typeof(string))]), MethodBodyStatement.Empty, model));
            }
            var previous = new ContractView(model.Name);
            previous.ContractConstructors =
            [
                new ConstructorProvider(new ConstructorSignature(previous.Type, null, MethodSignatureModifiers.Public,
                    [new ParameterProvider("size", $"", typeof(long?))]), MethodBodyStatement.Empty, previous),
                new ConstructorProvider(new ConstructorSignature(previous.Type, null, MethodSignatureModifiers.Public,
                    [new ParameterProvider("size", $"", typeof(long))]), MethodBodyStatement.Empty, previous)
            ];
            ModelTestHelper.SetLastContractView(model, previous);

            model.Update(constructors: ConstructorProviderHelpers.RestoreValueTypeNullabilityOverloads(model, original, constructors).ToArray());
            var type = Compile(plugin.Object, customizationSource: customization).GetType("Samples.Models.CapacityModel")!;
            var property = type.GetProperty("Size")!;
            Assert.That(property.GetValue(Activator.CreateInstance(type)), Is.Null,
                "Adding an overload must not change this(default) from a nullable default to zero.");
            foreach (object? value in new object?[] { null, 31L })
            {
                Assert.That(property.GetValue(type.GetConstructor([typeof(long?)])!.Invoke([value])), Is.EqualTo(value));
            }
            var restored = type.GetConstructors().SingleOrDefault(c => c.GetParameters().Length == 1
                && c.GetParameters()[0].ParameterType == typeof(long));
            Assert.That(restored is not null, Is.EqualTo(!customInitializer && !ambiguousTargets));
            if (restored is not null)
            {
                Assert.That(property.GetValue(restored.Invoke([31L])), Is.EqualTo(31L));
            }
        }

        [Test]
        public void MixedHistoricalConstructorNullabilityRestoresCrossedSignatures([Values] bool nullableFirst)
        {
            var inner = InputFactory.Model("CapacityProperties", properties:
            [
                InputFactory.Property("size", InputPrimitiveType.Int64),
                InputFactory.Property("count", InputPrimitiveType.Int32)
            ]);
            var wrapper = InputFactory.Property("capacity", inner);
            Flatten(wrapper);
            var input = InputFactory.Model("CapacityModel", properties:
            [
                InputFactory.Property("location", InputPrimitiveType.String, isRequired: true),
                wrapper
            ]);
            const string nullableSizeConstructor = "public CapacityModel(string location, long? size, int count) { }";
            const string nullableCountConstructor = "public CapacityModel(string location, long size, int? count) { }";
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, inner],
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", $$"""
                    namespace Samples.Models
                    {
                        public partial class CapacityModel
                        {
                            {{(nullableFirst ? nullableSizeConstructor : nullableCountConstructor)}}
                            {{(nullableFirst ? nullableCountConstructor : nullableSizeConstructor)}}
                            public string Location { get; set; }
                            public long? Size { get; set; }
                            public int? Count { get; set; }
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            ManagementMockHelpers.ProcessTypeForBackCompatibility(model);
            var type = Compile(plugin.Object).GetType("Samples.Models.CapacityModel")!;

            var nullableSize = type.GetConstructor([typeof(string), typeof(long?), typeof(int)])!.Invoke(["westus", null, 5]);
            Assert.That(type.GetProperty("Size")!.GetValue(nullableSize), Is.Null);
            Assert.That(type.GetProperty("Count")!.GetValue(nullableSize), Is.EqualTo(5));
            var nullableCount = type.GetConstructor([typeof(string), typeof(long), typeof(int?)])!.Invoke(["westus", 31L, null]);
            Assert.That(type.GetProperty("Size")!.GetValue(nullableCount), Is.EqualTo(31L));
            Assert.That(type.GetProperty("Count")!.GetValue(nullableCount), Is.Null);
            Assert.That(type.GetConstructor([typeof(string), typeof(long?), typeof(int?)]), Is.Null);
        }

        [Test]
        public void InternalHistoricalLeafDoesNotOverrideCurrentType([Values] bool safeFlatten)
        {
            var (plugin, model, _) = CreateCapacityModel(safeFlatten, wrapperRequired: false);
            var previous = new ContractView(model.Name);
            var name = safeFlatten ? "CapacitySize" : "Size";
            previous.ContractProperties =
            [
                new PropertyProvider(null, MethodSignatureModifiers.Internal, typeof(long), name, new AutoPropertyBody(true), previous)
            ];
            ModelTestHelper.SetLastContractView(model, previous);
            using var diagnostics = CaptureDiagnostics(plugin);
            Visit(model);
            _ = plugin.Object.GetWriter(model).Write();
            Assert.That(model.Properties.Single(p => p.Name == name).Type, Is.EqualTo(new CSharpType(typeof(long?))));
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""));
        }

        [Test]
        public void FlattenedEnumWithSamePublicTypeDoesNotRequireMapping()
        {
            var status = InputFactory.StringEnum("ProvisioningState", [("Ready", "Ready")],
                isExtensible: true, clientNamespace: "Samples.Models");
            var inner = InputFactory.Model("StoreProperties", properties: [InputFactory.Property("provisioningState", status)]);
            var wrapper = InputFactory.Property("properties", inner);
            Flatten(wrapper);
            var input = InputFactory.Model("StoreData", properties: [wrapper]);
            const string propertyName = "ProvisioningState";
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, inner],
                inputEnums: () => [status],
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", $$"""
                    namespace Samples.Models
                    {
                        public readonly partial struct ProvisioningState { }
                        public partial class StoreData
                        {
                            public ProvisioningState? {{propertyName}} { get; set; }
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            using var diagnostics = CaptureDiagnostics(plugin);
            Visit(model);

            var previousType = model.LastContractView!.Properties.Single(p => p.Name == propertyName).Type;
            var currentType = model.Properties.Single(p => p.Name == propertyName).Type;
            Assert.That(currentType.ToString(), Is.EqualTo(previousType.ToString()));
            Assert.That(currentType.Equals(previousType), Is.False,
                "The regression requires distinct generator type metadata for the same public C# type.");
            _ = plugin.Object.GetWriter(model).Write();
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("Cannot preserve flattened property"));
            Assert.That(Compile(plugin.Object).GetType("Samples.Models.StoreData"), Is.Not.Null);
        }

        [Test]
        public void FlattenedGenericLeafNullabilityDistinguishesValueTypesButNotReferences(
            [Values] bool valueType, [Values] bool nested)
        {
            var leaf = valueType ? (InputType)InputPrimitiveType.Int32 : InputPrimitiveType.String;
            var items = nested ? InputFactory.Array(InputFactory.Array(leaf)) : InputFactory.Array(leaf);
            var inner = InputFactory.Model("ListProperties", properties: [InputFactory.Property("items", items)]);
            var wrapper = InputFactory.Property("properties", inner);
            Flatten(wrapper);
            var input = InputFactory.Model("ListData", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            var innerModel = plugin.Object.TypeFactory.CreateModel(inner)!;
            var oldType = ChangeLeafNullability(innerModel.Properties.Single(p => p.Name == "Items").Type).WithNullable(true);
            var previous = new ContractView(model.Name);
            previous.ContractProperties =
            [
                new PropertyProvider(null, MethodSignatureModifiers.Public, oldType, "Items", new AutoPropertyBody(true), previous)
            ];
            ModelTestHelper.SetLastContractView(model, previous);

            using var diagnostics = CaptureDiagnostics(plugin);
            Visit(model);
            var currentType = model.Properties.Single(p => p.Name == "Items").Type;
            Assert.That(oldType.FullyQualifiedName, Is.EqualTo(currentType.FullyQualifiedName));
            Assert.That(oldType.HasSamePublicType(currentType), Is.EqualTo(!valueType),
                "Nullable reference annotations do not change generic type identity, but Nullable<T> does.");
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""));
        }

        private static CSharpType ChangeLeafNullability(CSharpType type)
            => type.Arguments.Count == 0
                ? type.WithNullable(!type.IsNullable)
                : new CSharpType(type.FrameworkType, type.IsNullable, type.Arguments.Select(ChangeLeafNullability).ToArray());

        [Test]
        public void HistoricalConstructorComparesNestedReferenceAnnotationsButKeepsValueNullability(
            [Values] bool nullableReference, [Values] bool nullableValue)
        {
            var (plugin, model, _) = CreateCapacityModel(safeFlatten: false, wrapperRequired: false);
            Visit(model);
            // Upstream constructs the same scalar projection before visitors. This
            // assertion tests CLR generic identity, not the retired visitor's provider.
            var flattened = model.Properties.OfType<Microsoft.TypeSpec.Generator.Providers.FlattenedPropertyProvider>().Single(p => p.Name == "Size");
            Assert.That(flattened.Path.Select(p => p.WireInfo!.SerializedName), Is.EqualTo(new[] { "capacity", "size" }));
            Assert.That(flattened.WireInfo, Is.Null, "Wire identity remains on the original path.");
            var previous = new ContractView(model.Name);
            var currentKeyType = new CSharpType(typeof(KeyValuePair<,>), typeof(string), typeof(int));
            var previousKeyType = new CSharpType(typeof(KeyValuePair<,>),
                new CSharpType(typeof(string), isNullable: nullableReference),
                new CSharpType(typeof(int), isNullable: nullableValue));
            var leaf = flattened.AsParameter;
            var currentParameters = new[] { leaf, new ParameterProvider("key", $"", currentKeyType, Default) };
            var previousParameters = new[] { leaf, new ParameterProvider("key", $"", previousKeyType, Default) };
            model.Update(constructors:
            [
                new ConstructorProvider(new ConstructorSignature(model.Type, null, MethodSignatureModifiers.Public, currentParameters),
                    MethodBodyStatement.Empty, model)
            ]);
            previous.ContractConstructors =
            [
                new ConstructorProvider(new ConstructorSignature(previous.Type, null, MethodSignatureModifiers.Public, previousParameters),
                    MethodBodyStatement.Empty, previous)
            ];
            ModelTestHelper.SetLastContractView(model, previous);

            Assert.That(currentKeyType.HasSamePublicType(previousKeyType), Is.EqualTo(!nullableValue),
                "Only nullable value-type arguments change a constructed generic type's CLR signature.");
        }

        [Test]
        public void DerivedWithOwnFlattenedPropertyCompilesAndInitializesFlattenedBase()
        {
            var state = InputFactory.StringEnum("DataTypeState", [("Enabled", "Enabled"), ("Disabled", "Disabled")],
                isExtensible: true, clientNamespace: "Samples.Models");
            var common = InputFactory.Model("DataConnectorDataTypeCommon", properties:
                [InputFactory.Property("state", state, isRequired: true)]);
            var baseModel = InputFactory.Model("AlertsDataTypeOfDataConnector", properties:
                [InputFactory.Property("alerts", common, isRequired: true)]);
            var derivedModel = InputFactory.Model("McasDataConnectorDataTypes", baseModel: baseModel, properties:
                [InputFactory.Property("discoveryLogs", common)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [common, baseModel, derivedModel], inputEnums: () => [state]);
            var baseProvider = plugin.Object.TypeFactory.CreateModel(baseModel)!;
            var derivedProvider = plugin.Object.TypeFactory.CreateModel(derivedModel)!;
            _ = baseProvider.Constructors;
            _ = derivedProvider.Constructors;
            Visit(derivedProvider);

            var assembly = Compile(plugin.Object);
            var stateType = assembly.GetType("Samples.Models.DataTypeState")!;
            var derivedType = assembly.GetType("Samples.Models.McasDataConnectorDataTypes")!;
            var constructor = derivedType.GetConstructor([stateType]);
            Assert.That(constructor, Is.Not.Null);
            var enabled = Activator.CreateInstance(stateType, ["Enabled"]);
            var instance = constructor!.Invoke([enabled]);
            Assert.That(derivedType.GetProperty("AlertsState")!.GetValue(instance)!.ToString(), Is.EqualTo("Enabled"));
            var disabled = Activator.CreateInstance(stateType, ["Disabled"]);
            derivedType.GetProperty("DiscoveryLogsState")!.SetValue(instance, disabled);
            Assert.That(derivedType.GetProperty("DiscoveryLogsState")!.GetValue(instance)!.ToString(), Is.EqualTo("Disabled"));
        }

        [Test]
        public void RestoredFlattenedEnumConstructorDoesNotRequireMapping()
        {
            var status = InputFactory.StringEnum("ProvisioningState", [("Ready", "Ready")],
                isExtensible: true, clientNamespace: "Samples.Models");
            var inner = InputFactory.Model("StoreProperties", properties:
                [InputFactory.Property("provisioningState", status, isRequired: true)]);
            var wrapper = InputFactory.Property("properties", inner, isRequired: true);
            Flatten(wrapper);
            var input = InputFactory.Model("StoreData", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, inner],
                inputEnums: () => [status],
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", """
                    namespace Samples.Models
                    {
                        public readonly partial struct ProvisioningState { }
                        public partial class StoreData
                        {
                            public StoreData(ProvisioningState provisioningState) { }
                            public ProvisioningState ProvisioningState { get; set; }
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            using var diagnostics = CaptureDiagnostics(plugin);
            Visit(model);
            ManagementMockHelpers.ProcessTypeForBackCompatibility(model);
            _ = plugin.Object.GetWriter(model).Write();

            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("Cannot preserve historical constructor"));
            Assert.That(model.Constructors.Any(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)
                && c.Signature.Parameters.Count == 1
                && c.Signature.Parameters[0].Type.ToString() == "global::Samples.Models.ProvisioningState"), Is.True);
            var assembly = Compile(plugin.Object);
            var storeType = assembly.GetType("Samples.Models.StoreData")!;
            var statusType = assembly.GetType("Samples.Models.ProvisioningState")!;
            Assert.That(storeType.GetConstructor([statusType]), Is.Not.Null);
        }

        [Test]
        public void FlattenedTypeChangedFromEnumToStructIsNotConsideredSamePublicType()
        {
            var status = InputFactory.StringEnum("ProvisioningState", [("Ready", "Ready")],
                isExtensible: true, clientNamespace: "Samples.Models");
            var inner = InputFactory.Model("StoreProperties", properties: [InputFactory.Property("provisioningState", status)]);
            var wrapper = InputFactory.Property("properties", inner);
            Flatten(wrapper);
            var input = InputFactory.Model("StoreData", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, inner],
                inputEnums: () => [status],
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", """
                    namespace Samples.Models
                    {
                        public enum ProvisioningState { Ready }
                        public partial class StoreData
                        {
                            public ProvisioningState? ProvisioningState { get; set; }
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            using var diagnostics = CaptureDiagnostics(plugin);
            Visit(model);

            var previousType = model.LastContractView!.Properties.Single(p => p.Name == "ProvisioningState").Type;
            var currentType = model.Properties.Single(p => p.Name == "ProvisioningState").Type;
            Assert.That(previousType.ToString(), Is.EqualTo(currentType.ToString()));
            Assert.That(previousType.IsStruct, Is.False);
            Assert.That(currentType.IsStruct, Is.True);
            Assert.That(previousType.HasSamePublicType(currentType), Is.False);
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""));
        }

        [Test]
        public void IncompatibleLeafTypeDoesNotBlockGeneration([Values] bool safeFlatten, [Values] bool customized)
        {
            var (plugin, model, _) = CreateCapacityModel(safeFlatten, wrapperRequired: false);
            var previous = new ContractView(model.Name);
            var name = safeFlatten ? "CapacitySize" : "Size";
            previous.ContractProperties =
            [
                new PropertyProvider(null, MethodSignatureModifiers.Public, typeof(Uri), name, new AutoPropertyBody(true), previous)
            ];
            ModelTestHelper.SetLastContractView(model, previous);
            if (customized)
            {
                var custom = new ContractView(model.Name);
                custom.ContractProperties =
                [
                    new PropertyProvider(null, MethodSignatureModifiers.Public, typeof(Uri), name, new AutoPropertyBody(true), custom)
                ];
                ManagementMockHelpers.SetCustomCodeView(model, custom);
            }
            using var diagnostics = CaptureDiagnostics(plugin);
            Visit(model);
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""));
            if (!customized)
            {
                Assert.That(model.Properties.Single(p => p.Name == name).Type, Is.Not.EqualTo(new CSharpType(typeof(Uri))));
            }
        }

        [Test]
        public void LostSafeFlattenedLeafDoesNotBlockGeneration([Values(false, true)] bool customProperty, [Values(false, true)] bool acceptedRemoval)
        {
            var entries = InputFactory.Model("ManagedByResources", properties:
            [
                InputFactory.Property("clientId", InputPrimitiveType.String),
                InputFactory.Property("resourceIds", InputFactory.Array(InputPrimitiveType.String))
            ]);
            var input = InputFactory.Model("VolumePatch", properties:
            [
                InputFactory.Property("managedBy", InputFactory.Array(entries))
            ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, entries],
                apiCompatBaseline: acceptedRemoval
                    ? ApiCompatBaseline.Parse(["MembersMustExist : Member 'Samples.Models.VolumePatch.ManagedByResourceId.get()' does not exist in the implementation but it does exist in the contract."])
                    : null,
                customizationSources: customProperty
                    ? ["namespace Samples.Models { public partial class VolumePatch { public Azure.Core.ResourceIdentifier ManagedByResourceId { get; set; } } }"]
                    : null,
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", """
                    namespace Samples.Models
                    {
                        public partial class VolumePatch
                        {
                            public Azure.Core.ResourceIdentifier ManagedByResourceId { get; set; }
                        }
                    }
                    """)
                ]));
            using var diagnostics = CaptureDiagnostics(plugin);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            _ = plugin.Object.GetWriter(model).Write();

            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""));
            Assert.That(model.Properties.Any(p => p.Name == "ManagedByResourceId"), Is.False,
                "The generator cannot invent a mapping when the wire shape changes.");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FactoryPreservesNestedValuesWithoutGuessingChangedShapes(bool changedToArray)
        {
            var managed = InputFactory.Model("ManagedByInfo", properties: changedToArray
                ? [InputFactory.Property("clientId", InputPrimitiveType.String), InputFactory.Property("resourceIds", InputFactory.Array(InputPrimitiveType.String))]
                : [InputFactory.Property("resourceId", InputFactory.Primitive.String("armResourceIdentifier", "Azure.Core.armResourceIdentifier"))]);
            var properties = InputFactory.Model("VolumeProperties", properties:
            [
                InputFactory.Property("sizeGiB", InputPrimitiveType.Int64),
                InputFactory.Property("managedBy", changedToArray ? InputFactory.Array(managed) : managed)
            ]);
            var wrapper = InputFactory.Property("properties", properties);
            Flatten(wrapper);
            var input = InputFactory.Model("VolumePatch", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, properties, managed],
                configurationJson: """{"package-name":"Samples"}""");
            using var diagnostics = CaptureDiagnostics(plugin);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previous = new ContractView(factory.Name);
            var signature = new MethodSignature("VolumePatch", null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static, model.Type, null,
                [
                    new ParameterProvider("sizeGiB", $"", typeof(long?), Default),
                    new ParameterProvider("managedByResourceId", $"", typeof(ResourceIdentifier), Default)
                ]);
            previous.ContractMethods = [new MethodProvider(signature, MethodBodyStatement.Empty, previous)];
            ModelTestHelper.SetLastContractView(factory, previous);
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);
            var linked = factory.Methods.Single(method => ModelFactoryVisitor.HasSameCSharpSignature(method.Signature, signature));
            var linkedBody = linked.BodyStatements;
            _ = plugin.Object.GetWriter(factory).Write();

            var messages = Encoding.UTF8.GetString(diagnostics.ToArray());
            if (changedToArray)
            {
                var compatibility = factory.Methods.Single(ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod);
                var body = compatibility.BodyStatements!.ToDisplayString();
                Assert.That(body, Does.Contain("sizeGiB"));
                Assert.That(body, Does.Not.Contain("managedByResourceId"),
                    "A scalar resource ID cannot be mapped to a list of managed resources.");
                Assert.That(messages, Does.Not.Contain("\"severity\":\"error\""));
            }
            else
            {
                Assert.That(messages, Does.Not.Contain("\"severity\":\"error\""));
                // Upstream preserves this already generated CLR signature as the visible
                // primary, not a second hidden MPG repair with the same parameter types.
                var compatibility = factory.Methods.Single(method => ModelFactoryVisitor.HasSameCSharpSignature(method.Signature, signature));
                Assert.That(factory.Methods.Count(method => method.Signature.Name == signature.Name), Is.EqualTo(1));
                Assert.That(compatibility.Signature.Parameters.Select(p => p.Name), Is.EqualTo(new[] { "sizeGiB", "managedByResourceId" }));
                Assert.That(compatibility.Signature.Parameters.All(p => p.DefaultValue is not null), Is.True);
                Assert.That(ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(compatibility), Is.False);
                Assert.That(compatibility.BodyStatements, Is.SameAs(linkedBody));
                var body = compatibility.BodyStatements!.ToDisplayString();
                Assert.That(body, Does.Contain("managedByResourceId"));
                Assert.That(body, Does.Contain("new global::Samples.Models.ManagedByInfo(managedByResourceId"));
                Assert.That(body, Does.Contain("sizeGiB"));
                var assembly = Compile(plugin.Object, includeFactory: true);
                var method = assembly.GetType(factory.Type.FullyQualifiedName)!.GetMethod("VolumePatch", [typeof(long?), typeof(ResourceIdentifier)])!;
                var id = new ResourceIdentifier("/subscriptions/sub/resourceGroups/rg/providers/Test/widgets/a");
                var result = method.Invoke(null, [55L, id])!;
                Assert.That(result.GetType().GetProperty("SizeGiB")!.GetValue(result), Is.EqualTo(55L));
                Assert.That(result.GetType().GetProperty("ManagedByResourceId")!.GetValue(result),
                    Is.EqualTo(id));
                using var json = JsonDocument.Parse(ModelReaderWriter.Write(result, new ModelReaderWriterOptions("J")));
                Assert.That(json.RootElement.GetProperty("properties").GetProperty("managedBy").GetProperty("resourceId").GetString(),
                    Is.EqualTo("/subscriptions/sub/resourceGroups/rg/providers/Test/widgets/a"));
                var omitted = method.Invoke(null, [null, null])!;
                Assert.That(omitted.GetType().GetProperty("ManagedByResourceId")!.GetValue(omitted), Is.Null);
            }
        }

        [Test]
        public void FactoryRetainsNonNullableValueTypeOverloadWhenFlattenedWrapperIsOptional()
        {
            // ProviderHub's shipped ResourceTypeEndpointBase factory takes FeaturesPolicy, while
            // flattening an optional properties wrapper now emits FeaturesPolicy?. Both CLR
            // signatures must remain available; the old overload must still forward its value.
            var policy = InputFactory.StringEnum("FeaturesPolicy", [("Required", "Required")],
                isExtensible: true, clientNamespace: "Samples.Models");
            var properties = InputFactory.Model("EndpointProperties", properties:
                [InputFactory.Property("requiredFeaturesPolicy", policy, isRequired: true)]);
            var wrapper = InputFactory.Property("properties", properties);
            Flatten(wrapper);
            var input = InputFactory.Model("ResourceTypeEndpointBase", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, properties], inputEnums: () => [policy],
                configurationJson: """{"package-name":"Samples"}""",
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", """
                    namespace Samples.Models
                    {
                        public readonly partial struct FeaturesPolicy { }
                        public partial class ResourceTypeEndpointBase { }
                    }
                    namespace Samples
                    {
                        public static partial class SamplesModelFactory
                        {
                            public static Samples.Models.ResourceTypeEndpointBase ResourceTypeEndpointBase(
                                Samples.Models.FeaturesPolicy requiredFeaturesPolicy = default) => default;
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            Assert.That(factory.LastContractView, Is.Not.Null);
            Assert.That(factory.LastContractView!.Methods.Single().Signature.Parameters.Single().Type.IsNullable,
                Is.False);
            Assert.That(factory.Methods.Where(m => m.Signature.Name == "ResourceTypeEndpointBase")
                    .Select(m => m.Signature.Parameters.Single().Type.IsNullable),
                Is.EquivalentTo(new[] { true }), "The primary factory should reflect the lifted leaf.");
            var visitType = typeof(LibraryVisitor).GetMethod("VisitTypeCore", BindingFlags.NonPublic | BindingFlags.Instance)!;
            foreach (var visitor in plugin.Object.Visitors)
            {
                visitType.Invoke(visitor, [factory]);
            }
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);
            _ = plugin.Object.GetWriter(factory).Write();

            var overloads = factory.Methods.Where(m => m.Signature.Name == "ResourceTypeEndpointBase").ToArray();
            Assert.That(overloads.Any(m => !m.Signature.Parameters.Single().Type.IsNullable), Is.True,
                "A nullable value-type factory parameter must not replace a shipped non-nullable overload.");
            var oldOverload = overloads.Single(m => !m.Signature.Parameters.Single().Type.IsNullable);
            Assert.That(oldOverload.BodyStatements!.ToDisplayString(), Does.Contain("requiredFeaturesPolicy"));
        }

        [Test]
        public void LiftedFactoryDoesNotProduceAmbiguousOptionalOverloads()
        {
            // With optional parameters, both F(T = default) and F(T? = default)
            // match a call to F(). Replacing the primary method retains the GA
            // signature without introducing a source-level ambiguity.
            var policy = InputFactory.StringEnum("FeaturesPolicy", [("Required", "Required")],
                isExtensible: true, clientNamespace: "Samples.Models");
            var properties = InputFactory.Model("EndpointProperties", properties:
                [InputFactory.Property("requiredFeaturesPolicy", policy, isRequired: true)]);
            var wrapper = InputFactory.Property("properties", properties);
            Flatten(wrapper);
            var input = InputFactory.Model("ResourceTypeEndpointBase", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, properties], inputEnums: () => [policy],
                configurationJson: """{"package-name":"Samples"}""",
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", """
                    namespace Samples.Models
                    {
                        public readonly partial struct FeaturesPolicy { }
                        public partial class ResourceTypeEndpointBase { }
                    }
                    namespace Samples
                    {
                        public static partial class SamplesModelFactory
                        {
                            public static Samples.Models.ResourceTypeEndpointBase ResourceTypeEndpointBase(
                                Samples.Models.FeaturesPolicy requiredFeaturesPolicy = default) => default;
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var visitType = typeof(LibraryVisitor).GetMethod("VisitTypeCore", BindingFlags.NonPublic | BindingFlags.Instance)!;
            foreach (var visitor in plugin.Object.Visitors)
            {
                visitType.Invoke(visitor, [factory]);
            }
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);

            var overloads = factory.Methods.Where(m => m.Signature.Name == "ResourceTypeEndpointBase").ToArray();
            Assert.That(overloads, Has.Length.EqualTo(1));
            Assert.That(overloads[0].Signature.Parameters.Single().Type.IsNullable, Is.False);
            Assert.That(ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(overloads[0]), Is.False,
                "The shipped factory remains visible rather than becoming a hidden compatibility overload.");
            Assert.That(overloads[0].Signature.Parameters.Single().DefaultValue, Is.Not.Null,
                "A visible restored primary factory must preserve published omitted-argument calls.");
        }

        [Test]
        public void FactoryRestorationDoesNotDuplicateExistingCSharpSignature()
        {
            // An extensible enum and a previous enum have different generator metadata,
            // but both factories would be emitted with the same C# parameter type name.
            var frequency = InputFactory.StringEnum("TumblingWindowFrequency", [("Hour", "Hour")],
                isExtensible: true, clientNamespace: "Samples.Models");
            var timestamp = new InputDateTimeType(DateTimeKnownEncoding.Rfc3339, "utcDateTime", "TypeSpec.utcDateTime", InputPrimitiveType.String);
            var properties = InputFactory.Model("TumblingWindowTriggerTypeProperties", properties:
            [
                InputFactory.Property("frequency", frequency, isRequired: true),
                InputFactory.Property("interval", InputPrimitiveType.Int32, isRequired: true),
                InputFactory.Property("startsOn", timestamp, isRequired: true),
                InputFactory.Property("endsOn", timestamp)
            ]);
            var wrapper = InputFactory.Property("typeProperties", properties, isRequired: true);
            Flatten(wrapper);
            var dependency = InputFactory.Model("DependencyReference", properties: [InputFactory.Property("name", InputPrimitiveType.String)]);
            var input = InputFactory.Model("TumblingWindowTrigger", properties:
            [
                InputFactory.Property("annotations", InputFactory.Array(InputPrimitiveType.String)),
                InputFactory.Property("dependsOn", InputFactory.Array(dependency)),
                wrapper
            ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, properties, dependency], inputEnums: () => [frequency],
                configurationJson: """{"package-name":"Samples"}""",
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", """
                    using System;
                    namespace Samples.Models
                    {
                        public enum TumblingWindowFrequency { Hour }
                        public partial class DependencyReference { }
                        public partial class TumblingWindowTrigger { }
                    }
                    namespace Samples
                    {
                        public static partial class SamplesModelFactory
                        {
                            public static Samples.Models.TumblingWindowTrigger TumblingWindowTrigger(
                                System.Collections.Generic.IEnumerable<string> annotations = default,
                                System.Collections.Generic.IEnumerable<Samples.Models.DependencyReference> dependsOn = default,
                                Samples.Models.TumblingWindowFrequency frequency = default,
                                int interval = default, DateTimeOffset startsOn = default,
                                DateTimeOffset? endsOn = default) => default;
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var visitType = typeof(LibraryVisitor).GetMethod("VisitTypeCore", BindingFlags.NonPublic | BindingFlags.Instance)!;
            foreach (var visitor in plugin.Object.Visitors)
            {
                visitType.Invoke(visitor, [factory]);
            }
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);

            var overloads = factory.Methods.Where(m => m.Signature.Name == "TumblingWindowTrigger").ToArray();
            Assert.That(overloads.Select(m => m.Signature.Parameters.Select(p => p.Type.ToString()).ToArray()).DistinctBy(types => string.Join(",", types)).Count(),
                Is.EqualTo(1), "Both methods have the same emitted C# parameter types.");
            Assert.That(overloads, Has.Length.EqualTo(1),
                "Restoring an already generated C# signature produces CS0111.");
        }

        [Test]
        public void FrameworkBackedFactoryParameterMatchesContractTypeWithSameCSharpName()
        {
            // In DataFactory, delay is emitted as DataFactoryElement<string> on both sides,
            // but only the current type has IsFrameworkType=true. Use a model and a CLR
            // type with the same C# name to isolate the signature-matching rule.
            var input = InputFactory.Model(nameof(Samples.Models.FactoryFrameworkElement));
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input]);
            var contractType = plugin.Object.TypeFactory.CreateModel(input)!.Type;
            var frameworkType = new CSharpType(typeof(Samples.Models.FactoryFrameworkElement));
            Assert.That(frameworkType.FullyQualifiedName, Is.EqualTo(contractType.FullyQualifiedName));
            Assert.That(frameworkType.IsFrameworkType, Is.True);
            Assert.That(contractType.IsFrameworkType, Is.False);

            MethodSignature Signature(CSharpType type) => new("Create", null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static, type, null,
                [new ParameterProvider("delay", $"", type, Default)]);
            var matches = typeof(ModelFactoryVisitor).GetMethod("HasSameCSharpSignature",
                BindingFlags.NonPublic | BindingFlags.Static)!;
            Assert.That(matches.Invoke(null, [Signature(frameworkType), Signature(contractType)]), Is.True,
                "The framework classification cannot create a distinct C# factory overload.");
        }

        [Test]
        public void FactoryPreservesRenamedUriWithSameWireName()
        {
            // KustoClusterPatch's historical factory accepts `uri`, while the current flattened
            // model exposes the same wire property (`properties.uri`) as `ClusterUri`.
            var properties = InputFactory.Model("ClusterProperties", properties:
            [
                InputFactory.Property("clusterUri", InputPrimitiveType.Url, wireName: "uri")
            ]);
            var wrapper = InputFactory.Property("properties", properties);
            Flatten(wrapper);
            var input = InputFactory.Model("ClusterPatch", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, properties],
                configurationJson: """{"package-name":"Samples"}""");
            using var diagnostics = CaptureDiagnostics(plugin);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            Assert.That(model.Properties.Single(p => p.Name == "ClusterUri").Type.FrameworkType, Is.EqualTo(typeof(Uri)));
            var leaf = plugin.Object.TypeFactory.CreateModel(properties)!.FullConstructor.Signature.Parameters
                .Single(p => p.Name == "clusterUri");
            Assert.That(leaf.Property?.WireInfo?.SerializedName, Is.EqualTo("uri"));
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previous = new ContractView(factory.Name);
            var signature = new MethodSignature("ClusterPatch", null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static, model.Type, null,
                [new ParameterProvider("uri", $"", typeof(Uri), Default)]);
            previous.ContractMethods = [new MethodProvider(signature, MethodBodyStatement.Empty, previous)];
            ModelTestHelper.SetLastContractView(factory, previous);
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);
            var upstream = factory.Methods.Single(method => ModelFactoryVisitor.HasSameCSharpSignature(method.Signature, signature));
            var upstreamBody = upstream.BodyStatements;
            _ = plugin.Object.GetWriter(factory).Write();
            var compatibility = factory.Methods.Single(method => ModelFactoryVisitor.HasSameCSharpSignature(method.Signature, signature));
            Assert.That(factory.Methods.Count(method => method.Signature.Name == signature.Name), Is.EqualTo(1));
            Assert.That(compatibility.Signature.Parameters.Single().Name, Is.EqualTo("uri"));
            Assert.That(compatibility.Signature.Parameters.Single().DefaultValue, Is.Not.Null);
            Assert.That(ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(compatibility), Is.False);
            Assert.That(compatibility.BodyStatements, Is.SameAs(upstreamBody), "MPG must not rebuild an upstream-owned path factory.");
            var body = compatibility.BodyStatements!.ToDisplayString();

            var messages = Encoding.UTF8.GetString(diagnostics.ToArray());
            Assert.That(body, Does.Contain("uri"), messages);
            Assert.That(messages, Does.Not.Contain("Cannot preserve parameter 'uri' of compatibility factory"));

            var assembly = Compile(plugin.Object, includeFactory: true);
            var uri = new Uri("https://example.com/cluster");
            var method = assembly.GetType(factory.Type.FullyQualifiedName)!.GetMethod("ClusterPatch", [typeof(Uri)])!;
            var result = method.Invoke(null, [uri])!;
            Assert.That(result.GetType().GetProperty("ClusterUri")!.GetValue(result), Is.EqualTo(uri));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(result, new ModelReaderWriterOptions("J")));
            Assert.That(json.RootElement.GetProperty("properties").GetProperty("uri").GetString(),
                Is.EqualTo(uri.ToString()));
        }

        [Test]
        public void FactoryDoesNotGuessBetweenDuplicateSerializedNames()
        {
            var primary = InputFactory.Model("PrimaryProperties", properties:
            [
                InputFactory.Property("clusterUri", InputPrimitiveType.Url, wireName: "uri")
            ]);
            var secondary = InputFactory.Model("SecondaryProperties", properties:
            [
                InputFactory.Property("backupUri", InputPrimitiveType.Url, wireName: "uri")
            ]);
            var primaryWrapper = InputFactory.Property("primary", primary);
            var secondaryWrapper = InputFactory.Property("secondary", secondary);
            Flatten(primaryWrapper);
            Flatten(secondaryWrapper);
            var input = InputFactory.Model("ClusterPatch", properties: [primaryWrapper, secondaryWrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, primary, secondary],
                configurationJson: """{"package-name":"Samples"}""");
            using var diagnostics = CaptureDiagnostics(plugin);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previous = new ContractView(factory.Name);
            var signature = new MethodSignature("ClusterPatch", null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static, model.Type, null,
                [new ParameterProvider("uri", $"", typeof(Uri), Default)]);
            previous.ContractMethods = [new MethodProvider(signature, MethodBodyStatement.Empty, previous)];
            ModelTestHelper.SetLastContractView(factory, previous);
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);
            _ = plugin.Object.GetWriter(factory).Write();

            // Ambiguous wire names must not silently route the old value to either branch.
            var compatibility = factory.Methods.Single(ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod);
            Assert.That(compatibility.BodyStatements!.ToDisplayString(), Does.Not.Contain("uri"));
        }

        [Test]
        public void UnmappedFactoryParameterDoesNotBlockGeneration([Values] bool customMethod, [Values] bool acceptedRemoval)
        {
            var input = InputFactory.Model("VolumePatch", properties: [InputFactory.Property("sizeGiB", InputPrimitiveType.Int64)]);
            var baseline = acceptedRemoval ? ApiCompatBaseline.Parse(
                ["MembersMustExist : Member 'Samples.SamplesModelFactory.VolumePatch(System.String)' does not exist in the implementation but it does exist in the contract."]) : null;
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input], apiCompatBaseline: baseline,
                configurationJson: """{"package-name":"Samples"}""");
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var signature = new MethodSignature("VolumePatch", null, MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type, null, [new ParameterProvider("managedByResourceId", $"", typeof(string))],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), FrameworkEnumValue(EditorBrowsableState.Never))]);
            var method = new MethodProvider(signature, Return(Default), factory);
            factory.Update(methods: [method]);
            if (customMethod)
            {
                var custom = new ContractView(factory.Name);
                custom.ContractMethods = [new MethodProvider(signature, Return(Default), custom)];
                ManagementMockHelpers.SetCustomCodeView(factory, custom);
            }
            using var diagnostics = CaptureDiagnostics(plugin);
            _ = plugin.Object.GetWriter(factory).Write();
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""));
            Assert.That(method.BodyStatements!.ToDisplayString(), Does.Not.Contain("managedByResourceId"));
        }

        // Regression for #63425: losing a value used by the historical factory is different
        // from retaining a parameter that the historical implementation already discarded.
        [TestCase(true, false)]
        [TestCase(false, false)]
        [TestCase(true, true)]
        [TestCase(false, true)]
        public void FactoryReportsNewlyDiscardedHistoricalValue(bool historicallyConsumed, bool metadataOnly)
            => AssertHistoricalFactoryValue(historicallyConsumed, metadataOnly);

        [TestCase(false)]
        [TestCase(true)]
        public void FactoryReportsNewlyDiscardedHistoricalValueWithFixedLiteral(bool metadataOnly)
            => AssertHistoricalFactoryValue(true, metadataOnly, includeFixedLiteral: true);

        [Test]
        public void SkippingUnsafeFactoryKeepsSafeHistoricalOverload()
            => AssertHistoricalFactoryValue(true, true, "safe-sibling");

        [Test]
        public void UnsafeFactoryWarnsOnceAndContinuesWithSubsequentOverloads()
            => AssertHistoricalFactoryValue(true, true, "multiple-losses");

        [TestCase("custom")]
        [TestCase("suppressed")]
        [TestCase("suppressed-type")]
        [TestCase("preview")]
        [TestCase("preview-selection")]
        [TestCase("mismatched-selection")]
        [TestCase("missing-selection")]
        [TestCase("alias")]
        [TestCase("unknown-expression")]
        [TestCase("object-initializer")]
        [TestCase("nested-unknown-expression")]
        [TestCase("scoped-expression")]
        [TestCase("normalized-parameter")]
        [TestCase("normalized-parameter-copy")]
        public void HistoricalFactoryValidationRespectsExemptionsAndUnknownEvidence(string resolution)
            => AssertHistoricalFactoryValue(true, true, resolution);

        private static void AssertHistoricalFactoryValue(bool historicallyConsumed, bool metadataOnly, string? resolution = null, bool includeFixedLiteral = false)
        {
            var legacyName = resolution is "normalized-parameter" or "normalized-parameter-copy" ? "managed_by_resource_id" : "managedByResourceId";
            using var baselineProject = new FactoryBaselineProject(resolution switch
            {
                "preview-selection" => "1.0.0-beta.1",
                "mismatched-selection" => "2.0.0",
                "missing-selection" => null,
                _ => "1.0.0"
            });
            var baselinePath = Path.Combine(baselineProject.Path, "factory-baseline.dll");
            Compilation? lastContract = null;
            Compilation? metadataContract = null;
            Compilation GetLastContract() => lastContract ??= Helpers.BuildCompilation(
            [
                ("LastContract.cs", $$"""
                [assembly: System.Reflection.AssemblyInformationalVersion("{{(resolution == "preview" ? "1.0.0-beta.1" : "1.0.0")}}")]
                namespace Samples.Models
                {
                    public partial class VolumePatch
                    {
                        public long? SizeGiB { get; set; }
                        public string ManagedByResourceId { get; set; }
                        {{(resolution == "multiple-losses" ? "public string ManagedByTenantId { get; set; }" : "")}}
                    }
                }
                namespace Samples
                {
                    public static partial class SamplesModelFactory
                    {
                        public static Samples.Models.VolumePatch VolumePatch(
                            long? sizeGiB = default, string {{legacyName}} = default{{(resolution == "multiple-losses" ? ", string managedByTenantId = default" : "")}})
                            => new Samples.Models.VolumePatch
                            {
                                SizeGiB = sizeGiB,
                                ManagedByResourceId = {{(historicallyConsumed ? legacyName : "default")}}
                                {{(resolution == "multiple-losses" ? ", ManagedByTenantId = managedByTenantId" : "")}}
                            };
                        {{(resolution is "safe-sibling" or "multiple-losses" ? "public static Samples.Models.VolumePatch VolumePatch(long sizeGiB) => new Samples.Models.VolumePatch { SizeGiB = sizeGiB };" : "")}}
                        {{(resolution == "multiple-losses" ? "public static Samples.Models.VolumePatch VolumePatch(string managedByTenantId) => new Samples.Models.VolumePatch { ManagedByTenantId = managedByTenantId };" : "")}}
                    }
                }
                """)
            ]).WithAssemblyName("Samples");

            Compilation GetBaseline()
            {
                if (!metadataOnly) return GetLastContract();
                if (metadataContract is not null) return metadataContract;
                using (var baselineFile = new FileStream(baselinePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    var baselineEmit = GetLastContract().Emit(baselineFile);
                    Assert.That(baselineEmit.Success, Is.True, string.Join(Environment.NewLine, baselineEmit.Diagnostics));
                    baselineFile.Flush();
                }
                metadataContract = GetLastContract().RemoveAllSyntaxTrees().WithAssemblyName("MetadataContract")
                    .AddReferences(MetadataReference.CreateFromFile(baselinePath));
                Assert.That(metadataContract.SyntaxTrees, Is.Empty,
                    "Exercise the production metadata-only baseline path without historical source.");
                return metadataContract;
            }

            // A scalar resource ID no longer has a lossless destination when managedBy
            // becomes an array of objects; neither guessing nor silently discarding is safe.
            var managed = InputFactory.Model("ManagedByInfo", properties:
            [
                InputFactory.Property("clientId", InputPrimitiveType.String),
                InputFactory.Property("resourceIds", InputFactory.Array(InputPrimitiveType.String))
            ]);
            var properties = InputFactory.Model("VolumeProperties", properties:
            [
                InputFactory.Property("sizeGiB", InputPrimitiveType.Int64),
                InputFactory.Property("managedBy", InputFactory.Array(managed))
            ]);
            var wrapper = InputFactory.Property("properties", properties);
            Flatten(wrapper);
            var input = InputFactory.Model("VolumePatch", properties: includeFixedLiteral
                ? [wrapper, InputFactory.Property("mode", InputFactory.Literal.String("Fixed"), isRequired: true)]
                : [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [input, properties, managed],
                configurationJson: """{"package-name":"Samples"}""",
                lastContractCompilation: GetBaseline,
                outputDirectory: baselineProject.Path);

            // Prove whether the old body actually preserved the value instead of inferring
            // that from the mere presence of a parameter in its public signature.
            using var contractStream = new MemoryStream();
            var emit = GetLastContract().WithAssemblyName("HistoricalFactory" + Guid.NewGuid().ToString("N")).Emit(contractStream);
            Assert.That(emit.Success, Is.True, string.Join(Environment.NewLine, emit.Diagnostics));
            var contractAssembly = Assembly.Load(contractStream.ToArray());
            const string resourceId = "/subscriptions/sub/resourceGroups/rg/providers/Test/widgets/a";
            var oldResult = contractAssembly.GetType("Samples.SamplesModelFactory")!
                .GetMethod("VolumePatch", resolution == "multiple-losses"
                    ? [typeof(long?), typeof(string), typeof(string)] : [typeof(long?), typeof(string)])!
                .Invoke(null, resolution == "multiple-losses" ? [55L, resourceId, "tenant"] : [55L, resourceId])!;
            Assert.That(oldResult.GetType().GetProperty("ManagedByResourceId")!.GetValue(oldResult),
                Is.EqualTo(historicallyConsumed ? resourceId : null));

            using var diagnostics = CaptureDiagnostics(plugin);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Visit(model);
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            Assert.That(factory.LastContractView, Is.Not.Null);
            Assert.That(factory.LastContractView!.Methods.Single(m => m.Signature.Name == "VolumePatch"
                && m.Signature.Parameters.Any(parameter => parameter.Name == legacyName))
                .BodyStatements!.ToDisplayString(), Is.Empty,
                "Contract providers retain signatures, not the old implementation's parameter usage.");
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);
            var primaryMethods = factory.Methods.Where(method => !ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(method)).ToArray();
            var compatibility = factory.Methods.Single(method => ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(method)
                && method.Signature.Parameters.Any(parameter => parameter.Name == legacyName));
            var safeSibling = resolution is "safe-sibling" or "multiple-losses"
                ? factory.Methods.Single(method => ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(method)
                    && method.Signature.Parameters.Count == 1 && method.Signature.Parameters[0].Name == "sizeGiB")
                : null;
            var laterUnsafe = resolution == "multiple-losses"
                ? factory.Methods.Single(method => ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(method)
                    && method.Signature.Parameters.Count == 1 && method.Signature.Parameters[0].Name == "managedByTenantId")
                : null;
            if (laterUnsafe is not null)
            {
                // Make the outer-loop order explicit: unsafe, safe, then another unsafe overload.
                factory.Update(methods: [compatibility, safeSibling!, laterUnsafe, .. primaryMethods]);
            }
            if (resolution == "custom")
            {
                var custom = new ContractView(factory.Name);
                custom.ContractMethods = [new MethodProvider(compatibility.Signature, Return(Default), custom)];
                ManagementMockHelpers.SetCustomCodeView(factory, custom);
            }
            if (resolution is "suppressed" or "suppressed-type")
            {
                var baseline = ApiCompatBaseline.Parse(resolution == "suppressed"
                    ? ["MembersMustExist : Member 'Samples.SamplesModelFactory.VolumePatch(System.Nullable<System.Int64>, System.String)' does not exist in the implementation but it does exist in the contract."]
                    : ["TypesMustExist : Type 'Samples.Models.VolumePatch' does not exist in the implementation but it does exist in the contract."]);
                Assert.That(ModelFactoryVisitor.IsRemovalAcceptedInBaseline(factory, compatibility.Signature), Is.False);
                plugin.Setup(p => p.SourceInputModel).Returns(new SourceInputModel(null, GetBaseline(), baseline));
                Assert.That(ModelFactoryVisitor.IsRemovalAcceptedInBaseline(factory, compatibility.Signature), Is.True);
            }
            if (resolution == "alias")
            {
                var declaration = Declare("saved", typeof(string),
                    compatibility.Signature.Parameters.Single(p => p.Name == "managedByResourceId"), out var saved);
                compatibility.Update(bodyStatements: new MethodBodyStatement[]
                {
                    declaration,
                    Return(new InvokeMethodExpression(null, "PreserveViaAlias", [saved]))
                });
            }
            if (resolution == "unknown-expression")
            {
                compatibility.Update(bodyStatements: Return(new TernaryConditionalExpression(True, Default, Default)));
            }
            if (resolution == "object-initializer")
            {
                var legacy = compatibility.Signature.Parameters.Single(p => p.Name == "managedByResourceId");
                compatibility.Update(bodyStatements: Return(new NewInstanceExpression(model.Type, [],
                    new ObjectInitializerExpression(new Dictionary<ValueExpression, ValueExpression>
                    {
                        [new MemberExpression(null, "SizeGiB")] = compatibility.Signature.Parameters.Single(p => p.Name == "sizeGiB"),
                        [new MemberExpression(null, "ManagedBy")] = new InvokeMethodExpression(null, "RestoreManagedBy", [legacy])
                    }))));
            }
            if (resolution is "nested-unknown-expression" or "scoped-expression")
            {
                var legacy = compatibility.Signature.Parameters.Single(p => p.Name == "managedByResourceId");
                ValueExpression argument = resolution == "nested-unknown-expression"
                    ? new FormattableStringExpression("{0}", [legacy]) : legacy.As<string>();
                compatibility.Update(bodyStatements: Return(new InvokeMethodExpression(null, "RestoreVolumePatch",
                    [compatibility.Signature.Parameters.Single(p => p.Name == "sizeGiB"), argument])));
            }
            if (resolution is "normalized-parameter" or "normalized-parameter-copy")
            {
                var legacy = compatibility.Signature.Parameters.Single(p => p.Name == legacyName);
                VariableExpression reference = legacy;
                Assert.That(legacy.Name, Is.EqualTo("managed_by_resource_id"));
                Assert.That(reference.Declaration.RequestedName, Is.EqualTo("managedByResourceId"));
                var selectedVersion = HistoricalFactoryUsage.SelectedVersion(plugin.Object.Configuration.OutputDirectory, "Samples");
                Assert.That(selectedVersion, Is.EqualTo("1.0.0"));
                var selectedUsage = HistoricalFactoryUsage.Read(GetBaseline(), factory.Type, selectedVersion, "Samples");
                Assert.That(selectedUsage[HistoricalFactoryUsage.Key(compatibility.Signature)], Is.EquivalentTo(new[] { "sizeGiB", legacyName }));
                ValueExpression argument = resolution == "normalized-parameter-copy"
                    ? new VariableExpression(legacy.Type, reference.Declaration) : reference;
                compatibility.Update(bodyStatements: Return(new InvokeMethodExpression(null, "RestoreVolumePatch",
                    [compatibility.Signature.Parameters.Single(p => p.Name == "sizeGiB"), argument])));
            }
            var writtenFactory = plugin.Object.GetWriter(factory).Write().Content;
            var shouldSkip = historicallyConsumed && resolution is null or "safe-sibling" or "multiple-losses";
            Assert.That(factory.Methods.Contains(compatibility), Is.EqualTo(!shouldSkip),
                "Warn and omit only the unsafe restoration, rather than emitting a factory that silently drops a GA value.");
            foreach (var primary in primaryMethods)
            {
                Assert.That(factory.Methods, Does.Contain(primary), "Current factory overloads must remain available.");
            }
            if (safeSibling is not null)
            {
                Assert.That(factory.Methods, Does.Contain(safeSibling), "Other safe GA overloads must remain available.");
                Assert.That(safeSibling.BodyStatements!.ToDisplayString(), Does.Contain("sizeGiB"));
            }
            if (laterUnsafe is not null)
            {
                Assert.That(factory.Methods, Does.Not.Contain(laterUnsafe),
                    "The outer loop must continue past the first unsafe overload.");
                Assert.That(writtenFactory, Does.Not.Contain("managedByTenantId"));
            }
            Assert.That(writtenFactory, shouldSkip ? Does.Not.Contain("managedByResourceId") : Does.Contain("managedByResourceId"));
            var repeatedWrite = plugin.Object.GetWriter(factory).Write().Content;
            Assert.That(repeatedWrite, Is.EqualTo(writtenFactory), "Writing again must not restore the rejected overload.");

            Assert.That(compatibility.Signature.Parameters.Select(p => p.Name),
                Does.Contain(legacyName));
            var usage = HistoricalFactoryUsage.Read(GetBaseline(), factory.Type, "1.0.0", "Samples");
            var key = HistoricalFactoryUsage.Key(compatibility.Signature);
            Assert.That(usage.ContainsKey(key), Is.EqualTo(resolution != "preview"),
                $"The stable baseline implementation must be understood. Key: {key}; known methods: {string.Join(", ", usage.Keys)}");
            if (resolution != "preview")
            {
                Assert.That(usage[key].Contains(legacyName), Is.EqualTo(historicallyConsumed));
                if (laterUnsafe is not null)
                {
                    Assert.That(usage[key], Does.Contain("managedByTenantId"), "Both lost values must have been preserved historically.");
                    Assert.That(usage[HistoricalFactoryUsage.Key(laterUnsafe.Signature)], Does.Contain("managedByTenantId"));
                }
            }
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""),
                "An unsafe factory restoration must not block generation.");
            if (resolution is not (null or "safe-sibling" or "multiple-losses"))
            {
                Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"warning\""));
                return;
            }
            var body = compatibility.BodyStatements!.ToDisplayString();
            Assert.That(body, Does.Contain("sizeGiB"), "The still-mappable value must remain forwarded.");
            Assert.That(body, Does.Not.Contain("managedByResourceId"),
                "The changed wire shape has no unambiguous destination for the old scalar.");
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()).Contains("\"severity\":\"warning\""),
                Is.EqualTo(historicallyConsumed),
                "Warn about newly lost historical values, not parameters already discarded by the old factory. " +
                $"Selected version: {HistoricalFactoryUsage.SelectedVersion(plugin.Object.Configuration.OutputDirectory, "Samples")}; " +
                $"statements: {string.Join(", ", compatibility.BodyStatements!.Select(s => s.GetType().Name))}; body: {body}; " +
                $"diagnostics: {Encoding.UTF8.GetString(diagnostics.ToArray())}");
            if (historicallyConsumed)
            {
                var warnings = new List<string>();
                foreach (var line in Encoding.UTF8.GetString(diagnostics.ToArray()).Split('\n', StringSplitOptions.RemoveEmptyEntries))
                {
                    using var notification = JsonDocument.Parse(line);
                    var parameters = notification.RootElement.GetProperty("params");
                    if (parameters.GetProperty("severity").GetString() == "warning")
                    {
                        Assert.That(parameters.GetProperty("code").GetString(), Is.EqualTo("general-warning"));
                        warnings.Add(parameters.GetProperty("message").GetString()!);
                    }
                }
                Assert.That(warnings, Has.Count.EqualTo(laterUnsafe is null ? 1 : 2), "Emit one warning per omitted overload.");
                Assert.That(warnings[0], Does.Contain("Samples.SamplesModelFactory.VolumePatch"));
                Assert.That(warnings[0], Does.Contain("parameter 'managedByResourceId'"));
                Assert.That(warnings[0], Does.Not.Contain("parameter 'sizeGiB'"));
                if (laterUnsafe is not null)
                {
                    Assert.That(warnings[0], Does.Not.Contain("parameter 'managedByTenantId'"), "Only report the first lost value in an overload.");
                    Assert.That(warnings[1], Does.Contain("parameter 'managedByTenantId'"));
                    Assert.That(warnings[1], Does.Not.Contain("managedByResourceId"), "This warning must identify the later overload.");
                }
            }
        }

        [Test]
        public void HistoricalFactoryValidationDistinguishesNormalizedDeclarations()
        {
            using var baselineProject = new FactoryBaselineProject("1.0.0");
            Compilation? baseline = null;
            Compilation GetBaseline() => baseline ??= Helpers.BuildCompilation(
            [
                ("LastContract.cs", """
                [assembly: System.Reflection.AssemblyInformationalVersion("1.0.0")]
                namespace Samples.Models
                {
                    public class VolumePatch
                    {
                        public string First { get; set; }
                        public string Second { get; set; }
                    }
                }
                namespace Samples
                {
                    public static class SamplesModelFactory
                    {
                        public static Models.VolumePatch VolumePatch(string managed_by_resource_id = default, string managedByResourceId = default)
                            => new Models.VolumePatch { First = managed_by_resource_id, Second = managedByResourceId };
                    }
                }
                """)
            ]).WithAssemblyName("Samples");
            var input = InputFactory.Model("VolumePatch", properties:
                [InputFactory.Property("values", InputFactory.Array(InputPrimitiveType.String))]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input],
                configurationJson: """{"package-name":"Samples"}""", lastContractCompilation: GetBaseline,
                outputDirectory: baselineProject.Path);
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);
            var historical = factory.Methods.Single(method => ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(method));
            var first = historical.Signature.Parameters.Single(parameter => parameter.Name == "managed_by_resource_id");
            var second = historical.Signature.Parameters.Single(parameter => parameter.Name == "managedByResourceId");
            VariableExpression firstReference = first;
            VariableExpression secondReference = second;
            Assert.That(firstReference.Declaration.RequestedName, Is.EqualTo(secondReference.Declaration.RequestedName));
            Assert.That(firstReference.Declaration, Is.Not.SameAs(secondReference.Declaration));
            Assert.That(HistoricalFactoryUsage.Read(GetBaseline(), factory.Type, "1.0.0", "Samples")[HistoricalFactoryUsage.Key(historical.Signature)],
                Is.EquivalentTo(new[] { first.Name, second.Name }));
            historical.Update(bodyStatements: Return(new InvokeMethodExpression(null, "RestoreSecond", [second])));
            using var diagnostics = CaptureDiagnostics(plugin);

            _ = plugin.Object.GetWriter(factory).Write();

            Assert.That(factory.Methods, Does.Not.Contain(historical), "Forwarding a distinct normalized-name sibling must not hide a lost GA argument.");
            using var notification = JsonDocument.Parse(Encoding.UTF8.GetString(diagnostics.ToArray()).Trim());
            var warnings = notification.RootElement.GetProperty("params").GetProperty("message").GetString();
            Assert.That(warnings, Does.Contain("parameter 'managed_by_resource_id'"));
            Assert.That(warnings, Does.Not.Contain("parameter 'managedByResourceId'"));
        }

        private sealed class FactoryBaselineProject : IDisposable
        {
            internal string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"factory-project-{Guid.NewGuid():N}");
            internal FactoryBaselineProject(string? version)
            {
                Directory.CreateDirectory(System.IO.Path.Combine(Path, "src"));
                File.WriteAllText(System.IO.Path.Combine(Path, "src", "Samples.csproj"),
                    $"<Project><PropertyGroup>{(version is null ? "" : $"<ApiCompatVersion>{version}</ApiCompatVersion>")}</PropertyGroup></Project>");
            }
            public void Dispose() => Directory.Delete(Path, recursive: true);
        }

        [Test]
        public void FactoryGuardAndNamedDefaultDoNotPreserveTheValue()
        {
            var input = InputFactory.Model("VolumePatch", properties: [InputFactory.Property("sizeGiB", InputPrimitiveType.Int64)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var parameter = new ParameterProvider("managedByResourceId", $"", typeof(string));
            var signature = new MethodSignature("VolumePatch", null, MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type, null, [parameter],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), FrameworkEnumValue(EditorBrowsableState.Never))]);
            var method = new MethodProvider(signature,
                new MethodBodyStatement[]
                {
                    parameter.Assign(Null, nullCoalesce: true).Terminate(),
                    Return(new TernaryConditionalExpression(parameter.Is(Null), Default,
                        New.Instance(model.Type, new PositionalParameterReferenceExpression(parameter.Name, Default))))
                }, factory);
            factory.Update(methods: [method]);
            using var diagnostics = CaptureDiagnostics(plugin);
            _ = plugin.Object.GetWriter(factory).Write();
            var body = method.BodyStatements!.ToDisplayString();
            Assert.That(body, Does.Contain("managedByResourceId"));
            Assert.That(body, Does.Contain("default"));
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""));
        }

        [Test]
        public void FactoryPreservesNestedRenamedAndConvertedValues()
        {
            var timestamp = new InputDateTimeType(DateTimeKnownEncoding.Rfc3339, "utcDateTime", "TypeSpec.utcDateTime", InputPrimitiveType.String);
            var properties = InputFactory.Model("PolicyProperties", properties:
            [
                InputFactory.Property("startTime", timestamp),
                InputFactory.Property("count", InputPrimitiveType.Int64, isRequired: true),
                InputFactory.Property("tags", InputFactory.Array(InputPrimitiveType.String))
            ]);
            var wrapper = InputFactory.Property("properties", properties);
            Flatten(wrapper);
            var input = InputFactory.Model("PolicyModel", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, properties]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            var inner = plugin.Object.TypeFactory.CreateModel(properties)!;
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var signature = new MethodSignature("PolicyModel", null, MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type, null,
                [
                    new ParameterProvider("legacyTimestamp", $"", typeof(DateTimeOffset?), Default,
                        property: inner.Properties.Single(p => p.Name == "StartsOn")),
                    new ParameterProvider("count", $"", typeof(long?), Default),
                    new ParameterProvider("tags", $"", typeof(IEnumerable<string>), Default)
                ]);
            var previous = new ContractView(factory.Name);
            previous.ContractMethods = [new MethodProvider(signature, MethodBodyStatement.Empty, previous)];
            ModelTestHelper.SetLastContractView(factory, previous);
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);
            using var diagnostics = CaptureDiagnostics(plugin);
            _ = plugin.Object.GetWriter(factory).Write();
            Assert.That(Encoding.UTF8.GetString(diagnostics.ToArray()), Does.Not.Contain("\"severity\":\"error\""));
            var body = factory.Methods.Single(method =>
                method.Signature.Parameters.Any(parameter => parameter.Name == "legacyTimestamp")).BodyStatements!.ToDisplayString();
            Assert.That(body, Does.Contain("legacyTimestamp"));
            Assert.That(body, Does.Contain("count.GetValueOrDefault()"));
            Assert.That(body, Does.Contain("ToList()"));
        }

        private static (Moq.Mock<ManagementClientGenerator> Plugin, ModelProvider Model) CreateCollectionWrapperModel(
            bool safeFlatten, bool dictionary, bool wrapperRequired)
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Input | InputModelTypeUsage.Json;
            InputType collection = dictionary
                ? new InputDictionaryType("dictionary", InputPrimitiveType.String, InputPrimitiveType.String)
                : InputFactory.Array(InputPrimitiveType.String);
            var properties = InputFactory.Model("CollectionProperties", usage: usage, properties:
                [InputFactory.Property("items", collection)]);
            var wrapper = InputFactory.Property("collectionProperties", properties, isRequired: wrapperRequired);
            if (!safeFlatten)
            {
                Flatten(wrapper);
            }
            var input = InputFactory.Model("CollectionContent", usage: usage, properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, properties]);
            return (plugin, plugin.Object.TypeFactory.CreateModel(input)!);
        }

        private static (Moq.Mock<ManagementClientGenerator> Plugin, ModelProvider Model, ModelProvider Inner) CreateCapacityModel(
            bool safeFlatten, bool wrapperRequired, bool leafRequired = false)
        {
            var inner = InputFactory.Model("CapacityProperties", properties: [InputFactory.Property("size", InputPrimitiveType.Int64, isRequired: leafRequired)]);
            var wrapper = InputFactory.Property("capacity", inner, isRequired: wrapperRequired);
            if (!safeFlatten)
            {
                Flatten(wrapper);
            }
            var input = InputFactory.Model("CapacityModel", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner]);
            return (plugin, plugin.Object.TypeFactory.CreateModel(input)!, plugin.Object.TypeFactory.CreateModel(inner)!);
        }

        private static void Flatten(InputModelProperty property)
            // TCGC resolves the scoped decorator into this flag before emitting the code model.
            => typeof(InputModelProperty).GetProperty(nameof(InputModelProperty.Flatten))!.SetValue(property, true);

        private static void Visit(ModelProvider model)
        {
            var visit = typeof(LibraryVisitor).GetMethod("VisitTypeCore", BindingFlags.NonPublic | BindingFlags.Instance)!;
            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visit.Invoke(visitor, [model]);
            }
        }

        private static MemoryStream CaptureDiagnostics(Moq.Mock<ManagementClientGenerator> plugin)
        {
            var stream = new MemoryStream();
            var emitter = (Emitter)Activator.CreateInstance(typeof(Emitter),
                BindingFlags.Instance | BindingFlags.NonPublic, null, [stream], null)!;
            plugin.Setup(p => p.Emitter).Returns(emitter);
            return stream;
        }

        internal static Assembly Compile(ManagementClientGenerator plugin, bool includeFactory = false, string? customizationSource = null, string? runtimeFixture = null)
        {
            var types = plugin.OutputLibrary.TypeProviders.Where(t => t is ModelProvider or EnumProvider
                || (includeFactory && t is ModelFactoryProvider)
                || t.Name is "Argument" or "Optional" or "ChangeTrackingList" or "ChangeTrackingDictionary"
                    or "ModelSerializationExtensions" or "TypeFormatters" or "SerializationFormat" or "SamplesContext").ToArray();
            var documents = types.Concat(types.SelectMany(t => t.SerializationProviders))
                .Select(t => (t.Name + ".cs", plugin.GetWriter(t).Write().Content));
            return CompileGeneratedDocuments(documents, customizationSource, runtimeFixture);
        }

        internal static Assembly CompileGeneratedDocuments(IEnumerable<(string Name, string Content)> generatedDocuments,
            string? customizationSource = null, string? runtimeFixture = null, bool includeSharedSources = false)
        {
            var documents = generatedDocuments
                // Scalar JSON paths do not need the separately source-generated context type builders.
                .Append(("Context.cs", """
                    namespace Samples
                    {
                        public partial class SamplesContext
                        {
                            public static SamplesContext Default { get; } = new SamplesContext();
                        }
                    }
                    """))
                .Concat(customizationSource is null ? [] : new[] { ("Customization.cs", customizationSource) })
                .Concat(runtimeFixture is null ? [] : new[] { (runtimeFixture + ".cs", File.ReadAllText(
                    Path.Combine(AppContext.BaseDirectory, "TestData", "FlattenPropertyVisitorTests", runtimeFixture + ".cs"))) });
            if (includeSharedSources)
            {
                // GeneratedCodeWorkspace adds these exact shared documents before reducing
                // generated syntax. Full-library tests must use the same compilation inputs.
                documents = documents.Concat(ManagementClientGenerator.Instance.SharedSourceDirectories
                    .SelectMany(directory => Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Select(path => (path, File.ReadAllText(path))));
            }
            var compilation = Helpers.BuildCompilation(documents)
                .WithAssemblyName("FlattenedCompatibility" + Guid.NewGuid().ToString("N"))
                .AddReferences(((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
                    .Select(path => MetadataReference.CreateFromFile(path)));
            if (includeSharedSources)
            {
                using var workspace = new AdhocWorkspace();
                var project = workspace.AddProject(compilation.AssemblyName!, LanguageNames.CSharp)
                    .WithCompilationOptions(compilation.Options)
                    .AddMetadataReferences(compilation.References);
                foreach (var tree in compilation.SyntaxTrees)
                {
                    project = project.AddDocument(tree.FilePath, tree.GetRoot().WithAdditionalAnnotations(Simplifier.Annotation)).Project;
                }
                foreach (var id in project.DocumentIds)
                {
                    project = Simplifier.ReduceAsync(project.GetDocument(id)!).GetAwaiter().GetResult().Project;
                }
                compilation = project.GetCompilationAsync().GetAwaiter().GetResult()!;
            }
            using var stream = new MemoryStream();
            var result = compilation.Emit(stream);
            Assert.That(result.Success, Is.True, string.Join(Environment.NewLine, result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
            return Assembly.Load(stream.ToArray());
        }

        private sealed class ContractView(string name) : TypeProvider
        {
            public PropertyProvider[] ContractProperties { get; set; } = [];
            public MethodProvider[] ContractMethods { get; set; } = [];
            public ConstructorProvider[] ContractConstructors { get; set; } = [];
            protected override string BuildName() => name;
            protected override string BuildRelativeFilePath() => $"{Name}.cs";
            protected override PropertyProvider[] BuildProperties() => ContractProperties;
            protected override MethodProvider[] BuildMethods() => ContractMethods;
            protected override ConstructorProvider[] BuildConstructors() => ContractConstructors;
        }
    }
}

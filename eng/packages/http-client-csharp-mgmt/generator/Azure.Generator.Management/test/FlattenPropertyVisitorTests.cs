// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management;
using Azure.Generator.Management.Primitives;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Azure.Generator.Management.Visitors;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using UpstreamFlattenedPropertyProvider = Microsoft.TypeSpec.Generator.Providers.FlattenedPropertyProvider;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Mgmt.Tests
{
    internal class FlattenPropertyVisitorTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void ExplicitFlattenUsesResolvedFlagRatherThanDecoratorMetadata(bool flatten)
        {
            var inner = InputFactory.Model("FlagProperties", properties:
                [InputFactory.Property("first", InputPrimitiveType.String),
                 InputFactory.Property("second", InputPrimitiveType.Int32)]);
            var wrapper = InputFactory.Property("payload", inner);
            typeof(InputModelProperty).GetProperty(nameof(InputModelProperty.Decorators))!.SetValue(wrapper,
                new[] { new InputDecoratorInfo("Azure.ResourceManager.@flattenProperty", new Dictionary<string, BinaryData>()) });
            if (flatten)
            {
                ApplyFlattenDecorator(wrapper);
            }
            var input = InputFactory.Model("FlagOwner", properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;

            Assert.That(model.Properties.OfType<UpstreamFlattenedPropertyProvider>().Select(p => p.Name),
                Is.EqualTo(flatten ? new[] { "First", "Second" } : Array.Empty<string>()));
            Assert.That(model.Properties.Single(p => p.Name == "Payload").Modifiers.HasFlag(MethodSignatureModifiers.Public),
                Is.EqualTo(!flatten));
        }

        [TestCase("Something")]
        [TestCase("RequiredString")]
        public void ZooReferenceNullRetainsLegacyAssignmentAndSiblingState(string propertyName)
        {
            var model = new Azure.Generator.MgmtTypeSpec.Tests.ZooData(new Azure.Core.AzureLocation("westus2"));
            var type = model.GetType();
            var leaf = type.GetProperty(propertyName)!;
            var storage = type.GetProperty("Properties", BindingFlags.Instance | BindingFlags.NonPublic)!;
            Assert.That(storage.GetValue(model), Is.Null);
            leaf.SetValue(model, null);
            Assert.That(storage.GetValue(model), Is.Not.Null, "HEAD lazily creates the wrapper even for a null reference assignment.");
            model.RequiredInt = 42;
            leaf.SetValue(model, "before");
            var existing = storage.GetValue(model);
            leaf.SetValue(model, null);
            Assert.Multiple(() =>
            {
                Assert.That(leaf.GetValue(model), Is.Null, "HEAD assigns null to the reference leaf, rather than ignoring it.");
                Assert.That(storage.GetValue(model), Is.SameAs(existing));
                Assert.That(model.RequiredInt, Is.EqualTo(42));
            });
            model.RequiredInt = null;
            Assert.That(model.RequiredInt, Is.EqualTo(42), "Lifted value-type null remains a no-op.");
        }

        [TestCase("EscapedWireVersionTest", false)]
        [TestCase("EscapedWireVersionTest", true)]
        [TestCase("OrdinaryWireVersionTest", false)]
        [TestCase("OrdinaryWireVersionTest", true)]
        public void SavedOutputOwnerRetainsGetterOnlyProjection(string name, bool constructorsFirst)
        {
            // Use the committed save-inputs graph, including the shared Input/Output
            // properties model, ARM bases, resource schema and operation metadata.
            var source = GetTestSourceDirectory();
            var savedInputs = System.IO.Path.GetFullPath(System.IO.Path.Combine(source,
                "..", "..", "TestProjects", "Local", "Mgmt-ApiVersionOverride"));
            ManagementMockHelpers.LoadMockPlugin();
            var library = new ManagementInputLibrary(savedInputs);
            var ns = library.InputNamespace;
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => ns.Models,
                inputEnums: () => ns.Enums, clients: () => ns.Clients, primaryNamespace: ns.Name);
            plugin.SetupGet(p => p.InputLibrary).Returns(library);
            var input = ns.Models.Single(m => m.Name == name);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            Assert.That(model, Is.TypeOf<Azure.Generator.Management.Providers.ResourceDataModelProvider>());
            Assert.That(input.Usage, Is.EqualTo(InputModelTypeUsage.Output | InputModelTypeUsage.Json));
            Assert.That(input.Properties.Single(p => p.Name == "properties").IsReadOnly, Is.False);
            if (constructorsFirst)
            {
                _ = model.FullConstructor;
                _ = model.SerializationProviders.SelectMany(p => p.Methods).ToArray();
            }
            var projection = model.CanonicalView.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single();
            TestContext.WriteLine($"Saved owner={input.Name} usage={input.Usage}; provider={model.GetType().Name}; " +
                $"wrapperOwner={projection.Path[0].EnclosingType.Name}; wrapperSetter={projection.Path[0].Body.HasSetter}; " +
                $"wireReadOnly={projection.Path[0].WireInfo!.IsReadOnly}; leafSetter={projection.Path[^1].Body.HasSetter}");
            Assert.Multiple(() =>
            {
                Assert.That(projection.Name, Is.EqualTo("WireVersionTestValue"));
                Assert.That(((InputModelType)input.Properties.Single(p => p.Name == "properties").Type)
                    .Usage.HasFlag(InputModelTypeUsage.Input), Is.True);
                Assert.That(projection.Path[^1].Body.HasSetter, Is.True, "The shared input-capable leaf stays mutable.");
                Assert.That(projection.Body.HasSetter, Is.False,
                    "HEAD's output-only resource projection is getter-only, independently of storage setter timing.");
            });
        }

        private static string GetTestSourceDirectory([System.Runtime.CompilerServices.CallerFilePath] string file = "")
            => System.IO.Path.GetDirectoryName(file)!;

        [TestCase("EscapedWireVersionTestData")]
        [TestCase("OrdinaryWireVersionTestData")]
        public void OutputOnlyWireVersionWrapperDoesNotGainPublicSetter(string name)
        {
            var inner = InputFactory.Model("WireVersionTestProperties", properties:
                [InputFactory.Property("value", InputPrimitiveType.String)]);
            var wrapper = InputFactory.Property("properties", inner);
            var input = InputFactory.Model(name, usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            var projection = model.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single();
            Assert.Multiple(() =>
            {
                Assert.That(projection.Name, Is.EqualTo("WireVersionTestValue"));
                Assert.That(projection.Body.HasSetter, Is.False,
                    "HEAD exposes a getter only through the output-only ARM wrapper, even when readOnly is false.");
                Assert.That(projection.Path[0].WireInfo!.IsReadOnly, Is.False);
                Assert.That(projection.Path[^1].Body.HasSetter, Is.True);
            });
        }

        [TestCase("EscapedWireVersionTestData")]
        [TestCase("OrdinaryWireVersionTestData")]
        public void ReadOnlyWireVersionWrapperDoesNotGainPublicSetter(string name)
        {
            var inner = InputFactory.Model("WireVersionTestProperties", properties:
                [InputFactory.Property("value", InputPrimitiveType.String)]);
            var wrapper = InputFactory.Property("properties", inner, isReadOnly: true);
            var input = InputFactory.Model(name, properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            var projection = model.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single();
            Assert.Multiple(() =>
            {
                Assert.That(projection.Name, Is.EqualTo("WireVersionTestValue"));
                Assert.That(projection.Body.HasSetter, Is.False, "HEAD exposes a getter only through the read-only ARM wrapper.");
                Assert.That(projection.Path[0].WireInfo!.IsReadOnly, Is.True);
                Assert.That(projection.Path[^1].Body.HasSetter, Is.True, "The inner model remains independently mutable.");
                Assert.That(model.FullConstructor.Signature.Parameters.Any(p => p.Property == projection.Path[0]), Is.True);
            });
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RecursiveExplicitFlattenPreservesBoundaryProjection(bool buildWrapperFirst)
        {
            var (plugin, owner, properties, nested) = CreateRecursiveFlattenModels(buildWrapperFirst);
            foreach (var model in new[] { properties, owner })
            {
                var projection = model.Properties.OfType<UpstreamFlattenedPropertyProvider>()
                    .SingleOrDefault(p => p.Name == "NestedPropertyProperties");
                Assert.That(projection, Is.Not.Null, "The old visitor retains the model-valued leaf at the cycle boundary.");
                Assert.Multiple(() =>
                {
                    Assert.That(projection!.Type.WithNullable(false), Is.EqualTo(properties.Type.WithNullable(false)));
                    Assert.That(projection.Path.Select(p => p.WireInfo!.SerializedName),
                        Is.EqualTo(model == owner ? new[] { "properties", "nestedProperty", "properties" } : new[] { "nestedProperty", "properties" }));
                    Assert.That(model.Constructors.Where(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                        .Any(c => c.Signature.Parameters.Any(p => p.Name == "nestedPropertyProperties" && p.Type.WithNullable(false).Equals(properties.Type.WithNullable(false)))), Is.True);
                });
            }
            Assert.That(nested.Properties.Single(p => p.Name == "Properties").Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RecursiveExplicitFlattenPreservesFactorySignature(bool buildWrapperFirst)
        {
            var (plugin, owner, properties, _) = CreateRecursiveFlattenModels(buildWrapperFirst);
            var factory = plugin.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            foreach (var model in new[] { properties, owner })
            {
                var method = factory.Methods.Single(m => m.Signature.Name == model.Name);
                Assert.That(method.Signature.Parameters.Any(p => p.Name == "nestedPropertyProperties" &&
                    p.Type.WithNullable(false).Equals(properties.Type.WithNullable(false))), Is.True,
                    "Published factories must accept the original recursive leaf, not the intermediate wrapper.");
                Assert.That(method.Signature.Parameters.Select(p => p.Name), Does.Not.Contain("nestedProperty"));
            }
        }

        private static (ManagementClientGenerator Plugin, ModelProvider Owner, ModelProvider Properties, ModelProvider Nested)
            CreateRecursiveFlattenModels(bool buildWrapperFirst)
        {
            var usage = InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json;
            var properties = InputFactory.Model("RecursiveProperties", usage: usage);
            var nested = InputFactory.Model("RecursiveNested", usage: usage,
                properties: [InputFactory.Property("properties", properties, isRequired: true)]);
            properties.Update(properties: [InputFactory.Property("name", InputPrimitiveType.String, isRequired: true),
                InputFactory.Property("nestedProperty", nested, isRequired: true)]);
            var wrapper = InputFactory.Property("properties", properties, isRequired: true);
            ApplyFlattenDecorator(wrapper);
            var owner = InputFactory.Model("RecursiveData", usage: usage, properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [owner, properties, nested]).Object;
            var ownerProvider = plugin.TypeFactory.CreateModel(owner)!;
            var propertiesProvider = plugin.TypeFactory.CreateModel(properties)!;
            var nestedProvider = plugin.TypeFactory.CreateModel(nested)!;
            _ = (buildWrapperFirst ? nestedProvider : ownerProvider).Properties;
            return (plugin, ownerProvider, propertiesProvider, nestedProvider);
        }

        [TestCase("VirtualMachine", "provisioningState", false, false)]
        [TestCase("Disk", "provisioningState", false, false)]
        [TestCase("ManagedIdentityTrackedResource", "provisioningState", true, false)]
        [TestCase("Collection", "displayName", false, true)]
        public void UpstreamArmReadOnlyProjectionRetainsGeneratedContract(string name, string leafName, bool requiredLeaf, bool outputOnly)
        {
            var usage = InputModelTypeUsage.Output | InputModelTypeUsage.Json;
            if (!outputOnly) usage |= InputModelTypeUsage.Input;
            var leaf = InputFactory.Property(leafName, InputPrimitiveType.String, isRequired: requiredLeaf, isReadOnly: !outputOnly);
            var inner = InputFactory.Model(name + "Properties", usage: usage, properties: [leaf]);
            var wrapper = InputFactory.Property("properties", inner);
            var input = InputFactory.Model(name, usage: usage, properties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            var projection = model.Properties.OfType<UpstreamFlattenedPropertyProvider>().SingleOrDefault();
            Assert.That(projection, Is.Not.Null, "HEAD generated getter-only ARM projections must not disappear behind Properties.");
            Assert.Multiple(() =>
            {
                Assert.That(projection!.Name, Is.EqualTo(name + char.ToUpperInvariant(leafName[0]) + leafName[1..]));
                Assert.That(projection.Body.HasSetter, Is.False);
                Assert.That(projection.Path.Select(p => p.WireInfo!.SerializedName), Is.EqualTo(new[] { "properties", leafName }));
                Assert.That(model.FullConstructor.Signature.Parameters.Any(p => p.Property == projection.Path[0]), Is.True);
                Assert.That(model.Constructors.Where(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                    .SelectMany(c => c.Signature.Parameters), Is.Empty, "A required response-only leaf is not a client initialization argument.");
                Assert.That(leaf.IsRequired, Is.EqualTo(requiredLeaf));
                Assert.That(leaf.IsReadOnly, Is.EqualTo(!outputOnly));
            });
        }

        [Test]
        public void UpstreamFlattenIntegrationEnablesHookWithoutLegacyVisitor()
        {
            var plugin = ManagementMockHelpers.LoadMockPlugin();
            var hook = typeof(ManagementClientGenerator).GetMethod("EnableSafeFlatten",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            Assert.That(hook, Is.Not.Null, "MPG must explicitly opt in to upstream safe flattening.");
            Assert.That(hook!.Invoke(plugin.Object, null), Is.True);
            Assert.That(plugin.Object.Visitors.Any(v => v.GetType().Name == "FlattenPropertyVisitor"), Is.False,
                "The legacy visitor must not process upstream projections a second time.");
            Assert.That(typeof(ManagementClientGenerator).Assembly.GetType(
                "Azure.Generator.Management.Visitors.FlattenPropertyVisitor"), Is.Null,
                "The superseded projection engine must be removed, not merely unregistered.");
            Assert.That(typeof(ManagementClientGenerator).Assembly.GetType(
                "Azure.Generator.Management.Primitives.FlattenedPropertyProvider"), Is.Null,
                "Only the upstream path-based projection provider should remain.");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void UpstreamFlattenIntegrationProjectsOnlySingleLeaf(bool independentSibling)
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json;
            var name = InputFactory.Property("name", InputPrimitiveType.String, isRequired: true);
            var inner = InputFactory.Model("Details", usage: usage, properties: independentSibling
                ? [name, InputFactory.Property("count", InputPrimitiveType.Int32, isRequired: true)]
                : [name]);
            var baseModel = InputFactory.Model("BasePayload", usage: usage,
                properties: [InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true)]);
            var input = InputFactory.Model("Payload", usage: usage,
                properties: [InputFactory.Property("details", inner, isRequired: true)], baseModel: baseModel);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input, inner, baseModel]);
            var model = plugin.Object.TypeFactory.CreateModel(input)!;
            var wrapper = model.Properties.Single(p => p.Name == "Details");
            Assert.That(wrapper.Modifiers, Is.EqualTo(independentSibling
                ? MethodSignatureModifiers.Public : MethodSignatureModifiers.Internal));
            Assert.That(model.Properties.Any(p => p.Name == "DetailsName"), Is.EqualTo(!independentSibling));
            Assert.That(model.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                .Signature.Parameters.Select(p => p.Name), Is.EqualTo(independentSibling
                    ? new[] { "details" } : new[] { "detailsName" }));
            Assert.That(model.FullConstructor.Signature.Parameters.Any(p => p.Property == wrapper), Is.True,
                "Serialization must continue to receive the original wire wrapper.");
            // Source-bound leaf metadata must not survive on the public projection:
            // it describes the old path and may bind to an unresolved attribute type.
            if (!independentSibling)
            {
                var projection = model.Properties.Single(p => p is UpstreamFlattenedPropertyProvider);
                projection.Update(attributes: [new AttributeStatement(plugin.Object.OutputLibrary.WirePathAttributeDefinition.Type,
                    [new LiteralExpression("name")])]);
            }
            typeof(LibraryVisitor).GetMethod("VisitTypeCore", BindingFlags.NonPublic | BindingFlags.Instance)!
                .Invoke(new WirePathVisitor(), [model]);
            foreach (var property in model.Properties)
            {
                var expectedPath = property is UpstreamFlattenedPropertyProvider ? "details.name" : property.WireInfo!.SerializedName;
                Assert.That(property.Attributes.Single(a => a.Type.Name == "WirePathAttribute").Arguments.Single(),
                    Is.EqualTo(new LiteralExpression(expectedPath)), "Upstream projections must ship their complete wire path for the next contract lookup.");
            }
        }

        [Test]
        public void GeneratedModelWithIndependentInternalPropertyIsNotSafeFlattened()
        {
            var modelType = typeof(Azure.Generator.MgmtTypeSpec.Tests.Models.IndependentInternalPropertyModel);
            Assert.That(modelType.IsPublic, Is.True);
            var valueProperty = modelType.GetProperty("Value", BindingFlags.Instance | BindingFlags.Public);
            Assert.That(valueProperty, Is.Not.Null);
            Assert.That(valueProperty!.GetMethod!.IsPublic, Is.True);
            var internalProperty = modelType.GetProperty("InternalState", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(internalProperty, Is.Not.Null);
            Assert.That(internalProperty!.GetMethod!.IsAssembly, Is.True);
            Assert.That(internalProperty.SetMethod!.IsAssembly, Is.True);

            var parentType = typeof(Azure.Generator.MgmtTypeSpec.Tests.MultiFlattenTestData);
            var wrapperProperty = parentType.GetProperty("IndependentInternal", BindingFlags.Instance | BindingFlags.Public);
            Assert.That(wrapperProperty, Is.Not.Null, "The wrapper must remain public instead of being safe-flattened.");
            Assert.That(wrapperProperty!.PropertyType, Is.EqualTo(modelType));
            Assert.That(parentType.GetProperty("IndependentInternalValue", BindingFlags.Instance | BindingFlags.Public), Is.Null);
        }

        /// <summary>
        /// Verifies that flattening works correctly when the nested properties model
        /// has no public constructor (Output-only usage). Previously this crashed with
        /// "Sequence contains no matching element" because UpdatePublicConstructorBody
        /// unconditionally passed publicConstructor: true to BuildConstructorParameters.
        /// </summary>
        [Test]
        public void TestFlattenWithNoPublicConstructorOnNestedModel()
        {
            // Create a nested "properties" model with Output-only usage.
            // Output-only models don't get a public constructor — only an internal FullConstructor.
            var innerProperty = InputFactory.Property("displayName", InputPrimitiveType.String, isRequired: true, serializedName: "displayName");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties: [innerProperty]);

            // Create a property on the parent model referencing the properties model,
            // then apply the @flattenProperty decorator to it.
            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: true, serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);

            // Create the parent model with Input+Output usage so it gets a public constructor.
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);

            // Create the model provider (this runs PreVisit* visitors only).
            var model = plugin.Object.TypeFactory.CreateModel(parentModel);
            Assert.That(model, Is.Not.Null);

            // Verify the Output-only nested model has no public constructor (precondition).
            var nestedModel = plugin.Object.TypeFactory.CreateModel(propertiesModel);
            Assert.That(nestedModel, Is.Not.Null);
            Assert.That(
                nestedModel!.Constructors.Any(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)),
                Is.False,
                "Precondition: Output-only nested model should have no public constructor");

            // Now run the VisitType visitors on the parent model.
            // FlattenPropertyVisitor.VisitType() processes @flattenProperty decorators and
            // calls BuildConstructorParameters on the nested model. The fix checks whether
            // the nested model has a public constructor and falls back to FullConstructor
            // when it does not. Without the fix, this throws InvalidOperationException:
            // "Sequence contains no matching element" from .First().
            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null, "Could not find LibraryVisitor.VisitTypeCore method");

            Assert.DoesNotThrow(() =>
            {
                foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
                {
                    visitTypeCore!.Invoke(visitor, [model]);
                }
            });
        }

        /// <summary>
        /// Verifies that IsBackwardCompatMethod correctly identifies methods with the
        /// [EditorBrowsable(EditorBrowsableState.Never)] attribute.
        /// </summary>
        [Test]
        public void TestIsBackwardCompatMethod()
        {
            // Set up the mock plugin (required for ManagementClientGenerator.Instance)
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("displayName", InputPrimitiveType.String, serializedName: "displayName")]);
            ManagementMockHelpers.LoadMockPlugin(inputModels: () => [propertiesModel]);

            var enclosingType = ManagementClientGenerator.Instance.TypeFactory.CreateModel(propertiesModel)!;

            // Create a method WITHOUT the EditorBrowsable attribute
            var primarySignature = new MethodSignature(
                "TestMethod",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                null,
                null,
                []);
            var primaryMethod = new MethodProvider(primarySignature, MethodBodyStatement.Empty, enclosingType);
            Assert.That(ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(primaryMethod), Is.False);

            // Create a method WITH the EditorBrowsable(Never) attribute
            var backCompatSignature = new MethodSignature(
                "TestMethod",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                null,
                null,
                [],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);
            var backCompatMethod = new MethodProvider(backCompatSignature, MethodBodyStatement.Empty, enclosingType);
            Assert.That(ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(backCompatMethod), Is.True);
        }

        [Test]
        public void TestFlattenedGetterAddsNullGuardForOptionalReadOnlyParent()
        {
            var errorsProperty = InputFactory.Property("errors", InputFactory.Array(InputPrimitiveType.String), isRequired: false, serializedName: "errors");
            var dataModel = InputFactory.Model(
                "AnalysisData",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties: [errorsProperty]);

            var dataProperty = InputFactory.Property("data", dataModel, isRequired: false, serializedName: "data");
            ApplyFlattenDecorator(dataProperty);

            var resultModel = InputFactory.Model(
                "AnalysisResult",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties: [dataProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [resultModel, dataModel]);

            var model = plugin.Object.TypeFactory.CreateModel(resultModel);
            Assert.That(model, Is.Not.Null);

            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null, "Could not find LibraryVisitor.VisitTypeCore method");

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [model]);
            }

            var rendered = new TypeProviderWriter(model!).Write().Content;
            Assert.That(rendered, Does.Match(@"(?:this\.)?Data is null"));
            Assert.That(rendered, Does.Contain("Data.Errors"));
            Assert.That(rendered, Does.Not.Match(@"\breturn\s+(?:this\.)?Data\.Errors;"));
        }

        [Test]
        public void TestFlattenedGetterReturnsNullableDefaultWhenOptionalParentIsMissing()
        {
            var countProperty = InputFactory.Property("count", InputPrimitiveType.Int32, isRequired: true, serializedName: "count");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [countProperty]);
            var propertiesProperty = InputFactory.Property("properties", propertiesModel, serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);
            var parentModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [parentModel, propertiesModel]);
            var model = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var projection = model.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single();
            Assert.That(projection.Type, Is.EqualTo(new CSharpType(typeof(int?))));
            Assert.That(projection.Path.Last().Name, Is.EqualTo("Count"));
            AssertGeneratedRuntime(plugin.Object, "NullableDefaultRuntime");
        }

        [Test]
        public void TestFlattenedDateTimePropertyPreservesOuterLastContractName()
        {
            var dateTimeType = new InputDateTimeType(
                DateTimeKnownEncoding.Rfc3339,
                "utcDateTime",
                "TypeSpec.utcDateTime",
                InputPrimitiveType.String);
            var accessTierChangeTime = InputFactory.Property(
                "accessTierChangeTime",
                dateTimeType,
                serializedName: "accessTierChangeTime");
            var propertiesModel = InputFactory.Model(
                "TestResourceProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [accessTierChangeTime]);

            var propertiesProperty = InputFactory.Property(
                "properties",
                propertiesModel,
                serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var propertiesProvider = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;

            Assert.That(
                propertiesProvider.Properties.Single().Name,
                Is.EqualTo("AccessTierChangedOn"),
                "Precondition: MTG should use its canonical name on the internal model, which has no GA contract.");

            var lastContractView = new TestTypeView(parentProvider.Name);
            lastContractView.PropertiesToBuild =
            [
                new PropertyProvider(
                    null,
                    MethodSignatureModifiers.Public,
                    typeof(DateTimeOffset?),
                    "AccessTierChangeOn",
                    new AutoPropertyBody(true),
                    lastContractView)
            ];
            ModelTestHelper.SetLastContractView(parentProvider, lastContractView);

            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null);

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [parentProvider]);
            }

            Assert.That(
                parentProvider.Properties.Select(p => p.Name),
                Does.Contain("AccessTierChangeOn"));
            Assert.That(
                parentProvider.Properties.Select(p => p.Name),
                Does.Not.Contain("AccessTierChangedOn"));
        }

        [Test]
        public void TestChainedFlattenedDateTimePropertyPreservesOuterLastContractName()
        {
            var dateTimeType = new InputDateTimeType(
                DateTimeKnownEncoding.Rfc3339,
                "utcDateTime",
                "TypeSpec.utcDateTime",
                InputPrimitiveType.String);
            var detailsModel = InputFactory.Model(
                "TestScheduleDetails",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("startTime", dateTimeType, serializedName: "startTime")]);

            var detailsProperty = InputFactory.Property("details", detailsModel, serializedName: "details");
            ApplyFlattenDecorator(detailsProperty);
            var propertiesModel = InputFactory.Model(
                "TestResourceProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [detailsProperty]);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel, detailsModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var propertiesProvider = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;

            var lastContractView = new TestTypeView(parentProvider.Name);
            lastContractView.PropertiesToBuild =
            [
                new PropertyProvider(
                    null,
                    MethodSignatureModifiers.Public,
                    typeof(DateTimeOffset?),
                    "StartOn",
                    new AutoPropertyBody(true),
                    lastContractView)
            ];
            ModelTestHelper.SetLastContractView(parentProvider, lastContractView);

            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null);

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [parentProvider]);
            }

            Assert.That(propertiesProvider.Properties.Select(p => p.Name), Does.Contain("StartsOn"));
            Assert.That(parentProvider.Properties.Select(p => p.Name), Does.Contain("StartOn"));
            Assert.That(parentProvider.Properties.Select(p => p.Name), Does.Not.Contain("StartsOn"));
        }

        [Test]
        public void TestSafeFlattenPreservesPublicLastContractWrapperProperty()
        {
            var conditionProperty = InputFactory.Property(
                "condition",
                InputPrimitiveType.String,
                serializedName: "condition");
            var actionModel = InputFactory.Model(
                "TestAction",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [conditionProperty]);
            var actionProperty = InputFactory.Property(
                "action",
                actionModel,
                serializedName: "action");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [actionProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, actionModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var actionProvider = plugin.Object.TypeFactory.CreateModel(actionModel)!;

            var lastContractView = new TestTypeView(parentProvider.Name);
            lastContractView.PropertiesToBuild =
            [
                new PropertyProvider(
                    null,
                    MethodSignatureModifiers.Public,
                    actionProvider.Type,
                    "Action",
                    new AutoPropertyBody(true),
                    lastContractView)
            ];
            ModelTestHelper.SetLastContractView(parentProvider, lastContractView);

            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null);

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [parentProvider]);
            }

            var action = parentProvider.Properties.Single(p => p.Name == "Action");
            Assert.That(action.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
            Assert.That(parentProvider.Properties.Select(p => p.Name), Does.Not.Contain("Condition"));
        }

        [Test]
        public void TestSafeFlattenIgnoresInternalLastContractWrapperProperty()
        {
            var skuModel = InputFactory.Model(
                "TestSku",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("name", InputPrimitiveType.String, serializedName: "name")]);
            var skuProperty = InputFactory.Property("sku", skuModel, serializedName: "sku");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [skuProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, skuModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var skuProvider = plugin.Object.TypeFactory.CreateModel(skuModel)!;

            var lastContractView = new TestTypeView(parentProvider.Name);
            lastContractView.PropertiesToBuild =
            [
                new PropertyProvider(
                    null,
                    MethodSignatureModifiers.Internal,
                    skuProvider.Type,
                    "Sku",
                    new AutoPropertyBody(true),
                    lastContractView),
                new PropertyProvider(
                    null,
                    MethodSignatureModifiers.Public,
                    typeof(string),
                    "SkuName",
                    new AutoPropertyBody(true),
                    lastContractView)
            ];
            ModelTestHelper.SetLastContractView(parentProvider, lastContractView);

            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null);

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [parentProvider]);
            }

            var sku = parentProvider.Properties.Single(p => p.Name == "Sku");
            Assert.That(sku.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.False);
            Assert.That(parentProvider.Properties.Select(p => p.Name), Does.Contain("SkuName"));
        }

        [Test]
        public void TestFlattenedCollectionPreservesLastContractSetter()
        {
            var stagesProperty = InputFactory.Property("stages", InputFactory.Array(InputPrimitiveType.String), isRequired: true, serializedName: "stages");
            var strategyModel = InputFactory.Model(
                "TestUpdateRunStrategy",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [stagesProperty]);

            var strategyProperty = InputFactory.Property("strategy", strategyModel, isRequired: false, serializedName: "strategy");
            var propertiesModel = InputFactory.Model(
                "TestUpdateRunProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [strategyProperty]);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);
            var parentModel = InputFactory.Model(
                "TestUpdateRunData",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel, strategyModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel);
            var propertiesProvider = plugin.Object.TypeFactory.CreateModel(propertiesModel);
            Assert.That(parentProvider, Is.Not.Null);
            Assert.That(propertiesProvider, Is.Not.Null);

            var lastContractView = new TestTypeView(parentProvider!.Name);
            lastContractView.PropertiesToBuild =
            [
                new PropertyProvider(
                    null,
                    MethodSignatureModifiers.Public,
                    typeof(IList<string>),
                    "StrategyStages",
                    new AutoPropertyBody(true),
                    lastContractView)
            ];
            ModelTestHelper.SetLastContractView(parentProvider, lastContractView);

            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null, "Could not find LibraryVisitor.VisitTypeCore method");

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [parentProvider]);
            }

            var renderedParent = new TypeProviderWriter(parentProvider).Write().Content;
            Assert.That(renderedParent, Does.Match(@"set\s*\{"));
            Assert.That(renderedParent, Does.Contain("Properties = new global::Samples.Models.TestUpdateRunProperties()"));
            Assert.That(renderedParent, Does.Contain("Properties.StrategyStages = value"));

            var renderedProperties = new TypeProviderWriter(propertiesProvider!).Write().Content;
            Assert.That(renderedProperties, Does.Match(@"set\s*\{"));
            Assert.That(renderedProperties, Does.Contain("Strategy = new global::Samples.Models.TestUpdateRunStrategy(value)"));
            AssertGeneratedRuntime(plugin.Object, "HistoricalCollectionRuntime");
        }

        [Test]
        public void TestFlattenedCollectionSkipsDelegationSetterWhenParentCustomCodePreservesSetter()
        {
            var stagesProperty = InputFactory.Property("stages", InputFactory.Array(InputPrimitiveType.String), isRequired: true, serializedName: "stages");
            var strategyModel = InputFactory.Model(
                "TestUpdateRunStrategy",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [stagesProperty]);

            var strategyProperty = InputFactory.Property("strategy", strategyModel, isRequired: false, serializedName: "strategy");
            var propertiesModel = InputFactory.Model(
                "TestUpdateRunProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [strategyProperty]);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);
            var parentModel = InputFactory.Model(
                "TestUpdateRunData",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel, strategyModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel);
            var propertiesProvider = plugin.Object.TypeFactory.CreateModel(propertiesModel);
            Assert.That(parentProvider, Is.Not.Null);
            Assert.That(propertiesProvider, Is.Not.Null);

            var lastContractView = CreateStrategyStagesView(parentProvider!.Name);
            ModelTestHelper.SetLastContractView(parentProvider, lastContractView);

            var customCodeView = CreateStrategyStagesView(parentProvider.Name);
            ManagementMockHelpers.SetCustomCodeView(parentProvider, customCodeView);

            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null, "Could not find LibraryVisitor.VisitTypeCore method");

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [parentProvider]);
            }

            var renderedProperties = new TypeProviderWriter(propertiesProvider!).Write().Content;
            Assert.That(renderedProperties, Does.Not.Match(@"set\s*\{"));
            Assert.That(renderedProperties, Does.Not.Contain("Strategy = new global::Samples.Models.TestUpdateRunStrategy(value)"));
        }

        /// <summary>
        /// Verifies that FixModelFactoryBackwardCompatOverloads correctly reorders arguments in
        /// backward-compat overloads when the primary method's parameter order has changed
        /// after property flattening.
        /// </summary>
        [Test]
        public void TestFixModelFactoryBackwardCompatOverloadsReordersArguments()
        {
            // Set up the mock plugin (required for ManagementClientGenerator.Instance)
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("displayName", InputPrimitiveType.String, serializedName: "displayName")]);
            ManagementMockHelpers.LoadMockPlugin(inputModels: () => [propertiesModel]);

            var enclosingType = ManagementClientGenerator.Instance.TypeFactory.CreateModel(propertiesModel)!;

            // Create the primary method signature with params in the FLATTENED order:
            // (id, name, displayName, provisioningState, etag)
            var paramId = new ParameterProvider("id", $"", typeof(string)) { DefaultValue = Default };
            var paramName = new ParameterProvider("name", $"", typeof(string)) { DefaultValue = Default };
            var paramDisplayName = new ParameterProvider("displayName", $"", typeof(string)) { DefaultValue = Default };
            var paramProvState = new ParameterProvider("provisioningState", $"", typeof(string)) { DefaultValue = Default };
            var paramEtag = new ParameterProvider("etag", $"", typeof(string)) { DefaultValue = Default };

            var primarySignature = new MethodSignature(
                "TestData",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                typeof(object),
                null,
                [paramId, paramName, paramDisplayName, paramProvState, paramEtag]);
            var primaryMethod = new MethodProvider(primarySignature, MethodBodyStatement.Empty, enclosingType);

            // Create the backward-compat overload that calls the primary method.
            // The OLD param order was: (id, name, etag, displayName, provisioningState)
            var oldParamId = new ParameterProvider("id", $"", typeof(string));
            var oldParamName = new ParameterProvider("name", $"", typeof(string));
            var oldParamEtag = new ParameterProvider("etag", $"", typeof(string));
            var oldParamDisplayName = new ParameterProvider("displayName", $"", typeof(string));
            var oldParamProvState = new ParameterProvider("provisioningState", $"", typeof(string));

            var oldSignature = new MethodSignature(
                "TestData",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                typeof(object),
                null,
                [oldParamId, oldParamName, oldParamEtag, oldParamDisplayName, oldParamProvState],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);

            // The old invoke signature (what the base generator used to build the call)
            // has params in the PRE-FLATTEN order: (id, name, etag, displayName, provisioningState)
            var preFlattenSignature = new MethodSignature(
                "TestData",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                typeof(object),
                null,
                [paramId, paramName, paramEtag, paramDisplayName, paramProvState]);

            // Build the invoke call with positional args in the OLD (pre-flatten) order
            var invokeExpression = new InvokeMethodExpression(null, preFlattenSignature,
                [oldParamId, oldParamName, oldParamEtag, oldParamDisplayName, oldParamProvState]);

            var backCompatBody = Return(invokeExpression);
            var backCompatMethod = new MethodProvider(oldSignature, backCompatBody, enclosingType);

            // Act: Run the fix
            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads([primaryMethod, backCompatMethod]);

            // Assert: The backward-compat overload's body should now have arguments
            // in the PRIMARY method's current parameter order
            Assert.That(backCompatMethod.BodyStatements, Is.Not.Null);
            var statements = backCompatMethod.BodyStatements!.ToArray();
            Assert.That(statements.Length, Is.EqualTo(1));

            var returnStatement = statements[0] as ExpressionStatement;
            Assert.That(returnStatement, Is.Not.Null);
            var keywordExpr = returnStatement!.Expression as KeywordExpression;
            Assert.That(keywordExpr, Is.Not.Null);
            var newInvoke = keywordExpr!.Expression as InvokeMethodExpression;
            Assert.That(newInvoke, Is.Not.Null);

            // The arguments should now be in the PRIMARY method's order:
            // (id, name, displayName, provisioningState, etag)
            var args = newInvoke!.Arguments;
            Assert.That(args.Count, Is.EqualTo(5));
            AssertArgIsParameter(args[0], "id", "position 0");
            AssertArgIsParameter(args[1], "name", "position 1");
            AssertArgIsParameter(args[2], "displayName", "position 2");
            AssertArgIsParameter(args[3], "provisioningState", "position 3");
            AssertArgIsParameter(args[4], "etag", "position 4");
        }

        [Test]
        public void TestBackwardCompatNewInstanceConstructsDroppedModelArgument()
        {
            var provisioningStateProperty = InputFactory.Property("provisioningState", InputPrimitiveType.String, serializedName: "provisioningState");
            var isRestoreProperty = InputFactory.Property("isRestore", InputPrimitiveType.Boolean, serializedName: "isRestore");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [provisioningStateProperty, isRestoreProperty]);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var oldProvisioningStateParam = new ParameterProvider("testProvisioningState", $"", typeof(string));
            var oldSignature = new MethodSignature(
                "TestResource",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldProvisioningStateParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);

            var constructorParameters = parentProvider.FullConstructor.Signature.Parameters;
            var propertiesIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "properties").i;
            var constructorArguments = constructorParameters
                .Select(p => p.Name == "properties" ? Default : p.DefaultValue ?? Default)
                .ToArray();
            var method = new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, constructorArguments)), modelFactory);
            modelFactory.Update(methods: [method]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var updatedMethod = modelFactory.Methods.Single();
            var statement = updatedMethod.BodyStatements!.Single() as ExpressionStatement;
            var keywordExpression = statement!.Expression as KeywordExpression;
            var newInstance = keywordExpression!.Expression as NewInstanceExpression;
            var propertiesArgument = newInstance!.Parameters[propertiesIndex].ToDisplayString();
            Assert.That(propertiesArgument, Does.Contain("testProvisioningState"));
            Assert.That(propertiesArgument, Does.Contain("TestProperties"));
        }

        [Test]
        public void TestBackwardCompatNewInstanceRebuildsWhenAdditionalPropertiesParameterWasInserted()
        {
            var provisioningStateProperty = InputFactory.Property("provisioningState", InputPrimitiveType.String, serializedName: "provisioningState");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [provisioningStateProperty]);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var oldProvisioningStateParam = new ParameterProvider("testProvisioningState", $"", typeof(string));
            var oldSignature = new MethodSignature(
                "TestResource",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldProvisioningStateParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);

            var constructorParameters = parentProvider.FullConstructor.Signature.Parameters;
            var propertiesIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "properties").i;
            var additionalDataIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "additionalBinaryDataProperties").i;
            var staleConstructorArguments = constructorParameters
                .Where(p => p.Name != "additionalBinaryDataProperties")
                .Select(p => p.Name == "properties" ? Default : p.DefaultValue ?? Default)
                .ToArray();
            var method = new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, staleConstructorArguments)), modelFactory);
            modelFactory.Update(methods: [method]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var updatedMethod = modelFactory.Methods.Single();
            var statement = updatedMethod.BodyStatements!.Single() as ExpressionStatement;
            var keywordExpression = statement!.Expression as KeywordExpression;
            var newInstance = keywordExpression!.Expression as NewInstanceExpression;
            Assert.That(newInstance!.Parameters.Count, Is.EqualTo(constructorParameters.Count));
            Assert.That(newInstance.Parameters[additionalDataIndex].ToDisplayString(), Does.Contain("IDictionary<string, global::System.BinaryData>)default"));
            Assert.That(newInstance.Parameters[propertiesIndex].ToDisplayString(), Does.Contain("testProvisioningState"));
            Assert.That(newInstance.Parameters[propertiesIndex].ToDisplayString(), Does.Contain("TestProperties"));
        }

        [Test]
        public void TestBackwardCompatNewInstanceUnwrapsNullableValueTypeForNestedRequiredValue()
        {
            var keyExpirationProperty = InputFactory.Property("keyExpirationPeriodInDays", InputPrimitiveType.Int32, isRequired: true, serializedName: "keyExpirationPeriodInDays");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [keyExpirationProperty]);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var oldKeyExpirationParam = new ParameterProvider("keyExpirationPeriodInDays", $"", new CSharpType(typeof(int)).WithNullable(true));
            var oldSignature = new MethodSignature(
                "TestResource",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldKeyExpirationParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);

            var constructorParameters = parentProvider.FullConstructor.Signature.Parameters;
            var propertiesIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "properties").i;
            var constructorArguments = constructorParameters
                .Select(p => p.Name == "properties" ? Default : p.DefaultValue ?? Default)
                .ToArray();
            var method = new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, constructorArguments)), modelFactory);
            modelFactory.Update(methods: [method]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var updatedMethod = modelFactory.Methods.Single();
            var statement = updatedMethod.BodyStatements!.Single() as ExpressionStatement;
            var keywordExpression = statement!.Expression as KeywordExpression;
            var newInstance = keywordExpression!.Expression as NewInstanceExpression;
            var propertiesArgument = newInstance!.Parameters[propertiesIndex].ToDisplayString();
            Assert.That(propertiesArgument, Does.Contain("keyExpirationPeriodInDays is null"));
            Assert.That(propertiesArgument, Does.Contain("keyExpirationPeriodInDays.GetValueOrDefault()"));
        }

        [Test]
        public void TestBackwardCompatNewInstanceGuardsOptionalRecursiveNestedModel()
        {
            var deploymentModeProperty = InputFactory.Property("deploymentMode", InputPrimitiveType.Int32, isRequired: true, serializedName: "deploymentMode");
            var deploymentPolicyModel = InputFactory.Model(
                "TestDeploymentPolicy",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [deploymentModeProperty]);
            var lockLevelProperty = InputFactory.Property("lockLevel", InputPrimitiveType.Int32, isRequired: true, serializedName: "lockLevel");
            var deploymentPolicyProperty = InputFactory.Property("deploymentPolicy", deploymentPolicyModel, serializedName: "deploymentPolicy");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [lockLevelProperty, deploymentPolicyProperty]);
            var propertiesProperty = InputFactory.Property("properties", propertiesModel, serializedName: "properties");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel, deploymentPolicyModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(deploymentPolicyModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var oldLockLevelParam = new ParameterProvider("lockLevel", $"", typeof(int));
            var oldDeploymentModeParam = new ParameterProvider("deploymentMode", $"", new CSharpType(typeof(int)).WithNullable(true));
            var oldSignature = new MethodSignature(
                "TestResource",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldLockLevelParam, oldDeploymentModeParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);
            var constructorArguments = parentProvider.FullConstructor.Signature.Parameters
                .Select(parameter => parameter.Name == "properties" ? Default : parameter.DefaultValue ?? Default)
                .ToArray();
            modelFactory.Update(methods:
                [new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, constructorArguments)), modelFactory)]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var rendered = plugin.Object.GetWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain("new global::Samples.Models.TestProperties(lockLevel,"));
            Assert.That(rendered, Does.Contain("(deploymentMode is null) ? default : new global::Samples.Models.TestDeploymentPolicy(deploymentMode.GetValueOrDefault(),"));
        }

        [Test]
        public void TestBackwardCompatNewInstanceGuardsRecursiveNestedModelFromUnrelatedParentParameters()
        {
            var objectIdProperty = InputFactory.Property("objectId", InputPrimitiveType.String, serializedName: "objectId");
            var principalTypeProperty = InputFactory.Property("principalType", InputPrimitiveType.Int32, isRequired: true, serializedName: "principalType");
            var tenantIdProperty = InputFactory.Property("tenantId", InputPrimitiveType.String, serializedName: "tenantId");
            var externalIdentityModel = InputFactory.Model(
                "TestExternalIdentity",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [objectIdProperty, principalTypeProperty, tenantIdProperty]);
            var roleTypeProperty = InputFactory.Property("roleType", InputPrimitiveType.String, serializedName: "roleType");
            var externalIdentityProperty = InputFactory.Property("externalIdentity", externalIdentityModel, serializedName: "externalIdentity");
            var provisioningStateProperty = InputFactory.Property("provisioningState", InputPrimitiveType.String, serializedName: "provisioningState");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [roleTypeProperty, externalIdentityProperty, provisioningStateProperty]);
            var propertiesProperty = InputFactory.Property("properties", propertiesModel, serializedName: "properties");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel, externalIdentityModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(externalIdentityModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var oldRoleTypeParam = new ParameterProvider("roleType", $"", typeof(string), Default);
            var oldObjectIdParam = new ParameterProvider("objectId", $"", typeof(string), Default);
            var oldPrincipalTypeParam = new ParameterProvider("principalType", $"", new CSharpType(typeof(int)).WithNullable(true), Default);
            var oldTenantIdParam = new ParameterProvider("tenantId", $"", typeof(string), Default);
            var oldProvisioningStateParam = new ParameterProvider("provisioningState", $"", typeof(string), Default);
            var oldSignature = new MethodSignature(
                "TestResource",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldRoleTypeParam, oldObjectIdParam, oldPrincipalTypeParam, oldTenantIdParam, oldProvisioningStateParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);
            var constructorArguments = parentProvider.FullConstructor.Signature.Parameters
                .Select(parameter => parameter.Name == "properties" ? Default : parameter.DefaultValue ?? Default)
                .ToArray();
            modelFactory.Update(methods:
                [new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, constructorArguments)), modelFactory)]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var rendered = plugin.Object.GetWriter(modelFactory).Write().Content;
            var parentGuard = rendered[..rendered.IndexOf("? default : new global::Samples.Models.TestProperties", StringComparison.Ordinal)];
            Assert.That(parentGuard, Does.Contain("roleType is null"));
            Assert.That(parentGuard, Does.Contain("objectId is null"));
            Assert.That(parentGuard, Does.Contain("principalType is null"));
            Assert.That(parentGuard, Does.Contain("tenantId is null"));
            Assert.That(parentGuard, Does.Contain("provisioningState is null"));
            Assert.That(rendered, Does.Contain("(((objectId is null) && (principalType is null)) && (tenantId is null)) ? default : new global::Samples.Models.TestExternalIdentity(objectId, principalType.GetValueOrDefault(), tenantId,"));
        }

        [Test]
        public void TestBackwardCompatNewInstanceSkipsNamedConstructorMismatch()
        {
            var provisioningStateProperty = InputFactory.Property("provisioningState", InputPrimitiveType.String, serializedName: "provisioningState");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [provisioningStateProperty]);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var oldProvisioningStateParam = new ParameterProvider("testProvisioningState", $"", typeof(string));
            var oldSignature = new MethodSignature(
                "TestResource",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldProvisioningStateParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);

            var constructorParameters = parentProvider.FullConstructor.Signature.Parameters;
            var propertiesIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "properties").i;
            var additionalDataIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "additionalBinaryDataProperties").i;
            var constructorArguments = constructorParameters
                .Select(p => p.DefaultValue ?? Default)
                .ToArray();
            constructorArguments[propertiesIndex] = Default;
            constructorArguments[additionalDataIndex] = Snippet.PositionalReference(new ParameterProvider("serializedAdditionalRawData", $"", constructorParameters[additionalDataIndex].Type), Null);
            var method = new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, constructorArguments)), modelFactory);
            modelFactory.Update(methods: [method]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var updatedMethod = modelFactory.Methods.Single();
            var statement = updatedMethod.BodyStatements!.Single() as ExpressionStatement;
            var keywordExpression = statement!.Expression as KeywordExpression;
            var newInstance = keywordExpression!.Expression as NewInstanceExpression;
            Assert.That(newInstance!.Parameters[propertiesIndex].ToDisplayString(), Is.EqualTo("default"));
            Assert.That(newInstance.Parameters[additionalDataIndex].ToDisplayString(), Does.Contain("serializedAdditionalRawData"));
        }

        [Test]
        public void TestBackwardCompatNewInstanceUsesCombinedNestedParameterNameBeforeResourceName()
        {
            var policySettingsProperty = InputFactory.Property("policySettings", InputPrimitiveType.String, serializedName: "policySettings");
            var rulesProperty = InputFactory.Property("rules", InputFactory.Array(InputPrimitiveType.String), serializedName: "rules");
            var ruleListModel = InputFactory.Model(
                "TestRuleList",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [rulesProperty]);
            var rulesListProperty = InputFactory.Property("rulesList", ruleListModel, serializedName: "customRules");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [policySettingsProperty, rulesListProperty]);
            var skuNameProperty = InputFactory.Property("name", InputPrimitiveType.String, serializedName: "name");
            var skuModel = InputFactory.Model(
                "TestSku",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [skuNameProperty]);
            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            var eTagProperty = InputFactory.Property("eTag", InputPrimitiveType.String, serializedName: "etag");
            var skuProperty = InputFactory.Property("sku", skuModel, isRequired: false, serializedName: "sku");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty, eTagProperty, skuProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel, ruleListModel, skuModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var propertiesProvider = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            var ruleListProvider = plugin.Object.TypeFactory.CreateModel(ruleListModel)!;
            var skuProvider = plugin.Object.TypeFactory.CreateModel(skuModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var policySettingsParam = propertiesProvider.FullConstructor.Signature.Parameters.Single(p => p.Name == "policySettings");
            var rulesParam = ruleListProvider.FullConstructor.Signature.Parameters.Single(p => p.Name == "rules");
            var eTagParam = parentProvider.FullConstructor.Signature.Parameters.Single(p => string.Equals(p.Name, "eTag", StringComparison.OrdinalIgnoreCase));
            var skuNameParam = skuProvider.FullConstructor.Signature.Parameters.Single(p => p.Name == "name");
            var oldResourceNameParam = new ParameterProvider("name", $"", typeof(string));
            var oldPolicySettingsParam = new ParameterProvider("policySettings", $"", policySettingsParam.Type);
            var oldRulesParam = new ParameterProvider("rules", $"", rulesParam.Type.InputType);
            var oldETagParam = new ParameterProvider("etag", $"", eTagParam.Type);
            var oldSkuNameParam = new ParameterProvider("skuName", $"", skuNameParam.Type);
            var oldSignature = new MethodSignature(
                "TestResource",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldResourceNameParam, oldETagParam, oldSkuNameParam, oldPolicySettingsParam, oldRulesParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);

            var constructorParameters = parentProvider.FullConstructor.Signature.Parameters;
            var propertiesIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "properties").i;
            var eTagIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => string.Equals(p.Name, "eTag", StringComparison.OrdinalIgnoreCase)).i;
            var skuIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "sku").i;
            var constructorArguments = constructorParameters
                .Select(p => p.Name is "properties" or "sku" || string.Equals(p.Name, "eTag", StringComparison.OrdinalIgnoreCase) ? Default : p.DefaultValue ?? Default)
                .ToArray();
            var method = new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, constructorArguments)), modelFactory);
            modelFactory.Update(methods: [method]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var updatedMethod = modelFactory.Methods.Single();
            var statement = updatedMethod.BodyStatements!.Single() as ExpressionStatement;
            var keywordExpression = statement!.Expression as KeywordExpression;
            var newInstance = keywordExpression!.Expression as NewInstanceExpression;
            var propertiesArgument = newInstance!.Parameters[propertiesIndex].ToDisplayString();
            var eTagArgument = newInstance.Parameters[eTagIndex].ToDisplayString();
            var skuArgument = newInstance.Parameters[skuIndex].ToDisplayString();
            Assert.That(propertiesArgument, Does.Contain("policySettings"));
            Assert.That(propertiesArgument, Does.Contain("rules"));
            Assert.That(propertiesArgument, Does.Contain("ToList"));
            Assert.That(eTagArgument, Is.EqualTo("etag"));
            Assert.That(skuArgument, Does.Contain("skuName"));
            Assert.That(skuArgument, Does.Not.Contain("new TestSku(name"));
        }

        [Test]
        public void TestWriterFixesSynthesizedLastContractBackwardCompatNewInstance()
        {
            var provisioningStateProperty = InputFactory.Property("provisioningState", InputPrimitiveType.String, serializedName: "provisioningState");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [provisioningStateProperty]);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);

            // This test exercises the writer's synthesized overload repair, not
            // the factory already flattened during upstream property construction.
            // Keep the wire input until that writer seam is reached.
            plugin.Object.InputLibrary.SafeFlattenDisabledModels.Add(propertiesModel);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var previousSignature = new MethodSignature(
                "TestResource",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [new ParameterProvider("testProvisioningState", $"", typeof(string))]);

            var lastContractView = new TestTypeView(modelFactory.Name);
            lastContractView.MethodsToBuild = [new MethodProvider(previousSignature, MethodBodyStatement.Empty, lastContractView)];
            ModelTestHelper.SetLastContractView(modelFactory, lastContractView);

            ProcessTypeForBackCompatibility(modelFactory);

            var rendered = plugin.Object.GetWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain("testProvisioningState is null) ? default : new global::Samples.Models.TestProperties(testProvisioningState"));
            Assert.That(rendered, Does.Not.Contain("return new global::Samples.Models.TestResource(\r\n                default"));
        }

        [Test]
        public void TestBackwardCompatDirectListArgumentIsNullCoalesced()
        {
            var requiredFeaturesProperty = InputFactory.Property("requiredFeatures", InputFactory.Array(InputPrimitiveType.String), serializedName: "requiredFeatures");
            var parentModel = InputFactory.Model(
                "TestResourceWithList",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [requiredFeaturesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var requiredFeaturesConstructorParam = parentProvider.FullConstructor.Signature.Parameters.Single(p => p.Name == "requiredFeatures");
            var oldRequiredFeaturesParam = new ParameterProvider("requiredFeatures", $"", requiredFeaturesConstructorParam.Type.InputType);
            var oldSignature = new MethodSignature(
                "TestResourceWithList",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldRequiredFeaturesParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);

            var constructorParameters = parentProvider.FullConstructor.Signature.Parameters;
            var requiredFeaturesIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "requiredFeatures").i;
            var method = new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, constructorParameters.Select(p => p.DefaultValue ?? Default).ToArray())), modelFactory);
            modelFactory.Update(methods: [method]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var updatedMethod = modelFactory.Methods.Single();
            var statement = updatedMethod.BodyStatements!.Single() as ExpressionStatement;
            var keywordExpression = statement!.Expression as KeywordExpression;
            var newInstance = keywordExpression!.Expression as NewInstanceExpression;
            var requiredFeaturesArgument = newInstance!.Parameters[requiredFeaturesIndex].ToDisplayString();
            Assert.That(requiredFeaturesArgument, Does.Contain("requiredFeatures ??"));
            Assert.That(requiredFeaturesArgument, Does.Contain("ChangeTrackingList<string>"));
            Assert.That(requiredFeaturesArgument, Does.Contain("ToList()"));
        }

        [Test]
        public void TestBackwardCompatNestedArgumentUsesContextualNameBeforeResourceName()
        {
            var stepNameProperty = InputFactory.Property("name", InputPrimitiveType.String, serializedName: "name");
            var stepDescriptionProperty = InputFactory.Property("description", InputPrimitiveType.String, serializedName: "description");
            var stepModel = InputFactory.Model(
                "TestStep",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [stepNameProperty, stepDescriptionProperty]);
            var progressProperty = InputFactory.Property("progress", stepModel, isRequired: false, serializedName: "progress");
            var propertiesModel = InputFactory.Model(
                "TestUpdateRunProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [progressProperty]);
            var resourceNameProperty = InputFactory.Property("name", InputPrimitiveType.String, serializedName: "name");
            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            var parentModel = InputFactory.Model(
                "TestUpdateRunData",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [resourceNameProperty, propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel, stepModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(stepModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var oldResourceNameParam = new ParameterProvider("name", $"", typeof(string));
            var oldStepNameParam = new ParameterProvider("namePropertiesProgressName", $"", typeof(string));
            var oldDescriptionParam = new ParameterProvider("description", $"", typeof(string));
            var oldSignature = new MethodSignature(
                "TestUpdateRunData",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldResourceNameParam, oldStepNameParam, oldDescriptionParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);

            var constructorParameters = parentProvider.FullConstructor.Signature.Parameters;
            var propertiesIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "properties").i;
            var constructorArguments = constructorParameters
                .Select(p => p.Name == "properties" ? Default : p.DefaultValue ?? Default)
                .ToArray();
            var method = new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, constructorArguments)), modelFactory);
            modelFactory.Update(methods: [method]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var updatedMethod = modelFactory.Methods.Single();
            var statement = updatedMethod.BodyStatements!.Single() as ExpressionStatement;
            var keywordExpression = statement!.Expression as KeywordExpression;
            var newInstance = keywordExpression!.Expression as NewInstanceExpression;
            var propertiesArgument = newInstance!.Parameters[propertiesIndex].ToDisplayString();
            Assert.That(propertiesArgument, Does.Contain("namePropertiesProgressName"));
            Assert.That(propertiesArgument, Does.Contain("description"));
            Assert.That(propertiesArgument, Does.Not.Match(@"new\s+[\w\.:]*TestStep\s*\(\s*name\s*,"));
        }

        [Test]
        public void TestBackwardCompatNestedArgumentDoesNotUseResourceIdForNestedId()
        {
            var profileIdProperty = InputFactory.Property("id", InputPrimitiveType.String, serializedName: "id");
            var profileModel = InputFactory.Model(
                "TestProfileReference",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [profileIdProperty]);
            var provisioningStateProperty = InputFactory.Property("provisioningState", InputPrimitiveType.String, serializedName: "provisioningState");
            var profileProperty = InputFactory.Property("containerGroupProfile", profileModel, isRequired: false, serializedName: "containerGroupProfile");
            var propertiesModel = InputFactory.Model(
                "TestContainerProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [provisioningStateProperty, profileProperty]);
            var resourceIdProperty = InputFactory.Property("id", InputPrimitiveType.String, serializedName: "id");
            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            var parentModel = InputFactory.Model(
                "TestContainerGroupData",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [resourceIdProperty, propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel, profileModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(propertiesModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(profileModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var oldResourceIdParam = new ParameterProvider("id", $"", typeof(string));
            var oldProvisioningStateParam = new ParameterProvider("provisioningState", $"", typeof(string));
            var oldSignature = new MethodSignature(
                "TestContainerGroupData",
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                parentProvider.Type,
                null,
                [oldResourceIdParam, oldProvisioningStateParam],
                Attributes: [new AttributeStatement(typeof(EditorBrowsableAttribute), Snippet.FrameworkEnumValue(EditorBrowsableState.Never))]);

            var constructorParameters = parentProvider.FullConstructor.Signature.Parameters;
            var propertiesIndex = constructorParameters.Select((p, i) => (p.Name, i)).Single(p => p.Name == "properties").i;
            var constructorArguments = constructorParameters
                .Select(p => p.Name == "properties" ? Default : p.DefaultValue ?? Default)
                .ToArray();
            var method = new MethodProvider(oldSignature, Return(New.Instance(parentProvider.Type, constructorArguments)), modelFactory);
            modelFactory.Update(methods: [method]);

            ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(modelFactory.Methods);

            var updatedMethod = modelFactory.Methods.Single();
            var statement = updatedMethod.BodyStatements!.Single() as ExpressionStatement;
            var keywordExpression = statement!.Expression as KeywordExpression;
            var newInstance = keywordExpression!.Expression as NewInstanceExpression;
            var propertiesArgument = newInstance!.Parameters[propertiesIndex].ToDisplayString();
            Assert.That(propertiesArgument, Does.Contain("provisioningState"));
            Assert.That(propertiesArgument, Does.Not.Match(@"new\s+[\w\.:]*TestProfileReference\s*\(\s*id\s*,"));
        }

        [Test]
        public void TestBackwardCompatDictionaryArgumentUsesConcreteDictionaryForInterfaceMismatch()
        {
            ManagementMockHelpers.LoadMockPlugin();

            var oldIconFileUrisParam = new ParameterProvider("iconFileUris", $"", typeof(IDictionary<string, string>));
            var expectedType = new CSharpType(typeof(IReadOnlyDictionary<string, string>));
            var buildParameterArgument = typeof(ModelFactoryBackwardCompatHelper).GetMethod(
                "BuildParameterArgument",
                BindingFlags.NonPublic | BindingFlags.Static)!;

            var argument = (ValueExpression)buildParameterArgument.Invoke(null, [oldIconFileUrisParam, expectedType])!;

            Assert.That(argument.ToDisplayString(), Does.Contain("new global::Samples.ChangeTrackingDictionary<string, string>((iconFileUris ?? new global::Samples.ChangeTrackingDictionary<string, string>()))"));
        }

        private static void AssertArgIsParameter(ValueExpression arg, string expectedName, string context)
        {
            string? actualName = arg is VariableExpression v ? v.Declaration.RequestedName : null;
            Assert.That(actualName, Is.EqualTo(expectedName), $"Expected parameter '{expectedName}' at {context}, but got '{actualName ?? arg.GetType().Name}'");
        }

        private static void ProcessTypeForBackCompatibility(TypeProvider typeProvider)
        {
            typeof(TypeProvider).GetMethod(
                    "ProcessTypeForBackCompatibility",
                    BindingFlags.NonPublic | BindingFlags.Instance)!
                .Invoke(typeProvider, null);
        }

        private static TestTypeView CreateStrategyStagesView(string name)
        {
            var view = new TestTypeView(name);
            view.PropertiesToBuild =
            [
                new PropertyProvider(
                    null,
                    MethodSignatureModifiers.Public,
                    typeof(IList<string>),
                    "StrategyStages",
                    new AutoPropertyBody(true),
                    view)
            ];
            return view;
        }

        private class TestTypeView : TypeProvider
        {
            private readonly string _name;

            public TestTypeView(string name)
            {
                _name = name;
            }

            public MethodProvider[] MethodsToBuild { get; set; } = [];
            public PropertyProvider[] PropertiesToBuild { get; set; } = [];

            protected override string BuildName() => _name;

            protected override string BuildRelativeFilePath() => $"{Name}.cs";

            protected override MethodProvider[] BuildMethods() => MethodsToBuild;

            protected override PropertyProvider[] BuildProperties() => PropertiesToBuild;
        }

        private static void ApplyFlattenDecorator(InputModelProperty property)
        {
            // Model TCGC's resolved output, not raw decorator metadata.
            var flattenProperty = typeof(InputModelProperty).GetProperty(
                nameof(InputModelProperty.Flatten),
                BindingFlags.Public | BindingFlags.Instance);
            Assert.That(flattenProperty, Is.Not.Null, "Could not find InputModelProperty.Flatten property");
            flattenProperty!.SetValue(property, true);
        }

        [Test]
        public void TestPropertyFlattenSkipsDynamicPatchProperty()
        {
            var valueProperty = InputFactory.Property("value", InputPrimitiveType.String, isRequired: true, serializedName: "value");
            var propertiesModel = InputFactory.Model(
                "TestProperties",
                properties: [valueProperty],
                isDynamicModel: true);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: true, serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);
            var parentModel = InputFactory.Model(
                "TestResource",
                properties: [propertiesProperty],
                isDynamicModel: true);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;

            RunVisitors(parentProvider);

            Assert.That(parentProvider.Properties.Count(p => p.Name == "Patch"), Is.EqualTo(1));
            Assert.That(parentProvider.Properties.Any(p => p.Name == "Value"), Is.True);
        }

        [Test]
        public void TestSafeFlattenIgnoresDynamicPatchProperty()
        {
            var valueProperty = InputFactory.Property("value", InputPrimitiveType.String, isRequired: true, serializedName: "value");
            var wrapperModel = InputFactory.Model(
                "WrapperModel",
                properties: [valueProperty],
                isDynamicModel: true);
            var wrapperProperty = InputFactory.Property("wrapper", wrapperModel, isRequired: true, serializedName: "wrapper");
            var parentModel = InputFactory.Model(
                "ParentModel",
                properties: [wrapperProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, wrapperModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;

            RunVisitors(parentProvider);

            AssertSafeFlattenApplied(parentProvider, "dynamic Patch property");
            Assert.That(wrapperModel.IsDynamicModel, Is.True);
            var innerProvider = plugin.Object.TypeFactory.CreateModel(wrapperModel)!;
            Assert.That(innerProvider.CanonicalView.Properties.Count(p => p.Name == "Patch"), Is.EqualTo(1));
            Assert.That(parentProvider.Properties.Single(p => p.Name == "Wrapper").Modifiers,
                Is.EqualTo(MethodSignatureModifiers.Internal));
            var generated = new TypeProviderWriter(parentProvider).Write().Content;
            Assert.That(generated, Does.Not.Contain("System.ClientModel.Primitives.JsonPatch"));
            TestContext.WriteLine(generated);
            AssertGeneratedRuntime(plugin.Object, "SafeDynamicRuntime");
        }

        [Test]
        public void TestSafeFlattenCountsCustomizedReplacementProperty()
        {
            var nameProperty = InputFactory.Property("name", InputPrimitiveType.String, isRequired: true, serializedName: "name");
            var tierProperty = InputFactory.Property("tier", InputPrimitiveType.String, isRequired: false, serializedName: "tier");
            var skuModel = InputFactory.Model(
                "TestSku",
                properties: [nameProperty, tierProperty]);
            var skuProperty = InputFactory.Property("sku", skuModel, isRequired: false, serializedName: "sku");
            var parentModel = InputFactory.Model(
                "ParentModel",
                properties: [skuProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, skuModel]);
            var skuProvider = plugin.Object.TypeFactory.CreateModel(skuModel)!;
            var customCodeView = new TestTypeView(skuProvider.Name)
            {
                PropertiesToBuild =
                [
                    new PropertyProvider(
                        null,
                        MethodSignatureModifiers.Public,
                        typeof(string),
                        "Name",
                        new AutoPropertyBody(true),
                        skuProvider)
                ]
            };
            ManagementMockHelpers.SetCustomCodeView(skuProvider, customCodeView);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;

            RunVisitors(parentProvider);

            var resultingSkuProperty = parentProvider.Properties.Single(p => p.Name == "Sku");
            Assert.That(
                resultingSkuProperty.Modifiers.HasFlag(MethodSignatureModifiers.Public),
                Is.True,
                "A model with generated Tier and customized Name properties must not be treated as a single-property wrapper.");
            Assert.That(parentProvider.Properties.Any(p => p.Name == "SkuTier"), Is.False);
        }

        [TestCase(MethodSignatureModifiers.Public, false)]
        [TestCase(MethodSignatureModifiers.Internal, false)]
        [TestCase(MethodSignatureModifiers.Private, false)]
        [TestCase(MethodSignatureModifiers.Public, true)]
        [TestCase(MethodSignatureModifiers.Internal, true)]
        [TestCase(MethodSignatureModifiers.Private, true)]
        public void TestSafeFlattenCountsIndependentCustomPropertyWithoutWireInfo(MethodSignatureModifiers modifiers, bool nested)
        {
            var leafModel = InputFactory.Model("LeafModel", properties:
                [InputFactory.Property("leaf", InputPrimitiveType.String, isRequired: true, serializedName: "leaf")]);
            var valueProperty = InputFactory.Property("value", InputPrimitiveType.String, isRequired: true, serializedName: "value");
            if (nested)
            {
                valueProperty = InputFactory.Property("value", leafModel, isRequired: true, serializedName: "value");
            }
            var wrapperModel = InputFactory.Model(
                "WrapperModel",
                properties: [valueProperty]);
            var wrapperProperty = InputFactory.Property("wrapper", wrapperModel, isRequired: true, serializedName: "wrapper");
            var parentModel = InputFactory.Model(
                "ParentModel",
                properties: [wrapperProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, wrapperModel, leafModel]);
            var wrapperProvider = plugin.Object.TypeFactory.CreateModel(wrapperModel)!;
            var customCodeView = new TestTypeView(wrapperProvider.Name)
            {
                PropertiesToBuild =
                [
                    new PropertyProvider(
                        null,
                        modifiers,
                        typeof(string),
                        "DisplayName",
                        new AutoPropertyBody(true),
                        wrapperProvider)
                ]
            };
            ManagementMockHelpers.SetCustomCodeView(wrapperProvider, customCodeView);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;

            RunVisitors(parentProvider);

            var resultingWrapperProperty = parentProvider.Properties.Single(p => p.Name == "Wrapper");
            Assert.That(
                resultingWrapperProperty.Modifiers.HasFlag(MethodSignatureModifiers.Public),
                Is.True,
                "A custom property without wire metadata must contribute to the effective property count regardless of visibility.");
            Assert.That(parentProvider.Properties.Any(p => p.Name == "WrapperValue"), Is.False);
            Assert.That(parentProvider.Properties.OfType<UpstreamFlattenedPropertyProvider>(), Is.Empty,
                "Independent custom properties must block outer safe flatten even when the inner wrapper was already flattened.");
        }

        [TestCase("private", false)]
        [TestCase("private", true)]
        [TestCase("internal", false)]
        [TestCase("internal", true)]
        [TestCase("", false)]
        [TestCase("private protected", false)]
        [TestCase("public", false)]
        [TestCase("public", true)]
        [TestCase("protected", false)]
        [TestCase("protected internal", false)]
        public void TestSafeFlattenWithStaticCustomizedProperty(string visibility, bool nested)
        {
            var leafModel = InputFactory.Model("LeafModel", properties:
                [InputFactory.Property("leaf", InputPrimitiveType.String, isRequired: true, serializedName: "leaf")]);
            InputType valueType = nested ? leafModel : InputPrimitiveType.String;
            var wrapperModel = InputFactory.Model("WrapperModel", properties:
                [InputFactory.Property("value", valueType, isRequired: true, serializedName: "value")]);
            var parentModel = InputFactory.Model("ParentModel", properties:
                [InputFactory.Property("wrapper", wrapperModel, isRequired: true, serializedName: "wrapper")]);
            var customization = $$"""
                namespace Samples.Models
                {
                    public partial class WrapperModel
                    {
                        {{visibility}} static string Helper => "default";
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, wrapperModel, leafModel],
                customizationSources: [customization]);
            var wrapperProvider = plugin.Object.TypeFactory.CreateModel(wrapperModel)!;
            var helper = wrapperProvider.CustomCodeView?.Properties.SingleOrDefault(p => p.Name == "Helper");
            Assert.That(helper, Is.Not.Null);
            Assert.That(helper!.Modifiers.HasFlag(MethodSignatureModifiers.Static), Is.True);
            Assert.That(helper.WireInfo, Is.Null);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            // Projection is automatic upstream; do not invoke the retired flatten visitor
            // or require its provider/map. Keep the original behavior assertions and cases.
            AssertSafeFlattenApplied(parentProvider, $"{visibility} static property");
            var flattened = parentProvider.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single();
            Assert.That(flattened.Name, Is.EqualTo(nested ? "WrapperValueLeaf" : "WrapperValue"));
            var original = flattened.Path.Last();
            Assert.That(original.Modifiers.HasFlag(MethodSignatureModifiers.Static), Is.False);
            Assert.That(original.WireInfo?.SerializedName, Is.EqualTo(nested ? "leaf" : "value"));
            Assert.That(flattened.Path.First().Name, Is.EqualTo("Wrapper"));
            Assert.That(flattened.Path.Count, Is.EqualTo(nested ? 3 : 2));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TestFlattenSkipsStaticPropertyWithWireInfo(bool explicitFlatten)
        {
            var wrapperModel = InputFactory.Model("WrapperModel", properties:
                [
                    InputFactory.Property("value", InputPrimitiveType.String, isRequired: true, serializedName: "value"),
                    InputFactory.Property("helper", InputPrimitiveType.String, isRequired: true, serializedName: "helper")
                ]);
            var wrapperProperty = InputFactory.Property("wrapper", wrapperModel, isRequired: true, serializedName: "wrapper");
            if (explicitFlatten)
            {
                ApplyFlattenDecorator(wrapperProperty);
            }
            var parentModel = InputFactory.Model("ParentModel", properties: [wrapperProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [parentModel, wrapperModel],
                configurationJson: """{"library-name":"Samples"}""");
            var wrapperProvider = plugin.Object.TypeFactory.CreateModel(wrapperModel)!;
            var helper = wrapperProvider.Properties.Single(p => p.Name == "Helper");
            Assert.That(helper.WireInfo, Is.Not.Null);
            helper.Update(modifiers: helper.Modifiers | MethodSignatureModifiers.Static);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            RunVisitors(parentProvider);

            AssertSafeFlattenApplied(parentProvider, explicitFlatten ? "explicit flatten" : "safe flatten");
            var flattened = parentProvider.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single();
            Assert.That(flattened.Name, Is.EqualTo(explicitFlatten ? "Value" : "WrapperValue"));
            Assert.That(flattened.Path.Last().Name, Is.EqualTo("Value"));
            Assert.That(flattened.Path.Last().WireInfo?.SerializedName, Is.EqualTo("value"));
            Assert.That(wrapperProvider.CanonicalView.Properties.Single(p => p.Name == "Helper"), Is.SameAs(helper));
            Assert.That(helper.Modifiers, Is.EqualTo(MethodSignatureModifiers.Internal));
            Assert.That(wrapperProvider.FullConstructor.Signature.Parameters.Any(p => p.Property == helper), Is.True);
            AssertGeneratedRuntime(plugin.Object, "StaticWireRuntime");
        }

        [Test]
        public void TestSafeFlattenWithStaticExplicitInterfaceProperty()
        {
            var wrapperModel = InputFactory.Model("WrapperModel", properties:
                [InputFactory.Property("value", InputPrimitiveType.String, isRequired: true, serializedName: "value")]);
            var parentModel = InputFactory.Model("ParentModel", properties:
                [InputFactory.Property("wrapper", wrapperModel, isRequired: true, serializedName: "wrapper")]);
            var customization = """
                namespace Samples.Models
                {
                    public interface IStaticHelper
                    {
                        static abstract string Helper { get; }
                    }

                    public partial class WrapperModel : IStaticHelper
                    {
                        static string IStaticHelper.Helper => "default";
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, wrapperModel],
                customizationSources: [customization]);
            var wrapperProvider = plugin.Object.TypeFactory.CreateModel(wrapperModel)!;
            var customProperties = wrapperProvider.CustomCodeView?.Properties ?? [];
            var helper = customProperties.SingleOrDefault(p =>
                p.Name.EndsWith("IStaticHelper.Helper", StringComparison.Ordinal));
            Assert.That(helper, Is.Not.Null,
                $"Customization properties: {string.Join(", ", customProperties.Select(p => $"{p.Name} ({p.Modifiers})"))}");
            Assert.That(helper!.Modifiers.HasFlag(MethodSignatureModifiers.Static), Is.True);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            AssertSafeFlattenApplied(parentProvider, "static explicit interface property");
            var projected = parentProvider.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single();
            Assert.That(projected.Name, Is.EqualTo("WrapperValue"));
            Assert.That(projected.Path.Select(p => p.Name), Is.EqualTo(new[] { "Wrapper", "Value" }));
            Assert.That(projected.Path.Last().WireInfo!.SerializedName, Is.EqualTo("value"));
            AssertGeneratedRuntime(plugin.Object, "StaticInterfaceRuntime", customization);
        }

        private static void RunVisitors(ModelProvider model)
        {
            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null);

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [model]);
            }
        }

        /// <summary>
        /// Verifies that when all flattened sub-properties are optional (non-required),
        /// the public constructor is kept as a parameterless constructor instead of being removed.
        /// This is the regression scenario: a model with a "properties" bag where every
        /// sub-property is optional should still have a public parameterless constructor
        /// so users can create the object and populate optional properties via setters.
        /// </summary>
        [Test]
        public void TestFlattenKeepsPublicConstructorWhenAllPropertiesAreOptional()
        {
            // Create a nested "properties" model with only optional sub-properties.
            var optionalProp1 = InputFactory.Property("displayName", InputPrimitiveType.String, isRequired: false, serializedName: "displayName");
            var optionalProp2 = InputFactory.Property("description", InputPrimitiveType.String, isRequired: false, serializedName: "description");
            var propertiesModel = InputFactory.Model(
                "TestOptionalProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [optionalProp1, optionalProp2]);

            // Create a required "properties" property with @flattenProperty decorator.
            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: true, serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);

            // Create the parent model with Input+Output usage so it gets a public constructor.
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);

            // Create the model provider.
            var model = plugin.Object.TypeFactory.CreateModel(parentModel);
            Assert.That(model, Is.Not.Null);

            // Verify precondition: before visitors run, there IS a public constructor.
            Assert.That(
                model!.Constructors.Any(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)),
                Is.True,
                "Precondition: model should have a public constructor before visitors run");

            // Run the VisitType visitors (which triggers FlattenPropertyVisitor).
            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null, "Could not find LibraryVisitor.VisitTypeCore method");

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [model]);
            }

            // After visitors run, the public constructor should still exist (parameterless).
            var publicCtor = model.Constructors.SingleOrDefault(
                c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public));
            Assert.That(publicCtor, Is.Not.Null, "Public constructor should be kept (as parameterless) when all flattened properties are optional");
            Assert.That(publicCtor!.Signature.Parameters.Count, Is.EqualTo(0),
                "Public constructor should be parameterless since all flattened properties are optional");

            // The serialization type should NOT have an internal parameterless constructor
            // (it would conflict with the public one in the partial class, causing CS0111).
            foreach (var serializationType in model!.SerializationProviders)
            {
                var serializationParameterlessCtor = serializationType.Constructors
                    .SingleOrDefault(c => !c.Signature.Parameters.Any());
                Assert.That(serializationParameterlessCtor, Is.Null,
                    "Serialization type should not have a parameterless constructor when the model already has one");
            }
        }

        /// <summary>
        /// Verifies that when flattened sub-properties contain a mix of required and optional,
        /// only the required ones appear as constructor parameters.
        /// </summary>
        [Test]
        public void TestFlattenConstructorIncludesOnlyRequiredProperties()
        {
            // Create a nested "properties" model with one required and one optional property.
            var requiredProp = InputFactory.Property("name", InputPrimitiveType.String, isRequired: true, serializedName: "name");
            var optionalProp = InputFactory.Property("description", InputPrimitiveType.String, isRequired: false, serializedName: "description");
            var propertiesModel = InputFactory.Model(
                "TestMixedProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [requiredProp, optionalProp]);

            // Create a required "properties" property with @flattenProperty decorator.
            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: true, serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);

            // Create the parent model.
            var parentModel = InputFactory.Model(
                "TestResourceMixed",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);

            var model = plugin.Object.TypeFactory.CreateModel(parentModel);
            Assert.That(model, Is.Not.Null);

            // Run the VisitType visitors.
            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null);

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [model]);
            }

            // The public constructor should exist with only the required property as parameter.
            var publicCtorMixed = model!.Constructors.SingleOrDefault(
                c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public));
            Assert.That(publicCtorMixed, Is.Not.Null, "Public constructor should exist");
            Assert.That(publicCtorMixed!.Signature.Parameters, Has.Count.EqualTo(1),
                "Public constructor should have exactly 1 parameter (the required property)");
            Assert.That(publicCtorMixed.Signature.Parameters[0].Name, Is.EqualTo("name"),
                "The constructor parameter should be the required 'name' property");
        }

        /// <summary>
        /// Verifies that a discriminator base model with a single non-discriminator public property
        /// is NOT safe-flattened. Previously, since the discriminator property is internal and not
        /// counted in publicPropertyCount, the model appeared to have only one public property,
        /// triggering safe-flatten and making the discriminator base type internal — breaking the
        /// polymorphic hierarchy.
        /// </summary>
        [Test]
        public void TestSafeFlattenSkipsDiscriminatorBaseModel()
        {
            // Create a discriminator base model with one discriminator property and one regular property.
            // The discriminator property will be internal, so publicPropertyCount == 1.
            var discriminatorProperty = InputFactory.Property("kind", InputPrimitiveType.String, isRequired: true, isDiscriminator: true, serializedName: "kind");
            var regularProperty = InputFactory.Property("retentionDays", InputPrimitiveType.Int32, isRequired: false, serializedName: "retentionDays");

            var derivedModel = InputFactory.Model(
                "PeriodicBackupPolicy",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("intervalInHours", InputPrimitiveType.Int32, isRequired: true, serializedName: "intervalInHours")],
                discriminatedKind: "Periodic");

            var discriminatorBaseModel = InputFactory.Model(
                "BackupPolicy",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [discriminatorProperty, regularProperty],
                derivedModels: [derivedModel],
                discriminatedModels: new Dictionary<string, InputModelType> { { "Periodic", derivedModel } });

            // Create a parent model that has a property of the discriminator base type.
            var backupPolicyProperty = InputFactory.Property("backupPolicy", discriminatorBaseModel, isRequired: false, serializedName: "backupPolicy");
            var parentModel = InputFactory.Model(
                "DatabaseAccount",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [backupPolicyProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, discriminatorBaseModel, derivedModel]);

            // Create model providers.
            var parentModelProvider = plugin.Object.TypeFactory.CreateModel(parentModel);
            Assert.That(parentModelProvider, Is.Not.Null);

            var discriminatorModelProvider = plugin.Object.TypeFactory.CreateModel(discriminatorBaseModel);
            Assert.That(discriminatorModelProvider, Is.Not.Null);

            // Run all visitors on the parent model.
            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null, "Could not find LibraryVisitor.VisitTypeCore method");

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [parentModelProvider]);
            }

            // The backupPolicy property should NOT have been flattened — it should remain public.
            var backupPolicyProp = parentModelProvider!.Properties.FirstOrDefault(p => p.Name == "BackupPolicy");
            Assert.That(backupPolicyProp, Is.Not.Null, "BackupPolicy property should still exist on the parent model");
            Assert.That(
                backupPolicyProp!.Modifiers.HasFlag(MethodSignatureModifiers.Public),
                Is.True,
                "BackupPolicy property should remain public (not flattened to internal)");
        }

        /// <summary>
        /// Verifies that properties marked [Obsolete] on a child model's custom code (partial class)
        /// are skipped during property flattening. Only non-obsolete public properties should be
        /// flattened onto the parent model, avoiding CS0618 warnings.
        /// </summary>
        [Test]
        public void TestFlattenSkipsObsoletePropertiesFromCustomCode()
        {
            // Create a child model "Step" with one normal property.
            var startTimeUtcProp = InputFactory.Property("startTimeUtc", InputPrimitiveType.PlainDate, isRequired: false, serializedName: "startTimeUtc");
            var stepModel = InputFactory.Model(
                "Step",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [startTimeUtcProp]);

            // Create a "properties" property on the parent model referencing the Step model,
            // then apply the @flattenProperty decorator to it.
            var progressProperty = InputFactory.Property("progress", stepModel, isRequired: false, serializedName: "progress");
            ApplyFlattenDecorator(progressProperty);

            // Create the parent model.
            var parentModel = InputFactory.Model(
                "MyProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [progressProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, stepModel]);

            // Create the model providers.
            var parentModelProvider = plugin.Object.TypeFactory.CreateModel(parentModel);
            Assert.That(parentModelProvider, Is.Not.Null);

            var stepModelProvider = plugin.Object.TypeFactory.CreateModel(stepModel);
            Assert.That(stepModelProvider, Is.Not.Null);

            // Set up a custom code view on the Step model that has an [Obsolete] property.
            var customCodeView = new ObsoletePropertyCustomCodeView(stepModelProvider!);
            ManagementMockHelpers.SetCustomCodeView(stepModelProvider!, customCodeView);

            // Run all visitors on the parent model.
            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null, "Could not find LibraryVisitor.VisitTypeCore method");

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [parentModelProvider]);
            }

            // After flattening, the parent model should have:
            // 1. The original "Progress" property (now internal)
            // 2. A flattened "StartTimeUtc" property (from the non-obsolete property)
            // It should NOT have a flattened "OldPropertyName" (the obsolete property from custom code).

            var flattenedStartTimeUtc = parentModelProvider!.Properties.FirstOrDefault(p => p.Name == "StartTimeUtc");
            Assert.That(flattenedStartTimeUtc, Is.Not.Null, "Non-obsolete property 'StartTimeUtc' should be flattened onto the parent model");

            var flattenedObsolete = parentModelProvider.Properties.FirstOrDefault(p => p.Name == "OldPropertyName");
            Assert.That(flattenedObsolete, Is.Null, "Obsolete property 'OldPropertyName' should NOT be flattened onto the parent model");
        }

        /// <summary>
        /// Verifies that when the child model has multiple normal properties and an [Obsolete]
        /// property from custom code, all non-obsolete properties are flattened via PropertyFlatten
        /// while the obsolete one is skipped. This exercises the PropertyFlatten iteration loop
        /// (as opposed to SafeFlatten which handles the single-property case).
        /// </summary>
        [Test]
        public void TestPropertyFlattenSkipsObsoleteWithMultipleProperties()
        {
            // Create a child model "Step" with two normal properties.
            var startTimeUtcProp = InputFactory.Property("startTimeUtc", InputPrimitiveType.PlainDate, isRequired: false, serializedName: "startTimeUtc");
            var endTimeUtcProp = InputFactory.Property("endTimeUtc", InputPrimitiveType.PlainDate, isRequired: false, serializedName: "endTimeUtc");
            var stepModel = InputFactory.Model(
                "Step",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [startTimeUtcProp, endTimeUtcProp]);

            // Create a "properties" property on the parent model referencing the Step model,
            // then apply the @flattenProperty decorator to it.
            var progressProperty = InputFactory.Property("progress", stepModel, isRequired: false, serializedName: "progress");
            ApplyFlattenDecorator(progressProperty);

            // Create the parent model.
            var parentModel = InputFactory.Model(
                "MyProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [progressProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, stepModel]);

            // Create the model providers.
            var parentModelProvider = plugin.Object.TypeFactory.CreateModel(parentModel);
            Assert.That(parentModelProvider, Is.Not.Null);

            var stepModelProvider = plugin.Object.TypeFactory.CreateModel(stepModel);
            Assert.That(stepModelProvider, Is.Not.Null);

            // Set up a custom code view on the Step model that has an [Obsolete] property.
            var customCodeView = new ObsoletePropertyCustomCodeView(stepModelProvider!);
            ManagementMockHelpers.SetCustomCodeView(stepModelProvider!, customCodeView);

            // Run all visitors on the parent model.
            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null, "Could not find LibraryVisitor.VisitTypeCore method");

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [parentModelProvider]);
            }

            // After property flattening, the parent model should have:
            // 1. The original "Progress" property (now internal)
            // 2. Flattened "StartTimeUtc" and "EndTimeUtc" properties (non-obsolete)
            // It should NOT have a flattened "OldPropertyName" (the obsolete property from custom code).

            var flattenedStartTimeUtc = parentModelProvider!.Properties.FirstOrDefault(p => p.Name == "StartTimeUtc");
            Assert.That(flattenedStartTimeUtc, Is.Not.Null, "Non-obsolete property 'StartTimeUtc' should be flattened onto the parent model");

            var flattenedEndTimeUtc = parentModelProvider.Properties.FirstOrDefault(p => p.Name == "EndTimeUtc");
            Assert.That(flattenedEndTimeUtc, Is.Not.Null, "Non-obsolete property 'EndTimeUtc' should be flattened onto the parent model");

            var flattenedObsolete = parentModelProvider.Properties.FirstOrDefault(p => p.Name == "OldPropertyName");
            Assert.That(flattenedObsolete, Is.Null, "Obsolete property 'OldPropertyName' should NOT be flattened onto the parent model");
        }

        /// <summary>
        /// Verifies the bug fix: when a base model is safe-flattened (a single-property wrapper type
        /// becomes internal and its property is promoted), the derived class's public constructor
        /// parameters AND base initializer (: base(...)) are both updated to use the flattened type.
        ///
        /// Scenario (mirrors CommonExportProperties / ExportProperties):
        ///   - WrapperModel has one required public property: Value (string)
        ///   - BaseModel has: wrapper (WrapperModel, required), name (string, required)
        ///   - DerivedModel extends BaseModel with: description (string, optional)
        ///
        /// After safe-flatten:
        ///   - BaseModel.wrapper becomes internal, WrapperValue (string) is promoted
        ///   - BaseModel public ctor: (string wrapperValue, string name)
        ///   - DerivedModel public ctor must also use (string wrapperValue, string name), NOT (WrapperModel wrapper, string name)
        ///   - DerivedModel base initializer must pass wrapperValue, not wrapper
        /// </summary>
        [Test]
        public void TestSafeFlattenUpdatesDerivedClassCtorParamsAndBaseInitializer()
        {
            // Create WrapperModel with a single required property.
            var valueProp = InputFactory.Property("value", InputPrimitiveType.String, isRequired: true, serializedName: "value");
            var wrapperModel = InputFactory.Model(
                "WrapperModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [valueProp]);

            // Create BaseModel with wrapper (WrapperModel, required) + name (string, required).
            var wrapperProp = InputFactory.Property("wrapper", wrapperModel, isRequired: true, serializedName: "wrapper");
            var nameProp = InputFactory.Property("name", InputPrimitiveType.String, isRequired: true, serializedName: "name");
            var baseModel = InputFactory.Model(
                "BaseModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [wrapperProp, nameProp]);

            // Create DerivedModel extending BaseModel with an optional description.
            var descriptionProp = InputFactory.Property("description", InputPrimitiveType.String, isRequired: false, serializedName: "description");
            var derivedModel = InputFactory.Model(
                "DerivedModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                baseModel: baseModel,
                properties: [descriptionProp]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [wrapperModel, baseModel, derivedModel]);

            var baseModelProvider = plugin.Object.TypeFactory.CreateModel(baseModel)!;
            var derivedModelProvider = plugin.Object.TypeFactory.CreateModel(derivedModel)!;
            Assert.That(baseModelProvider, Is.Not.Null);
            Assert.That(derivedModelProvider, Is.Not.Null);
            Assert.That(baseModelProvider.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single().Path
                .Select(p => p.Name), Is.EqualTo(new[] { "Wrapper", "Value" }));

            // Upstream constructs the projected result before visitors. Assert the same
            // public contract, not a retired visitor's pre-projection intermediate shape.
            var publicCtor = derivedModelProvider.Constructors
                .SingleOrDefault(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public));
            Assert.That(publicCtor, Is.Not.Null, "DerivedModel should still have a public ctor after flatten");

            Assert.That(
                publicCtor!.Signature.Parameters.Any(p => p.Type.Name == "WrapperModel"),
                Is.False,
                "DerivedModel public ctor should NOT have WrapperModel param after safe-flatten");
            Assert.That(
                publicCtor.Signature.Parameters.Any(p => p.Name == "wrapperValue"),
                Is.True,
                "DerivedModel public ctor should have the flattened 'wrapperValue' (string) param");

            // The base initializer must exist and be a base (not this) call.
            var initializer = publicCtor.Signature.Initializer;
            Assert.That(initializer, Is.Not.Null, "DerivedModel public ctor should have a base initializer");
            Assert.That(initializer!.IsBase, Is.True, "Initializer should be a base call");

            // None of the base initializer arguments should reference the old WrapperModel param.
            var initializerArgNames = initializer.Arguments
                .OfType<VariableExpression>()
                .Select(v => v.Declaration.RequestedName)
                .ToList();

            Assert.That(
                initializerArgNames.Contains("wrapper"),
                Is.False,
                $"Base initializer should NOT pass 'wrapper' (WrapperModel). Args: [{string.Join(", ", initializerArgNames)}]");
            Assert.That(
                initializerArgNames.Contains("wrapperValue"),
                Is.True,
                $"Base initializer should pass the flattened 'wrapperValue'. Args: [{string.Join(", ", initializerArgNames)}]");
            Assert.That(publicCtor.Signature.Parameters.Select(p => p.Type),
                Is.EqualTo(new[] { new CSharpType(typeof(string)), new CSharpType(typeof(string)) }));
            AssertGeneratedRuntime(plugin.Object, "DerivedConstructorRuntime");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void DerivedConstructorUsesFlattenedBaseParameterWhenDerivedAlsoFlattens(bool flattenDerivedProperty)
        {
            var state = InputFactory.StringEnum("DataTypeState", [("Enabled", "Enabled"), ("Disabled", "Disabled")],
                isExtensible: true, clientNamespace: "Samples.Models");
            var common = InputFactory.Model("DataConnectorDataTypeCommon", properties:
                [InputFactory.Property("state", state, isRequired: true)]);
            var baseModel = InputFactory.Model("AlertsDataTypeOfDataConnector", properties:
                [InputFactory.Property("alerts", common, isRequired: true)]);
            var derivedProperties = flattenDerivedProperty
                ? new[] { InputFactory.Property("discoveryLogs", common) }
                : Array.Empty<InputModelProperty>();
            var derivedModel = InputFactory.Model("McasDataConnectorDataTypes", baseModel: baseModel, properties: derivedProperties);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [common, baseModel, derivedModel], inputEnums: () => [state]);
            var baseProvider = plugin.Object.TypeFactory.CreateModel(baseModel)!;
            var derivedProvider = plugin.Object.TypeFactory.CreateModel(derivedModel)!;
            Assert.That(baseProvider.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single().Path
                .Select(p => p.Name), Is.EqualTo(new[] { "Alerts", "State" }));
            var baseConstructor = baseProvider.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public));
            var constructor = derivedProvider.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public));
            Assert.That(baseConstructor.Signature.Parameters.Any(p => p.Name == "alertsState" && p.Type.Name == "DataTypeState"), Is.True);
            Assert.That(constructor.Signature.Parameters.Any(p => p.Name == "alertsState" && p.Type.Name == "DataTypeState"), Is.True,
                "The derived constructor must accept the same flattened parameter as its base.");
            Assert.That(constructor.Signature.Parameters.Any(p => p.Name == "alerts"), Is.False);
            Assert.That(constructor.Signature.Initializer, Is.Not.Null);
            var initializerArguments = constructor.Signature.Initializer!.Arguments.OfType<VariableExpression>()
                .Select(argument => argument.Declaration.RequestedName).ToArray();
            Assert.That(initializerArguments, Does.Contain("alertsState"));
            Assert.That(initializerArguments, Does.Not.Contain("alerts"));
            if (flattenDerivedProperty)
            {
                Assert.That(derivedProvider.Properties.Any(p => p.Name == "DiscoveryLogsState"), Is.True);
                Assert.That(derivedProvider.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single().Path
                    .Select(p => p.Name), Is.EqualTo(new[] { "DiscoveryLogs", "State" }));
            }
            AssertGeneratedRuntime(plugin.Object, flattenDerivedProperty ? "DerivedOwnEnumRuntime" : "DerivedEnumRuntime");
        }

        [Test]
        public void DerivedConstructorCombinesOwnAndGrandparentFlattening()
        {
            var common = InputFactory.Model("CommonState", properties:
                [InputFactory.Property("value", InputPrimitiveType.String, isRequired: true)]);
            var grandparent = InputFactory.Model("Grandparent", properties:
                [InputFactory.Property("alerts", common, isRequired: true)]);
            var parent = InputFactory.Model("Intermediate", baseModel: grandparent, properties: []);
            var child = InputFactory.Model("Child", baseModel: parent, properties:
                [InputFactory.Property("logs", common, isRequired: true)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [common, grandparent, parent, child]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parent)!;
            var childProvider = plugin.Object.TypeFactory.CreateModel(child)!;
            _ = parentProvider.Constructors;
            _ = childProvider.Constructors;
            var visitor = new WirePathVisitor();
            var visit = typeof(LibraryVisitor).GetMethod("VisitTypeCore", BindingFlags.NonPublic | BindingFlags.Instance)!;
            visit.Invoke(visitor, [childProvider]);

            var parentConstructor = parentProvider.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public));
            var childConstructor = childProvider.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public));
            Assert.That(parentConstructor.Signature.Parameters.Select(p => p.Name), Does.Contain("alertsValue"));
            Assert.That(childConstructor.Signature.Parameters.Select(p => p.Name), Does.Contain("alertsValue").And.Contain("logsValue"));
            var initializerArguments = childConstructor.Signature.Initializer!.Arguments.OfType<VariableExpression>()
                .Select(argument => argument.Declaration.RequestedName).ToArray();
            Assert.That(initializerArguments, Does.Contain("alertsValue"));
            Assert.That(initializerArguments, Does.Not.Contain("alerts"));
        }

        /// <summary>
        /// Verifies that <see cref="WirePathVisitor.FilterAttributesForFlatten"/> drops any
        /// WirePath attribute attached to the inner property while preserving other attributes.
        /// When a property is flattened, its wire path changes (e.g., "left" -> "properties.left"),
        /// so any WirePath attribute copied from the inner property is stale and must be omitted;
        /// WirePathVisitor will later emit the correct combined wire-path attribute on the
        /// flattened property.
        /// </summary>
        [Test]
        public void TestFilterAttributesForFlattenDropsWirePath()
        {
            // LoadMockPlugin is required so ManagementClientGenerator.Instance is initialized,
            // which in turn is needed to resolve WirePathAttributeType inside the visitor.
            var dummyModel = InputFactory.Model(
                "Dummy",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("name", InputPrimitiveType.String, serializedName: "name")]);
            ManagementMockHelpers.LoadMockPlugin(inputModels: () => [dummyModel]);

            var wirePathType = ManagementClientGenerator.Instance.OutputLibrary.WirePathAttributeDefinition.Type;

            var wirePathAttribute = new AttributeStatement(wirePathType, Literal("left"));
            var obsoleteAttribute = new AttributeStatement(typeof(ObsoleteAttribute), Literal("use something else"));

            var filtered = WirePathVisitor.FilterAttributesForFlatten([wirePathAttribute, obsoleteAttribute]);

            Assert.That(filtered.Count, Is.EqualTo(1), "WirePath attribute should be filtered out");
            Assert.That(filtered[0], Is.SameAs(obsoleteAttribute), "Non-WirePath attributes should be preserved");
            Assert.That(
                filtered.Any(a => WirePathVisitor.IsWirePathAttribute(a, wirePathType)),
                Is.False,
                "Filtered list should contain no WirePath attribute");
        }

        /// <summary>
        /// Verifies the fix for https://github.com/microsoft/typespec/issues/7380.
        ///
        /// When SafeFlatten chains across 3+ levels of single-property models the immediate
        /// `innerProperty` on a parent is itself a <see cref="UpstreamFlattenedPropertyProvider"/>.
        /// Previously the generator emitted `internalProperty = new InnerModel(value)` for the
        /// flattened setter, but the value's type does not match any constructor on InnerModel
        /// (its only ctor takes the deeper inner model). The fix detects the chained case and
        /// emits the safe `if (internal == null) internal = new InnerModel(); internal.X = value;`
        /// pattern instead, delegating through the inner flattened setter.
        /// </summary>
        [Test]
        public void TestSafeFlattenChainedThreeLevelsEmitsSafeSetter()
        {
            // Level 3: leaf model with a single required string property.
            var valueProp = InputFactory.Property("value", InputPrimitiveType.String, isRequired: true, serializedName: "value");
            var levelThreeModel = InputFactory.Model(
                "LevelThreeModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [valueProp]);

            // Level 2: single required property of LevelThreeModel — triggers SafeFlatten.
            // Required ensures LevelTwoModel has no public parameterless constructor.
            var levelThreeProp = InputFactory.Property("levelThree", levelThreeModel, isRequired: true, serializedName: "levelThree");
            var levelTwoModel = InputFactory.Model(
                "LevelTwoModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [levelThreeProp]);

            // Level 1: single required property of LevelTwoModel — triggers SafeFlatten again.
            // After Level 2 is flattened, its single public property is itself a
            // FlattenedPropertyProvider (Value), so flattening Level 1 hits the chained case.
            var levelTwoProp = InputFactory.Property("levelTwo", levelTwoModel, isRequired: true, serializedName: "levelTwo");
            var levelOneModel = InputFactory.Model(
                "LevelOneModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [levelTwoProp]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [levelOneModel, levelTwoModel, levelThreeModel]);

            var levelOne = plugin.Object.TypeFactory.CreateModel(levelOneModel);
            var levelTwo = plugin.Object.TypeFactory.CreateModel(levelTwoModel);
            var levelThree = plugin.Object.TypeFactory.CreateModel(levelThreeModel);
            Assert.That(levelOne, Is.Not.Null);
            Assert.That(levelTwo, Is.Not.Null);
            Assert.That(levelThree, Is.Not.Null);

            // Precondition: LevelTwoModel has no public parameterless ctor (required prop).
            Assert.That(
                levelTwo!.Constructors.Any(c =>
                    c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public) &&
                    !c.Signature.Parameters.Any()),
                Is.False,
                "Precondition: LevelTwoModel should have no public parameterless constructor");

            var projected = levelOne!.Properties.OfType<UpstreamFlattenedPropertyProvider>().Single();
            Assert.That(projected.Path.Select(p => p.Name),
                Is.EqualTo(new[] { "LevelTwo", "LevelThree", "Value" }));
            // Compile and execute the actual setter with missing/null intermediate wire
            // models. A different constructor spelling must not hide a lost assignment.
            AssertGeneratedRuntime(plugin.Object, "ChainedSetterRuntime");
        }

        /// <summary>
        /// Baseline for the disable-safe-flatten opt-out tests: when a wrapper inner model has
        /// exactly one public property, the parent's wrapper property is normally safe-flattened
        /// (the wrapper property becomes internal and a new public property mirroring the inner
        /// one is added to the parent). This test pins that baseline behavior so the opt-out
        /// tests below can clearly demonstrate the difference.
        /// </summary>
        [Test]
        public void TestSafeFlattenAppliedByDefaultForSinglePropertyWrapper()
        {
            var (parentModelProvider, _) = SetupSafeFlattenScenario(
                wrapperDecorators: null,
                runVisitors: true);

            AssertSafeFlattenApplied(parentModelProvider, "baseline (no decorator)");
        }

        /// <summary>
        /// Verifies the new opt-out: when the wrapper inner model carries
        /// <c>@@clientOption(WrapperModel, "disable-safe-flatten", true, "csharp")</c>,
        /// safe-flatten is skipped for that wrapper. The parent's wrapper property remains
        /// public and no flattened mirror property is promoted onto the parent.
        /// </summary>
        [Test]
        public void TestSafeFlattenSkippedWhenDisableSafeFlattenDecoratorIsTrue()
        {
            var (parentModelProvider, _) = SetupSafeFlattenScenario(
                wrapperDecorators: [BuildClientOptionDecorator("disable-safe-flatten", BinaryData.FromObjectAsJson(true))],
                runVisitors: false);

            AssertSafeFlattenSkipped(parentModelProvider, "disable-safe-flatten=true");
            Assert.That(parentModelProvider.Properties.OfType<UpstreamFlattenedPropertyProvider>(), Is.Empty);
            Assert.That(parentModelProvider.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                .Signature.Parameters.Single().Type.Name, Is.EqualTo("WrapperModel"));
        }

        /// <summary>
        /// Only a JSON boolean <c>true</c> is honored. A boolean <c>false</c> must be ignored and
        /// the wrapper must still be safe-flattened normally.
        /// </summary>
        [Test]
        public void TestSafeFlattenStillAppliedWhenDisableSafeFlattenDecoratorIsFalse()
        {
            var (parentModelProvider, _) = SetupSafeFlattenScenario(
                wrapperDecorators: [BuildClientOptionDecorator("disable-safe-flatten", BinaryData.FromObjectAsJson(false))],
                runVisitors: true);

            AssertSafeFlattenApplied(parentModelProvider, "disable-safe-flatten=false (must be ignored)");
        }

        /// <summary>
        /// Only a JSON boolean <c>true</c> is honored. A non-boolean value (e.g. the string
        /// <c>"true"</c>) must be ignored and safe-flatten must still apply. This pins the
        /// "strictly boolean true" contract from the PR description.
        /// </summary>
        [Test]
        public void TestSafeFlattenStillAppliedWhenDisableSafeFlattenValueIsStringTrue()
        {
            var (parentModelProvider, _) = SetupSafeFlattenScenario(
                wrapperDecorators: [BuildClientOptionDecorator("disable-safe-flatten", BinaryData.FromObjectAsJson("true"))],
                runVisitors: true);

            AssertSafeFlattenApplied(parentModelProvider, "disable-safe-flatten=\"true\" (string, must be ignored)");
        }

        /// <summary>
        /// A different clientOption key (e.g. <c>resource-rbac-roles</c>) must not be misinterpreted
        /// as the disable-safe-flatten opt-out. Safe-flatten should still apply when only an
        /// unrelated clientOption decorator is present on the wrapper model.
        /// </summary>
        [Test]
        public void TestSafeFlattenStillAppliedForUnrelatedClientOptionDecorator()
        {
            var (parentModelProvider, _) = SetupSafeFlattenScenario(
                wrapperDecorators: [BuildClientOptionDecorator("some-other-option", BinaryData.FromObjectAsJson(true))],
                runVisitors: true);

            AssertSafeFlattenApplied(parentModelProvider, "unrelated clientOption key");
        }

        /// <summary>
        /// Verifies that <see cref="ManagementInputLibrary.SafeFlattenDisabledModels"/> exposes
        /// the wrapper input model when the decorator is present with a JSON boolean true.
        /// </summary>
        [Test]
        public void TestInputLibraryExposesSafeFlattenDisabledModels()
        {
            var (_, wrapperInputModel) = SetupSafeFlattenScenario(
                wrapperDecorators: [BuildClientOptionDecorator("disable-safe-flatten", BinaryData.FromObjectAsJson(true))],
                runVisitors: false);

            Assert.That(
                ManagementClientGenerator.Instance.InputLibrary.SafeFlattenDisabledModels,
                Has.Member(wrapperInputModel),
                "InputLibrary.SafeFlattenDisabledModels should contain the wrapper model when the decorator opts it out");

            var wrapperOutput = ManagementClientGenerator.Instance.TypeFactory.CreateModel(wrapperInputModel);
            Assert.That(wrapperOutput, Is.Not.Null);
            Assert.That(
                wrapperOutput!.Properties.OfType<UpstreamFlattenedPropertyProvider>(),
                Is.Empty,
                "The opt-out must be honored by upstream projection without a parallel output map.");
        }

        // After safe-flatten on a wrapper-shape parent (`Wrapper -> WrapperModel { value }`):
        //  - The original "Wrapper" property is internalized.
        //  - A new public flattened property is promoted onto the parent.
        // The exact promoted name is computed by PropertyHelpers.GetCombinedPropertyName and is
        // not part of the disable-safe-flatten contract, so we assert structural signals (the
        // wrapper's modifier change + the gain of an extra public property) rather than a
        // hard-coded name.
        private static void AssertSafeFlattenApplied(ModelProvider parent, string scenario)
        {
            var wrapperProp = parent.Properties.SingleOrDefault(p => p.Name == "Wrapper");
            Assert.That(wrapperProp, Is.Not.Null, $"[{scenario}] Wrapper property should still exist on the parent");
            Assert.That(
                wrapperProp!.Modifiers.HasFlag(MethodSignatureModifiers.Internal),
                Is.True,
                $"[{scenario}] Wrapper property should be internalized when safe-flatten is applied");
            Assert.That(
                wrapperProp.Modifiers.HasFlag(MethodSignatureModifiers.Public),
                Is.False,
                $"[{scenario}] Wrapper property should not be public after safe-flatten");

            var promotedPublic = parent.Properties
                .Where(p => p.Name != "Wrapper" && p.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                .ToList();
            Assert.That(
                promotedPublic,
                Has.Count.EqualTo(1),
                $"[{scenario}] Exactly one new public property should be promoted onto the parent by safe-flatten");
        }

        private static void AssertSafeFlattenSkipped(ModelProvider parent, string scenario)
        {
            var wrapperProp = parent.Properties.SingleOrDefault(p => p.Name == "Wrapper");
            Assert.That(wrapperProp, Is.Not.Null, $"[{scenario}] Wrapper property must still exist on the parent");
            Assert.That(
                wrapperProp!.Modifiers.HasFlag(MethodSignatureModifiers.Public),
                Is.True,
                $"[{scenario}] Wrapper property should remain public when safe-flatten is disabled");
            Assert.That(
                wrapperProp.Modifiers.HasFlag(MethodSignatureModifiers.Internal),
                Is.False,
                $"[{scenario}] Wrapper property should not be internalized when safe-flatten is disabled");

            var promotedPublic = parent.Properties
                .Where(p => p.Name != "Wrapper" && p.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                .ToList();
            Assert.That(
                promotedPublic,
                Is.Empty,
                $"[{scenario}] No flattened mirror property should be promoted when safe-flatten is disabled");
        }

        /// <summary>
        /// A decorator scoped to a different language (e.g. <c>"java"</c>) must be ignored
        /// by the C# generator, even when the key and value match.
        /// </summary>
        [Test]
        public void TestSafeFlattenStillAppliedWhenDisableSafeFlattenScopeIsNotCSharp()
        {
            var (parentModelProvider, _) = SetupSafeFlattenScenario(
                wrapperDecorators: [BuildClientOptionDecorator("disable-safe-flatten", BinaryData.FromObjectAsJson(true), scope: "java")],
                runVisitors: true);

            AssertSafeFlattenApplied(parentModelProvider, "disable-safe-flatten=true scoped to \"java\"");
        }

        /// <summary>
        /// A decorator with no scope argument is treated by TCGC as "all languages" and must
        /// be honored by the C# generator.
        /// </summary>
        [Test]
        public void TestSafeFlattenSkippedWhenDisableSafeFlattenHasNoScope()
        {
            var (parentModelProvider, _) = SetupSafeFlattenScenario(
                wrapperDecorators: [BuildClientOptionDecorator("disable-safe-flatten", BinaryData.FromObjectAsJson(true), scope: null)],
                runVisitors: false);

            AssertSafeFlattenSkipped(parentModelProvider, "disable-safe-flatten=true with no scope (all languages)");
            Assert.That(parentModelProvider.Properties.OfType<UpstreamFlattenedPropertyProvider>(), Is.Empty);
            Assert.That(parentModelProvider.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                .Signature.Parameters.Single().Type.Name, Is.EqualTo("WrapperModel"));
        }

        private static void AssertGeneratedRuntime(ManagementClientGenerator plugin, string fixture, string? customization = null)
        {
            var assembly = FlattenedCompatibilityTests.Compile(plugin, includeFactory: fixture == "StaticWireRuntime",
                customizationSource: customization, runtimeFixture: fixture);
            var run = assembly.GetType("Samples." + fixture)!.GetMethod("Run", BindingFlags.Public | BindingFlags.Static)!;
            Assert.DoesNotThrow(() => run.Invoke(null, null), "Generated runtime contract: " + fixture);
        }

        private static InputDecoratorInfo BuildClientOptionDecorator(string optionName, BinaryData value, string? scope = "csharp")
        {
            // Mirrors the shape that TCGC propagates for @@clientOption: positional-named
            // parameters surface as a Dictionary<string, BinaryData>. The second positional
            // parameter is named "name" in TCGC's decorator definition (even though our docs
            // refer to it as a "key").
            var arguments = new Dictionary<string, BinaryData>
            {
                ["name"] = BinaryData.FromObjectAsJson(optionName),
                ["value"] = value,
            };
            if (scope is not null)
            {
                arguments["scope"] = BinaryData.FromObjectAsJson(scope);
            }
            return new InputDecoratorInfo("Azure.ClientGenerator.Core.@clientOption", arguments);
        }

        /// <summary>
        /// Builds a wrapper-style scenario: a parent model with a single property whose type is
        /// a wrapper model that itself has a single public property — the canonical safe-flatten
        /// trigger. Optionally attaches decorators to the wrapper model and runs all visitors so
        /// callers can inspect the post-visit state of the parent.
        /// </summary>
        private static (ModelProvider Parent, InputModelType WrapperInput) SetupSafeFlattenScenario(
            IReadOnlyList<InputDecoratorInfo>? wrapperDecorators,
            bool runVisitors)
        {
            var valueProp = InputFactory.Property("value", InputPrimitiveType.String, isRequired: true, serializedName: "value");
            var wrapperModel = InputFactory.Model(
                "WrapperModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [valueProp],
                decorators: wrapperDecorators);

            var wrapperProperty = InputFactory.Property("wrapper", wrapperModel, isRequired: true, serializedName: "wrapper");
            var parentInputModel = InputFactory.Model(
                "ParentModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [wrapperProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentInputModel, wrapperModel]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentInputModel)!;
            Assert.That(parentProvider, Is.Not.Null);

            if (runVisitors)
            {
                var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                    "VisitTypeCore",
                    BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.That(visitTypeCore, Is.Not.Null);

                foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
                {
                    visitTypeCore!.Invoke(visitor, [parentProvider]);
                }
            }

            return (parentProvider, wrapperModel);
        }

        private class ObsoletePropertyCustomCodeView : TypeProvider
        {
            private readonly TypeProvider _enclosingType;

            public ObsoletePropertyCustomCodeView(TypeProvider enclosingType)
            {
                _enclosingType = enclosingType;
            }

            protected override string BuildName() => _enclosingType.Name;
            protected override string BuildRelativeFilePath() => $"{Name}.cs";

            protected override PropertyProvider[] BuildProperties()
            {
                return
                [
                    new PropertyProvider(
                        null,
                        MethodSignatureModifiers.Public,
                        typeof(DateTimeOffset?),
                        "OldPropertyName",
                        new AutoPropertyBody(true),
                        _enclosingType,
                        attributes: [new AttributeStatement(typeof(ObsoleteAttribute), Literal("Use StartTimeUtc instead."))])
                ];
            }
        }

        /// <summary>
        /// Verifies that when a required value-type inner property is flattened from an optional
        /// "properties?:" parent, the generated flattened property is wrapped in Nullable&lt;T&gt;.
        /// Regression test for issue #58288: the public getter returns the inner value unguarded,
        /// but the backing "Properties" reference can be null at runtime (e.g. output-only models
        /// deserialized without a properties bag). Exposing it as non-nullable masks the NRE risk
        /// and diverges from the corresponding ModelFactory parameter shape.
        /// </summary>
        [Test]
        public void TestFlattenMakesRequiredValueTypeNullable()
        {
            var requiredIntProp = InputFactory.Property("count", InputPrimitiveType.Int32, isRequired: true, serializedName: "count");
            var propertiesModel = InputFactory.Model(
                "TestValueTypeProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [requiredIntProp]);

            var propertiesProperty = InputFactory.Property("properties", propertiesModel, isRequired: false, serializedName: "properties");
            ApplyFlattenDecorator(propertiesProperty);

            var parentModel = InputFactory.Model(
                "TestResourceWithValueType",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [propertiesProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, propertiesModel]);

            var model = plugin.Object.TypeFactory.CreateModel(parentModel);
            Assert.That(model, Is.Not.Null);

            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitTypeCore, Is.Not.Null, "Could not find LibraryVisitor.VisitTypeCore method");

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                visitTypeCore!.Invoke(visitor, [model]);
            }

            var flattened = model!.Properties.SingleOrDefault(p => p.Name == "Count");
            Assert.That(flattened, Is.Not.Null, "Expected flattened 'Count' property on parent model");
            Assert.That(flattened!.Type.IsNullable, Is.True,
                "Required value-type property flattened from an optional parent should be exposed as Nullable<T>");
        }
    }
}

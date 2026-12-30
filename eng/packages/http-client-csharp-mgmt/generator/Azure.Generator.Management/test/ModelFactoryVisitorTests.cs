// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.SourceInput;
using Microsoft.TypeSpec.Generator.Statements;
using NUnit.Framework;
using System.Reflection;
using System.Text;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Mgmt.Tests
{
    internal class ModelFactoryVisitorTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void ConstructorRepairPreservesFixedLiteralValues(bool repairViaWriter)
        {
            // Issue #64624: required literals are omitted from the public factory signature, but must
            // still be passed to the full constructor instead of overwriting the property initializers.
            var thresholdType = InputFactory.StringEnum(
                "CostControlThresholdType",
                [("Percentage", "Percentage"), ("Absolute", "Absolute")],
                isExtensible: true);
            var model = InputFactory.Model("CostControlAction", properties:
            [
                InputFactory.Property("type", InputFactory.Literal.String("Block"), isRequired: true),
                InputFactory.Property("thresholdType", thresholdType, isRequired: true),
                InputFactory.Property("threshold", InputPrimitiveType.Float64, isRequired: true),
                InputFactory.Property("operator", InputFactory.Literal.String("GreaterThanOrEqualTo"), isRequired: true)
            ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [model], inputEnums: () => [thresholdType]);

            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var method = factory.Methods.Single(m => m.Signature.ReturnType!.Name == "CostControlAction");
            Assert.That(method.Signature.Parameters.Select(p => p.Name), Is.EqualTo(new[] { "thresholdType", "threshold" }));
            Assert.That(method.BodyStatements!.ToDisplayString(), Does.Contain("\"Block\""));
            Assert.That(method.BodyStatements!.ToDisplayString(), Does.Contain("\"GreaterThanOrEqualTo\""));

            if (repairViaWriter)
            {
                _ = plugin.Object.GetWriter(factory).Write();
            }
            else
            {
                var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                    "VisitType", BindingFlags.NonPublic | BindingFlags.Instance)!;
                visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [factory]);
            }

            var body = method.BodyStatements!.ToDisplayString();
            Assert.Multiple(() =>
            {
                Assert.That(body, Does.Contain("\"Block\""));
                Assert.That(body, Does.Contain("\"GreaterThanOrEqualTo\""));
                Assert.That(body, Does.Contain("thresholdType, threshold"));
            });
        }

        [Test]
        public void ConstructorRepairPreservesDefaultEnumDiscriminator(
            [Values(false, true)] bool isExtensible,
            [Values(false, true)] bool isNullable,
            [Values("visitor", "writer", "hidden")] string repairKind)
        {
            var discriminatorEnum = InputFactory.StringEnum(
                "DiscriminatorKind", [("Known", "Known")], access: "internal",
                isExtensible: isExtensible, clientNamespace: "Samples.Models");
            var derivedModel = InputFactory.Model(
                "KnownDiscriminatorModel", properties: [], discriminatedKind: "Known");
            var baseModel = InputFactory.Model(
                "DiscriminatorModel",
                properties: [InputFactory.Property("kind",
                    isNullable ? new InputNullableType(discriminatorEnum) : discriminatorEnum,
                    isRequired: true, isDiscriminator: true)],
                derivedModels: [derivedModel]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputEnums: () => [discriminatorEnum],
                inputModels: () => [baseModel, derivedModel]);
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var method = modelFactory.Methods.Single(m => m.Signature.Name == "DiscriminatorModel");
            var conversion = isExtensible
                ? "new global::Samples.Models.DiscriminatorKind(kind)"
                : "kind.ToDiscriminatorKind()";
            Assert.That(method.BodyStatements!.ToDisplayString(), Does.Contain(conversion),
                "Keep the supplied-input discriminator repair as a separate invariant.");

            if (repairKind == "hidden")
            {
                var signature = method.Signature;
                var hiddenSignature = new MethodSignature(
                    signature.Name, signature.Description, signature.Modifiers, signature.ReturnType,
                    signature.ReturnDescription,
                    [.. signature.Parameters, new ParameterProvider("legacyValue", $"Legacy input.", typeof(string), Default)],
                    [new AttributeStatement(typeof(System.ComponentModel.EditorBrowsableAttribute),
                        FrameworkEnumValue(System.ComponentModel.EditorBrowsableState.Never))]);
                method = new MethodProvider(hiddenSignature, method.BodyStatements!, modelFactory);
                modelFactory.Update(methods: [.. modelFactory.Methods, method]);
            }

            if (repairKind == "visitor")
            {
                var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                    "VisitType", BindingFlags.NonPublic | BindingFlags.Instance)!;
                visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);
            }
            else
            {
                _ = plugin.Object.GetWriter(modelFactory).Write();
            }

            var defaultValue = isNullable
                ? "((global::Samples.Models.DiscriminatorKind?)default)"
                : "((global::Samples.Models.DiscriminatorKind)default)";
            Assert.That(method.BodyStatements!.ToDisplayString(),
                Does.Contain($"(kind is null) ? {defaultValue} : {conversion}"),
                "Omitted/null factory inputs must preserve the constructor's typed default, including null for nullable enums.");
            var afterRepair = method.BodyStatements!.ToDisplayString();
            _ = plugin.Object.GetWriter(modelFactory).Write();
            Assert.That(method.BodyStatements!.ToDisplayString(), Is.EqualTo(afterRepair),
                "Repeated repair must retain both the null guard and supplied-input conversion.");
        }

        [TestCase("ExecutionIdentity", false)]
        [TestCase("ReferencedExecutionIdentity", false)]
        [TestCase("ExecutionIdentity", true)]
        [TestCase("ReferencedExecutionIdentity", true)]
        public void ConstructorRepairPreservesInternalEnumDiscriminator(string factoryName, bool repairAtWriteTime)
        {
            var discriminatorEnum = InputFactory.StringEnum(
                "ExecutionIdentityProvisioningMode",
                [("Referenced", "Referenced")],
                access: "internal",
                isExtensible: true,
                clientNamespace: "Samples.Models");
            var discriminatorProperty = InputFactory.Property(
                "provisioningMode", discriminatorEnum, isRequired: true, isDiscriminator: true);
            InputModelProperty[] properties =
            [
                discriminatorProperty,
                InputFactory.Property("scope", InputPrimitiveType.String)
            ];
            var derivedModel = InputFactory.Model(
                "ReferencedExecutionIdentity",
                properties: properties,
                discriminatedKind: "Referenced");
            var baseModel = InputFactory.Model(
                "ExecutionIdentity",
                properties: properties,
                derivedModels: [derivedModel]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputEnums: () => [discriminatorEnum],
                inputModels: () => [derivedModel, baseModel]);
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var method = modelFactory.Methods.Single(m => m.Signature.Name == factoryName);
            var isBaseFactory = factoryName == "ExecutionIdentity";
            var expectedDiscriminator = isBaseFactory
                ? "new global::Samples.Models.ExecutionIdentityProvisioningMode(provisioningMode)"
                : "global::Samples.Models.ExecutionIdentityProvisioningMode.Referenced";

            // Anchor the regression in the correct upstream factory, without a previous API contract.
            if (isBaseFactory)
            {
                Assert.That(method.Signature.Parameters.Single(p => p.Name == "provisioningMode").Type,
                    Is.EqualTo(new CSharpType(typeof(string))));
            }
            else
            {
                Assert.That(method.Signature.Parameters.Any(p => p.Name == "provisioningMode"), Is.False);
            }
            Assert.That(method.BodyStatements!.ToDisplayString(), Does.Contain(expectedDiscriminator),
                "The upstream factory must supply the discriminator before management repair.");

            if (repairAtWriteTime)
            {
                // Exercise the write-time repair independently, starting with the unmodified upstream body.
                _ = plugin.Object.GetWriter(modelFactory).Write();
            }
            else
            {
                var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                    "VisitType", BindingFlags.NonPublic | BindingFlags.Instance)!;
                visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);
            }

            Assert.That(method.BodyStatements!.ToDisplayString(), Does.Contain(expectedDiscriminator),
                "Management constructor repair must not discard the discriminator.");
        }

        [TestCase("ExecutionIdentity")]
        [TestCase("ReferencedExecutionIdentity")]
        public void WriteTimeRepairPreservesHiddenOverloadDiscriminator(string factoryName)
        {
            var discriminatorEnum = InputFactory.StringEnum(
                "ExecutionIdentityProvisioningMode", [("Referenced", "Referenced")],
                access: "internal", isExtensible: true, clientNamespace: "Samples.Models");
            var derivedModel = InputFactory.Model(
                "ReferencedExecutionIdentity", properties: [], discriminatedKind: "Referenced");
            var baseModel = InputFactory.Model(
                "ExecutionIdentity",
                properties: [InputFactory.Property("provisioningMode", discriminatorEnum, isRequired: true, isDiscriminator: true)],
                derivedModels: [derivedModel]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputEnums: () => [discriminatorEnum],
                inputModels: () => [baseModel, derivedModel]);
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var primaryMethod = modelFactory.Methods.Single(m => m.Signature.Name == factoryName);
            var signature = primaryMethod.Signature;
            var hiddenSignature = new MethodSignature(
                signature.Name,
                signature.Description,
                signature.Modifiers,
                signature.ReturnType,
                signature.ReturnDescription,
                [.. signature.Parameters, new ParameterProvider("legacyValue", $"Legacy input.", typeof(string), Default)],
                [new AttributeStatement(typeof(System.ComponentModel.EditorBrowsableAttribute),
                    FrameworkEnumValue(System.ComponentModel.EditorBrowsableState.Never))]);
            // Model the direct-constructor body of a previously generated hidden overload, rather than
            // a delegating overload that is repaired by a different path.
            var hiddenMethod = new MethodProvider(hiddenSignature, primaryMethod.BodyStatements!, modelFactory);
            modelFactory.Update(methods: [.. modelFactory.Methods, hiddenMethod]);
            var expectedDiscriminator = factoryName == "ExecutionIdentity"
                ? "new global::Samples.Models.ExecutionIdentityProvisioningMode(provisioningMode)"
                : "global::Samples.Models.ExecutionIdentityProvisioningMode.Referenced";
            Assert.That(Management.Visitors.ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(hiddenMethod), Is.True);
            Assert.That(hiddenMethod.BodyStatements!.ToDisplayString(), Does.Contain(expectedDiscriminator));

            // Primary repair deliberately skips hidden overloads. Only the write-time compatibility
            // repair can update this method, so checking its body distinguishes the two paths.
            Management.Visitors.ModelFactoryBackwardCompatHelper.FixModelFactoryConstructorCalls(modelFactory.Methods);
            Assert.That(hiddenMethod.BodyStatements!.ToDisplayString(), Does.Contain(expectedDiscriminator));
            var generated = plugin.Object.GetWriter(modelFactory).Write().Content;
            Assert.That(hiddenMethod.BodyStatements!.ToDisplayString(), Does.Contain(expectedDiscriminator));
            Assert.That(generated, Does.Contain("legacyValue"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RepeatedConstructorRepairPreservesDiscriminatorsFromEachHierarchyLevel(bool useEnum)
        {
            var discriminatorEnum = InputFactory.StringEnum(
                "HierarchyKind", [("Child", "Child")], access: "internal", isExtensible: true,
                clientNamespace: "Samples.Models");
            var grandChildModel = InputFactory.Model(
                "GrandChildModel", properties: [], discriminatedKind: "GrandChild");
            var childModel = InputFactory.Model(
                "ChildModel",
                properties: [InputFactory.Property("nestedKind", InputPrimitiveType.String, isRequired: true, isDiscriminator: true)],
                discriminatedKind: "Child",
                derivedModels: [grandChildModel]);
            var baseModel = InputFactory.Model(
                "BaseModel",
                properties: [InputFactory.Property("kind", useEnum ? discriminatorEnum : InputPrimitiveType.String, isRequired: true, isDiscriminator: true)],
                derivedModels: [childModel]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputEnums: () => useEnum ? [discriminatorEnum] : [],
                inputModels: () => [baseModel, childModel, grandChildModel]);
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var baseFactory = modelFactory.Methods.Single(m => m.Signature.Name == "BaseModel");
            var grandChildFactory = modelFactory.Methods.Single(m => m.Signature.Name == "GrandChildModel");
            var expectedBaseDiscriminator = useEnum ? "new global::Samples.Models.HierarchyKind(kind)" : "kind";
            var expectedParentDiscriminator = useEnum ? "global::Samples.Models.HierarchyKind.Child" : "\"Child\"";
            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType", BindingFlags.NonPublic | BindingFlags.Instance)!;

            AssertDiscriminators();
            visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);
            AssertDiscriminators();
            var afterVisit = grandChildFactory.BodyStatements!.ToDisplayString();
            _ = plugin.Object.GetWriter(modelFactory).Write();
            AssertDiscriminators();
            Assert.That(grandChildFactory.BodyStatements!.ToDisplayString(), Is.EqualTo(afterVisit));

            void AssertDiscriminators()
            {
                Assert.That(baseFactory.BodyStatements!.ToDisplayString(), Does.Contain(expectedBaseDiscriminator));
                Assert.That(grandChildFactory.BodyStatements!.ToDisplayString(), Does.Contain(expectedParentDiscriminator));
                Assert.That(grandChildFactory.BodyStatements!.ToDisplayString(), Does.Contain("\"GrandChild\""));
            }
        }

        [Test]
        public void DateTimeFactoryParameterBackCompatKeepsMrwDeserializationLocals()
        {
            var dateTimeType = new InputDateTimeType(
                DateTimeKnownEncoding.Rfc3339,
                "utcDateTime",
                "TypeSpec.utcDateTime",
                InputPrimitiveType.String);
            var providerLocation = InputFactory.Model(
                "providerLocation",
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Json);
            var inputModel = InputFactory.Model(
                "testModel",
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("providerLocation", providerLocation, isRequired: true),
                    InputFactory.Property("providers", InputFactory.Array(InputPrimitiveType.String)),
                    InputFactory.Property("azureLocations", InputFactory.Array(InputPrimitiveType.String)),
                    InputFactory.Property("startTime", dateTimeType, isRequired: true),
                    InputFactory.Property("endTime", dateTimeType, isRequired: true)
                ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel, providerLocation],
                lastContractCompilation: () => Helpers.BuildCompilation(
                    [("LastContract.cs", LastContractSource)]));
            var output = plugin.Object.OutputLibrary;
            var ensureBuilt = typeof(TypeProvider).GetMethod(
                "EnsureBuilt",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
            foreach (var type in output.TypeProviders)
            {
                ensureBuilt.Invoke(type, null);
            }

            var modelFactory = output.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var currentFactoryMethod = modelFactory.Methods.Single(m => m.Signature.ReturnType?.Name == "TestModel");
            var previousFactoryParameters = currentFactoryMethod.Signature.Parameters
                .Select(p => new ParameterProvider(
                    p.Name switch
                    {
                        "startsOn" => "startOn",
                        "endsOn" => "endOn",
                        _ => p.Name
                    },
                    p.Description,
                    p.Type,
                    p.DefaultValue))
                .ToArray();
            var lastContractFactory = new TestModelFactoryView(modelFactory.Name);
            var previousFactorySignature = new MethodSignature(
                currentFactoryMethod.Signature.Name,
                currentFactoryMethod.Signature.Description,
                currentFactoryMethod.Signature.Modifiers,
                currentFactoryMethod.Signature.ReturnType,
                currentFactoryMethod.Signature.ReturnDescription,
                previousFactoryParameters);
            lastContractFactory.MethodsToBuild =
                [new MethodProvider(previousFactorySignature, MethodBodyStatement.Empty, lastContractFactory)];
            ModelTestHelper.SetLastContractView(modelFactory, lastContractFactory);

            var visitLibrary = typeof(LibraryVisitor).GetMethod(
                "VisitLibrary",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
            foreach (var visitor in plugin.Object.Visitors)
            {
                visitLibrary.Invoke(visitor, [output]);
            }

            var testModel = output.TypeProviders.OfType<ModelProvider>().Single(p => p.Name == "TestModel");
            var rebuiltModel = new Microsoft.TypeSpec.Generator.ClientModel.Providers.ScmModelProvider(inputModel);
            testModel.Update(
                constructors: rebuiltModel.Constructors,
                properties: rebuiltModel.Properties);
            typeof(ModelProvider).GetField("_fullConstructor", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(testModel, rebuiltModel.FullConstructor);

            var generatorAssembly = typeof(TypeProvider).Assembly;
            foreach (var type in output.TypeProviders)
            {
                ManagementMockHelpers.ProcessTypeForBackCompatibility(type);
            }

            Assert.That(
                testModel.SerializationProviders.Single().Methods
                    .First(m => m.Signature.Name.StartsWith("Deserialize")).BodyStatements!.ToDisplayString(),
                Does.Contain("global::System.DateTimeOffset startOn = default;"));

            using var referenceMap = (IDisposable)generatorAssembly
                .GetType("Microsoft.TypeSpec.Generator.ProviderReferenceMapAnalyzer")!
                .GetMethod("PrepareForGeneration", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!
                .Invoke(null, [output.TypeProviders])!;
            var model = output.TypeProviders.OfType<ModelProvider>().Single(p => p.Name == "TestModel");
            _ = plugin.Object.GetWriter(model).Write();
            var serialization = model.SerializationProviders.Single();
            var generated = plugin.Object.GetWriter(serialization).Write().Content.Replace("\r\n", "\n");

            Assert.That(generated, Does.Contain("global::System.DateTimeOffset startOn = default;"));
            Assert.That(generated, Does.Contain("global::System.DateTimeOffset endOn = default;"));
            Assert.That(generated, Does.Contain("startOn = prop.Value.GetDateTimeOffset(\"O\");"));
            Assert.That(generated, Does.Contain("endOn = prop.Value.GetDateTimeOffset(\"O\");"));
            Assert.That(generated, Does.Contain("startOn,\n                endOn,"));
        }

        private const string LastContractSource = """
            using System;
            using System.Collections.Generic;

            namespace Samples.Models
            {
                public partial class TestModel
                {
                    public TestModel(ProviderLocation providerLocation, DateTimeOffset startOn, DateTimeOffset endOn) { }

                    internal TestModel(
                        ProviderLocation providerLocation,
                        IList<string> providers,
                        IList<string> azureLocations,
                        DateTimeOffset startOn,
                        DateTimeOffset endOn,
                        IDictionary<string, BinaryData> additionalBinaryDataProperties) { }

                    public ProviderLocation ProviderLocation { get; }
                    public IList<string> Providers { get; }
                    public IList<string> AzureLocations { get; }
                    public DateTimeOffset StartOn { get; }
                    public DateTimeOffset EndOn { get; }
                }

                public partial class ProviderLocation { }
            }
            """;

        [Test]
        public void ModelFactoryParametersPreserveLastContractNames()
        {
            var parentModel = InputFactory.Model(
                "TestResource",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel]);
            var model = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var eTagParameter = new ParameterProvider("eTag", $"ETag description", typeof(string));
            eTagParameter.Update(wireInfo: new WireInformation(default, "etag"));
            var ipv4Parameter = new ParameterProvider("ipv4Address", $"IPv4 description", typeof(string));
            ipv4Parameter.Update(wireInfo: new WireInformation(default, "ipv4Address"));
            var ipv6Parameter = new ParameterProvider("ipv6Address", $"IPv6 description", typeof(string));
            ipv6Parameter.Update(wireInfo: new WireInformation(default, "ipv6Address"));

            var signature = new MethodSignature(
                "TestResource",
                $"Creates a test resource.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test resource.",
                [eTagParameter, ipv4Parameter, ipv6Parameter]);
            var method = new MethodProvider(signature, MethodBodyStatement.Empty, modelFactory);

            var lastContractView = new TestModelFactoryView(modelFactory.Name);
            var previousSignature = new MethodSignature(
                "TestResource",
                $"Creates a test resource.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test resource.",
                [
                    new ParameterProvider("etag", $"ETag description", typeof(string)),
                    new ParameterProvider("iPv4Address", $"IPv4 description", typeof(string)),
                    new ParameterProvider("iPv6Address", $"IPv6 description", typeof(string))
                ]);
            lastContractView.MethodsToBuild = [new MethodProvider(previousSignature, MethodBodyStatement.Empty, lastContractView)];

            ModelTestHelper.SetLastContractView(modelFactory, lastContractView);
            modelFactory.Update(methods: [method]);

            var updateParameterNames = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "UpdateParameterNames",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(updateParameterNames, Is.Not.Null);

            updateParameterNames!.Invoke(new Management.Visitors.ModelFactoryVisitor(), [method]);

            var updatedMethod = modelFactory.Methods.Single();
            Assert.That(updatedMethod.Signature.Parameters.Select(p => p.Name), Is.EqualTo(new[] { "etag", "iPv4Address", "iPv6Address" }));

            var rendered = new TypeProviderWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain("string etag"));
            Assert.That(rendered, Does.Not.Contain("string eTag"));
        }

        [Test]
        public void KeepsExistingFactoryMethodsForSdkModels()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var signature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [new ParameterProvider("value", $"Value description", typeof(string))]);
            var method = new MethodProvider(signature, MethodBodyStatement.Empty, modelFactory);
            modelFactory.Update(methods: [method]);

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitType, Is.Not.Null);

            visitType!.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            Assert.That(modelFactory.Methods, Has.Count.EqualTo(1));
            Assert.That(modelFactory.Methods[0].Signature.Name, Is.EqualTo("TestModel"));
        }

        [TestCase("none")]
        [TestCase("generated")]
        [TestCase("custom")]
        public void RestoredFactoryPreservesOptionalCallsOnlyWithoutCompetingOverloads(string competitor)
        {
            var inputModel = InputFactory.Model("TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel],
                configurationJson: """{"package-name":"Samples"}""");
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var factory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var historical = new TestModelFactoryView(factory.Name);
            var signature = new MethodSignature("TestModel", $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static, model.Type, $"A test model.",
                [new ParameterProvider("value", $"Value.", typeof(string), Default)],
                [new AttributeStatement(typeof(ObsoleteAttribute), Literal("Historical factory."))]);
            historical.MethodsToBuild = [new MethodProvider(signature, MethodBodyStatement.Empty, historical)];
            ModelTestHelper.SetLastContractView(factory, historical);
            var competingSignature = new MethodSignature("TestModel", $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static, model.Type, $"A test model.",
                [
                    new ParameterProvider("value", $"Value.", typeof(string), Default),
                    new ParameterProvider("count", $"Count.", typeof(int?), Default)
                ]);
            factory.Update(methods: competitor == "generated"
                ? [new MethodProvider(competingSignature, MethodBodyStatement.Empty, factory)] : []);
            if (competitor == "custom")
            {
                var custom = new TestModelFactoryView(factory.Name);
                custom.MethodsToBuild = [new MethodProvider(competingSignature, MethodBodyStatement.Empty, custom)];
                ManagementMockHelpers.SetCustomCodeView(factory, custom);
            }

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType", BindingFlags.NonPublic | BindingFlags.Instance)!;
            visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [factory]);
            var restored = factory.Methods.Single(method => method.Signature.Parameters.Count == 1);
            Assert.Multiple(() =>
            {
                Assert.That(restored.Signature.Parameters.Single().DefaultValue is not null, Is.EqualTo(competitor == "none"));
                Assert.That(Management.Visitors.ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(restored),
                    Is.EqualTo(competitor != "none"));
                Assert.That(restored.Signature.Attributes, Does.Contain(signature.Attributes.Single()),
                    "Restoration must retain historical attributes in either case.");
                Assert.That(signature.Parameters.Single().DefaultValue, Is.SameAs(Default));
            });

            var generated = new TypeProviderWriter(factory).Write().Content;
            var root = CSharpSyntaxTree.ParseText(generated).GetRoot();
            root = root.ReplaceNodes(root.DescendantNodes().OfType<MethodDeclarationSyntax>(),
                (method, _) => method.WithBody(null)
                    .WithExpressionBody(SyntaxFactory.ArrowExpressionClause(SyntaxFactory.LiteralExpression(SyntaxKind.DefaultLiteralExpression)))
                    .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken)));
            var customSource = competitor == "custom"
                ? $"namespace {factory.Type.Namespace} {{ public static partial class {factory.Name} {{ public static global::Samples.Models.TestModel TestModel(string value = default, int? count = default) => default; }} }}"
                : "";
            var compilation = Helpers.BuildCompilation(
            [
                ("Factory.cs", root.ToFullString()),
                ("Custom.cs", customSource),
                ("Callers.cs", $$"""
                namespace Samples.Models { public class TestModel { } }
                public class Caller
                {
                    public object Omitted() => {{factory.Type.FullyQualifiedName}}.TestModel();
                    public object Supplied() => {{factory.Type.FullyQualifiedName}}.TestModel("value");
                }
                """)
            ]);
            Assert.That(compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error), Is.Empty,
                "Compile actual restored signatures to catch missing defaults and ambiguous omitted-argument calls.");
        }

        [TestCase(true, "none")]
        [TestCase(false, "none")]
        [TestCase(true, "suppressed")]
        [TestCase(false, "suppressed")]
        [TestCase(false, "generated")]
        [TestCase(false, "custom")]
        public void RestoredFactoryPreservesRealLastContractVisibility(bool historicallyHidden, string competitor)
        {
            var inputModel = InputFactory.Model("TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);
            var historicalAttribute = historicallyHidden
                ? "[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]"
                : "";
            var historicalDefault = historicallyHidden ? "" : " = default";
            var customization = competitor switch
            {
                "suppressed" => """
                    namespace Samples
                    {
                        [System.AttributeUsage(System.AttributeTargets.Class, AllowMultiple = true)]
                        internal sealed class CodeGenSuppressAttribute : System.Attribute
                        {
                            public CodeGenSuppressAttribute(string name, params System.Type[] parameterTypes) { }
                        }
                        [CodeGenSuppress("TestModel", typeof(string))]
                        public static partial class SamplesModelFactory { }
                    }
                    """,
                "custom" => """
                    namespace Samples
                    {
                        public static partial class SamplesModelFactory
                        {
                            public static Samples.Models.TestModel TestModel(string value = default) => default;
                        }
                    }
                    """,
                _ => ""
            };
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel],
                configurationJson: """{"package-name":"Samples"}""",
                customizationCompilation: () => customization.Length == 0 ? null : Helpers.BuildCompilation(
                [
                    ("Customization.cs", customization),
                    ("Model.cs", "namespace Samples.Models { public partial class TestModel { } }")
                ]),
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", $$"""
                    namespace Samples.Models { public partial class TestModel { } }
                    namespace Samples
                    {
                        public static partial class SamplesModelFactory
                        {
                            {{historicalAttribute}}
                            public static Samples.Models.TestModel TestModel(int? value{{historicalDefault}}) => default;
                        }
                    }
                    """)
                ]));
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            model.Update(@namespace: "Samples.Models");
            var factory = plugin.Object.TypeFactory.CreateModelFactory([inputModel]);
            Assert.That(factory.LastContractView, Is.Not.Null);
            if (competitor == "none")
            {
                factory.Update(methods: []);
            }
            else if (competitor == "suppressed")
            {
                Assert.That(factory.Methods, Is.Empty, "The actual custom attribute must suppress the current string overload.");
                Assert.That(factory.CustomCodeView!.Methods, Is.Empty, "A suppression is not a custom competing factory.");
            }

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType", BindingFlags.NonPublic | BindingFlags.Instance)!;
            visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [factory]);
            var restored = factory.Methods.Single(method => method.Signature.Parameters.Single().Type.IsValueType);
            var hasCompetitor = competitor is "generated" or "custom";
            Assert.Multiple(() =>
            {
                Assert.That(Management.Visitors.ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(restored),
                    Is.EqualTo(historicallyHidden || hasCompetitor));
                Assert.That(restored.Signature.Parameters.Single().DefaultValue is not null,
                    Is.EqualTo(!historicallyHidden && !hasCompetitor));
                Assert.That(factory.Methods.Count + (factory.CustomCodeView?.Methods.Count ?? 0),
                    Is.EqualTo(hasCompetitor ? 2 : 1));
            });

            var generated = new TypeProviderWriter(factory).Write().Content;
            var root = CSharpSyntaxTree.ParseText(generated).GetRoot();
            root = root.ReplaceNodes(root.DescendantNodes().OfType<MethodDeclarationSyntax>(),
                (method, _) => method.WithBody(null)
                    .WithExpressionBody(SyntaxFactory.ArrowExpressionClause(SyntaxFactory.LiteralExpression(SyntaxKind.DefaultLiteralExpression)))
                    .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken)));
            var omittedCall = !historicallyHidden || hasCompetitor
                ? $"public object Omitted() => {factory.Type.FullyQualifiedName}.TestModel();"
                : "";
            var compilation = Helpers.BuildCompilation(
            [
                ("Factory.cs", root.ToFullString()),
                ("Customization.cs", customization),
                ("Callers.cs", $$"""
                namespace Samples.Models { public partial class TestModel { } }
                public class Caller
                {
                    {{omittedCall}}
                    public object Supplied() => {{factory.Type.FullyQualifiedName}}.TestModel((int?)1);
                }
                """)
            ]);
            using var assembly = new MemoryStream();
            var result = compilation.Emit(assembly);
            Assert.That(result.Success, Is.True, string.Join(Environment.NewLine, result.Diagnostics));
            var methodSymbol = compilation.GetTypeByMetadataName(factory.Type.FullyQualifiedName)!
                .GetMembers("TestModel").OfType<IMethodSymbol>().Single(method => method.Parameters.Single().Type.IsValueType);
            var visibility = methodSymbol.GetAttributes().SingleOrDefault(attribute =>
                attribute.AttributeClass?.ToDisplayString() == typeof(System.ComponentModel.EditorBrowsableAttribute).FullName);
            Assert.That(visibility is not null, Is.EqualTo(historicallyHidden || hasCompetitor));
            if (visibility is not null)
            {
                var argument = visibility.ConstructorArguments.Single();
                Assert.Multiple(() =>
                {
                    Assert.That(argument.Kind, Is.EqualTo(TypedConstantKind.Enum));
                    Assert.That(argument.Value, Is.EqualTo((int)System.ComponentModel.EditorBrowsableState.Never));
                });
            }
        }

        [Test]
        public void RestoresMissingLastContractFactoryMethodsForSdkModels()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var lastContractView = new TestModelFactoryView(modelFactory.Name);
            var previousSignature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [new ParameterProvider("value", $"Value description", typeof(string))]);
            lastContractView.MethodsToBuild = [new MethodProvider(previousSignature, MethodBodyStatement.Empty, lastContractView)];
            ModelTestHelper.SetLastContractView(modelFactory, lastContractView);
            modelFactory.Update(methods: []);

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitType, Is.Not.Null);

            visitType!.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            Assert.That(modelFactory.Methods, Has.Count.EqualTo(1));
            Assert.That(modelFactory.Methods[0].Signature.Name, Is.EqualTo("TestModel"));
            Assert.That(Management.Visitors.ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(modelFactory.Methods[0]), Is.False);
            var rendered = new TypeProviderWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Not.Contain("EditorBrowsable"));
            Assert.That(rendered, Does.Contain("return new global::Samples.Models.TestModel"));
        }

        [Test]
        public void RestoringHiddenFactoryOverloadDoesNotMutateLastContractParameters()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previousParameter = new ParameterProvider(
                "value",
                $"Published parameter description.",
                typeof(string),
                Default,
                attributes: [new AttributeStatement(typeof(System.Diagnostics.CodeAnalysis.AllowNullAttribute))],
                property: model.Properties.Single(),
                initializationValue: Literal("initialized"),
                location: ParameterLocation.Query,
                wireInfo: new WireInformation(default, "publishedValue"),
                validation: ParameterValidationType.AssertNotNull,
                inputParameter: InputFactory.MethodParameter("value", InputPrimitiveType.String))
            {
                SpreadSource = model
            };
            var previousDescription = previousParameter.Description;
            var previousSignature = new MethodSignature(
                "TestModel",
                $"Published factory description.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"Published return description.",
                [previousParameter]);
            var lastContractView = new TestModelFactoryView(modelFactory.Name);
            lastContractView.MethodsToBuild = [new MethodProvider(previousSignature, MethodBodyStatement.Empty, lastContractView)];
            ModelTestHelper.SetLastContractView(modelFactory, lastContractView);
            var currentSignature = new MethodSignature(
                previousSignature.Name, previousSignature.Description, previousSignature.Modifiers,
                previousSignature.ReturnType, previousSignature.ReturnDescription,
                [
                    new ParameterProvider("value", $"Current value.", typeof(string), Default),
                    new ParameterProvider("count", $"Current count.", typeof(int?), Default)
                ]);
            modelFactory.Update(methods: [new MethodProvider(currentSignature, MethodBodyStatement.Empty, modelFactory)]);

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType", BindingFlags.NonPublic | BindingFlags.Instance)!;
            visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            var restoredMethod = modelFactory.Methods.Single(method => method.Signature.Parameters.Count == 1);
            var restoredParameter = restoredMethod.Signature.Parameters.Single();
            Assert.Multiple(() =>
            {
                Assert.That(Management.Visitors.ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(restoredMethod), Is.True);
                Assert.That(restoredParameter.DefaultValue, Is.Null,
                    "The restored hidden overload still requires an explicit argument.");
                Assert.That(restoredParameter, Is.Not.SameAs(previousParameter),
                    "A restored signature must own its mutable parameter providers.");
                Assert.That(restoredParameter.Name, Is.EqualTo(previousParameter.Name));
                Assert.That(restoredParameter.Type, Is.SameAs(previousParameter.Type));
                Assert.That(restoredParameter.Attributes, Is.SameAs(previousParameter.Attributes));
                Assert.That(restoredParameter.Property, Is.SameAs(previousParameter.Property));
                Assert.That(restoredParameter.InitializationValue, Is.SameAs(previousParameter.InitializationValue));
                Assert.That(restoredParameter.Location, Is.EqualTo(previousParameter.Location));
                Assert.That(restoredParameter.WireInfo, Is.SameAs(previousParameter.WireInfo));
                Assert.That(restoredParameter.Validation, Is.EqualTo(previousParameter.Validation));
                Assert.That(restoredParameter.InputParameter, Is.SameAs(previousParameter.InputParameter));
                Assert.That(restoredParameter.SpreadSource, Is.SameAs(previousParameter.SpreadSource));
                Assert.That(lastContractView.Methods.Single().Signature.Parameters.Single(), Is.SameAs(previousParameter));
                Assert.That(previousParameter.DefaultValue, Is.SameAs(Default),
                    "Requiring a hidden overload's arguments must not change published optionality.");
                Assert.That(previousParameter.Description, Is.SameAs(previousDescription),
                    "Regenerating documentation must not change the historical contract either.");
            });
        }

        [Test]
        public void RestoredHiddenFactoryOverloadRequiresAllParametersAndKeepsCurrentOverloadOptional()
        {
            // Regression for #63828: DataProtectionBackup replaces the nullable enum with a settings model.
            // MPG must restore the legacy CLR signature without giving it the current overload's defaults.
            var state = InputFactory.StringEnum(
                "BackupVaultImmutabilityState", [("Locked", "Locked")],
                isExtensible: true, clientNamespace: "Samples.Models");
            var softDeleteSettings = InputFactory.Model("BackupVaultSoftDeleteSettings", properties: []);
            var encryptionSettings = InputFactory.Model("BackupVaultEncryptionSettings", properties: []);
            var configuration = InputFactory.Model("ImmutabilityConfiguration", properties:
            [
                InputFactory.Property("type", InputPrimitiveType.String),
                InputFactory.Property("duration", InputPrimitiveType.Int32)
            ]);
            var immutabilitySettings = InputFactory.Model("ImmutabilitySettings", properties:
            [
                InputFactory.Property("state", state),
                InputFactory.Property("configuration", configuration)
            ]);
            var inputModel = InputFactory.Model("BackupVaultSecuritySettings", properties:
            [
                InputFactory.Property("softDeleteSettings", softDeleteSettings),
                InputFactory.Property("immutabilitySettings", immutabilitySettings),
                InputFactory.Property("encryptionSettings", encryptionSettings)
            ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel, softDeleteSettings, immutabilitySettings, encryptionSettings, configuration],
                inputEnums: () => [state],
                configurationJson: """{"package-name":"Samples"}""",
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", """
                    namespace Samples.Models
                    {
                        public partial class BackupVaultSecuritySettings { }
                        public partial class BackupVaultSoftDeleteSettings { }
                        public partial class BackupVaultEncryptionSettings { }
                        public readonly partial struct BackupVaultImmutabilityState { }
                    }
                    namespace Samples
                    {
                        public static partial class SamplesModelFactory
                        {
                            public static Samples.Models.BackupVaultSecuritySettings BackupVaultSecuritySettings(
                                Samples.Models.BackupVaultSoftDeleteSettings softDeleteSettings = default,
                                Samples.Models.BackupVaultImmutabilityState? immutabilityState = default,
                                Samples.Models.BackupVaultEncryptionSettings encryptionSettings = default) => default;
                        }
                    }
                    """)
                ]));
            var output = plugin.Object.OutputLibrary;
            var factory = output.TypeProviders.OfType<ModelFactoryProvider>().Single();
            Assert.That(factory.LastContractView, Is.Not.Null);

            var visitLibrary = typeof(LibraryVisitor).GetMethod(
                "VisitLibrary", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
            foreach (var visitor in plugin.Object.Visitors)
            {
                visitLibrary.Invoke(visitor, [output]);
            }
            ManagementMockHelpers.ProcessTypeForBackCompatibility(factory);
            var generated = plugin.Object.GetWriter(factory).Write().Content;

            var overloads = factory.Methods.Where(m => m.Signature.Name == "BackupVaultSecuritySettings").ToArray();
            Assert.That(overloads, Has.Length.EqualTo(2), generated);
            Assert.That(overloads.Select(m => m.Signature.Parameters[1].Type.Name),
                Is.EquivalentTo(new[] { "BackupVaultImmutabilityState", "ImmutabilitySettings" }), generated);
            var legacyOverload = overloads.Single(m => m.Signature.Parameters[1].Type.Name == "BackupVaultImmutabilityState");
            var currentOverload = overloads.Single(m => m.Signature.Parameters[1].Type.Name == "ImmutabilitySettings");
            Assert.Multiple(() =>
            {
                Assert.That(Management.Visitors.ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(legacyOverload), Is.True);
                Assert.That(Management.Visitors.ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(currentOverload), Is.False);
                Assert.That(legacyOverload.Signature.Parameters.Select(p => p.DefaultValue), Is.All.Null,
                    "Hidden compatibility overloads must require every parameter, as in TypeSpec #11832.");
                Assert.That(currentOverload.Signature.Parameters.Select(p => p.DefaultValue), Is.All.Not.Null,
                    "The new overload must retain defaults for its optional current-model parameters.");
            });
        }

        [Test]
        public void RestoredFactoryMethodRegeneratesDocumentationFromCurrentModel()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            model.FullConstructor.Signature.Parameters.Single(parameter => parameter.Name == "value")
                .Update(description: $"Current parameter summary.\nCurrent parameter details.");
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previousMethod = CreatePreviousFactoryMethod(
                modelFactory,
                model.Type,
                "value",
                $"Previous parameter summary.\n            Previous parameter details.");

            Assert.That(
                Management.Visitors.ModelFactoryBackwardCompatHelper.TryCreateBackwardCompatMethod(
                    previousMethod,
                    modelFactory,
                    out var restoredMethod),
                Is.True);

            var docs = DescribeDocs(restoredMethod!);

            Assert.That(docs, Does.Contain("TestModel description"));
            Assert.That(docs, Does.Contain("Current parameter summary."));
            Assert.That(docs, Does.Contain("Current parameter details."));
            Assert.That(docs, Does.Not.Contain("Previous model summary."));
            Assert.That(docs, Does.Not.Contain("Previous parameter summary."));
            Assert.That(docs, Does.Not.Contain("Previous parameter details."));
            Assert.That(docs, Does.Contain("A new global::Samples.Models.TestModel instance for mocking."));
            Assert.That(docs, Does.Not.Contain("Previous return summary."));
        }

        [Test]
        public void RestoredFactoryMethodSignatureCarriesCurrentModelDescription()
        {
            var restored = BuildRestoredMethodWithUnmatchedParameter(
                $"Legacy parameter summary.\n            Legacy parameter details.");

            // The signature is the single source of the docs, so it must carry the current model's description.
            // Leaving it empty is what let a later rebuild silently produce no summary at all.
            Assert.That(restored.Signature.Description?.ToString(), Is.EqualTo("TestModel description"));

            var docs = DescribeDocs(restored);
            Assert.That(docs, Does.Contain("TestModel description"));
            Assert.That(docs, Does.Not.Contain("Legacy parameter details."));
            Assert.That(docs, Does.Not.Contain("Previous model summary."));
            Assert.That(docs, Does.Not.Contain("Previous return summary."));
        }

        [Test]
        public void RestoredFactoryMethodDocumentationSurvivesBackwardCompatOverloadFixup()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previousMethod = CreatePreviousFactoryMethod(
                modelFactory,
                model.Type,
                "value",
                $"Previous parameter summary.\n            Previous parameter details.");

            Assert.That(
                Management.Visitors.ModelFactoryBackwardCompatHelper.TryCreateBackwardCompatMethod(
                    previousMethod,
                    modelFactory,
                    out var restoredMethod),
                Is.True);

            var primaryMethod = modelFactory.Methods.Single(
                method => !Management.Visitors.ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(method)
                    && method.Signature.Name == "TestModel");
            var docsBeforeFixup = DescribeDocs(restoredMethod!);

            Management.Visitors.ModelFactoryBackwardCompatHelper.FixModelFactoryBackwardCompatOverloads(
                [primaryMethod, restoredMethod!]);

            Assert.That(DescribeDocs(restoredMethod!), Is.EqualTo(docsBeforeFixup));
            Assert.That(docsBeforeFixup, Does.Not.Contain("Previous parameter details."));
        }

        [Test]
        public void RestoredFactoryMethodDropsUnmatchedLastContractDocumentation()
        {
            var restored = BuildRestoredMethodWithUnmatchedParameter(
                $"Legacy parameter summary.\n            \n             - First item.\n            Legacy parameter details.");
            var docs = DescribeDocs(restored);

            // The parameter no longer maps to the model, so there is no current description to regenerate. The
            // previous one is dropped rather than salvaged: it came back out of generated C# with its cref text
            // already lost and the writer's indentation baked in.
            Assert.That(docs, Does.Not.Contain("Legacy parameter"));
            Assert.That(docs, Does.Contain("<param name=\"legacyValue\">"));

            // Model factory methods are for mocking and never validate, so they must not document exceptions.
            Assert.That(restored.XmlDocs.Exceptions, Is.Empty);
        }

        [Test]
        public void RestoredFactoryMethodDocumentationIsIndependentOfLastContractIndentation()
        {
            // The indentation is varied on a parameter that still maps to the model as well as one that does not,
            // so this cannot pass merely because unmatched text is discarded.
            var firstDocs = DescribeDocs(BuildRestoredMethodWithIndentedLegacyDocs(
                $"Previous parameter summary.\n            Previous parameter details.",
                $"Legacy parameter summary.\n             - First item.\n            Legacy parameter details."));
            var secondDocs = DescribeDocs(BuildRestoredMethodWithIndentedLegacyDocs(
                $"Previous parameter summary.\n                        Previous parameter details.",
                $"Legacy parameter summary.\n                         - First item.\n                        Legacy parameter details."));

            Assert.That(secondDocs, Is.EqualTo(firstDocs));

            // The matched parameter is documented from the current model regardless of how the last contract was
            // indented, and no rendered line carries the writer's indentation. That growth is the #62444 regression.
            Assert.That(firstDocs, Does.Contain("Current parameter summary."));
            Assert.That(firstDocs, Does.Contain("Current parameter details."));
            Assert.That(firstDocs, Does.Not.Contain("Previous parameter details."));
            Assert.That(
                firstDocs.Split('\n').Any(line => line.StartsWith("      ")),
                Is.False,
                "regenerated documentation must not carry the last contract's continuation indentation");
        }

        [Test]
        public void DoesNotRestoreLastContractFactoryMethodsImplementedByCustomCode()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previousSignature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [new ParameterProvider("value", $"Value description", typeof(string))]);
            var lastContractView = new TestModelFactoryView(modelFactory.Name);
            lastContractView.MethodsToBuild = [new MethodProvider(previousSignature, MethodBodyStatement.Empty, lastContractView)];
            var customCodeView = new TestModelFactoryView(modelFactory.Name);
            customCodeView.MethodsToBuild = [new MethodProvider(previousSignature, MethodBodyStatement.Empty, customCodeView)];
            ModelTestHelper.SetLastContractView(modelFactory, lastContractView);
            ManagementMockHelpers.SetCustomCodeView(modelFactory, customCodeView);
            modelFactory.Update(methods: []);

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitType, Is.Not.Null);

            visitType!.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            Assert.That(modelFactory.Methods, Is.Empty);
        }

        [TestCase("StartTime", "startsOn", "startOn")]
        [TestCase("EndTime", "endsOn", "endOn")]
        [TestCase("ExpirationTime", "expiresOn", "expireOn")]
        [TestCase("AccessTierChangeTime", "accessTierChangedOn", "accessTierChangeOn")]
        [TestCase("LastSyncTimestamp", "lastSyncOn", "lastSyncTimestamp")]
        public void RebuildsPrimaryFactoryBodyWithPreservedDateTimeParameterName(
            string inputName,
            string normalizedName,
            string gaName)
        {
            var dateTimeType = new InputDateTimeType(
                DateTimeKnownEncoding.Rfc3339,
                "utcDateTime",
                "TypeSpec.utcDateTime",
                InputPrimitiveType.String);
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property(inputName, dateTimeType, serializedName: "unrelated_wire_name")]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var method = modelFactory.Methods.Single(m => m.Signature.ReturnType?.Name == "TestModel");
            method.Signature.Parameters.Single(p => p.Name == normalizedName).Update(name: gaName);
            method.Update(signature: method.Signature);

            Management.Visitors.ModelFactoryBackwardCompatHelper.FixModelFactoryConstructorCalls(modelFactory.Methods);

            var rendered = new TypeProviderWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain($"global::System.DateTimeOffset? {gaName} = default"));
            Assert.That(rendered, Does.Contain($"return new global::Samples.Models.TestModel({gaName},"));
        }

        [Test]
        public void DoesNotRestoreLastContractFactoryMethodsSuppressedByApiCompatBaseline()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);

            var baseline = ApiCompatBaseline.Parse(
            [
                $"MembersMustExist : Member '{ResolveModelFactoryFullName(inputModel)}.TestModel(System.String)' does not exist in the implementation but it does exist in the contract."
            ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel],
                apiCompatBaseline: baseline);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previousSignature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [new ParameterProvider("value", $"Value description", typeof(string))]);
            var lastContractView = new TestModelFactoryView(modelFactory.Name);
            lastContractView.MethodsToBuild = [new MethodProvider(previousSignature, MethodBodyStatement.Empty, lastContractView)];
            ModelTestHelper.SetLastContractView(modelFactory, lastContractView);
            modelFactory.Update(methods: []);

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitType, Is.Not.Null);

            visitType!.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            Assert.That(modelFactory.Methods, Is.Empty);
        }

        [Test]
        public void DoesNotRestoreLastContractFactoryMethodsReferencingSuppressedTypes()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);

            var baseline = ApiCompatBaseline.Parse(
            [
                "TypesMustExist : Type 'Samples.Models.RemovedModel' does not exist in the implementation but it does exist in the contract."
            ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel],
                apiCompatBaseline: baseline);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var removedType = new CSharpType(typeof(global::Samples.Models.RemovedModel));
            var previousSignature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [new ParameterProvider("removed", $"A parameter typed with a removed model.", removedType)]);
            var lastContractView = new TestModelFactoryView(modelFactory.Name);
            lastContractView.MethodsToBuild = [new MethodProvider(previousSignature, MethodBodyStatement.Empty, lastContractView)];
            ModelTestHelper.SetLastContractView(modelFactory, lastContractView);
            modelFactory.Update(methods: []);

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(visitType, Is.Not.Null);

            visitType!.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            Assert.That(modelFactory.Methods, Is.Empty);
        }

        [Test]
        public void ModelFactoryVisitorRebuildsPrimaryFactoryBodyFromCurrentConstructor()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                 properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String),
                    InputFactory.Property("name", InputPrimitiveType.String),
                ]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var idParameter = new ParameterProvider("id", $"", typeof(string));
            var nameParameter = new ParameterProvider("name", $"", typeof(string));
            var legacyParameter = new ParameterProvider("legacyValue", $"", typeof(string));
            var signature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [idParameter, nameParameter, legacyParameter]);
            var method = new MethodProvider(
                signature,
                Return(new NewInstanceExpression(model.Type, [nameParameter, idParameter])),
                modelFactory);
            modelFactory.Update(methods: [method]);

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType",
                BindingFlags.NonPublic | BindingFlags.Instance)!;
            visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            var rendered = new TypeProviderWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain("string legacyValue"));
            Assert.That(rendered, Does.Contain("return new global::Samples.Models.TestModel(id, name, ((global::System.Collections.Generic.IDictionary<string, global::System.BinaryData>)default));"));
        }

        [Test]
        public void ModelFactoryVisitorRebuildsReorderedNestedModelArgument()
        {
            var nestedModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("annotation", InputPrimitiveType.String)]);
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("properties", nestedModel),
                    InputFactory.Property("identity", InputPrimitiveType.String)
                ]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel, nestedModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var nestedProvider = plugin.Object.TypeFactory.CreateModel(nestedModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var annotationParameter = new ParameterProvider("annotation", $"", typeof(string), Default);
            var identityParameter = new ParameterProvider("identity", $"", typeof(string), Default);
            var signature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [annotationParameter, identityParameter]);
            var nestedArguments = nestedProvider.FullConstructor.Signature.Parameters
                .Select(parameter => parameter.Name == "annotation" ? annotationParameter : parameter.DefaultValue ?? Default)
                .ToArray();
            var reorderedArguments = model.FullConstructor.Signature.Parameters
                .Select(parameter => parameter.Name switch
                {
                    "properties" => (ValueExpression)identityParameter,
                    "identity" => New.Instance(nestedProvider.Type, nestedArguments),
                    _ => parameter.DefaultValue ?? Default
                })
                .ToArray();
            modelFactory.Update(methods:
                [new MethodProvider(signature, Return(New.Instance(model.Type, reorderedArguments)), modelFactory)]);

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType",
                BindingFlags.NonPublic | BindingFlags.Instance)!;
            visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            var visitedBody = modelFactory.Methods.Single().BodyStatements!.ToDisplayString();
            Assert.That(visitedBody, Does.Contain("new global::Samples.Models.TestProperties(annotation,"));
            var rendered = plugin.Object.GetWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain("new global::Samples.Models.TestProperties(annotation,"));
            Assert.That(rendered, Does.Contain("), identity,"));
        }

        [Test]
        public void ModelFactoryVisitorRebuildsReorderedArgumentsWithSameNestedModelType()
        {
            var nestedModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("annotation", InputPrimitiveType.String)]);
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("left", nestedModel),
                    InputFactory.Property("right", nestedModel)
                ]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel, nestedModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var nestedProvider = plugin.Object.TypeFactory.CreateModel(nestedModel)!;
            var leftProperty = model.Properties.Single(property => property.Name == "Left");
            var rightProperty = model.Properties.Single(property => property.Name == "Right");
            var annotationProperty = nestedProvider.Properties.Single(property => property.Name == "Annotation");
            var leftAnnotationParameter = new ParameterProvider(
                Azure.Generator.Management.Utilities.PropertyHelpers.GetCombinedPropertyName(annotationProperty, leftProperty).ToVariableName(),
                $"",
                typeof(string),
                Default);
            var rightAnnotationParameter = new ParameterProvider(
                Azure.Generator.Management.Utilities.PropertyHelpers.GetCombinedPropertyName(annotationProperty, rightProperty).ToVariableName(),
                $"",
                typeof(string),
                Default);
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var signature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [leftAnnotationParameter, rightAnnotationParameter]);
            ValueExpression BuildNested(ParameterProvider annotationParameter)
                => New.Instance(
                    nestedProvider.Type,
                    nestedProvider.FullConstructor.Signature.Parameters
                        .Select(parameter => parameter.Name == "annotation" ? annotationParameter : parameter.DefaultValue ?? Default)
                        .ToArray());
            var reorderedArguments = model.FullConstructor.Signature.Parameters
                .Select(parameter => parameter.Name switch
                {
                    "left" => BuildNested(rightAnnotationParameter),
                    "right" => BuildNested(leftAnnotationParameter),
                    _ => parameter.DefaultValue ?? Default
                })
                .ToArray();
            var method = new MethodProvider(signature, Return(New.Instance(model.Type, reorderedArguments)), modelFactory);
            modelFactory.Update(methods: [method]);

            var findOriginalArgumentIndex = typeof(Management.Visitors.ModelFactoryBackwardCompatHelper).GetMethod(
                "FindOriginalArgumentIndex",
                BindingFlags.NonPublic | BindingFlags.Static)!;
            var leftConstructorParameter = model.FullConstructor.Signature.Parameters.Single(parameter => parameter.Name == "left");
            var rightConstructorParameter = model.FullConstructor.Signature.Parameters.Single(parameter => parameter.Name == "right");
            Assert.That(findOriginalArgumentIndex.Invoke(null, [method, leftConstructorParameter, reorderedArguments]), Is.EqualTo(1));
            Assert.That(findOriginalArgumentIndex.Invoke(null, [method, rightConstructorParameter, reorderedArguments]), Is.EqualTo(0));

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType",
                BindingFlags.NonPublic | BindingFlags.Instance)!;
            visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            var visitedBody = modelFactory.Methods.Single().BodyStatements!.ToDisplayString();
            Assert.That(visitedBody, Does.Contain($"new global::Samples.Models.TestProperties({leftAnnotationParameter.Name},"));
            Assert.That(visitedBody, Does.Contain($"new global::Samples.Models.TestProperties({rightAnnotationParameter.Name},"));
            var rendered = plugin.Object.GetWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain($"new global::Samples.Models.TestProperties({leftAnnotationParameter.Name},"));
            Assert.That(rendered, Does.Contain($"new global::Samples.Models.TestProperties({rightAnnotationParameter.Name},"));
        }

        [Test]
        public void ModelFactoryVisitorAlwaysConstructsNestedModelForNonNullableValueParameter()
        {
            var nestedModel = InputFactory.Model(
                "TestProperties",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("annotation", InputPrimitiveType.String),
                    InputFactory.Property("count", InputPrimitiveType.Int32, isRequired: true)
                ]);
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("properties", nestedModel)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel, nestedModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            _ = plugin.Object.TypeFactory.CreateModel(nestedModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var annotationParameter = new ParameterProvider("annotation", $"", typeof(string), Default);
            var countParameter = new ParameterProvider("count", $"", typeof(int), Default);
            var signature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [annotationParameter, countParameter]);
            var constructorArguments = model.FullConstructor.Signature.Parameters
                .Select(parameter => parameter.Name == "properties" ? Default : parameter.DefaultValue ?? Default)
                .ToArray();
            modelFactory.Update(methods:
                [new MethodProvider(signature, Return(New.Instance(model.Type, constructorArguments)), modelFactory)]);

            var visitType = typeof(Management.Visitors.ModelFactoryVisitor).GetMethod(
                "VisitType",
                BindingFlags.NonPublic | BindingFlags.Instance)!;
            visitType.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            var rendered = plugin.Object.GetWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain("new global::Samples.Models.TestProperties(annotation, count,"));
            Assert.That(rendered, Does.Not.Contain("annotation is null) ? default"));
        }

        [Test]
        public void SkipsAmbiguousDuplicateFactoryParameters()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("name", InputPrimitiveType.String)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var firstNameParameter = new ParameterProvider("name", $"", typeof(string));
            var secondNameParameter = new ParameterProvider("name", $"", typeof(string));
            var signature = new MethodSignature(
                "TestModel",
                $"Creates a test model.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"A test model.",
                [firstNameParameter, secondNameParameter]);
            var method = new MethodProvider(
                signature,
                Return(new NewInstanceExpression(model.Type, [firstNameParameter])),
                modelFactory);
            modelFactory.Update(methods: [method]);

            Assert.DoesNotThrow(() => Management.Visitors.ModelFactoryBackwardCompatHelper.FixModelFactoryConstructorCalls(modelFactory.Methods));
        }

        [Test]
        public void RebuildsRenamedDateTimeDeserializeArgumentsAfterConstructorReorder()
        {
            var dateTimeType = new InputDateTimeType(
                DateTimeKnownEncoding.Rfc3339,
                "utcDateTime",
                "TypeSpec.utcDateTime",
                InputPrimitiveType.String);
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("startTime", dateTimeType, isRequired: true),
                    InputFactory.Property("endTime", dateTimeType, isRequired: true)
                ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var startProperty = model.Properties.Single(p => p.Name == "StartsOn");
            var endProperty = model.Properties.Single(p => p.Name == "EndsOn");
            var startVariable = startProperty.AsVariableExpression;
            var endVariable = endProperty.AsVariableExpression;
            startProperty.AsParameter.Update(name: "startOn");
            endProperty.AsParameter.Update(name: "endOn");

            var rebuiltModel = new Microsoft.TypeSpec.Generator.ClientModel.Providers.ScmModelProvider(inputModel);
            var rebuiltParameters = rebuiltModel.FullConstructor.Signature.Parameters;
            var rebuiltStartProperty = rebuiltModel.Properties.Single(p => p.Name == "StartsOn");
            var rebuiltEndProperty = rebuiltModel.Properties.Single(p => p.Name == "EndsOn");
            var rebuiltStart = new ParameterProvider(
                "startsOn", rebuiltStartProperty.Description!, rebuiltStartProperty.Type, property: rebuiltStartProperty);
            var rebuiltEnd = new ParameterProvider(
                "endsOn", rebuiltEndProperty.Description!, rebuiltEndProperty.Type, property: rebuiltEndProperty);
            var additionalData = rebuiltParameters.Single(p => p.Name == "additionalBinaryDataProperties");
            rebuiltModel.FullConstructor.Signature.Update(parameters: [rebuiltEnd, rebuiltStart, additionalData]);
            typeof(ModelProvider).GetField("_fullConstructor", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(model, rebuiltModel.FullConstructor);

            var additionalDataVariable = new VariableExpression(additionalData.Type, additionalData.Name);
            var method = new MethodProvider(
                new MethodSignature(
                    "DeserializeTestModel",
                    null,
                    MethodSignatureModifiers.Internal | MethodSignatureModifiers.Static,
                    model.Type,
                    null,
                    []),
                Return(new NewInstanceExpression(model.Type, [startVariable, endVariable, additionalDataVariable])),
                model);

            Management.Visitors.SerializationConstructorCallHelper.FixConstructorCalls([method]);

            var rendered = method.BodyStatements!.ToDisplayString();
            Assert.That(rendered, Does.Contain("new global::Samples.Models.TestModel(endOn, startOn, additionalBinaryDataProperties)"));
        }

        [Test]
        public void RebuildsDeserializeConstructorCallFromCurrentConstructor()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String),
                    InputFactory.Property("name", InputPrimitiveType.String),
                ]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var id = new VariableExpression(typeof(string), "id");
            var name = new VariableExpression(typeof(string), "name");
            var staleNameDeclaration = Declare("name0", typeof(string), Default, out var staleName);
            var method = new MethodProvider(
                new MethodSignature(
                    "DeserializeTestModel",
                    null,
                    MethodSignatureModifiers.Internal | MethodSignatureModifiers.Static,
                    model.Type,
                    null,
                    []),
                MethodBodyStatement.Empty,
                modelFactory);
            method.Update(
                signature: method.Signature,
                bodyStatements: new MethodBodyStatement[]
                {
                    staleNameDeclaration,
                    Return(new NewInstanceExpression(model.Type, [id, name, staleName]))
                });
            modelFactory.Update(methods: [method]);

            Management.Visitors.SerializationConstructorCallHelper.FixConstructorCalls(modelFactory.Methods);

            var rendered = new TypeProviderWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Not.Contain("name0"));
            Assert.That(rendered, Does.Contain("return new global::Samples.Models.TestModel(id, name, ((global::System.Collections.Generic.IDictionary<string, global::System.BinaryData>)default));"));
        }

        [Test]
        public void RebuildsDeserializeConstructorCallWithCasingOnlyDifference()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("vmwareId", InputPrimitiveType.String),
                ]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            model.FullConstructor.Signature.Parameters[0].Update(name: "vMwareId");
            var vmwareId = new VariableExpression(typeof(string), "vmwareId");
            var method = new MethodProvider(
                new MethodSignature(
                    "DeserializeTestModel",
                    null,
                    MethodSignatureModifiers.Internal | MethodSignatureModifiers.Static,
                    model.Type,
                    null,
                    []),
                Return(new NewInstanceExpression(model.Type, [vmwareId])),
                modelFactory);
            modelFactory.Update(methods: [method]);

            Management.Visitors.SerializationConstructorCallHelper.FixConstructorCalls(modelFactory.Methods);

            var rendered = new TypeProviderWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain("return new global::Samples.Models.TestModel(vmwareId, ((global::System.Collections.Generic.IDictionary<string, global::System.BinaryData>)default));"));
        }

        [Test]
        public void RebuildsDeserializeConstructorCallPrefersExactCasing()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("vmwareId", InputPrimitiveType.String),
                ]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var legacyVmwareId = new VariableExpression(typeof(string), "vMwareId");
            var vmwareId = new VariableExpression(typeof(string), "vmwareId");
            var method = new MethodProvider(
                new MethodSignature(
                    "DeserializeTestModel",
                    null,
                    MethodSignatureModifiers.Internal | MethodSignatureModifiers.Static,
                    model.Type,
                    null,
                    []),
                Return(new NewInstanceExpression(model.Type, [legacyVmwareId, vmwareId])),
                modelFactory);
            modelFactory.Update(methods: [method]);

            Management.Visitors.SerializationConstructorCallHelper.FixConstructorCalls(modelFactory.Methods);

            var rendered = new TypeProviderWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain("return new global::Samples.Models.TestModel(vmwareId, ((global::System.Collections.Generic.IDictionary<string, global::System.BinaryData>)default));"));
            Assert.That(rendered, Does.Not.Contain("TestModel(vMwareId"));
        }

        private static MethodProvider CreatePreviousFactoryMethod(
            TypeProvider modelFactory,
            CSharpType returnType,
            string parameterName,
            FormattableString parameterDescription)
        {
            var previousSignature = new MethodSignature(
                "TestModel",
                $"Previous model summary.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                returnType,
                $"Previous return summary.",
                [new ParameterProvider(parameterName, parameterDescription, typeof(string))]);
            var lastContractView = new TestModelFactoryView(modelFactory.Name);
            return new MethodProvider(previousSignature, MethodBodyStatement.Empty, lastContractView);
        }

        private static MethodProvider BuildRestoredMethodWithUnmatchedParameter(
            FormattableString parameterDescription)
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;

            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previousMethod = CreatePreviousFactoryMethod(
                modelFactory,
                model.Type,
                "legacyValue",
                parameterDescription);

            Assert.That(
                Management.Visitors.ModelFactoryBackwardCompatHelper.TryCreateBackwardCompatMethod(
                    previousMethod,
                    modelFactory,
                    out var restoredMethod),
                Is.True);

            return restoredMethod!;
        }

        private static MethodProvider BuildRestoredMethodWithIndentedLegacyDocs(
            FormattableString matchedLegacyDescription,
            FormattableString unmatchedLegacyDescription)
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            var model = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            model.FullConstructor.Signature.Parameters.Single(parameter => parameter.Name == "value")
                .Update(description: $"Current parameter summary.\nCurrent parameter details.");

            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var previousSignature = new MethodSignature(
                "TestModel",
                $"Previous model summary.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static,
                model.Type,
                $"Previous return summary.",
                [
                    new ParameterProvider("value", matchedLegacyDescription, typeof(string)),
                    new ParameterProvider("legacyValue", unmatchedLegacyDescription, typeof(string))
                ]);
            var lastContractView = new TestModelFactoryView(modelFactory.Name);
            var previousMethod = new MethodProvider(previousSignature, MethodBodyStatement.Empty, lastContractView);

            Assert.That(
                Management.Visitors.ModelFactoryBackwardCompatHelper.TryCreateBackwardCompatMethod(
                    previousMethod,
                    modelFactory,
                    out var restoredMethod),
                Is.True);

            return restoredMethod!;
        }

        private static string DescribeDocs(MethodProvider method)
        {
            var builder = new StringBuilder();
            builder.AppendLine("<summary>");
            foreach (var line in method.XmlDocs.Summary?.Lines ?? [])
            {
                builder.AppendLine(line.ToString());
            }

            foreach (var parameter in method.XmlDocs.Parameters)
            {
                builder.AppendLine($"<param name=\"{parameter.Parameter.Name}\">");
                foreach (var line in parameter.Lines)
                {
                    builder.AppendLine(line.ToString());
                }
            }

            if (method.XmlDocs.Returns is not null)
            {
                builder.AppendLine("<returns>");
                foreach (var line in method.XmlDocs.Returns.Lines)
                {
                    builder.AppendLine(line.ToString());
                }
            }

            return builder.ToString().Replace("\r\n", "\n");
        }

        /// <summary>
        /// Loads the mock plugin once purely to discover the fully-qualified name the model factory will be given,
        /// so a baseline entry can be written for it before the plugin is reloaded with that baseline attached.
        /// </summary>
        private static string ResolveModelFactoryFullName(InputModelType inputModel)
        {
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            return plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single().Type.FullyQualifiedName;
        }

        private class TestModelFactoryView : TypeProvider
        {
            private readonly string _name;

            public TestModelFactoryView(string name)
            {
                _name = name;
            }

            public MethodProvider[] MethodsToBuild { get; set; } = [];

            protected override string BuildName() => _name;

            protected override string BuildRelativeFilePath() => $"{Name}.cs";

            protected override MethodProvider[] BuildMethods() => MethodsToBuild;
        }

        [Test]
        public void PrimaryFactoryMethodDocumentationSurvivesConstructorCallFixup()
        {
            var inputModel = InputFactory.Model(
                "TestModel",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [inputModel]);
            _ = plugin.Object.TypeFactory.CreateModel(inputModel)!;
            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();

            var before = DescribeDocs(modelFactory.Methods.Single());
            Assert.That(before, Does.Contain("TestModel description"));

            Management.Visitors.ModelFactoryBackwardCompatHelper.FixModelFactoryConstructorCalls(modelFactory.Methods);

            // Rebuilding the constructor call only changes the body. The summary that core attached to the primary
            // factory method lives on the XmlDocProvider, not on the (empty) signature description, so a signature
            // round-trip would silently erase it.
            Assert.That(DescribeDocs(modelFactory.Methods.Single()), Is.EqualTo(before));
        }
}
}

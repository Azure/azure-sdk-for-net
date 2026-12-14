// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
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
        public void WriterDoesNotRewriteEnumDiscriminatorFactoryBody(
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
            var originalBody = method.BodyStatements;
            Assert.That(method.BodyStatements!.ToDisplayString(), Does.Contain(conversion),
                "Model factories must keep discriminator conversion in the generated body.");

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

            Assert.That(method.BodyStatements, Is.SameAs(originalBody));
            var afterWrite = method.BodyStatements!.ToDisplayString();
            Assert.That(afterWrite, Does.Contain(conversion));
            _ = plugin.Object.GetWriter(modelFactory).Write();
            Assert.That(method.BodyStatements!.ToDisplayString(), Is.EqualTo(afterWrite));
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

            ManagementMockHelpers.ProcessTypeForBackCompatibility(modelFactory);
            visitType!.Invoke(new Management.Visitors.ModelFactoryVisitor(), [modelFactory]);

            Assert.That(modelFactory.Methods, Has.Count.EqualTo(1));
            Assert.That(modelFactory.Methods[0].Signature.Name, Is.EqualTo("TestModel"));
            Assert.That(Management.Visitors.ModelFactoryBackwardCompatHelper.IsBackwardCompatMethod(modelFactory.Methods[0]), Is.True);
            var rendered = new TypeProviderWriter(modelFactory).Write().Content;
            Assert.That(rendered, Does.Contain("EditorBrowsable"));
            Assert.That(rendered, Does.Contain("EditorBrowsableState.Never"));
            Assert.That(rendered, Does.Contain("return new global::Samples.Models.TestModel"));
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
        public void WriterDoesNotRewritePrimaryFactoryBody(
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
            var originalBody = method.BodyStatements;
            method.Signature.Parameters.Single(p => p.Name == normalizedName).Update(name: gaName);
            method.Update(signature: method.Signature);

            _ = plugin.Object.GetWriter(modelFactory).Write();

            Assert.That(method.BodyStatements, Is.SameAs(originalBody));
            Assert.That(method.BodyStatements!.ToDisplayString(), Does.Contain(gaName));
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
    }
}

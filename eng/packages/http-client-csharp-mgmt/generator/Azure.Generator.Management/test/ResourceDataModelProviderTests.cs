// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Providers;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Azure.Generator.Management.Visitors;
using Azure.Generator.Management;
using Azure.Generator.MgmtTypeSpec.Tests;
using Azure.Generator.MgmtTypeSpec.Tests.Models;
using Azure.ResourceManager;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using NUnit.Framework;
using System.ClientModel.Primitives;
using System.Text.Json;

namespace Azure.Generator.Mgmt.Tests
{
    public class ResourceDataModelProviderTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void ResourceDataSafeFlattenHonorsPerInnerModelPolicy(bool disableSafeFlatten)
        {
            var first = InputFactory.Model("FirstDetails", properties:
                [InputFactory.Property("value", InputPrimitiveType.String, isRequired: true)]);
            var second = InputFactory.Model("SecondDetails", properties:
                [InputFactory.Property("label", InputPrimitiveType.String, isRequired: true)],
                decorators:
                [
                    new InputDecoratorInfo("Azure.ClientGenerator.Core.@clientOption", new Dictionary<string, BinaryData>
                    {
                        ["name"] = BinaryData.FromObjectAsJson("disable-safe-flatten"),
                        ["value"] = BinaryData.FromObjectAsJson(disableSafeFlatten),
                        ["scope"] = BinaryData.FromObjectAsJson("csharp")
                    })
                ]);
            var (client, models) = InputResourceData.ClientWithResource(isInputModel: true,
                additionalProperties:
                [
                    InputFactory.Property("first", first, isRequired: true),
                    InputFactory.Property("second", second, isRequired: true)
                ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [.. models, first, second], clients: () => [client]);

            var model = plugin.Object.TypeFactory.CreateModel(models.Single())!;

            Assert.That(model, Is.TypeOf<ResourceDataModelProvider>());
            Assert.That(plugin.Object.InputLibrary.SafeFlattenDisabledModels.Contains(second), Is.EqualTo(disableSafeFlatten));
            Assert.That(model.Properties.OfType<FlattenedPropertyProvider>().Select(p => p.Name),
                Is.EqualTo(disableSafeFlatten ? new[] { "FirstValue" } : new[] { "FirstValue", "SecondLabel" }));
            var firstWrapper = model.Properties.Single(p => p.Name == "First");
            var secondWrapper = model.Properties.Single(p => p.Name == "Second");
            Assert.That(firstWrapper.Modifiers, Is.EqualTo(MethodSignatureModifiers.Internal));
            Assert.That(secondWrapper.Modifiers, Is.EqualTo(disableSafeFlatten
                ? MethodSignatureModifiers.Public : MethodSignatureModifiers.Internal));
            Assert.That(model.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                .Signature.Parameters.Select(p => p.Name),
                Is.EqualTo(disableSafeFlatten ? new[] { "firstValue", "second" } : new[] { "firstValue", "secondLabel" }));
            Assert.That(model.FullConstructor.Signature.Parameters.Any(p => p.Property == firstWrapper), Is.True);
            Assert.That(model.FullConstructor.Signature.Parameters.Any(p => p.Property == secondWrapper), Is.True);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ResourceDataExplicitFlattenIgnoresSafeFlattenOptOut(bool multipleLeaves)
        {
            var value = InputFactory.Property("value", InputPrimitiveType.String, isRequired: true);
            var inner = InputFactory.Model("PayloadDetails", properties: multipleLeaves
                ? [value, InputFactory.Property("count", InputPrimitiveType.Int32, isRequired: true)]
                : [value],
                decorators:
                [
                    new InputDecoratorInfo("Azure.ClientGenerator.Core.@clientOption", new Dictionary<string, BinaryData>
                    {
                        ["name"] = BinaryData.FromObjectAsJson("disable-safe-flatten"),
                        ["value"] = BinaryData.FromObjectAsJson(true),
                        ["scope"] = BinaryData.FromObjectAsJson("csharp")
                    })
                ]);
            var wrapper = InputFactory.Property("payload", inner, isRequired: true);
            typeof(InputModelProperty).GetProperty(nameof(InputModelProperty.Flatten))!.SetValue(wrapper, true);
            var (client, models) = InputResourceData.ClientWithResource(isInputModel: true,
                additionalProperties: [wrapper]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [.. models, inner], clients: () => [client]);

            var model = plugin.Object.TypeFactory.CreateModel(models.Single())!;

            Assert.That(model, Is.TypeOf<ResourceDataModelProvider>());
            Assert.That(plugin.Object.InputLibrary.SafeFlattenDisabledModels, Has.Member(inner));
            var projections = model.Properties.OfType<FlattenedPropertyProvider>().ToArray();
            Assert.That(projections.Select(p => p.Name),
                Is.EqualTo(multipleLeaves ? new[] { "Value", "Count" } : new[] { "Value" }));
            var storage = model.Properties.Single(p => p.Name == "Payload");
            Assert.That(storage.Modifiers, Is.EqualTo(MethodSignatureModifiers.Internal));
            Assert.That(projections.All(p => p.Path[0] == storage), Is.True);
            Assert.That(model.Constructors.Single(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                .Signature.Parameters.Select(p => p.Name),
                Is.EqualTo(multipleLeaves ? new[] { "value", "count" } : new[] { "value" }));
            Assert.That(model.FullConstructor.Signature.Parameters.Any(p => p.Property == storage), Is.True);
        }

        [TestCase("J")]
        [TestCase("W")]
        public void GeneratedArmModelsPreserveInheritedIdentity(string format)
        {
            VerifyInheritedIdentityRoundTrip<PrivateLink>(format);
            VerifyInheritedIdentityRoundTrip<SampleData>(format);
        }

        private static void VerifyInheritedIdentityRoundTrip<T>(string format)
            where T : ResourceData, IPersistableModel<T>
        {
            const string id = "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/test/providers/Microsoft.Test/widgets/widget";
            var payload = BinaryData.FromString($$"""
                {
                    "id": "{{id}}",
                    "name": "widget",
                    "type": "Microsoft.Test/widgets",
                    "systemData": { "createdBy": "test" },
                    "location": "westus",
                    "tags": { "key": "value" }
                }
                """);
            var model = ModelReaderWriter.Read<T>(payload, new ModelReaderWriterOptions(format))!;

            Assert.Multiple(() =>
            {
                Assert.That(model.Id.ToString(), Is.EqualTo(id));
                Assert.That(model.Name, Is.EqualTo("widget"));
                Assert.That(model.ResourceType.ToString(), Is.EqualTo("Microsoft.Test/widgets"));
                Assert.That(model.SystemData.CreatedBy, Is.EqualTo("test"));
            });

            using var persistent = JsonDocument.Parse(ModelReaderWriter.Write(model, new ModelReaderWriterOptions("J")));
            Assert.That(persistent.RootElement.GetProperty("id").GetString(), Is.EqualTo(id));
            Assert.That(persistent.RootElement.GetProperty("name").GetString(), Is.EqualTo("widget"));
            Assert.That(persistent.RootElement.GetProperty("type").GetString(), Is.EqualTo("Microsoft.Test/widgets"));
            Assert.That(persistent.RootElement.GetProperty("systemData").GetProperty("createdBy").GetString(), Is.EqualTo("test"));

            using var wire = JsonDocument.Parse(ModelReaderWriter.Write(model, new ModelReaderWriterOptions("W")));
            foreach (var name in new[] { "id", "name", "type", "systemData" })
            {
                Assert.That(wire.RootElement.TryGetProperty(name, out _), Is.False, name);
            }
        }

        [Test]
        public void DiscriminatedArmModelRetainsUnknownVariantBaseDuringFactoryRegistration()
        {
            var armBase = InputFactory.Model(
                "Resource",
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true)
                ],
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            typeof(InputModelType).GetProperty(nameof(InputModelType.CrossLanguageDefinitionId))!
                .GetSetMethod(true)!
                .Invoke(armBase, ["Azure.ResourceManager.CommonTypes.Resource"]);
            var derived = InputFactory.Model(
                "ConcreteDevice",
                discriminatedKind: "concrete",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var model = InputFactory.Model(
                "Device",
                properties: [InputFactory.Property("kind", InputPrimitiveType.String, isRequired: true, isDiscriminator: true)],
                baseModel: armBase,
                discriminatedModels: new Dictionary<string, InputModelType> { ["concrete"] = derived },
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [armBase, model, derived]);

            var provider = plugin.Object.TypeFactory.CreateModel(model)!;
            var unknown = provider.DerivedModels.Single(m => m.IsUnknownDiscriminatorModel);

            Assert.That(unknown.Type.BaseType, Is.EqualTo(provider.Type));
            foreach (var serialization in unknown.SerializationProviders)
            {
                Assert.DoesNotThrow(() => plugin.Object.GetWriter(serialization).Write());
            }
        }

        [Test]
        public void ResourceDataModelProviderAvoidsStaleResourceClientCustomCodeView()
        {
            var (client, models) = InputResourceData.ClientWithResource();
            var resourceModel = models.Single();
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);

            var modelProvider = new ResourceDataModelProvider(resourceModel);

            Assert.That(modelProvider.Name, Is.EqualTo("ResponseTypeData"));
            Assert.That(modelProvider.CustomCodeView, Is.Null);
            Assert.That(modelProvider.BaseType?.FrameworkType, Is.Not.EqualTo(typeof(ArmResource)));
        }

        [Test]
        public void NewResourceDataRequestNamesRetainSuffixNormalization()
        {
            var (client, models) = InputResourceData.ClientWithResource(
                resourceName: "WidgetRequest",
                resourceModelName: "WidgetRequest");
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);

            var provider = plugin.Object.TypeFactory.CreateModel(models.Single());

            Assert.That(provider, Is.TypeOf<ResourceDataModelProvider>());
            Assert.That(provider!.Name, Is.EqualTo("WidgetContentData"));
            Assert.That(provider.LastContractView, Is.Null);
        }

        [TestCase("ResponseType")]
        public void ResourceDataPropertiesResolveLastContractAfterNamespaceVisitor(string resourceName)
        {
            var dateTime = new InputDateTimeType(
                DateTimeKnownEncoding.Rfc3339,
                "utcDateTime",
                "TypeSpec.utcDateTime",
                InputPrimitiveType.String);
            var baseModel = InputFactory.Model(
                "ResourceBase",
                clientNamespace: "Azure.ResourceManager.Test",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties: []);
            var (client, models) = InputResourceData.ClientWithResource(
                resourceName: resourceName,
                additionalProperties:
                [
                    InputFactory.Property("startTime", dateTime, isReadOnly: true),
                    InputFactory.Property("endTime", dateTime, isReadOnly: true)
                ],
                baseModel: baseModel,
                resourceModelName: resourceName);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client],
                primaryNamespace: "Azure.ResourceManager.Test",
                configurationJson: "{ \"package-name\": \"sample-library\", \"model-namespace\": true }",
                lastContractCompilation: () => Helpers.BuildCompilation(
                [
                    ("LastContract.cs", $$"""
                        namespace Azure.ResourceManager.Test
                        {
                            public class {{resourceName}}Data
                            {
                                public System.DateTimeOffset? StartOn { get; }
                                public System.DateTimeOffset? EndOn { get; }
                            }
                        }
                        """)
                ]));

            var provider = plugin.Object.TypeFactory.CreateModel(models.Single(m => m.Name == resourceName));

            Assert.That(provider, Is.TypeOf<ResourceDataModelProvider>());
            Assert.That(provider!.Name, Is.EqualTo($"{resourceName}Data"));
            Assert.That(provider.Type.Namespace, Is.EqualTo("Azure.ResourceManager.Test"));
            Assert.That(provider.LastContractView, Is.Not.Null);
            Assert.That(provider.Properties.Select(p => p.Name), Does.Contain("StartOn"));
            Assert.That(provider.Properties.Select(p => p.Name), Does.Contain("EndOn"));
            Assert.That(provider.Properties.Select(p => p.Name), Does.Not.Contain("StartsOn"));
            Assert.That(provider.Properties.Select(p => p.Name), Does.Not.Contain("EndsOn"));
        }

        [Test]
        public void ResourceDataModelUsesTrackedResourceDataBase()
        {
            var trackedResourceModel = InputFactory.Model(
                "TrackedResource",
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("location", InputPrimitiveType.String),
                ],
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            typeof(InputModelType).GetProperty(nameof(InputModelType.CrossLanguageDefinitionId))!
                .GetSetMethod(true)!
                .Invoke(trackedResourceModel, ["Azure.ResourceManager.CommonTypes.TrackedResource"]);

            var resourceModel = InputFactory.Model(
                "NewRelicMonitorResource",
                properties: [InputFactory.Property("properties", InputPrimitiveType.String)],
                baseModel: trackedResourceModel,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [trackedResourceModel, resourceModel]);

            var modelProvider = new ModelProvider(resourceModel);
            Assert.That(modelProvider.Name, Is.EqualTo("NewRelicMonitorResource"));
            Assert.That(modelProvider.BaseType?.AreNamesEqual(new CSharpType(typeof(TrackedResourceData))), Is.True);
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void ResourceDataModelWithTrackedResourceBaseFiltersInheritedPropertiesAndOverridesSerialization(bool isReadOnly, bool renamedOriginalName)
        {
            var trackedResourceModel = InputFactory.Model(
                "TrackedResource",
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("systemData", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("location", InputPrimitiveType.String),
                    InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String)),
                ],
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            typeof(InputModelType).GetProperty(nameof(InputModelType.CrossLanguageDefinitionId))!
                .GetSetMethod(true)!
                .Invoke(trackedResourceModel, ["Azure.ResourceManager.CommonTypes.TrackedResource"]);

            var nameAlias = InputFactory.Property("name0", InputPrimitiveType.String, isReadOnly: isReadOnly, wireName: "name", serializedName: "name");
            if (renamedOriginalName)
            {
                nameAlias.Update(originalName: "name");
            }
            var resourceModel = InputFactory.Model(
                "PrivateCloud",
                properties:
                [
                    nameAlias,
                    InputFactory.Property("properties", InputPrimitiveType.String),
                ],
                baseModel: trackedResourceModel,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [trackedResourceModel, resourceModel]);
            var trackedResourceType = new CSharpType(typeof(TrackedResourceData));
            ManagementClientGenerator.Instance.TypeFactory.CSharpTypeMap[trackedResourceType] =
                ManagementClientGenerator.Instance.TypeFactory.CreateModel(trackedResourceModel)!;

            var resourceDataModel = new ResourceDataModelProvider(resourceModel);
            // Reproduce the real generation ordering where constructors and serialization can be
            // built before inherited ARM properties are removed by the visitor.
            _ = resourceDataModel.Constructors;
            _ = resourceDataModel.SerializationProviders.SelectMany(s => s.Methods).ToArray();

            var visitor = new TestableInheritableSystemObjectModelVisitor();
            var result = visitor.InvokePreVisitModel(resourceModel, resourceDataModel);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.BaseModelProvider, Is.InstanceOf<SystemObjectModelProvider>());
            var propertyNames = result.Properties.Select(p => p.Name).ToList();
            Assert.That(propertyNames, Does.Not.Contain("Id"));
            Assert.That(propertyNames, Does.Not.Contain("Name"));
            Assert.That(propertyNames, Does.Not.Contain("ResourceType"));
            Assert.That(propertyNames, Does.Not.Contain("SystemData"));
            Assert.That(propertyNames, Does.Not.Contain("Tags"));
            Assert.That(propertyNames, Does.Not.Contain("Location"));
            Assert.That(propertyNames.Contains("Name0"), Is.EqualTo(!renamedOriginalName));
            Assert.That(propertyNames, Does.Contain("Properties"));

            var serialization = result.SerializationProviders.OfType<MrwSerializationTypeDefinition>().Single();
            var jsonModelWriteCore = serialization.Methods.Single(m => m.Signature.Name == "JsonModelWriteCore");
            Assert.That(jsonModelWriteCore.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Override), Is.True);

            var modelContent = new TypeProviderWriter(result).Write().Content;
            if (renamedOriginalName)
            {
                Assert.That(modelContent, Does.Not.Contain("Name0"));
            }
            else
            {
                Assert.That(modelContent, Does.Contain("Name0"));
            }

            var serializationContent = new TypeProviderWriter(serialization).Write().Content;
            Assert.That(serializationContent, Does.Contain("protected override void JsonModelWriteCore"));
            Assert.That(serializationContent, Does.Contain("base.JsonModelWriteCore(writer, options);"));
            if (renamedOriginalName)
            {
                Assert.That(serializationContent, Does.Not.Contain("Name0"));
                Assert.That(result.Constructors.SelectMany(constructor => constructor.Signature.Parameters).Select(parameter => parameter.Name),
                    Does.Not.Contain("name0"));
            }
        }

        [Test]
        public void ResourceDataReferencesUseRootNamespaceForEquivalentInputModelInstances()
        {
            var (client, models) = InputResourceData.ClientWithResource();
            var resourceModel = models.Single();
            var equivalentResourceModel = InputFactory.Model(resourceModel.Name);
            var referencingModel = InputFactory.Model(
                "ApplicableScheduleProperties",
                properties: [InputFactory.Property("labVmsShutdown", equivalentResourceModel)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [resourceModel, referencingModel],
                clients: () => [client]);

            var referencingModelProvider = plugin.Object.TypeFactory.CreateModel(referencingModel);

            Assert.That(referencingModelProvider, Is.Not.Null);
            var modelContent = new TypeProviderWriter(referencingModelProvider!).Write().Content;
            Assert.That(modelContent, Does.Contain("global::Samples.ResponseTypeData"));
            Assert.That(modelContent, Does.Not.Contain("global::Samples.Models.ResponseTypeData"));

            var serialization = referencingModelProvider!.SerializationProviders.OfType<MrwSerializationTypeDefinition>().Single();
            var serializationContent = new TypeProviderWriter(serialization).Write().Content;
            Assert.That(serializationContent, Does.Contain("global::Samples.ResponseTypeData"));
            Assert.That(serializationContent, Does.Not.Contain("global::Samples.Models.ResponseTypeData"));
        }

        [Test]
        public void ResourceDataSerializationUsesRootNamespaceForSelfReferences()
        {
            var (client, models) = InputResourceData.ClientWithResource();
            var resourceModel = models.Single();
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client]);

            var resourceDataModel = plugin.Object.TypeFactory.CreateModel(resourceModel);
            Assert.That(resourceDataModel, Is.Not.Null);

            var visitor = new TestableResourceVisitor();
            var result = visitor.InvokeVisitType(resourceDataModel!);
            var serialization = result!.SerializationProviders.OfType<MrwSerializationTypeDefinition>().Single();
            var serializationContent = new TypeProviderWriter(serialization).Write().Content;

            Assert.That(serializationContent, Does.Not.Contain("Models.ResponseTypeData"));
            Assert.That(serializationContent, Does.Not.Contain("global::Samples.Models.ResponseTypeData"));
        }

        [Test]
        public void ResourceDataModelUsesCustomizationNamespace()
        {
            var (client, models) = InputResourceData.ClientWithResource();
            var resourceModel = models.Single();
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client]);

            var modelProvider = plugin.Object.TypeFactory.CreateModel(resourceModel)!;
            ManagementMockHelpers.SetCustomCodeView(modelProvider, new ModelsNamespaceCustomCodeView());

            var visitor = new TestableResourceVisitor();
            var result = visitor.InvokeVisitType(modelProvider);

            Assert.That(result!.Type.Namespace, Is.EqualTo("Samples.Models"));
            Assert.That(result.SerializationProviders.Select(s => s.Type.Namespace), Is.All.EqualTo("Samples.Models"));
        }

        [Test]
        public void DerivedSerializationFromResponseHidesBaseWithNewModifier()
        {
            var baseModel = InputFactory.Model(
                "NetworkInterface",
                properties: [InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true)],
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var derivedModel = InputFactory.Model(
                "VirtualMachineScaleSetNetworkInterface",
                properties: [InputFactory.Property("parentId", InputPrimitiveType.String, isReadOnly: true)],
                baseModel: baseModel,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var getBaseOperation = InputFactory.Operation(
                "getBase",
                responses: [InputFactory.OperationResponse([200], baseModel)],
                path: "/subscriptions/{subscriptionId}/providers/Microsoft.Tests/networkInterfaces/{networkInterfaceName}");
            var getBaseMethod = InputFactory.BasicServiceMethod(
                "getBase",
                getBaseOperation,
                response: InputFactory.ServiceMethodResponse(baseModel, null));
            var getDerivedOperation = InputFactory.Operation(
                "getDerived",
                responses: [InputFactory.OperationResponse([200], derivedModel)],
                path: "/subscriptions/{subscriptionId}/providers/Microsoft.Tests/networkInterfaces/{networkInterfaceName}");
            var getDerivedMethod = InputFactory.BasicServiceMethod(
                "getDerived",
                getDerivedOperation,
                response: InputFactory.ServiceMethodResponse(derivedModel, null));
            var client = InputFactory.Client("TestClient", methods: [getBaseMethod, getDerivedMethod]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [baseModel, derivedModel], clients: () => [client]);
            var baseProvider = plugin.Object.TypeFactory.CreateModel(baseModel)!;
            var derivedProvider = plugin.Object.TypeFactory.CreateModel(derivedModel)!;
            var baseSerialization = baseProvider.SerializationProviders.OfType<MrwSerializationTypeDefinition>().Single();
            var derivedSerialization = derivedProvider.SerializationProviders.OfType<MrwSerializationTypeDefinition>().Single();
            var visitor = new TestableSerializationVisitor();

            foreach (var method in derivedSerialization.Methods)
            {
                visitor.InvokeVisitMethod(method);
            }

            var baseResponseOperator = baseSerialization.Methods.Single(m => m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Operator)
                && m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Explicit));
            var derivedFromResponse = derivedSerialization.Methods.Single(m => m.Signature.Name == SerializationVisitor.FromResponseMethodName);
            Assert.That(baseResponseOperator.Signature.Name, Is.Not.EqualTo(SerializationVisitor.FromResponseMethodName));
            Assert.That(derivedFromResponse.Signature.Modifiers.HasFlag(MethodSignatureModifiers.New), Is.True);
        }

        private class TestableInheritableSystemObjectModelVisitor : InheritableSystemObjectModelVisitor
        {
            public ModelProvider? InvokePreVisitModel(InputModelType inputType, ModelProvider? type)
            {
                return base.PreVisitModel(inputType, type);
            }
        }

        private class TestableResourceVisitor : ResourceVisitor
        {
            public TypeProvider? InvokeVisitType(TypeProvider type)
            {
                return base.VisitType(type);
            }
        }

        private class TestableSerializationVisitor : SerializationVisitor
        {
            public MethodProvider? InvokeVisitMethod(MethodProvider method)
            {
                return base.VisitMethod(method);
            }
        }

        private class ModelsNamespaceCustomCodeView : TypeProvider
        {
            protected override string BuildName() => "ResponseTypeData";
            protected override string BuildNamespace() => "Samples.Models";
            protected override string BuildRelativeFilePath() => "ResponseTypeData.cs";
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Generator.Management;
using Azure.Generator.Management.Primitives;
using Azure.Generator.Management.Providers;
using Azure.Generator.Management.Tests.TestHelpers;
using Azure.Generator.Management.Tests.Common;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources.Models;
using Microsoft.CodeAnalysis;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using NUnit.Framework;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Azure.Generator.Mgmt.Tests
{
    public class ManagementTypeFactoryTests
    {
        private static readonly InputPrimitiveType _armResourceIdentifier = new(InputPrimitiveTypeKind.String, "armResourceIdentifier", "Azure.Core.armResourceIdentifier");
        private static readonly InputPrimitiveType _armResourceType = new(InputPrimitiveTypeKind.String, "armResourceType", "Azure.Core.armResourceType");
        private static readonly InputPrimitiveType _azureLocation = new(InputPrimitiveTypeKind.String, "azureLocation", "Azure.Core.azureLocation");

        [TestCase(typeof(Azure.ResourceManager.Models.ResourceData), true)]
        [TestCase(typeof(Azure.ResourceManager.Models.TrackedResourceData), true)]
        [TestCase(typeof(InheritedWriter), true)]
        [TestCase(typeof(object), false)]
        [TestCase(typeof(OverloadOnlyWriter), false)]
        [TestCase(typeof(NonVirtualWriter), false)]
        [TestCase(typeof(SealedWriter), false)]
        [TestCase(typeof(PublicWriter), false)]
        [TestCase(typeof(WrongReturnWriter), false)]
        [TestCase(typeof(StaticWriter), false)]
        [TestCase(typeof(GenericWriter), false)]
        public void MappedFrameworkWriterRequiresCompatibleClrMethod(Type frameworkType, bool hasWriter)
        {
            var input = InputFactory.Model("Widget");
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [input]);
            var provider = new MgmtObjectModelProvider(frameworkType, input);

            Assert.That(provider.Methods.Any(method => method.Signature.Name == "JsonModelWriteCore"), Is.EqualTo(hasWriter));
        }

        [TestCase("Resource", false)]
        [TestCase("Resource", true)]
        [TestCase("TrackedResource", false)]
        [TestCase("TrackedResource", true)]
        public void MappedArmBaseUsesNativeWriterChaining(string commonType, bool intermediateBase)
        {
            var resource = InputFactory.Model(commonType, properties: [],
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            typeof(InputModelType).GetProperty(nameof(InputModelType.CrossLanguageDefinitionId))!
                .GetSetMethod(true)!.Invoke(resource, [$"Azure.ResourceManager.CommonTypes.{commonType}"]);
            var parent = InputFactory.Model("WidgetBase", properties: [], baseModel: resource,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var widget = InputFactory.Model("Widget",
                properties: [InputFactory.Property("value", InputPrimitiveType.String)],
                baseModel: intermediateBase ? parent : resource,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [resource, parent, widget]);
            var provider = plugin.Object.TypeFactory.CreateModel(widget)!;
            var serialization = provider.SerializationProviders.OfType<MrwSerializationTypeDefinition>().Single();

            // Bypass GetWriter and its visitor repairs: MTG must construct the right methods itself.
            var code = new TypeProviderWriter(serialization).Write().Content;

            Assert.That(code, Does.Contain("protected override void JsonModelWriteCore"));
            Assert.That(code, Does.Contain("base.JsonModelWriteCore(writer, options);"));
            foreach (var name in new[] { "JsonModelCreateCore", "PersistableModelCreateCore", "PersistableModelWriteCore" })
            {
                var method = serialization.Methods.Single(method => method.Signature.Name == name);
                Assert.That(method.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Override), Is.EqualTo(intermediateBase),
                    $"{name} must not override a nonexistent ARM framework method");
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void CommonResourceAliasesPreserveInheritedContractRegardlessOfCreationOrder(bool proxyFirst)
        {
            var resource = InputFactory.Model("Resource",
                properties:
                [
                    InputFactory.Property("id", _armResourceIdentifier, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", _armResourceType, isReadOnly: true),
                    InputFactory.Property("systemData", InputFactory.Model("SystemData"), isReadOnly: true)
                ],
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var proxy = InputFactory.Model("ProxyResource", properties: [], baseModel: resource,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var tracked = InputFactory.Model("TrackedResource",
                properties:
                [
                    InputFactory.Property("tags", new InputDictionaryType("tags", InputPrimitiveType.String, InputPrimitiveType.String)),
                    InputFactory.Property("location", _azureLocation, isRequired: true)
                ],
                baseModel: resource,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            foreach (var model in new[] { resource, proxy, tracked })
            {
                typeof(InputModelType).GetProperty(nameof(InputModelType.CrossLanguageDefinitionId))!
                    .GetSetMethod(true)!.Invoke(model, [$"Azure.ResourceManager.CommonTypes.{model.Name}"]);
            }
            var widget = InputFactory.Model("Widget",
                properties: [InputFactory.Property("name", InputPrimitiveType.String, isRequired: true)],
                baseModel: proxy,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [proxy, resource, tracked, widget]);
            var factory = plugin.Object.TypeFactory;
            _ = factory.CreateModel(proxyFirst ? proxy : resource);
            var proxyProvider = factory.CreateModel(proxy)!;
            var resourceProvider = factory.CreateModel(resource)!;
            var trackedProvider = factory.CreateModel(tracked)!;
            var widgetProvider = factory.CreateModel(widget)!;

            Assert.Multiple(() =>
            {
                Assert.That(proxyProvider, Is.SameAs(resourceProvider));
                Assert.That(factory.CreateCSharpType(proxy)!.IsFrameworkType, Is.True);
                Assert.That(factory.CreateCSharpType(proxy)!.AreNamesEqual(resourceProvider.Type), Is.True);
                Assert.That(trackedProvider.BaseModelProvider, Is.SameAs(resourceProvider));
                Assert.That(widgetProvider.BaseModelProvider, Is.SameAs(resourceProvider));
                Assert.That(widgetProvider.Properties.Select(property => property.Name), Does.Not.Contain("Name"));
                Assert.That(widgetProvider.FullConstructor.Signature.Parameters.Select(parameter => parameter.Name),
                    Does.Contain("id").And.Contain("name").And.Contain("resourceType").And.Contain("systemData"));
                Assert.That(trackedProvider.FullConstructor.Signature.Parameters.Select(parameter => parameter.Name),
                    Is.EqualTo(new[] { "id", "name", "resourceType", "systemData", "tags", "location" }));
            });

            var serialization = widgetProvider.SerializationProviders.OfType<MrwSerializationTypeDefinition>().Single();
            var code = plugin.Object.GetWriter(serialization).Write().Content;
            Assert.That(code, Does.Contain("prop.NameEquals(\"id\"u8)"));
            Assert.That(code, Does.Contain("prop.NameEquals(\"name\"u8)"));
            Assert.That(code, Does.Contain("prop.NameEquals(\"type\"u8)"));
            Assert.That(code, Does.Contain("prop.NameEquals(\"systemData\"u8)"));
        }

        [TestCase("Resource", false)]
        [TestCase("Resource", true)]
        [TestCase("ProxyResource", false)]
        [TestCase("ProxyResource", true)]
        [TestCase("ExtensionResource", false)]
        [TestCase("ExtensionResource", true)]
        [TestCase("TrackedResource", false)]
        [TestCase("TrackedResource", true)]
        public void CommonResourcePropertiesUseFrameworkDeserialization(string commonType, bool nullable)
        {
            var common = InputFactory.Model(commonType, properties: [],
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            typeof(InputModelType).GetProperty(nameof(InputModelType.CrossLanguageDefinitionId))!
                .GetSetMethod(true)!.Invoke(common, [$"Azure.ResourceManager.CommonTypes.{commonType}"]);
            InputType propertyType = nullable ? new InputNullableType(common) : common;
            var container = InputFactory.Model("Container",
                properties:
                [
                    InputFactory.Property("resource", propertyType),
                    InputFactory.Property("resources", new InputArrayType("resources", "Sample.Models", propertyType)),
                    InputFactory.Property("resourcesByName", new InputDictionaryType("resourcesByName", InputPrimitiveType.String, propertyType))
                ],
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [common, container]);
            var provider = plugin.Object.TypeFactory.CreateModel(container)!;
            var serialization = provider.SerializationProviders.OfType<MrwSerializationTypeDefinition>().Single();

            var code = new TypeProviderWriter(serialization).Write().Content;

            Assert.That(code, Does.Contain("ModelReaderWriter.Read<"));
            Assert.That(code, Does.Not.Contain("ResourceData.DeserializeResourceData"));
            Assert.That(code, Does.Not.Contain("TrackedResourceData.DeserializeTrackedResourceData"));
        }

        [TestCase("Azure.ResourceManager.Compute", ExpectedResult = "Compute")]
        [TestCase("Azure.ResourceManager.Storage", ExpectedResult = "Storage")]
        [TestCase("Azure.ResourceManager.Network", ExpectedResult = "Network")]
        [TestCase("Azure.ResourceManager.PostgreSql.FlexibleServers", ExpectedResult = "PostgreSqlFlexibleServers")]
        [TestCase("Azure.ResourceManager", ExpectedResult = "AzureResourceManager")] // not sure what we should expect on this since we did not get there yet.
        public string ValidateResourceProviderName(string primaryNamespace)
        {
            var plugin = ManagementMockHelpers.LoadMockPlugin(primaryNamespace: primaryNamespace);
            return plugin.Object.TypeFactory.ResourceProviderName;
        }

        [TestCase("Azure.ResourceManager.CommonTypes.ExtendedLocationType", typeof(ExtendedLocationType))]
        [TestCase("Azure.ResourceManager.CommonTypes.ManagedServiceIdentityType", typeof(ManagedServiceIdentityType))]
        public void EnumTypeIsReplacedWithSystemType(string crossLanguageDefinitionId, System.Type expectedType)
        {
            var enumType = new InputEnumType(
                "TestEnum",
                "Sample.Models",
                crossLanguageDefinitionId,
                "public",
                null,
                "",
                "TestEnum description",
                InputModelTypeUsage.Input | InputModelTypeUsage.Output,
                InputPrimitiveType.String,
                [],
                true);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputEnums: () => [enumType]);
            var result = plugin.Object.TypeFactory.CreateCSharpType(enumType);
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.FrameworkType, Is.EqualTo(expectedType));
        }

        [TestCase("Azure.ResourceManager.CommonTypes.ExtendedLocationType")]
        [TestCase("Azure.ResourceManager.CommonTypes.ManagedServiceIdentityType")]
        public void KnownSystemEnumTypeIsNotGenerated(string crossLanguageDefinitionId)
        {
            var enumType = new InputEnumType(
                "TestEnum",
                "Sample.Models",
                crossLanguageDefinitionId,
                "public",
                null,
                "",
                "TestEnum description",
                InputModelTypeUsage.Input | InputModelTypeUsage.Output,
                InputPrimitiveType.String,
                [],
                true);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputEnums: () => [enumType]);
            var result = plugin.Object.TypeFactory.CreateEnum(enumType, null);
            Assert.That(result, Is.Null);
        }

        [TestCase(typeof(ResourceData))]
        [TestCase(typeof(TrackedResourceData))]
        public void InheritableSystemTypesCanBeResolvedByClrType(System.Type frameworkType)
        {
            Assert.That(
                KnownManagementTypes.TryGetInheritableSystemType(new CSharpType(frameworkType), out var knownType),
                Is.True);
            Assert.That(knownType!.FrameworkType, Is.EqualTo(frameworkType));
            Assert.That(frameworkType.IsAbstract, Is.True,
                "Known ARM data bases are abstract marker classes without abstract members");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void KnownLastContractTrackedResourceDataCreatesMappedProvider(bool isFlat)
        {
            var currentBase = InputFactory.Model(
                "CurrentResource",
                properties:
                [
                    InputFactory.Property("id", _armResourceIdentifier, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", _armResourceType, isReadOnly: true),
                    InputFactory.Property("tags", new InputDictionaryType("tags", InputPrimitiveType.String, InputPrimitiveType.String)),
                    InputFactory.Property("location", _azureLocation)
                ]);
            var model = InputFactory.Model("WidgetData",
                properties: isFlat ? currentBase.Properties : [], baseModel: isFlat ? null : currentBase);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => isFlat ? [model] : [currentBase, model],
                primaryNamespace: "Azure.ResourceManager.Test",
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory());

            var provider = plugin.Object.TypeFactory.CreateModel(model)!;
            var previousBase = provider.LastContractView!.BaseType!;
            Assert.That(
                KnownManagementTypes.TryGetInheritableSystemType(previousBase, out _),
                Is.True,
                $"Expected '{previousBase.FullyQualifiedName}' to resolve as a known inheritable management type");
            var mappedBase = provider.BaseModelProvider as SystemObjectModelProvider;

            Assert.Multiple(() =>
            {
                Assert.That(provider.BaseType?.Name, Is.EqualTo(nameof(TrackedResourceData)));
                Assert.That(mappedBase, Is.Not.Null);
                Assert.That(mappedBase!.SystemType.FrameworkType, Is.EqualTo(typeof(TrackedResourceData)));
                Assert.That(mappedBase.FullConstructor.Signature.Parameters.Select(parameter => parameter.Name),
                    Is.EqualTo(new[] { "id", "name", "resourceType", "systemData", "tags", "location" }));
                Assert.That(mappedBase.Properties.Select(property => property.Name),
                    Is.EqualTo(new[] { "Tags", "Location", "Id", "Name", "ResourceType", "SystemData" }));
            });
        }

        [Test]
        public void KnownLastContractResourceDataCreatesMappedProvider()
        {
            var currentBase = InputFactory.Model(
                "CurrentResource",
                properties:
                [
                    InputFactory.Property("id", _armResourceIdentifier, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", _armResourceType, isReadOnly: true)
                ]);
            var model = InputFactory.Model("WidgetData", properties: [], baseModel: currentBase);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [currentBase, model],
                primaryNamespace: "Azure.ResourceManager.Test",
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory());

            var provider = plugin.Object.TypeFactory.CreateModel(model)!;
            var mappedBase = provider.BaseModelProvider as SystemObjectModelProvider;

            Assert.Multiple(() =>
            {
                Assert.That(provider.BaseType?.Name, Is.EqualTo(nameof(ResourceData)));
                Assert.That(mappedBase, Is.Not.Null);
                Assert.That(mappedBase!.SystemType.FrameworkType, Is.EqualTo(typeof(ResourceData)));
                Assert.That(mappedBase.FullConstructor.Signature.Parameters.Select(parameter => parameter.Name),
                    Is.EqualTo(new[] { "id", "name", "resourceType", "systemData" }));
                Assert.That(mappedBase.Properties.Select(property => property.Name),
                    Is.EqualTo(new[] { "Id", "Name", "ResourceType", "SystemData" }));
            });
        }

        [Test]
        public void KnownLastContractResourceDataIsRestoredForFlatModel()
        {
            // The shipped contract inherits ResourceData, but the current TypeSpec model has no extends.
            // Keep the ARM property types compatible to isolate missing base restoration from type conversion.
            var model = InputFactory.Model(
                "WidgetData",
                properties:
                [
                    InputFactory.Property("id", _armResourceIdentifier, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", _armResourceType, isReadOnly: true),
                    InputFactory.Property("description", InputPrimitiveType.String)
                ]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                primaryNamespace: "Azure.ResourceManager.Test",
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory(
                    method: nameof(KnownLastContractResourceDataCreatesMappedProvider)));

            var provider = plugin.Object.TypeFactory.CreateModel(model)!;
            Assert.That(model.BaseModel, Is.Null, "The current input must remain flat");
            Assert.That(
                KnownManagementTypes.TryGetInheritableSystemType(provider.LastContractView!.BaseType!, out var previousBase),
                Is.True);
            Assert.That(previousBase!.FrameworkType, Is.EqualTo(typeof(ResourceData)));

            Assert.That(provider.BaseType?.FullyQualifiedName, Is.EqualTo(typeof(ResourceData).FullName),
                "A flat input must preserve the known ResourceData base from the previous GA contract");
            Assert.That(provider.BaseModelProvider, Is.TypeOf<SystemObjectModelProvider>());
            Assert.That(((SystemObjectModelProvider)provider.BaseModelProvider!).SystemType.FrameworkType,
                Is.EqualTo(typeof(ResourceData)));
            Assert.That(provider.Properties.Select(property => property.Name), Is.EqualTo(new[] { "Description" }),
                "ARM identity properties must be inherited rather than redeclared on the flat model");
        }

        [Test]
        public void FlatHistoricalResourceDataKeepsEnvelopeDeserialization()
        {
            var model = InputFactory.Model("WidgetData", properties:
                [InputFactory.Property("description", InputPrimitiveType.String)]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                primaryNamespace: "Azure.ResourceManager.Test",
                customizationCompilation: () => Helpers.BuildCompilation([]).AddReferences(
                    MetadataReference.CreateFromFile(typeof(Utf8JsonWriter).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(ModelReaderWriterOptions).Assembly.Location)),
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory(
                    method: nameof(KnownLastContractResourceDataCreatesMappedProvider)));
            var provider = plugin.Object.TypeFactory.CreateModel(model)!;
            var mappedBase = (SystemObjectModelProvider)provider.BaseModelProvider!;

            foreach (string wireName in new[] { "id", "name", "type", "systemData" })
            {
                Assert.That(mappedBase.CanonicalView.Properties.Any(p => p.WireInfo?.SerializedName == wireName), Is.True, wireName);
            }
            Assert.That(model.Properties.Select(p => p.Name), Is.EqualTo(new[] { "description" }));
            var historicalBase = plugin.Object.SourceInputModel.FindForTypeInLastContract(typeof(ResourceData).Namespace!, nameof(ResourceData))!;
            Assert.That(historicalBase.Properties.All(p => p.WireInfo is null), Is.True,
                "Historical symbol properties must not be mutated with per-model fallback metadata");
            var serialization = new TypeProviderWriter(provider.SerializationProviders.Single()).Write().Content;
            Assert.That(serialization, Does.Contain("protected override void JsonModelWriteCore"));
            Assert.That(serialization, Does.Contain("base.JsonModelWriteCore(writer, options);"));
            foreach (string wireName in new[] { "id", "name", "type", "systemData" })
            {
                Assert.That(serialization, Does.Contain($"prop.NameEquals(\"{wireName}\"u8)"));
            }
        }

        [TestCase("id")]
        [TestCase("name")]
        [TestCase("type")]
        [TestCase("location")]
        [TestCase("tags")]
        public void IncompatibleLastContractPropertyTypeIsNotMapped(string wireName)
        {
            InputType propertyType = wireName == "tags"
                ? new InputDictionaryType("tags", InputPrimitiveType.String, InputPrimitiveType.Int32)
                : InputPrimitiveType.Int32;
            AssertIncompatibleLastContractPropertyIsNotMapped(
                InputFactory.Property(wireName, propertyType, isReadOnly: wireName is "id" or "name" or "type"));
        }

        [TestCase("id", typeof(ResourceIdentifier), false)]
        [TestCase("type", typeof(ResourceType), false)]
        [TestCase("location", typeof(AzureLocation), false)]
        [TestCase("id", typeof(ResourceIdentifier), true)]
        [TestCase("type", typeof(ResourceType), true)]
        [TestCase("location", typeof(AzureLocation), true)]
        public void PlainStringLastContractPropertyUsesHistoricalArmShape(string wireName, Type frameworkType, bool isFlat)
        {
            AssertHistoricalArmPropertyProjection(
                InputFactory.Property(wireName, InputPrimitiveType.String, isReadOnly: wireName != "location"),
                frameworkType, isFlat);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void OptionalNullableLocationUsesHistoricalArmShape(bool isFlat)
        {
            AssertHistoricalArmPropertyProjection(
                InputFactory.Property("location", new InputNullableType(_azureLocation)), typeof(AzureLocation), isFlat);
        }

        private static void AssertHistoricalArmPropertyProjection(InputModelProperty inputProperty, Type frameworkType, bool isFlat)
        {
            var originalType = inputProperty.Type;
            var currentBase = InputFactory.Model("CurrentResource", properties: [inputProperty]);
            var model = InputFactory.Model("WidgetData",
                properties: isFlat ? [inputProperty, InputFactory.Property("description", InputPrimitiveType.String)]
                    : [InputFactory.Property("description", InputPrimitiveType.String)],
                baseModel: isFlat ? null : currentBase);
            var originalOwner = inputProperty.EnclosingType;
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => isFlat ? [model] : [currentBase, model],
                primaryNamespace: "Azure.ResourceManager.Test",
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory(
                    method: nameof(KnownLastContractTrackedResourceDataCreatesMappedProvider)));

            var provider = plugin.Object.TypeFactory.CreateModel(model)!;
            Assert.That(provider.BaseType?.FullyQualifiedName, Is.EqualTo(typeof(TrackedResourceData).FullName));
            var mappedBase = (SystemObjectModelProvider)provider.BaseModelProvider!;
            var property = mappedBase.Properties.Single(p => p.WireInfo?.SerializedName == inputProperty.Name);
            Assert.Multiple(() =>
            {
                Assert.That(property.Type, Is.EqualTo(new CSharpType(frameworkType)));
                Assert.That(property.AsParameter.Type, Is.EqualTo(property.Type));
                Assert.That(property.Name, Is.EqualTo(inputProperty.Name switch { "id" => "Id", "type" => "ResourceType", _ => "Location" }));
                Assert.That(property.Body.HasSetter, Is.EqualTo(!inputProperty.IsReadOnly));
                Assert.That(property.WireInfo!.IsRequired, Is.EqualTo(inputProperty.IsRequired));
                Assert.That(property.WireInfo.IsReadOnly, Is.EqualTo(inputProperty.IsReadOnly));
                Assert.That(property.WireInfo.IsNullable, Is.EqualTo(originalType is InputNullableType));
                Assert.That(inputProperty.Type, Is.SameAs(originalType));
                Assert.That(inputProperty.EnclosingType, Is.SameAs(originalOwner));
                Assert.That(model.BaseModel, Is.SameAs(isFlat ? null : currentBase));
                Assert.That(provider.Properties.Select(p => p.Name), Is.EqualTo(new[] { "Description" }));
            });

            var parameter = provider.FullConstructor.Signature.Parameters.Single(p => p.Name == property.AsParameter.Name);
            Assert.That(parameter.Type, Is.EqualTo(property.Type));
            var serialization = new TypeProviderWriter(provider.SerializationProviders.Single()).Write().Content;
            Assert.That(serialization, Does.Contain($"new global::{frameworkType.FullName}(prop.Value.GetString())"));
        }

        [TestCase("id", false)]
        [TestCase("type", false)]
        [TestCase("location", true)]
        public void PlainStringHistoricalProjectionPreservesAccessorRejection(string wireName, bool isReadOnly)
        {
            AssertIncompatibleLastContractPropertyIsNotMapped(
                InputFactory.Property(wireName, InputPrimitiveType.String, isReadOnly: isReadOnly), isFlat: true);
        }

        [TestCase("id")]
        [TestCase("type")]
        [TestCase("location")]
        public void PlainStringWithoutHistoricalBaseIsNotProjected(string wireName)
        {
            var model = InputFactory.Model("WidgetData", properties:
                [InputFactory.Property(wireName, InputPrimitiveType.String, isReadOnly: wireName != "location")]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = plugin.Object.TypeFactory.CreateModel(model)!;

            Assert.That(provider.BaseType, Is.Null);
            Assert.That(provider.Properties.Single().Type.WithNullable(false), Is.EqualTo(new CSharpType(typeof(string))));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RequiredNullableLocationIsNotProjected(bool isFlat)
        {
            AssertIncompatibleLastContractPropertyIsNotMapped(
                InputFactory.Property("location", new InputNullableType(_azureLocation), isRequired: true), isFlat);
        }

        [TestCase("name", false)]
        [TestCase("location", true)]
        public void IncompatibleLastContractPropertyAccessorIsNotMapped(string wireName, bool isReadOnly)
        {
            AssertIncompatibleLastContractPropertyIsNotMapped(
                InputFactory.Property(wireName, GetArmPropertyType(wireName), isReadOnly: isReadOnly));
        }

        [TestCase("type")]
        public void NullableLastContractValuePropertyIsNotMapped(string wireName)
        {
            AssertIncompatibleLastContractPropertyIsNotMapped(
                InputFactory.Property(wireName, new InputNullableType(GetArmPropertyType(wireName)), isReadOnly: wireName == "type"));
        }

        [Test]
        public void NullableResourceTypeOnFlatModelIsNotMapped()
        {
            AssertIncompatibleLastContractPropertyIsNotMapped(
                InputFactory.Property("type", new InputNullableType(_armResourceType), isReadOnly: true), isFlat: true);
        }

        [Test]
        public void WritableResourceTypeOnFlatModelIsNotMapped()
        {
            AssertIncompatibleLastContractPropertyIsNotMapped(
                InputFactory.Property("type", _armResourceType), isFlat: true);
        }

        [Test]
        public void ReadOnlyLastContractTagsAreNotMapped()
        {
            AssertIncompatibleLastContractPropertyIsNotMapped(
                InputFactory.Property("tags", new InputDictionaryType("tags", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: true));
        }

        [TestCase(false, false, false, true)]
        [TestCase(false, false, true, false)]
        [TestCase(false, true, false, false)]
        [TestCase(false, true, true, false)]
        [TestCase(true, false, true, true)]
        [TestCase(true, false, false, false)]
        public void LastContractListPropertyUsesCollectionAccessorSemantics(
            bool isNullable, bool isReadOnly, bool hasSetter, bool expectedCompatible)
        {
            InputType listType = InputFactory.Array(InputPrimitiveType.String);
            if (isNullable)
            {
                listType = new InputNullableType(listType);
            }
            var inputProperty = InputFactory.Property("values", listType, isReadOnly: isReadOnly);
            var model = InputFactory.Model("CurrentResource", properties: [inputProperty]);
            ManagementMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var factory = new CompatibilityTypeFactory();
            // The known ARM bases currently expose only Tags. Exercise the compatibility hook
            // directly so the same collection semantics are covered for list-shaped properties.
            var previousProperty = new PropertyProvider(
                null, MethodSignatureModifiers.Public, new CSharpType(typeof(IList<string>), isNullable),
                "Values", new AutoPropertyBody(hasSetter), new ModelProvider(model));

            Assert.That(factory.IsCompatible(typeof(TrackedResourceData), inputProperty, previousProperty),
                Is.EqualTo(expectedCompatible));
        }

        private sealed class CompatibilityTypeFactory : ManagementTypeFactory
        {
            public bool IsCompatible(CSharpType mappedBase, InputModelProperty currentProperty, PropertyProvider previousProperty)
                => IsLastContractModelBasePropertyCompatibleCore(mappedBase, currentProperty, previousProperty);
        }

        [TestCase("id", typeof(ResourceIdentifier), false)]
        [TestCase("name", typeof(string), false)]
        [TestCase("type", typeof(ResourceType), false)]
        [TestCase("location", typeof(AzureLocation), true)]
        [TestCase("tags", typeof(IDictionary<string, string>), false)]
        [TestCase("systemData", typeof(SystemData), false)]
        public void LastContractSemanticPropertyPreservesWireMetadata(string wireName, Type frameworkType, bool hasSetter)
        {
            var inputProperty = InputFactory.Property(
                wireName, GetArmPropertyType(wireName), isReadOnly: wireName is "id" or "name" or "type" or "systemData");
            var currentBase = InputFactory.Model("CurrentResource", properties: [inputProperty]);
            var model = InputFactory.Model("WidgetData", properties: [], baseModel: currentBase);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [currentBase, model],
                primaryNamespace: "Azure.ResourceManager.Test",
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory(
                    method: nameof(KnownLastContractTrackedResourceDataCreatesMappedProvider)));

            var provider = plugin.Object.TypeFactory.CreateModel(model)!;
            var mappedBase = provider.BaseModelProvider as SystemObjectModelProvider;

            Assert.That(mappedBase, Is.Not.Null);
            var property = mappedBase!.Properties.Single(property => property.WireInfo?.SerializedName == wireName);
            Assert.Multiple(() =>
            {
                Assert.That(property.Type, Is.EqualTo(new CSharpType(frameworkType)));
                Assert.That(property.Body.HasSetter, Is.EqualTo(hasSetter));
                Assert.That(property.WireInfo!.IsReadOnly, Is.EqualTo(inputProperty.IsReadOnly));
                Assert.That(property.WireInfo.IsRequired, Is.EqualTo(inputProperty.IsRequired));
                Assert.That(property.WireInfo.IsNullable, Is.False);
            });
        }

        [Test]
        public void LastContractGetterOnlyLocationRemainsCompatible()
        {
            var currentBase = InputFactory.Model("CurrentResource", properties:
                [InputFactory.Property("location", _azureLocation, isReadOnly: true)]);
            var model = InputFactory.Model("WidgetData", properties: [], baseModel: currentBase);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [currentBase, model],
                primaryNamespace: "Azure.ResourceManager.Test",
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory());

            var provider = plugin.Object.TypeFactory.CreateModel(model)!;
            var mappedBase = provider.BaseModelProvider as SystemObjectModelProvider;

            Assert.That(mappedBase, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(mappedBase!.SystemType.FrameworkType, Is.EqualTo(typeof(TrackedResourceData)));
                Assert.That(mappedBase.Properties.Single(property => property.Name == nameof(TrackedResourceData.Location)).Body.HasSetter, Is.False);
            });
        }

        private static InputType GetArmPropertyType(string wireName) => wireName switch
        {
            "id" => _armResourceIdentifier,
            "type" => _armResourceType,
            "location" => _azureLocation,
            "tags" => new InputDictionaryType("tags", InputPrimitiveType.String, InputPrimitiveType.String),
            "systemData" => InputFactory.Model("Azure.ResourceManager.CommonTypes.SystemData", properties: []),
            _ => InputPrimitiveType.String
        };

        private static void AssertIncompatibleLastContractPropertyIsNotMapped(InputModelProperty property, bool isFlat = false)
        {
            var currentBase = InputFactory.Model("CurrentResource", properties: [property]);
            var model = InputFactory.Model("WidgetData",
                properties: isFlat ? [property] : [], baseModel: isFlat ? null : currentBase);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => isFlat ? [model] : [currentBase, model],
                primaryNamespace: "Azure.ResourceManager.Test",
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory(
                    method: nameof(KnownLastContractTrackedResourceDataCreatesMappedProvider)));

            var provider = plugin.Object.TypeFactory.CreateModel(model)!;

            Assert.That(provider.BaseType?.Name, Is.EqualTo(isFlat ? null : "CurrentResource"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void UnknownLastContractBaseIsNotMapped(bool isFlat)
        {
            var currentBase = InputFactory.Model("CurrentResource", properties: []);
            var model = InputFactory.Model("WidgetData", properties: [], baseModel: isFlat ? null : currentBase);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => isFlat ? [model] : [currentBase, model],
                primaryNamespace: "Azure.ResourceManager.Test",
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory());

            var provider = plugin.Object.TypeFactory.CreateModel(model)!;

            Assert.That(provider.BaseType?.Name, Is.EqualTo(isFlat ? null : "CurrentResource"));
        }

        [Test]
        public void ManagementModelUsesSharedProvider()
        {
            var model = InputFactory.Model("Widget");
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                primaryNamespace: "Azure.ResourceManager.Test");

            var provider = plugin.Object.TypeFactory.CreateModel(model);

            Assert.That(provider, Is.TypeOf<ManagementModelProvider>());
            Assert.That(provider, Is.InstanceOf<ScmModelProvider>());
            Assert.That(provider!.Type.Namespace, Is.EqualTo("Azure.ResourceManager.Test.Models"));
        }

        [Test]
        public void DynamicManagementModelHasPatchProperty()
        {
            var model = InputFactory.Model("DynamicWidget", isDynamicModel: true);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                primaryNamespace: "Azure.ResourceManager.Test");

            var provider = plugin.Object.TypeFactory.CreateModel(model);

            Assert.That(provider, Is.TypeOf<ManagementModelProvider>());
            Assert.That(provider, Is.InstanceOf<ScmModelProvider>());
            Assert.That(provider!.Type.Namespace, Is.EqualTo("Azure.ResourceManager.Test.Models"));
            Assert.That(provider.Properties.Count(p => p.Name == "Patch"), Is.EqualTo(1));
        }

        [Test]
        public void DynamicResourceModelUsesSharedProviderWithResourceIdentity()
        {
            var (client, models) = InputResourceData.ClientWithResource(isDynamicModel: true);
            var resourceModel = models.Single();
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client],
                primaryNamespace: "Azure.ResourceManager.Test");

            var provider = plugin.Object.TypeFactory.CreateModel(resourceModel);

            Assert.That(provider, Is.TypeOf<ResourceDataModelProvider>());
            Assert.That(provider, Is.InstanceOf<ScmModelProvider>());
            Assert.That(provider!.Name, Is.EqualTo("ResponseTypeData"));
            Assert.That(provider.Type.Namespace, Is.EqualTo("Azure.ResourceManager.Test"));
            Assert.That(provider.Properties.Count(p => p.Name == "Patch"), Is.EqualTo(1));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void EnumPreservesShippedUrlMemberAndNormalizesNewMember(bool isExtensible)
        {
            var enumName = isExtensible ? "ExtensibleTestKind" : "FixedTestKind";
            var enumType = InputFactory.StringEnum(
                enumName,
                [("ExistingUrl", "ExistingUrl"), ("NewUrl", "NewUrl")],
                isExtensible: isExtensible,
                clientNamespace: "Samples.Models");
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputEnums: () => [enumType],
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory());

            var provider = plugin.Object.TypeFactory.CreateEnum(enumType)!;
            var generatedNames = provider.EnumValues.Select(v => v.Name).ToArray();

            Assert.That(provider.LastContractView, Is.Not.Null);
            Assert.That(generatedNames, Does.Contain("ExistingUrl"));
            Assert.That(generatedNames, Does.Not.Contain("ExistingUri"));
            Assert.That(generatedNames, Does.Contain("NewUri"));
            Assert.That(generatedNames, Does.Not.Contain("NewUrl"));
        }

        [TestCase]
        public void UseManagedServiceIdentityV3_DetectsNoSpaceValue()
        {
            // v3/v5/v6 format: "SystemAssigned,UserAssigned" (no space)
            var enumValues = new List<InputEnumTypeValue>();
            var enumType = new InputEnumType(
                "ManagedServiceIdentityType",
                "Azure.ResourceManager.Models",
                "Azure.ResourceManager.CommonTypes.ManagedServiceIdentityType",
                "public",
                null,
                "",
                "ManagedServiceIdentityType description",
                InputModelTypeUsage.Input | InputModelTypeUsage.Output,
                InputPrimitiveType.String,
                enumValues,
                true);
            enumValues.Add(InputFactory.EnumMember.String("None", "None", enumType));
            enumValues.Add(InputFactory.EnumMember.String("SystemAssigned", "SystemAssigned", enumType));
            enumValues.Add(InputFactory.EnumMember.String("UserAssigned", "UserAssigned", enumType));
            enumValues.Add(InputFactory.EnumMember.String("SystemAssignedUserAssigned", "SystemAssigned,UserAssigned", enumType));

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputEnums: () => [enumType]);
            Assert.That(plugin.Object.TypeFactory.UseManagedServiceIdentityV3, Is.True);
        }

        [TestCase]
        public void UseManagedServiceIdentityV3_ReturnsFalseForV4SpaceValue()
        {
            // v4 format: "SystemAssigned, UserAssigned" (with space)
            var enumValues = new List<InputEnumTypeValue>();
            var enumType = new InputEnumType(
                "ManagedServiceIdentityType",
                "Azure.ResourceManager.Models",
                "Azure.ResourceManager.CommonTypes.ManagedServiceIdentityType",
                "public",
                null,
                "",
                "ManagedServiceIdentityType description",
                InputModelTypeUsage.Input | InputModelTypeUsage.Output,
                InputPrimitiveType.String,
                enumValues,
                true);
            enumValues.Add(InputFactory.EnumMember.String("None", "None", enumType));
            enumValues.Add(InputFactory.EnumMember.String("SystemAssigned", "SystemAssigned", enumType));
            enumValues.Add(InputFactory.EnumMember.String("UserAssigned", "UserAssigned", enumType));
            enumValues.Add(InputFactory.EnumMember.String("SystemAssignedUserAssigned", "SystemAssigned, UserAssigned", enumType));

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputEnums: () => [enumType]);
            Assert.That(plugin.Object.TypeFactory.UseManagedServiceIdentityV3, Is.False);
        }

        [TestCase]
        public void UseManagedServiceIdentityV3_ReturnsFalseWhenEnumAbsent()
        {
            // No ManagedServiceIdentityType enum at all
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputEnums: () => []);
            Assert.That(plugin.Object.TypeFactory.UseManagedServiceIdentityV3, Is.False);
        }

        private class OverridableWriter
        {
            protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options) { }
        }

        private class InheritedWriter : OverridableWriter { }

        private class OverloadOnlyWriter
        {
            protected virtual void JsonModelWriteCore(object writer, ModelReaderWriterOptions options) { }
        }

        private class NonVirtualWriter
        {
            protected void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options) { }
        }

        private class SealedWriter : OverridableWriter
        {
            protected sealed override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options) { }
        }

        private class PublicWriter
        {
            public virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options) { }
        }

        private class WrongReturnWriter
        {
            protected virtual int JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options) => 0;
        }

        private class StaticWriter
        {
            protected static void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options) { }
        }

        private class GenericWriter
        {
            protected virtual void JsonModelWriteCore<T>(Utf8JsonWriter writer, ModelReaderWriterOptions options) { }
        }
    }
}

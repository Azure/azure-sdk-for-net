// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Providers;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Providers;
using NUnit.Framework;

namespace Azure.Generator.Mgmt.Tests
{
    public class CustomNonAssignablePropertyConstructorTests
    {
        private static InputModelType CreateTrackedResourceInputModel()
        {
            return new InputModelType(
                "TrackedResource",
                "Azure.ResourceManager.CommonTypes",
                "Azure.ResourceManager.CommonTypes.TrackedResource",
                "public",
                null,
                null,
                "TrackedResource",
                InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("systemData", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("location", InputPrimitiveType.String),
                    InputFactory.Property("tags", InputPrimitiveType.String),
                ],
                null,
                [],
                null,
                null,
                new Dictionary<string, InputModelType>(),
                null,
                false,
                new InputSerializationOptions(),
                false);
        }

        [TestCase("public string OrganizationName => Name;")]
        [TestCase("public string OrganizationName { get => Name; }")]
        [TestCase("public string OrganizationName { get { return Name; } }")]
        public void CustomGetterOnlyAliasProperty_ExcludedFromConstructorAndDeserializer(string propertyDeclaration)
        {
            var trackedResource = CreateTrackedResourceInputModel();
            var inputModel = InputFactory.Model(
                "NapsterOrganizationData",
                properties:
                [
                    InputFactory.Property("properties", InputPrimitiveType.String),
                    InputFactory.Property("organizationName", InputPrimitiveType.String, isReadOnly: true, isHttpMetadata: true, serializedName: "name"),
                ],
                baseModel: trackedResource,
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = $$"""
                using System;
                using System.ComponentModel;

                namespace Samples.Models
                {
                    public partial class NapsterOrganizationData
                    {
                        [EditorBrowsable(EditorBrowsableState.Never)]
                        [Obsolete("Use Name instead.")]
                        {{propertyDeclaration}}
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [trackedResource, inputModel],
                customizationSources: [customSource]);

            var model = plugin.Object.TypeFactory.CreateModel(inputModel);
            Assert.That(model, Is.Not.Null);

            var generatedModel = plugin.Object.GetWriter(model!).Write().Content;
            var fullCtorParams = model!.FullConstructor.Signature.Parameters.Select(p => p.Name).ToArray();
            var generatedSerialization = plugin.Object.GetWriter(model.SerializationProviders[0]).Write().Content;

            Assert.That(fullCtorParams, Does.Not.Contain("organizationName"));
            Assert.That(generatedModel, Does.Not.Contain("OrganizationName = organizationName"));
            Assert.That(generatedModel, Does.Not.Contain("<param name=\"organizationName\">"));
            Assert.That(generatedSerialization, Does.Not.Contain("organizationName"));
        }

        [TestCase("public string OrganizationName { get; }")]
        [TestCase("public string OrganizationName { get; init; }")]
        [TestCase("private string _org; public string OrganizationName { get => _org; set => _org = value; }")]
        [TestCase("public string OrganizationName { get; set; }")]
        public void CustomAssignableProperty_RetainedInFullConstructor(string propertyDeclaration)
        {
            var trackedResource = CreateTrackedResourceInputModel();
            var inputModel = InputFactory.Model(
                "NapsterOrganizationData",
                properties:
                [
                    InputFactory.Property("properties", InputPrimitiveType.String),
                    InputFactory.Property("organizationName", InputPrimitiveType.String, isReadOnly: true, isHttpMetadata: true, serializedName: "name"),
                ],
                baseModel: trackedResource,
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = $$"""
                namespace Samples.Models
                {
                    public partial class NapsterOrganizationData
                    {
                        {{propertyDeclaration}}
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [trackedResource, inputModel],
                customizationSources: [customSource]);

            var model = plugin.Object.TypeFactory.CreateModel(inputModel);
            Assert.That(model, Is.Not.Null);

            var generatedModel = plugin.Object.GetWriter(model!).Write().Content;
            var fullCtorParams = model!.FullConstructor.Signature.Parameters.Select(p => p.Name).ToArray();

            Assert.That(fullCtorParams, Does.Contain("organizationName"));
            Assert.That(generatedModel, Does.Contain("OrganizationName = organizationName;"));
        }

        [Test]
        public void DerivedModel_ExcludesBaseNonAssignableCustomPropertyFromConstructorAndBaseCall()
        {
            var baseModel = InputFactory.Model(
                "BaseItem",
                properties:
                [
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("aliasName", InputPrimitiveType.String, isReadOnly: true, isHttpMetadata: true),
                ],
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var derivedModel = InputFactory.Model(
                "DerivedItem",
                properties:
                [
                    InputFactory.Property("extra", InputPrimitiveType.String),
                ],
                baseModel: baseModel,
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = """
                namespace Samples.Models
                {
                    public partial class BaseItem
                    {
                        public string AliasName => Name;
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [baseModel, derivedModel],
                customizationSources: [customSource]);

            var baseProvider = plugin.Object.TypeFactory.CreateModel(baseModel);
            var derivedProvider = plugin.Object.TypeFactory.CreateModel(derivedModel);
            Assert.That(baseProvider, Is.Not.Null);
            Assert.That(derivedProvider, Is.Not.Null);

            var baseCode = plugin.Object.GetWriter(baseProvider!).Write().Content;
            var derivedCode = plugin.Object.GetWriter(derivedProvider!).Write().Content;

            Assert.That(baseProvider!.FullConstructor.Signature.Parameters.Select(p => p.Name), Does.Not.Contain("aliasName"));
            Assert.That(derivedProvider!.FullConstructor.Signature.Parameters.Select(p => p.Name), Does.Not.Contain("aliasName"));
            Assert.That(baseCode, Does.Not.Contain("AliasName = aliasName"));
            Assert.That(derivedCode, Does.Not.Contain("aliasName"));
        }

        [Test]
        public void CustomGetterOnlyAliasProperty_NonHttpMetadata_KeepsLocalIfReferencedInDeserializer()
        {
            var inputModel = InputFactory.Model(
                "JsonAliasedItem",
                properties:
                [
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("aliasName", InputPrimitiveType.String, isReadOnly: true, isHttpMetadata: false),
                ],
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = """
                namespace Samples.Models
                {
                    public partial class JsonAliasedItem
                    {
                        public string AliasName => Name;
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel],
                customizationSources: [customSource]);

            var model = plugin.Object.TypeFactory.CreateModel(inputModel);
            Assert.That(model, Is.Not.Null);

            var generatedModel = plugin.Object.GetWriter(model!).Write().Content;
            var generatedSerialization = plugin.Object.GetWriter(model!.SerializationProviders[0]).Write().Content;

            Assert.That(model!.FullConstructor.Signature.Parameters.Select(p => p.Name), Does.Not.Contain("aliasName"));
            Assert.That(generatedModel, Does.Not.Contain("AliasName = aliasName"));
            // Deserializer still reads the JSON property into local variable, so the declaration must remain to avoid CS0103,
            // while the constructor call must not pass aliasName.
            Assert.That(generatedSerialization, Does.Contain("string aliasName = default;"));
            Assert.That(generatedSerialization, Does.Contain("return new global::Samples.Models.JsonAliasedItem(name, additionalBinaryDataProperties);"));
        }

        [Test]
        public void CustomGetterOnlyAliasProperty_ExcludedFromModelFactoryPrimarySignature()
        {
            var trackedResource = CreateTrackedResourceInputModel();
            var inputModel = InputFactory.Model(
                "NapsterOrganizationData",
                properties:
                [
                    InputFactory.Property("properties", InputPrimitiveType.String),
                    InputFactory.Property("organizationName", InputPrimitiveType.String, isReadOnly: true, isHttpMetadata: true, serializedName: "name"),
                ],
                baseModel: trackedResource,
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = """
                namespace Samples.Models
                {
                    public partial class NapsterOrganizationData
                    {
                        public string OrganizationName => Name;
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [trackedResource, inputModel],
                customizationSources: [customSource]);

            var modelFactory = plugin.Object.OutputLibrary.TypeProviders.OfType<ModelFactoryProvider>().Single();
            var factoryMethod = modelFactory.Methods.Single(m => m.Signature.Name == "NapsterOrganizationData");
            var generatedFactory = plugin.Object.GetWriter(modelFactory).Write().Content;

            Assert.That(factoryMethod.Signature.Parameters.Select(p => p.Name), Does.Not.Contain("organizationName"),
                $"Generated factory:\n{generatedFactory}");
            Assert.That(generatedFactory, Does.Not.Contain("organizationName"));
        }

        [Test]
        public void RequiredPropertyAsCustomGetterOnlyAlias_ExcludedFromPublicAndFullConstructors()
        {
            var baseModel = InputFactory.Model(
                "BaseRequiredItem",
                properties:
                [
                    InputFactory.Property("name", InputPrimitiveType.String, isRequired: true),
                    InputFactory.Property("aliasName", InputPrimitiveType.String, isRequired: true),
                ],
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var derivedModel = InputFactory.Model(
                "DerivedRequiredItem",
                properties:
                [
                    InputFactory.Property("extra", InputPrimitiveType.String, isRequired: true),
                ],
                baseModel: baseModel,
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = """
                namespace Samples.Models
                {
                    public partial class BaseRequiredItem
                    {
                        public string AliasName => Name;
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [baseModel, derivedModel],
                customizationSources: [customSource]);

            var baseProvider = plugin.Object.TypeFactory.CreateModel(baseModel);
            var derivedProvider = plugin.Object.TypeFactory.CreateModel(derivedModel);
            Assert.That(baseProvider, Is.Not.Null);
            Assert.That(derivedProvider, Is.Not.Null);

            var baseCode = plugin.Object.GetWriter(baseProvider!).Write().Content;
            var derivedCode = plugin.Object.GetWriter(derivedProvider!).Write().Content;

            Assert.That(baseCode, Does.Not.Contain("aliasName"));
            Assert.That(baseCode, Does.Not.Contain("AliasName ="));
            Assert.That(derivedCode, Does.Not.Contain("aliasName"));
        }

        [Test]
        public void PostExclusionConstructor_DeduplicatedAgainstCustomConstructor()
        {
            var inputModel = InputFactory.Model(
                "CustomCtorItem",
                properties:
                [
                    InputFactory.Property("name", InputPrimitiveType.String, isRequired: true),
                    InputFactory.Property("aliasName", InputPrimitiveType.String, isRequired: true),
                ],
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = """
                namespace Samples.Models
                {
                    public partial class CustomCtorItem
                    {
                        public CustomCtorItem(string name)
                        {
                            Name = name;
                        }

                        public string AliasName => Name;
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel],
                customizationSources: [customSource]);

            var model = plugin.Object.TypeFactory.CreateModel(inputModel);
            Assert.That(model, Is.Not.Null);

            var generatedModel = plugin.Object.GetWriter(model!).Write().Content;
            Assert.That(generatedModel, Does.Not.Contain("public CustomCtorItem(string name)"));
            Assert.That(generatedModel, Does.Not.Contain("aliasName"));
        }

        [Test]
        public void ExcludedCollectionAndKeywordNamedHttpMetadataProperties_CleanlyRemovedFromDeserializer()
        {
            var inputModel = InputFactory.Model(
                "CollectionAndKeywordItem",
                properties:
                [
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("items", InputFactory.Array(InputPrimitiveType.String), isReadOnly: true, isHttpMetadata: true),
                    InputFactory.Property("default", InputPrimitiveType.String, isReadOnly: true, isHttpMetadata: true),
                ],
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = """
                using System.Collections.Generic;

                namespace Samples.Models
                {
                    public partial class CollectionAndKeywordItem
                    {
                        public IReadOnlyList<string> Items => [];
                        public string Default => Name;
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel],
                customizationSources: [customSource]);

            var model = plugin.Object.TypeFactory.CreateModel(inputModel);
            Assert.That(model, Is.Not.Null);

            var generatedSerialization = plugin.Object.GetWriter(model!.SerializationProviders[0]).Write().Content;
            Assert.That(generatedSerialization, Does.Not.Contain("IReadOnlyList<string> items"));
            Assert.That(generatedSerialization, Does.Not.Contain("string @default = default;"));
            Assert.That(generatedSerialization, Does.Contain("return new global::Samples.Models.CollectionAndKeywordItem(name, additionalBinaryDataProperties);"));
        }

        [Test]
        public void ResourceDataModelProvider_ExcludesNonAssignableCustomGetterOnlyProperty()
        {
            var trackedResource = CreateTrackedResourceInputModel();
            var inputModel = InputFactory.Model(
                "NapsterOrganization",
                properties:
                [
                    InputFactory.Property("properties", InputPrimitiveType.String),
                    InputFactory.Property("organizationName", InputPrimitiveType.String, isReadOnly: true, isHttpMetadata: true, serializedName: "name"),
                ],
                baseModel: trackedResource,
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = """
                namespace Samples
                {
                    public partial class NapsterOrganizationData
                    {
                        public string OrganizationName => Name;
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [trackedResource, inputModel],
                customizationSources: [customSource]);

            var resourceDataModel = new ResourceDataModelProvider(inputModel);
            var generatedModel = plugin.Object.GetWriter(resourceDataModel).Write().Content;

            Assert.That(resourceDataModel.FullConstructor.Signature.Parameters.Select(p => p.Name), Does.Not.Contain("organizationName"));
            Assert.That(generatedModel, Does.Not.Contain("OrganizationName = organizationName"));
        }

        [Test]
        public void ShadowingCustomGetterOnlyProperty_RetainsFrameworkBaseConstructorParameter()
        {
            var trackedResource = CreateTrackedResourceInputModel();
            var inputModel = InputFactory.Model(
                "ShadowingResourceData",
                properties:
                [
                    InputFactory.Property("properties", InputPrimitiveType.String),
                ],
                baseModel: trackedResource,
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = """
                namespace Samples.Models
                {
                    public partial class ShadowingResourceData
                    {
                        public new string Name => base.Name;
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [trackedResource, inputModel],
                customizationSources: [customSource]);

            var model = plugin.Object.TypeFactory.CreateModel(inputModel);
            Assert.That(model, Is.Not.Null);

            var generatedModel = plugin.Object.GetWriter(model!).Write().Content;
            var fullCtorParams = model!.FullConstructor.Signature.Parameters.Select(p => p.Name).ToArray();

            Assert.That(fullCtorParams, Does.Contain("name"),
                $"Generated model:\n{generatedModel}");
            Assert.That(generatedModel, Does.Contain(": base(id, name, @type, systemData, location, tags)"));
        }

        [Test]
        public void DiscriminatedBaseWithComputedGetterDiscriminator_RemovesLiteralFromDerivedBaseInitializer()
        {
            var discriminator = InputFactory.Property("kind", InputPrimitiveType.String, isDiscriminator: true, isRequired: true);
            var derivedModel = InputFactory.Model(
                "DerivedPolyDevice",
                properties:
                [
                    InputFactory.Property("extra", InputPrimitiveType.String),
                ],
                discriminatedKind: "TypeA",
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var baseModel = new InputModelType(
                "BasePolyDevice",
                "Samples.Models",
                "Samples.Models.BasePolyDevice",
                "public",
                null,
                null,
                "Base discriminated device",
                InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                [discriminator],
                null,
                [],
                null,
                discriminator,
                new Dictionary<string, InputModelType> { ["TypeA"] = derivedModel },
                null,
                false,
                new InputSerializationOptions(),
                false);

            var customSource = """
                namespace Samples.Models
                {
                    public partial class BasePolyDevice
                    {
                        public string Kind => "TypeA";
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [baseModel, derivedModel],
                customizationSources: [customSource]);

            var baseProvider = plugin.Object.TypeFactory.CreateModel(baseModel);
            var derivedProvider = plugin.Object.TypeFactory.CreateModel(derivedModel);
            Assert.That(baseProvider, Is.Not.Null);
            Assert.That(derivedProvider, Is.Not.Null);

            var baseCode = plugin.Object.GetWriter(baseProvider!).Write().Content;
            var derivedCode = plugin.Object.GetWriter(derivedProvider!).Write().Content;

            Assert.That(baseCode, Does.Not.Contain("Kind = kind"));
            Assert.That(derivedCode, Does.Not.Contain(": base(\"TypeA\")"),
                $"Base:\n{baseCode}\nDerived:\n{derivedCode}");
        }

        [Test]
        public void ExcludedJsonAliasWithTrailingBackslashWireName_RetainsReferencedLocalInDeserializer()
        {
            var inputModel = InputFactory.Model(
                "BackslashWireItem",
                properties:
                [
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("aliasName", InputPrimitiveType.String, isReadOnly: true, isHttpMetadata: false, wireName: @"alias\"),
                ],
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json);

            var customSource = """
                namespace Samples.Models
                {
                    public partial class BackslashWireItem
                    {
                        public string AliasName => Name;
                    }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [inputModel],
                customizationSources: [customSource]);

            var model = plugin.Object.TypeFactory.CreateModel(inputModel);
            Assert.That(model, Is.Not.Null);

            var generatedSerialization = plugin.Object.GetWriter(model!.SerializationProviders[0]).Write().Content;

            Assert.That(generatedSerialization, Does.Contain("string aliasName = default;"),
                $"Generated serialization:\n{generatedSerialization}");
            Assert.That(generatedSerialization, Does.Contain("return new global::Samples.Models.BackslashWireItem(name, additionalBinaryDataProperties);"));
        }
    }
}

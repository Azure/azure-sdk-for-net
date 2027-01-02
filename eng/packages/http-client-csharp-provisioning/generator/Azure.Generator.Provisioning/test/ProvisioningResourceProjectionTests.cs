// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Models;
using Azure.Generator.Provisioning.Primitives;
using Azure.Generator.Provisioning.Providers;
using Azure.Generator.Provisioning.Tests.TestHelpers;
using Azure.Generator.Provisioning.Utilities;
using Azure.Generator.Provisioning.Visitors;
using Azure.Provisioning.Primitives;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Provisioning.Tests
{
    public class ProvisioningResourceProjectionTests
    {
        [SetUp]
        public void SetUp()
        {
            ProvisioningMockHelpers.LoadMockPlugin();
        }

        [Test]
        public void ProjectionDeserializesEmitterMetadata()
        {
            var model = CreateModel("TestResourceData");
            var method = CreateMethod(ResourceOperationKind.Create, ResourceScope.Extension);
            using var document = JsonDocument.Parse(
                """
                {
                  "resourceModelId": "Sample.Models.TestResourceData",
                  "resourceName": "TestResource",
                  "resourceType": "Microsoft.Test/widgets",
                  "singletonResourceName": "default",
                  "parentResourceId": "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}",
                  "nameConstraints": {
                    "pattern": "[a-z]+",
                    "minLength": 1,
                    "maxLength": 24
                  },
                  "resourceIdPatterns": [
                    "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/default"
                  ],
                  "apiVersions": [
                    "2024-01-01",
                    "2024-02-01"
                  ],
                  "methodIds": [
                    "Sample.CreateWidget"
                  ],
                  "rbacRoles": [
                    {
                      "name": "TestRole",
                      "value": "11111111-1111-1111-1111-111111111111"
                    }
                  ],
                  "readableScopes": [
                    "ResourceGroup"
                  ],
                  "writableScopes": [
                    "Extension"
                  ],
                  "isExtensionResource": true
                }
                """);

            var projection = ProvisioningResourceProjection.Deserialize(
                document.RootElement,
                new Dictionary<string, InputModelType> { [model.CrossLanguageDefinitionId] = model },
                new Dictionary<string, ResourceMethod> { [method.InputMethod.CrossLanguageDefinitionId] = method });

            Assert.That(projection.ResourceModel, Is.SameAs(model));
            Assert.That(projection.ResourceName, Is.EqualTo("TestResource"));
            Assert.That(projection.ResourceType, Is.EqualTo(new ResourceTypePattern("Microsoft.Test/widgets")));
            Assert.That(projection.SingletonResourceName, Is.EqualTo("default"));
            Assert.That(projection.ParentResourceId!.SerializedPath, Is.EqualTo(
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}"));
            Assert.That(projection.NameConstraints, Is.EqualTo(new ArmResourceNameConstraints("[a-z]+", 1, 24)));
            Assert.That(projection.ResourceIdPatterns.Select(p => p.SerializedPath), Is.EqualTo(new[]
            {
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/default"
            }));
            Assert.That(projection.ApiVersions, Is.EqualTo(new[] { "2024-01-01", "2024-02-01" }));
            Assert.That(projection.Methods, Is.EqualTo(new[] { method }));
            Assert.That(projection.RbacRoles, Is.EqualTo(new[]
            {
                new ArmResourceRbacRole("TestRole", "11111111-1111-1111-1111-111111111111")
            }));
            Assert.That(projection.ReadableScopes, Is.EqualTo(new[] { ResourceScope.ResourceGroup }));
            Assert.That(projection.WritableScopes, Is.EqualTo(new[] { ResourceScope.Extension }));
            Assert.That(projection.IsExtensionResource, Is.True);
        }

        [Test]
        public void ResourceVersionsAreRetainedAsNonRootType()
        {
            var model = CreateModel("TestResourceData");
            var resource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(resource);

            var resourceVersions = provider.NestedTypes.Single(type => type.Name == "ResourceVersions");
            var nonRootTypes = (HashSet<string>)typeof(CodeModelGenerator)
                .GetProperty("NonRootTypes", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(ProvisioningGenerator.Instance)!;

            Assert.That(resourceVersions.DeclarationModifiers.HasFlag(TypeSignatureModifiers.Public), Is.True);
            Assert.That(nonRootTypes, Does.Contain(resourceVersions.Type.FullyQualifiedName));
        }

        [Test]
        public void PreviewOnlyResourceIsExperimental()
        {
            var model = CreateModel("PreviewWidget");
            var resource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01-preview"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);

            var provider = CreateResourceProvider(resource);

            AssertExperimental(provider.Attributes);
        }

        [Test]
        public void ResourceWithStableVersionIsNotExperimental()
        {
            var model = CreateModel("StableWidget");
            var resource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01-preview", "2024-02-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);

            var provider = CreateResourceProvider(resource);

            Assert.That(provider.Attributes, Is.Empty);
        }

        [Test]
        public void PreviewOnlyModelIsExperimental()
        {
            var model = CreateModel("PreviewModel", apiVersions: ["2024-01-01-preview"]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                armProviderSchema: () => new ArmProviderSchema([], []));

            var provider = new ProvisioningModelProvider(model);

            AssertExperimental(provider.Attributes);
        }

        [TestCase("Experimental")]
        [TestCase("global::System.Diagnostics.CodeAnalysis.ExperimentalAttribute")]
        public void CustomModelExperimentalAttributeIsNotDuplicated(string attributeName)
        {
            var model = CreateModel("PreviewModel", apiVersions: ["2024-01-01-preview"]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                armProviderSchema: () => new ArmProviderSchema([], []),
                customizationSources:
                [
                    $$"""
                    using System.Diagnostics.CodeAnalysis;
                    namespace Azure.Provisioning.Tests;
                    [{{attributeName}}("CUSTOM001")]
                    public partial class PreviewModel { }
                    """
                ]);

            var provider = new ProvisioningModelProvider(model);

            Assert.That(provider.CustomCodeView, Is.Not.Null);
            Assert.That(provider.CustomCodeView!.Attributes.Single().Type.Name, Is.EqualTo("ExperimentalAttribute"));
            Assert.That(provider.Attributes, Is.Empty);
        }

        [Test]
        public void CustomResourceExperimentalAttributeIsNotDuplicated()
        {
            var model = CreateModel("PreviewWidget");
            var resource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01-preview"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                customizationSources:
                [
                    """
                    using System.Diagnostics.CodeAnalysis;
                    namespace Azure.Provisioning.Tests;
                    [Experimental("CUSTOM001")]
                    public partial class PreviewWidget { }
                    """
                ]);

            var provider = CreateResourceProvider(resource);

            Assert.That(provider.CustomCodeView, Is.Not.Null);
            Assert.That(provider.CustomCodeView!.Attributes.Single().Type.Name, Is.EqualTo("ExperimentalAttribute"));
            Assert.That(provider.Attributes, Is.Empty);
        }

        [Test]
        public void UnrelatedCustomAttributeDoesNotSuppressExperimentalInference()
        {
            var model = CreateModel("PreviewModel", apiVersions: ["2024-01-01-preview"]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                armProviderSchema: () => new ArmProviderSchema([], []),
                customizationSources:
                [
                    """
                    namespace Other
                    {
                        public class ExperimentalAttribute : System.Attribute { }
                    }
                    namespace Azure.Provisioning.Tests
                    {
                        [Other.Experimental]
                        public partial class PreviewModel { }
                    }
                    """
                ]);

            AssertExperimental(new ProvisioningModelProvider(model).Attributes);
        }

        [Test]
        public void StableModelWithPreviewOnlyPropertyMarksOnlyPropertyExperimental()
        {
            var previewProperty = CreateProperty(
                "PreviewValue",
                apiVersions: ["2024-01-01-preview"]);
            var stableProperty = CreateProperty(
                "StableValue",
                apiVersions: ["2024-01-01-preview", "2024-02-01"]);
            var model = CreateModel(
                "StableModel",
                [previewProperty, stableProperty],
                apiVersions: ["2024-01-01-preview", "2024-02-01"]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                armProviderSchema: () => new ArmProviderSchema([], []));

            var provider = new ProvisioningModelProvider(model);
            var properties = provider.Properties.ToDictionary(property => property.Name);

            Assert.That(provider.Attributes, Is.Empty);
            AssertExperimental(properties["PreviewValue"].Attributes);
            Assert.That(properties["StableValue"].Attributes, Is.Empty);
        }

        [TestCase("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Version>1.0.0</Version></PropertyGroup></Project>", true)]
        [TestCase("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Version>1.2.3</Version><ApiCompatVersion>1.1.0</ApiCompatVersion></PropertyGroup></Project>", true)]
        [TestCase("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Version> 1.2.3 </Version></PropertyGroup></Project>", true)]
        [TestCase("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Version>1.0.0-beta.1</Version></PropertyGroup></Project>", false)]
        [TestCase("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Version>1.2.0-beta.3</Version><ApiCompatVersion>1.1.0</ApiCompatVersion></PropertyGroup></Project>", false)]
        [TestCase("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Version>1.0.0-alpha.20261210.1</Version></PropertyGroup></Project>", false)]
        [TestCase("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Version>$(Version)</Version></PropertyGroup></Project>", false)]
        [TestCase("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup><ItemGroup><PackageReference Include=\"Azure.Provisioning\"><Version>1.0.0</Version></PackageReference></ItemGroup></Project>", false)]
        [TestCase("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Version>1.0.0", false)]
        [TestCase(null, false)]
        public void IsStablePackageReflectsCsprojVersion(string? csprojContent, bool expected)
        {
            const string packageName = "Azure.Provisioning.Sample";
            var tempRoot = Path.Combine(Path.GetTempPath(), $"provisioning-stable-test-{Guid.NewGuid():N}");
            try
            {
                if (csprojContent is not null)
                {
                    var srcDir = Path.Combine(tempRoot, "src");
                    Directory.CreateDirectory(srcDir);
                    File.WriteAllText(Path.Combine(srcDir, $"{packageName}.csproj"), csprojContent);
                }

                Assert.That(ApiVersionHelpers.IsStablePackage(tempRoot, packageName), Is.EqualTo(expected));
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }
        }

        [Test]
        public void StablePackageMarksPreviewResourceVersionExperimental()
        {
            var model = CreateModel("StableWidget");
            var resource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01", "2024-03-01-preview"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model], isStablePackage: true);

            var provider = CreateResourceProvider(resource);
            var resourceVersions = provider.NestedTypes.Single(nested => nested.Name == "ResourceVersions");
            var fields = resourceVersions.Fields.ToDictionary(field => field.Name);

            Assert.That(provider.Attributes, Is.Empty);
            AssertExperimental(fields["V2024_03_01_PREVIEW"].Attributes);
            Assert.That(fields["V2024_01_01"].Attributes, Is.Empty);
        }

        [Test]
        public void PreviewOnlyResourceOmitsExperimentalAttributesOnPropertiesAndResourceVersions()
        {
            var previewProperty = CreateProperty(
                "PreviewValue",
                apiVersions: ["2024-01-01-preview"]);
            var model = CreateModel(
                "PreviewWidget",
                [previewProperty],
                apiVersions: ["2024-01-01-preview"]);
            var resource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01-preview"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model], isStablePackage: true);

            var provider = CreateResourceProvider(resource);
            var resourceVersions = provider.NestedTypes.Single(nested => nested.Name == "ResourceVersions");

            AssertExperimental(provider.Attributes);
            Assert.That(provider.Properties.Single(property => property.Name == "PreviewValue").Attributes, Is.Empty);
            Assert.That(resourceVersions.Fields.Single(field => field.Name == "V2024_01_01_PREVIEW").Attributes, Is.Empty);
        }

        [Test]
        public void CustomExperimentalTypesOmitExperimentalAttributesOnMembers()
        {
            var previewModelProperty = CreateProperty(
                "PreviewModelValue",
                apiVersions: ["2024-03-01-preview"]);
            var customModel = CreateModel(
                "CustomExperimentalModel",
                [previewModelProperty],
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var previewResourceProperty = CreateProperty(
                "PreviewResourceValue",
                apiVersions: ["2024-03-01-preview"]);
            var nestedModelProperty = CreateProperty(
                "Nested",
                type: customModel,
                apiVersions: ["2024-03-01-preview"]);
            var customResourceModel = CreateModel(
                "CustomExperimentalWidget",
                [previewResourceProperty, nestedModelProperty],
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var resource = CreateMetadata(
                customResourceModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01", "2024-03-01-preview"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [customModel, customResourceModel],
                isStablePackage: true,
                customizationSources:
                [
                    """
                    using System.Diagnostics.CodeAnalysis;
                    namespace Azure.Provisioning.Tests;
                    [Experimental("CUSTOMMODEL001")]
                    public partial class CustomExperimentalModel { }
                    [Experimental("CUSTOMRESOURCE001")]
                    public partial class CustomExperimentalWidget { }
                    """
                ]);

            var resourceProvider = CreateResourceProvider(resource);
            var modelProvider = new ProvisioningModelProvider(customModel);
            var resourceVersions = resourceProvider.NestedTypes.Single(nested => nested.Name == "ResourceVersions");

            Assert.That(modelProvider.Attributes, Is.Empty);
            Assert.That(modelProvider.Properties.Single(property => property.Name == "PreviewModelValue").Attributes, Is.Empty);
            Assert.That(resourceProvider.Attributes, Is.Empty);
            Assert.That(resourceProvider.Properties.Single(property => property.Name == "PreviewResourceValue").Attributes, Is.Empty);
            Assert.That(resourceVersions.Fields.Single(field => field.Name == "V2024_03_01_PREVIEW").Attributes, Is.Empty);
        }

        [Test]
        public void NonExperimentalResourceKeepsExperimentalAttributesOnPreviewPropertyAndResourceVersion()
        {
            var previewProperty = CreateProperty(
                "PreviewValue",
                apiVersions: ["2024-03-01-preview"]);
            var stableProperty = CreateProperty(
                "StableValue",
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var model = CreateModel(
                "StableWidget",
                [previewProperty, stableProperty],
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var resource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01", "2024-03-01-preview"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model], isStablePackage: true);

            var provider = CreateResourceProvider(resource);
            var properties = provider.Properties.ToDictionary(property => property.Name);
            var resourceVersions = provider.NestedTypes.Single(nested => nested.Name == "ResourceVersions");
            var fields = resourceVersions.Fields.ToDictionary(field => field.Name);

            Assert.That(provider.Attributes, Is.Empty);
            AssertExperimental(properties["PreviewValue"].Attributes);
            Assert.That(properties["StableValue"].Attributes, Is.Empty);
            AssertExperimental(fields["V2024_03_01_PREVIEW"].Attributes);
            Assert.That(fields["V2024_01_01"].Attributes, Is.Empty);
        }

        [Test]
        public void ExperimentalTypeStripsOnlyMatchingExperimentalDiagnosticFromFlattenedProperty()
        {
            var innerLeafProperty = CreateProperty(
                "PreviewLeaf",
                apiVersions: ["2024-03-01-preview"]);
            var innerModel = CreateModel(
                "StableInner",
                [innerLeafProperty],
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var customWrapperLeaf = CreateProperty(
                "CustomWrapperLeaf",
                apiVersions: ["2024-03-01-preview"]);
            var customWrapperModel = CreateModel(
                "CustomWrapperModel",
                [customWrapperLeaf],
                apiVersions: ["2024-03-01-preview"]);
            var outerWrapperProperty = CreateProperty(
                "Inner",
                type: innerModel,
                apiVersions: ["2024-03-01-preview"]);
            var outerCustomWrapperProperty = CreateProperty(
                "CustomWrapper",
                type: customWrapperModel,
                apiVersions: ["2024-03-01-preview"]);
            var outerModel = CreateModel(
                "PreviewOuter",
                [outerWrapperProperty, outerCustomWrapperProperty],
                apiVersions: ["2024-03-01-preview"]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [innerModel, customWrapperModel, outerModel],
                armProviderSchema: () => new ArmProviderSchema([], []),
                isStablePackage: true,
                customizationSources:
                [
                    """
                    using System.Diagnostics.CodeAnalysis;
                    namespace Azure.Provisioning.Tests;
                    [Experimental("CUSTOMWRAPPER001")]
                    public partial class CustomWrapperModel { }
                    """
                ]);

            var innerProvider = ProvisioningGenerator.Instance.TypeFactory.CreateModel(innerModel)!;
            _ = ProvisioningGenerator.Instance.TypeFactory.CreateModel(customWrapperModel)!;
            var outerProvider = ProvisioningGenerator.Instance.TypeFactory.CreateModel(outerModel)!;

            var sameIdExperimental = new AttributeStatement(typeof(ExperimentalAttribute), [Literal("AZPROVISION001")]);
            var distinctExperimental = new AttributeStatement(typeof(ExperimentalAttribute), [Literal("CUSTOM001")]);
            var nonExperimental = new AttributeStatement(typeof(EditorBrowsableAttribute), [Literal(EditorBrowsableState.Never)]);

            var sameIdFlattenedProperty = CreateFlattenedProperty(
                outerProvider,
                outerProvider.Properties.Single(property => property.Name == "Inner"),
                "PreviewLeaf",
                "PreviewLeaf",
                attributes: [sameIdExperimental, nonExperimental]);
            var distinctLeafFlattenedProperty = CreateFlattenedProperty(
                outerProvider,
                outerProvider.Properties.Single(property => property.Name == "Inner"),
                "PreviewLeaf",
                "DistinctCustomLeaf",
                attributes: [distinctExperimental, nonExperimental]);
            var distinctWrapperFlattenedProperty = CreateFlattenedProperty(
                outerProvider,
                outerProvider.Properties.Single(property => property.Name == "CustomWrapper"),
                "CustomWrapperLeaf",
                "CustomWrapperLeaf");
            outerProvider.Update(properties:
            [
                .. outerProvider.Properties,
                sameIdFlattenedProperty,
                distinctLeafFlattenedProperty,
                distinctWrapperFlattenedProperty
            ]);

            new TestExperimentalFlattenedPropertyVisitor().Visit(outerProvider);

            AssertExperimental(outerProvider.Attributes);
            Assert.That(sameIdFlattenedProperty.Attributes.Any(ApiVersionHelpers.IsExperimental), Is.False);
            Assert.That(sameIdFlattenedProperty.Attributes, Has.Count.EqualTo(1));
            Assert.That(distinctLeafFlattenedProperty.Attributes, Has.Count.EqualTo(2));
            Assert.That(
                distinctLeafFlattenedProperty.Attributes.Select(ApiVersionHelpers.GetExperimentalDiagnosticId),
                Does.Contain("CUSTOM001"));
            Assert.That(
                distinctWrapperFlattenedProperty.Attributes.Select(ApiVersionHelpers.GetExperimentalDiagnosticId),
                Is.EqualTo(new[] { "CUSTOMWRAPPER001" }));
            AssertExperimental(innerProvider.Properties.Single(property => property.Name == "PreviewLeaf").Attributes);
        }

        [Test]
        public void InheritedFlattenedPathPreservesPreviewRestriction()
        {
            var previewLeafProperty = CreateProperty(
                "LeafValue",
                apiVersions: ["2024-03-01-preview"]);
            var previewWrapperModel = CreateModel(
                "PreviewWrapper",
                [previewLeafProperty],
                apiVersions: ["2024-03-01-preview"]);
            var baseWrapperProperty = CreateProperty(
                "PreviewWrapper",
                type: previewWrapperModel,
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var baseMiddleModel = CreateModel(
                "BaseMiddle",
                [baseWrapperProperty],
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var derivedMiddleModel = CreateModel(
                "DerivedMiddle",
                baseModel: baseMiddleModel,
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var outerMiddleProperty = CreateProperty(
                "Middle",
                type: derivedMiddleModel,
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var stableOuterModel = CreateModel(
                "StableOuter",
                [outerMiddleProperty],
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [previewWrapperModel, baseMiddleModel, derivedMiddleModel, stableOuterModel],
                armProviderSchema: () => new ArmProviderSchema([], []),
                isStablePackage: true);

            _ = ProvisioningGenerator.Instance.TypeFactory.CreateModel(previewWrapperModel)!;
            var baseMiddleProvider = ProvisioningGenerator.Instance.TypeFactory.CreateModel(baseMiddleModel)!;
            _ = ProvisioningGenerator.Instance.TypeFactory.CreateModel(derivedMiddleModel)!;
            var stableOuterProvider = ProvisioningGenerator.Instance.TypeFactory.CreateModel(stableOuterModel)!;

            var baseFlattenedProperty = CreateFlattenedProperty(
                baseMiddleProvider,
                baseMiddleProvider.Properties.Single(property => property.Name == "PreviewWrapper"),
                "LeafValue",
                "BaseFlattenedValue");
            baseMiddleProvider.Update(properties: [.. baseMiddleProvider.Properties, baseFlattenedProperty]);

            var outerFlattenedProperty = CreateFlattenedProperty(
                stableOuterProvider,
                stableOuterProvider.Properties.Single(property => property.Name == "Middle"),
                "BaseFlattenedValue",
                "OuterFlattenedValue");
            stableOuterProvider.Update(properties: [.. stableOuterProvider.Properties, outerFlattenedProperty]);

            // Visit the outer model before the base model to verify traversal resolves inherited paths directly.
            new TestExperimentalFlattenedPropertyVisitor().Visit(stableOuterProvider);

            Assert.That(stableOuterProvider.Attributes, Is.Empty);
            AssertExperimental(outerFlattenedProperty.Attributes);
        }

        [Test]
        public void DerivedOuterFlatteningThroughInheritedWrapperPreservesPreviewRestriction()
        {
            var previewLeafProperty = CreateProperty(
                "LeafValue",
                apiVersions: ["2024-03-01-preview"]);
            var previewWrapperModel = CreateModel(
                "PreviewWrapper",
                [previewLeafProperty],
                apiVersions: ["2024-03-01-preview"]);
            var inheritedWrapperProperty = CreateProperty(
                "InheritedWrapper",
                type: previewWrapperModel,
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var baseOuterModel = CreateModel(
                "BaseOuter",
                [inheritedWrapperProperty],
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            var derivedOuterModel = CreateModel(
                "DerivedOuter",
                baseModel: baseOuterModel,
                apiVersions: ["2024-01-01", "2024-03-01-preview"]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [previewWrapperModel, baseOuterModel, derivedOuterModel],
                armProviderSchema: () => new ArmProviderSchema([], []),
                isStablePackage: true);

            _ = ProvisioningGenerator.Instance.TypeFactory.CreateModel(previewWrapperModel)!;
            var baseOuterProvider = ProvisioningGenerator.Instance.TypeFactory.CreateModel(baseOuterModel)!;
            var derivedOuterProvider = ProvisioningGenerator.Instance.TypeFactory.CreateModel(derivedOuterModel)!;

            var derivedFlattenedProperty = CreateFlattenedProperty(
                derivedOuterProvider,
                baseOuterProvider.Properties.Single(property => property.Name == "InheritedWrapper"),
                "LeafValue",
                "DerivedFlattenedValue");
            derivedOuterProvider.Update(properties: [.. derivedOuterProvider.Properties, derivedFlattenedProperty]);

            new TestExperimentalFlattenedPropertyVisitor().Visit(derivedOuterProvider);

            Assert.That(derivedOuterProvider.Attributes, Is.Empty);
            AssertExperimental(derivedFlattenedProperty.Attributes);
        }

        [TestCase(new[] { "2018-03-01-beta" }, true)]
        [TestCase(new[] { "2018-03-01-BETA" }, true)]
        [TestCase(new[] { "2018-03-01-beta", "2020-05-01-preview" }, true)]
        [TestCase(new[] { "2018-03-01-beta", "2020-05-01" }, false)]
        public void BetaApiVersionsControlExperimentalInferenceForResourceModelAndProperty(
            string[] apiVersions,
            bool expectedExperimental)
        {
            var property = CreateProperty("BetaValue", apiVersions: apiVersions);
            var model = CreateModel("BetaModel", [property], apiVersions: apiVersions);
            var stableModelWithProperty = CreateModel(
                "StableHost",
                [property],
                apiVersions: ["2020-05-01"]);
            var resourceModel = CreateModel(
                "BetaWidget",
                [
                    CreateProperty("BetaModelProp", type: model, apiVersions: apiVersions),
                    CreateProperty("StableHostProp", type: stableModelWithProperty, apiVersions: ["2020-05-01"])
                ],
                apiVersions: apiVersions);
            var resource = CreateMetadata(
                resourceModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                apiVersions,
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [model, stableModelWithProperty, resourceModel],
                isStablePackage: true);

            var resourceProvider = CreateResourceProvider(resource);
            var modelProvider = new ProvisioningModelProvider(model);
            var stableHostProvider = new ProvisioningModelProvider(stableModelWithProperty);
            var hostedProperty = stableHostProvider.Properties.Single(p => p.Name == "BetaValue");

            if (expectedExperimental)
            {
                AssertExperimental(resourceProvider.Attributes);
                AssertExperimental(modelProvider.Attributes);
                AssertExperimental(hostedProperty.Attributes);
            }
            else
            {
                Assert.That(resourceProvider.Attributes, Is.Empty);
                Assert.That(modelProvider.Attributes, Is.Empty);
                Assert.That(hostedProperty.Attributes, Is.Empty);
            }
        }

        [Test]
        public void BetaApiVersionsAreTreatedAsPrereleaseInResourceVersions()
        {
            var betaLatestModel = CreateModel("BetaLatestWidget");
            var betaLatestResource = CreateMetadata(
                betaLatestModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/betaLatestWidgets/{widgetName}",
                "Microsoft.Test/betaLatestWidgets",
                ResourceScope.ResourceGroup,
                ["2017-01-01", "2018-03-01-beta"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            var stableLatestModel = CreateModel("StableLatestWidget");
            var stableLatestResource = CreateMetadata(
                stableLatestModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/stableLatestWidgets/{widgetName}",
                "Microsoft.Test/stableLatestWidgets",
                ResourceScope.ResourceGroup,
                ["2018-03-01-beta", "2020-05-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [betaLatestModel, stableLatestModel],
                isStablePackage: true);

            var providers = CreateAndRegisterResourceProviders(betaLatestResource, stableLatestResource);
            var betaLatestFields = providers[0].NestedTypes
                .Single(nested => nested.Name == "ResourceVersions")
                .Fields.ToDictionary(field => field.Name);
            var stableLatestFields = providers[1].NestedTypes
                .Single(nested => nested.Name == "ResourceVersions")
                .Fields.ToDictionary(field => field.Name);

            Assert.That(providers[0].Attributes, Is.Empty);
            AssertExperimental(betaLatestFields["V2018_03_01_BETA"].Attributes);
            Assert.That(betaLatestFields["V2017_01_01"].Attributes, Is.Empty);

            Assert.That(providers[1].Attributes, Is.Empty);
            Assert.That(stableLatestFields.Keys, Is.EquivalentTo(new[] { "V2020_05_01" }));
            Assert.That(stableLatestFields["V2020_05_01"].Attributes, Is.Empty);
        }

        private static PropertyProvider CreateFlattenedProperty(
            TypeProvider enclosingType,
            PropertyProvider outerProperty,
            string forwardedMemberName,
            string propertyName,
            IReadOnlyList<AttributeStatement>? attributes = null)
        {
            var outerMember = (MemberExpression)outerProperty;
            var body = new MethodPropertyBody(
                Return(new TernaryConditionalExpression(
                    outerMember.Is(Null),
                    Default,
                    new MemberExpression(outerMember, forwardedMemberName))));
            var wireInfo = new PropertyWireInformation(
                SerializationFormat.Default,
                isRequired: false,
                isReadOnly: false,
                isNullable: false,
                isDiscriminator: false,
                serializedName: forwardedMemberName,
                isHttpMetadata: false,
                isApiVersion: false);
            return new PropertyProvider(
                null,
                MethodSignatureModifiers.Public,
                typeof(string),
                propertyName,
                body,
                enclosingType,
                wireInfo: wireInfo,
                attributes: attributes);
        }

        private sealed class TestExperimentalFlattenedPropertyVisitor : ExperimentalFlattenedPropertyVisitor
        {
            public TypeProvider? Visit(TypeProvider type) => VisitType(type);
        }

        [Test]
        public void PrereleasePackageSuppressesExperimentalAttributesOnResourceAndResourceVersions()
        {
            var previewModel = CreateModel("PreviewWidget");
            var previewResource = CreateMetadata(
                previewModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/previewWidgets/{widgetName}",
                "Microsoft.Test/previewWidgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01-preview"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            var mixedModel = CreateModel("MixedWidget");
            var mixedResource = CreateMetadata(
                mixedModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/mixedWidgets/{widgetName}",
                "Microsoft.Test/mixedWidgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01", "2024-03-01-preview"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [previewModel, mixedModel],
                isStablePackage: false);

            var providers = CreateAndRegisterResourceProviders(previewResource, mixedResource);
            var previewVersions = providers[0].NestedTypes.Single(nested => nested.Name == "ResourceVersions");
            var mixedVersions = providers[1].NestedTypes.Single(nested => nested.Name == "ResourceVersions");

            Assert.That(providers[0].Attributes, Is.Empty);
            Assert.That(previewVersions.Fields.Single(field => field.Name == "V2024_01_01_PREVIEW").Attributes, Is.Empty);
            Assert.That(providers[1].Attributes, Is.Empty);
            Assert.That(mixedVersions.Fields.SelectMany(field => field.Attributes), Is.Empty);
        }

        [Test]
        public void PrereleasePackageSuppressesExperimentalAttributesOnModelAndProperty()
        {
            var previewProperty = CreateProperty(
                "PreviewValue",
                apiVersions: ["2024-01-01-preview"]);
            var model = CreateModel(
                "PreviewModel",
                [previewProperty],
                apiVersions: ["2024-01-01-preview"]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                armProviderSchema: () => new ArmProviderSchema([], []),
                isStablePackage: false);

            var provider = new ProvisioningModelProvider(model);

            Assert.That(provider.Attributes, Is.Empty);
            Assert.That(provider.Properties.Single().Attributes, Is.Empty);
        }

        [Test]
        public void ReadOnlyResourcePropertiesAreNotSettable()
        {
            var writableProperty = CreateProperty("WritableValue");
            var model = CreateModel("ReadOnlyWidget", [writableProperty]);
            var readOnlyResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(readOnlyResource);

            var propertyInfo = ((IProvisioningPropertyInfo)provider).GetProvisioningPropertyInfo(writableProperty);

            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsSettable, Is.False);
        }

        [Test]
        public void UpdateOnlyResourcePropertiesAreNotSettable()
        {
            var writableProperty = CreateProperty("WritableValue");
            var model = CreateModel("UpdateOnlyWidget", [writableProperty]);
            var updateOnlyResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Update, ResourceScope.ResourceGroup)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(updateOnlyResource);

            var propertyInfo = ((IProvisioningPropertyInfo)provider).GetProvisioningPropertyInfo(writableProperty);

            Assert.That(provider.ResourceProjection!.WritableScopes, Is.Empty);
            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsSettable, Is.False);
        }

        [Test]
        public void ReadOnlyExtensionResourceExposesScopeMetadata()
        {
            var model = CreateModel("ReadOnlyExtension");
            var resource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}/providers/Microsoft.Test/extensions/{extensionName}",
                "Microsoft.Test/extensions",
                ResourceScope.Extension,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.Extension)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(resource);

            Assert.That(provider.ResourceProjection!.WritableScopes, Is.Empty);
            Assert.That(provider.ResourceProjection.IsExtensionResource, Is.True);
            Assert.That(provider.Properties.Any(property => property.Name == "Scope"), Is.True);
        }

        [Test]
        public void WritableExtensionResourceExposesScopeMetadata()
        {
            var model = CreateModel("WritableExtension");
            var resource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}/providers/Microsoft.Test/extensions/{extensionName}",
                "Microsoft.Test/extensions",
                ResourceScope.Extension,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.Extension),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.Extension)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(resource);

            Assert.That(provider.ResourceProjection!.WritableScopes, Does.Contain(ResourceScope.Extension));
            Assert.That(provider.ResourceProjection.IsExtensionResource, Is.True);
            Assert.That(provider.Properties.Any(property => property.Name == "Scope"), Is.True);
            Assert.That(provider.Fields.Single(field => field.Name == "_scope").Type.Name,
                Is.EqualTo("ProvisioningResourceReference"));
            string generated = new TypeProviderWriter(provider).Write().Content;
            Assert.That(generated, Does.Contain("DefineProperty<string>(nameof(Scope)"));
            Assert.That(generated, Does.Not.Contain("DefineResource<"));
            Assert.That(ProvisioningGenerator.Instance.OutputLibrary.TypeProviders
                .OfType<ProvisioningResourceReferenceProvider>().Count(), Is.EqualTo(1));
        }

        [Test]
        public void ReadOnlyResourceNameRemainsSettable()
        {
            var nameProperty = CreateProperty("Name", isRequired: true);
            var model = CreateModel("ReadOnlyWidget", [nameProperty]);
            var readOnlyResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(readOnlyResource);

            var propertyInfo = ((IProvisioningPropertyInfo)provider).GetProvisioningPropertyInfo(nameProperty);

            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsRequired, Is.True);
            Assert.That(propertyInfo.IsSettable, Is.True);
        }

        [Test]
        public void ReadOnlyResourceRequiredBodyPropertiesAreNotRequired()
        {
            var requiredProperty = CreateProperty("RequiredValue", isRequired: true);
            var model = CreateModel("ReadOnlyWidget", [requiredProperty]);
            var readOnlyResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(readOnlyResource);

            var propertyInfo = ((IProvisioningPropertyInfo)provider).GetProvisioningPropertyInfo(requiredProperty);

            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsRequired, Is.False);
            Assert.That(propertyInfo.IsSettable, Is.False);
        }

        [Test]
        public void UppercaseSerializedNameIsNotTreatedAsResourceNameMetadata()
        {
            var uppercaseNameProperty = CreateProperty("Name", isRequired: true, serializedName: "Name");
            var model = CreateModel("ReadOnlyWidget", [uppercaseNameProperty]);
            var readOnlyResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(readOnlyResource);

            var propertyInfo = ((IProvisioningPropertyInfo)provider).GetProvisioningPropertyInfo(uppercaseNameProperty);

            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsRequired, Is.False);
            Assert.That(propertyInfo.IsSettable, Is.False);
        }

        [Test]
        public void UppercaseSerializedTypeIsNotTreatedAsResourceTypeMetadata()
        {
            var uppercaseTypeProperty = CreateProperty("Type", isReadOnly: true, serializedName: "Type");
            var model = CreateModel("ReadOnlyWidget", [uppercaseTypeProperty]);
            var readOnlyResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(readOnlyResource);

            var propertyInfo = ((IProvisioningPropertyInfo)provider).GetProvisioningPropertyInfo(uppercaseTypeProperty);

            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.True);
        }

        [Test]
        public void ModelOnlyReferencedByReadOnlyResourceIsNotSettable()
        {
            var detailsValueProperty = CreateProperty("RequiredValue", isRequired: true);
            var detailsModel = CreateModel("ReadOnlyWidgetDetails", [detailsValueProperty]);
            var detailsProperty = CreateProperty("Details", type: detailsModel);
            var resourceModel = CreateModel("ReadOnlyWidget", [detailsProperty]);
            var readOnlyResource = CreateMetadata(
                resourceModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [resourceModel, detailsModel]);
            var resourceProvider = CreateResourceProvider(readOnlyResource);
            RegisterResourceProviders(resourceProvider);
            var modelProvider = new ProvisioningModelProvider(detailsModel);

            var propertyInfo = ((IProvisioningPropertyInfo)modelProvider).GetProvisioningPropertyInfo(detailsValueProperty);

            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsRequired, Is.False);
            Assert.That(propertyInfo.IsSettable, Is.False);
        }

        [Test]
        public void ModelReferencedByWritableResourceRemainsSettable()
        {
            var detailsValueProperty = CreateProperty("RequiredValue", isRequired: true);
            var detailsModel = CreateModel("WritableWidgetDetails", [detailsValueProperty]);
            var detailsProperty = CreateProperty("Details", type: detailsModel);
            var resourceModel = CreateModel("WritableWidget", [detailsProperty]);
            var writableResource = CreateMetadata(
                resourceModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [resourceModel, detailsModel]);
            var resourceProvider = CreateResourceProvider(writableResource);
            RegisterResourceProviders(resourceProvider);
            var modelProvider = new ProvisioningModelProvider(detailsModel);

            var propertyInfo = ((IProvisioningPropertyInfo)modelProvider).GetProvisioningPropertyInfo(detailsValueProperty);

            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsRequired, Is.True);
            Assert.That(propertyInfo.IsSettable, Is.True);
        }

        [Test]
        public void DerivedModelPropertyHidingBasePropertyUsesNewModifier()
        {
            var baseProperty = CreateProperty("HostName");
            var derivedProperty = CreateProperty("HostName", isRequired: true);
            var baseModel = CreateModel("BaseOriginProperties", [baseProperty]);
            var derivedModel = CreateModel("OriginProperties", [derivedProperty], baseModel);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [baseModel, derivedModel],
                armProviderSchema: () => new ArmProviderSchema([], []));
            var modelProvider = new ProvisioningModelProvider(derivedModel);

            var property = modelProvider.Properties.Single(property => property.Name == "HostName");

            Assert.That(property.Modifiers.HasFlag(MethodSignatureModifiers.New), Is.True);
        }

        [Test]
        public void DerivedModelPropertyWithDifferentBicepPathUsesNewModifier()
        {
            var baseProperty = CreateProperty("HostName", serializedName: "host");
            var derivedProperty = CreateProperty("HostName", serializedName: "hostName");
            var baseModel = CreateModel("BaseOriginProperties", [baseProperty]);
            var derivedModel = CreateModel("OriginProperties", [derivedProperty], baseModel);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [baseModel, derivedModel],
                armProviderSchema: () => new ArmProviderSchema([], []));
            var modelProvider = new ProvisioningModelProvider(derivedModel);

            var property = modelProvider.Properties.Single(property => property.Name == "HostName");

            Assert.That(property.Modifiers.HasFlag(MethodSignatureModifiers.New), Is.True);
            Assert.That(((ProvisioningPropertyProvider)property).BicepPath, Is.EqualTo(new[] { "hostName" }));
        }

        [Test]
        public void GeneratedBasePropertiesRemainOnGeneratedBase()
        {
            var baseModel = CreateModel(
                "BaseOriginProperties",
                [CreateProperty("HostName")]);
            var derivedModel = CreateModel(
                "OriginProperties",
                [CreateProperty("Priority")],
                baseModel);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [baseModel, derivedModel],
                armProviderSchema: () => new ArmProviderSchema([], []));

            var modelProvider = new ProvisioningModelProvider(derivedModel);

            Assert.That(modelProvider.BaseModelProvider, Is.Not.Null);
            Assert.That(
                modelProvider.Properties.Select(property => property.Name),
                Is.EquivalentTo(new[] { "Priority" }));
        }

        [Test]
        public void GeneratedBasePropertyUsageDifferencesDoNotRequireNewProperty()
        {
            var baseModel = CreateModel(
                "WriteableSubResourceData",
                [CreateProperty("Id", isRequired: true)]);
            var derivedModel = CreateModel(
                "SubResourceDataWithStatus",
                [CreateProperty("Status")],
                baseModel);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [baseModel, derivedModel],
                armProviderSchema: () => new ArmProviderSchema([], []),
                modelSettableUsage: new Dictionary<string, bool>
                {
                    [baseModel.CrossLanguageDefinitionId] = true,
                    [derivedModel.CrossLanguageDefinitionId] = false
                });

            var modelProvider = new ProvisioningModelProvider(derivedModel);

            Assert.That(modelProvider.BaseModelProvider, Is.Not.Null);
            Assert.That(
                modelProvider.Properties.Select(property => property.Name),
                Is.EquivalentTo(new[] { "Status" }));
        }

        [Test]
        public void PropertyProvidedByCustomOnlyBaseIsNotGeneratedAgain()
        {
            var model = CreateModel(
                "CustomDerivedModel",
                [
                    CreateProperty("HostName"),
                    CreateProperty("Priority")
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [model],
                armProviderSchema: () => new ArmProviderSchema([], []),
                customizationSources:
                [
                    """
                    namespace Azure.Provisioning.Tests
                    {
                        public class CustomBase
                        {
                            public BicepValue<string> HostName { get; }
                        }

                        public partial class CustomDerivedModel : CustomBase
                        {
                        }
                    }
                    """
                ]);

            var modelProvider = new ProvisioningModelProvider(model);

            Assert.That(modelProvider.BaseType?.Name, Is.EqualTo("CustomBase"));
            Assert.That(
                modelProvider.Properties.Select(property => property.Name),
                Is.EquivalentTo(new[] { "Priority" }));
        }

        [Test]
        public void MostDerivedPropertyWinsWhenSkippedInputBasesRepeatAName()
        {
            var skippedBase = CreateModel(
                "Resource",
                [CreateProperty("Name", serializedName: "baseName")],
                crossLanguageDefinitionId: "Azure.ResourceManager.CommonTypes.Resource");
            var derivedModel = CreateModel(
                "ExportRun",
                [CreateProperty("Name", serializedName: "derivedName")],
                skippedBase);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [skippedBase, derivedModel],
                armProviderSchema: () => new ArmProviderSchema([], []));

            var modelProvider = new ProvisioningModelProvider(derivedModel);
            var property = modelProvider.Properties.Single(property => property.Name == "Name");

            Assert.That(((ProvisioningPropertyProvider)property).BicepPath, Is.EqualTo(new[] { "derivedName" }));
        }

        [Test]
        public void InputBasePropertiesAreFlattenedWhenBaseIsNotRepresentedInGeneratedHierarchy()
        {
            var resourceBase = CreateModel(
                "Resource",
                [
                    CreateProperty("Id", isReadOnly: true),
                    CreateProperty("Name", isReadOnly: true),
                    CreateProperty("Type", isReadOnly: true),
                    CreateProperty("SystemData", isReadOnly: true)
                ],
                crossLanguageDefinitionId: "Azure.ResourceManager.CommonTypes.Resource");
            var exportRun = CreateModel(
                "ExportRun",
                [CreateProperty("ETag")],
                resourceBase);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [resourceBase, exportRun],
                armProviderSchema: () => new ArmProviderSchema([], []));

            var modelProvider = new ProvisioningModelProvider(exportRun);

            Assert.That(modelProvider.Type.BaseType, Is.EqualTo(new CSharpType(typeof(ProvisionableConstruct))));
            Assert.That(
                modelProvider.Properties.Select(property => property.Name),
                Is.EquivalentTo(new[] { "ETag", "Id", "Name", "Type", "SystemData" }));
        }

        [Test]
        public void ReadOnlyResourceModelReferencedByWritableParentBodyIsSettable()
        {
            var childNameProperty = CreateProperty("Name", isRequired: true);
            var childValueProperty = CreateProperty("HostName", isRequired: true);
            var childModel = CreateModel("FrontendEndpoint", [childNameProperty, childValueProperty]);
            var childListProperty = CreateProperty(
                "FrontendEndpoints",
                type: new InputArrayType("array", "ArrayFrontendEndpoint", childModel));
            var parentModel = CreateModel("FrontDoor", [childListProperty]);
            var readOnlyChildResource = CreateMetadata(
                childModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/frontDoors/{frontDoorName}/frontendEndpoints/{frontendEndpointName}",
                "Microsoft.Test/frontDoors/frontendEndpoints",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)],
                parentResourceId: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/frontDoors/{frontDoorName}");
            var writableParentResource = CreateMetadata(
                parentModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/frontDoors/{frontDoorName}",
                "Microsoft.Test/frontDoors",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [parentModel, childModel]);
            var providers = CreateAndRegisterResourceProviders(writableParentResource, readOnlyChildResource);
            var parentProvider = providers[0];
            var childProvider = providers[1];

            var childNameInfo = ((IProvisioningPropertyInfo)childProvider).GetProvisioningPropertyInfo(childNameProperty);
            var childValueInfo = ((IProvisioningPropertyInfo)childProvider).GetProvisioningPropertyInfo(childValueProperty);

            Assert.That(ProvisioningGenerator.Instance.InputLibrary.IsModelSettable(childModel), Is.True);
            Assert.That(childProvider.Constructors.Single().Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
            Assert.That(childNameInfo, Is.Not.Null);
            Assert.That(childNameInfo!.IsSettable, Is.True);
            Assert.That(childValueInfo, Is.Not.Null);
            Assert.That(childValueInfo!.IsOutput, Is.False);
            Assert.That(childValueInfo.IsRequired, Is.True);
            Assert.That(childValueInfo.IsSettable, Is.True);
        }

        [Test]
        public void SharedResourceModelUsesModelSettableUsage()
        {
            var valueProperty = CreateProperty("Value", isRequired: true);
            var sharedModel = CreateModel("Profile", [valueProperty]);
            var writableResource = CreateMetadata(
                sharedModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/profiles/{profileName}",
                "Microsoft.Test/profiles",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            var readOnlySiblingResource = CreateMetadata(
                sharedModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/profiles/{profileName}/revisions/{revisionName}",
                "Microsoft.Test/profiles/revisions",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                resourceName: "ProfileRevision",
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)],
                parentResourceId: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/profiles/{profileName}");
            ProvisioningMockHelpers.LoadMockPlugin(
                inputModels: () => [sharedModel],
                customizationSources:
                [
                    """
                    namespace Azure.Provisioning.Tests;

                    public partial class Profile
                    {
                    }
                    """
                ]);
            var providers = CreateAndRegisterResourceProviders(writableResource, readOnlySiblingResource);
            var writableProvider = providers[0];
            var readOnlySiblingProvider = providers[1];

            Assert.That(writableProvider.Name, Is.EqualTo("Profile"));
            Assert.That(readOnlySiblingProvider.Name, Is.EqualTo("ProfileRevision"));
            var writablePropertyInfo = ((IProvisioningPropertyInfo)writableProvider).GetProvisioningPropertyInfo(valueProperty);
            var readOnlySiblingPropertyInfo = ((IProvisioningPropertyInfo)readOnlySiblingProvider).GetProvisioningPropertyInfo(valueProperty);

            Assert.That(ProvisioningGenerator.Instance.InputLibrary.IsModelSettable(sharedModel), Is.True);
            Assert.That(writablePropertyInfo, Is.Not.Null);
            Assert.That(writablePropertyInfo!.IsSettable, Is.True);
            Assert.That(readOnlySiblingPropertyInfo, Is.Not.Null);
            Assert.That(readOnlySiblingPropertyInfo!.IsSettable, Is.True);
            Assert.That(readOnlySiblingProvider.Constructors.Single().Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
        }

        [Test]
        public void ReadOnlyResourceDoesNotInheritSettableUsageThroughNonDiscriminatorBaseModel()
        {
            var baseModel = CreateModel("ProxyResource");
            var writableProperty = CreateProperty("WritableValue", isRequired: true);
            var writableModel = CreateModel("WritableResource", [writableProperty], baseModel);
            var readOnlyProperty = CreateProperty("ReadOnlyValue", isRequired: true);
            var readOnlyModel = CreateModel("DeletedResource", [readOnlyProperty], baseModel);
            var writableResource = CreateMetadata(
                writableModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/resources/{resourceName}",
                "Microsoft.Test/resources",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            var readOnlyResource = CreateMetadata(
                readOnlyModel,
                "/subscriptions/{subscriptionId}/providers/Microsoft.Test/deletedResources/{resourceName}",
                "Microsoft.Test/deletedResources",
                ResourceScope.Subscription,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.Subscription)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [baseModel, writableModel, readOnlyModel]);
            var providers = CreateAndRegisterResourceProviders(writableResource, readOnlyResource);
            var writableProvider = providers[0];
            var readOnlyProvider = providers[1];

            var writablePropertyInfo = ((IProvisioningPropertyInfo)writableProvider).GetProvisioningPropertyInfo(writableProperty);
            var readOnlyPropertyInfo = ((IProvisioningPropertyInfo)readOnlyProvider).GetProvisioningPropertyInfo(readOnlyProperty);

            Assert.That(ProvisioningGenerator.Instance.InputLibrary.IsModelSettable(writableModel), Is.True);
            Assert.That(ProvisioningGenerator.Instance.InputLibrary.IsModelSettable(readOnlyModel), Is.False);
            Assert.That(writablePropertyInfo, Is.Not.Null);
            Assert.That(writablePropertyInfo!.IsSettable, Is.True);
            Assert.That(readOnlyPropertyInfo, Is.Not.Null);
            Assert.That(readOnlyPropertyInfo!.IsSettable, Is.False);
            Assert.That(readOnlyProvider.Constructors.Single().Signature.Modifiers.HasFlag(MethodSignatureModifiers.Internal), Is.True);
        }

        [Test]
        public void SingletonResourceNameIsNotSettable()
        {
            var nameProperty = CreateProperty("Name", isRequired: true);
            var model = CreateModel("SingletonWidget", [nameProperty]);
            var singletonResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/default",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                singletonResourceName: "default",
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(singletonResource);

            var propertyInfo = ((IProvisioningPropertyInfo)provider).GetProvisioningPropertyInfo(nameProperty);

            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsSettable, Is.False);
            Assert.That(propertyInfo.DefaultValue, Is.EqualTo("default"));
        }

        [Test]
        public void SingletonResourceWithImmediateGeneratedParentHasTypedParentAndSettableDefaultName()
        {
            var parentModel = CreateModel("Parent");
            var nameProperty = CreateProperty("Name", isRequired: true);
            var singletonModel = CreateModel("SingletonSetting", [nameProperty]);
            var parentResource = CreateMetadata(
                parentModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}",
                "Microsoft.Test/parents",
                ResourceScope.ResourceGroup,
                ["2024-01-01"]);
            var singletonResource = CreateMetadata(
                singletonModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}/settings/default",
                "Microsoft.Test/parents/settings",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                singletonResourceName: "default",
                parentResourceId: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}",
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [parentModel, singletonModel]);
            var providers = CreateAndRegisterResourceProviders(parentResource, singletonResource);
            var parentProperty = providers[1].Properties.Single(property => property.Name == "Parent");

            var propertyInfo = ((IProvisioningPropertyInfo)providers[1]).GetProvisioningPropertyInfo(nameProperty);

            Assert.That(parentProperty.Type.FullyQualifiedName, Is.EqualTo(providers[0].Type.FullyQualifiedName));
            Assert.That(providers[1].Fields.Single(field => field.Name == "_parent").Type.Name,
                Is.EqualTo("ProvisioningResourceReference"));
            string generated = new TypeProviderWriter(providers[1]).Write().Content;
            Assert.That(generated, Does.Contain("DefineProperty<string>(nameof(Parent)"));
            Assert.That(generated, Does.Contain("new string[] { \"parent\" })"));
            Assert.That(generated, Does.Not.Contain("DefineResource<"));
            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsSettable, Is.True);
            Assert.That(propertyInfo.DefaultValue, Is.EqualTo("default"));
        }

        [Test]
        public void SingletonResourceWithoutGeneratedParentHasSettableName()
        {
            var nameProperty = CreateProperty("Name", isRequired: true);
            var model = CreateModel("SingletonSetting", [nameProperty]);
            var singletonResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}/settings/default",
                "Microsoft.Test/parents/settings",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                singletonResourceName: "default",
                parentResourceId: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}",
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(singletonResource);

            var propertyInfo = ((IProvisioningPropertyInfo)provider).GetProvisioningPropertyInfo(nameProperty);

            Assert.That(provider.Properties.Any(property => property.Name == "Parent"), Is.False);
            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsRequired, Is.True);
            Assert.That(propertyInfo.IsSettable, Is.True);
            Assert.That(propertyInfo.DefaultValue, Is.Null);
        }

        [Test]
        public void SingletonResourceWithDistantGeneratedParentHasSettableName()
        {
            var parentModel = CreateModel("Parent");
            var nameProperty = CreateProperty("Name", isRequired: true);
            var singletonModel = CreateModel("SingletonSetting", [nameProperty]);
            var parentResource = CreateMetadata(
                parentModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}",
                "Microsoft.Test/parents",
                ResourceScope.ResourceGroup,
                ["2024-01-01"]);
            var singletonResource = CreateMetadata(
                singletonModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}/children/{childName}/settings/default",
                "Microsoft.Test/parents/children/settings",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                singletonResourceName: "default",
                parentResourceId: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/parents/{parentName}",
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [parentModel, singletonModel]);
            var providers = CreateAndRegisterResourceProviders(parentResource, singletonResource);

            var propertyInfo = ((IProvisioningPropertyInfo)providers[1]).GetProvisioningPropertyInfo(nameProperty);

            Assert.That(providers[1].Properties.Any(property => property.Name == "Parent"), Is.False);
            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsRequired, Is.True);
            Assert.That(propertyInfo.IsSettable, Is.True);
            Assert.That(propertyInfo.DefaultValue, Is.Null);
        }

        [Test]
        public void WritableResourcePropertiesRemainSettable()
        {
            var writableProperty = CreateProperty("WritableValue");
            var model = CreateModel("WritableWidget", [writableProperty]);
            var writableResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(writableResource);

            var propertyInfo = ((IProvisioningPropertyInfo)provider).GetProvisioningPropertyInfo(writableProperty);

            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsSettable, Is.True);
        }

        [TestCase(SerializationFormat.Default, null)]
        [TestCase(SerializationFormat.DateTime_RFC1123, "R")]
        [TestCase(SerializationFormat.DateTime_RFC3339, "O")]
        [TestCase(SerializationFormat.DateTime_RFC7231, "R")]
        [TestCase(SerializationFormat.DateTime_ISO8601, "O")]
        [TestCase(SerializationFormat.DateTime_Unix, "U")]
        [TestCase(SerializationFormat.Date_ISO8601, "D")]
        [TestCase(SerializationFormat.Duration_ISO8601, "P")]
        [TestCase(SerializationFormat.Duration_Constant, "c")]
        [TestCase(SerializationFormat.Time_ISO8601, "T")]
        [TestCase(SerializationFormat.Bytes_Base64, "base64")]
        [TestCase(SerializationFormat.Bytes_Base64Url, "base64url")]
        [TestCase(SerializationFormat.Duration_Seconds, "seconds")]
        [TestCase(SerializationFormat.Duration_Seconds_Int64, "seconds-int64")]
        [TestCase(SerializationFormat.Duration_Seconds_Float, "seconds-float")]
        [TestCase(SerializationFormat.Duration_Seconds_Double, "seconds-double")]
        [TestCase(SerializationFormat.Duration_Milliseconds, "milliseconds")]
        [TestCase(SerializationFormat.Duration_Milliseconds_Int64, "milliseconds-int64")]
        [TestCase(SerializationFormat.Duration_Milliseconds_Float, "milliseconds-float")]
        [TestCase(SerializationFormat.Duration_Milliseconds_Double, "milliseconds-double")]
        [TestCase(SerializationFormat.Int_String, "string")]
        [TestCase(SerializationFormat.Array_CommaDelimited, null)]
        [TestCase(SerializationFormat.Array_SpaceDelimited, null)]
        [TestCase(SerializationFormat.Array_PipeDelimited, null)]
        [TestCase(SerializationFormat.Array_NewlineDelimited, null)]
        public void LiteralFormatPreservesSerializationFormat(SerializationFormat serializationFormat, string? expected)
        {
            Assert.That(BicepTypeHelpers.GetLiteralFormat(serializationFormat), Is.EqualTo(expected));
        }

        [Test]
        public void ResourcePropertiesPreserveLiteralFormats()
        {
            var durationProperty = CreateProperty(
                "RetentionPeriod",
                type: new InputNullableType(new InputDurationType(
                    DurationKnownEncoding.Iso8601,
                    "duration",
                    "TypeSpec.duration",
                    InputPrimitiveType.String,
                    null)));
            var dateTimeProperty = CreateProperty(
                "LastModified",
                type: new InputDateTimeType(
                    DateTimeKnownEncoding.Rfc3339,
                    "utcDateTime",
                    "TypeSpec.utcDateTime",
                    InputPrimitiveType.String,
                    null));
            var blobProperty = CreateProperty("Blob", type: InputPrimitiveType.Base64);
            var urlSafeBlobProperty = CreateProperty("UrlSafeBlob", type: InputPrimitiveType.Base64Url);
            var metadataProperty = CreateProperty("Metadata", type: InputPrimitiveType.Any);
            var model = CreateModel("FormattedWidget", [durationProperty, dateTimeProperty, blobProperty, urlSafeBlobProperty, metadataProperty]);
            var writableResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(writableResource);
            var properties = provider.Properties.OfType<ProvisioningPropertyProvider>().ToDictionary(property => property.Name);

            Assert.That(properties["RetentionPeriod"].Format, Is.EqualTo("P"));
            Assert.That(properties["LastModified"].Format, Is.EqualTo("O"));
            Assert.That(properties["Blob"].Format, Is.EqualTo("base64"));
            Assert.That(properties["UrlSafeBlob"].Format, Is.EqualTo("base64url"));
            Assert.That(properties["Metadata"].Format, Is.Null);
        }

        [Test]
        public void ReadOnlyResourceConstructorIsInternal()
        {
            var model = CreateModel("ReadOnlyWidget");
            var readOnlyResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(readOnlyResource);

            var constructor = provider.Constructors.Single();

            Assert.That(constructor.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Internal), Is.True);
            Assert.That(constructor.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.False);
        }

        [Test]
        public void WritableResourceConstructorIsPublic()
        {
            var model = CreateModel("WritableWidget");
            var writableResource = CreateMetadata(
                model,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var provider = CreateResourceProvider(writableResource);

            var constructor = provider.Constructors.Single();

            Assert.That(constructor.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
            Assert.That(constructor.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Internal), Is.False);
        }

        [Test]
        public void DerivedReadOnlyResourcePropertiesAreNotSettable()
        {
            var discriminatorProperty = CreateProperty("Kind", isRequired: true, isDiscriminator: true);
            var baseModel = CreateModel("ReadOnlyWidget", [discriminatorProperty]);
            var derivedProperty = CreateProperty("WritableValue");
            var derivedModel = CreateModel(
                "DerivedReadOnlyWidget",
                [derivedProperty],
                baseModel,
                discriminatorValue: "derived",
                discriminatorProperty: discriminatorProperty);
            AddDiscriminatedSubtype(baseModel, derivedModel);
            var readOnlyResource = CreateMetadata(
                baseModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods: [CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup)]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [baseModel, derivedModel]);
            var baseProvider = CreateResourceProvider(readOnlyResource);
            RegisterResourceProviders(baseProvider);
            var derivedProvider = new ProvisioningResourceProvider(derivedModel);

            var propertyInfo = ((IProvisioningPropertyInfo)derivedProvider).GetProvisioningPropertyInfo(derivedProperty);

            Assert.That(derivedProvider.Name, Is.EqualTo("DerivedReadOnlyWidget"));
            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsSettable, Is.False);
        }

        [Test]
        public void DerivedWritableResourcePropertiesRemainSettable()
        {
            var discriminatorProperty = CreateProperty("Kind", isRequired: true, isDiscriminator: true);
            var baseModel = CreateModel("WritableWidget", [discriminatorProperty]);
            var derivedProperty = CreateProperty("WritableValue");
            var derivedModel = CreateModel(
                "DerivedWritableWidget",
                [derivedProperty],
                baseModel,
                discriminatorValue: "derived",
                discriminatorProperty: discriminatorProperty);
            AddDiscriminatedSubtype(baseModel, derivedModel);
            var writableResource = CreateMetadata(
                baseModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [baseModel, derivedModel]);
            var baseProvider = CreateResourceProvider(writableResource);
            RegisterResourceProviders(baseProvider);
            var derivedProvider = new ProvisioningResourceProvider(derivedModel);

            var propertyInfo = ((IProvisioningPropertyInfo)derivedProvider).GetProvisioningPropertyInfo(derivedProperty);

            Assert.That(derivedProvider.Name, Is.EqualTo("DerivedWritableWidget"));
            Assert.That(propertyInfo, Is.Not.Null);
            Assert.That(propertyInfo!.IsOutput, Is.False);
            Assert.That(propertyInfo.IsSettable, Is.True);
        }

        [Test]
        public void DiscriminatedResourceUsesInternalPropertyAndDerivedAssignment()
        {
            var discriminatorEnum = CreateStringEnum(
                "WidgetKind",
                ("Base", "base"),
                ("Derived", "derived"));
            var discriminatorProperty = CreateProperty(
                "Kind",
                isRequired: true,
                isDiscriminator: true,
                type: discriminatorEnum,
                serializedName: "type");
            var armResourceType = CreateProperty("Type", serializedName: "type");
            var armResource = CreateModel("Resource", [armResourceType]);
            var baseModel = CreateModel(
                "WritableWidget",
                [discriminatorProperty],
                armResource,
                discriminatorProperty: discriminatorProperty);
            var derivedDiscriminator = CreateProperty(
                "Kind",
                isRequired: true,
                type: discriminatorEnum.Values.Single(value => Equals(value.Value, "derived")),
                serializedName: "type");
            var derivedModel = CreateModel(
                "DerivedWritableWidget",
                [derivedDiscriminator],
                baseModel,
                discriminatorValue: "derived");
            AddDiscriminatedSubtype(baseModel, derivedModel);
            var writableResource = CreateMetadata(
                baseModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(
                inputEnums: () => [discriminatorEnum],
                inputModels: () => [armResource, baseModel, derivedModel]);
            var baseProvider = CreateResourceProvider(writableResource);
            RegisterResourceProviders(baseProvider);
            var derivedProvider = new ProvisioningResourceProvider(derivedModel);
            var property = (ProvisioningPropertyProvider)baseProvider.Properties.Single();
            var constructorBody = derivedProvider.Constructors.Single().BodyStatements!.ToDisplayString();

            Assert.That(property.IsDiscriminator, Is.True);
            Assert.That(property.Modifiers.HasFlag(MethodSignatureModifiers.Internal), Is.True);
            Assert.That(property.Body.HasSetter, Is.False);
            Assert.That(property.BicepPath, Is.EqualTo(new[] { "type" }));
            Assert.That(property.Type.Arguments[0].Name, Is.EqualTo("WidgetKind"));
            Assert.That(derivedProvider.Properties, Is.Empty);
            Assert.That(constructorBody, Does.Contain("WidgetKind.Derived"));
            Assert.That(constructorBody, Does.Not.Contain("defaultValue: \"derived\""));
        }

        [Test]
        public void NestedResourceDiscriminatorsDefineAndAssignEachLevel()
        {
            var kind = CreateProperty("Kind", isRequired: true, isDiscriminator: true, serializedName: "type");
            var baseModel = CreateModel("WritableWidget", [kind], discriminatorProperty: kind);
            var breed = CreateProperty("Breed", isRequired: true, isDiscriminator: true);
            var intermediateModel = CreateModel(
                "IntermediateWritableWidget",
                [kind, breed],
                baseModel,
                discriminatorValue: "intermediate",
                discriminatorProperty: breed);
            var leafModel = CreateModel(
                "LeafWritableWidget",
                [breed],
                intermediateModel,
                discriminatorValue: "leaf");
            AddDiscriminatedSubtype(baseModel, intermediateModel);
            AddDiscriminatedSubtype(intermediateModel, leafModel);
            var writableResource = CreateMetadata(
                baseModel,
                "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}",
                "Microsoft.Test/widgets",
                ResourceScope.ResourceGroup,
                ["2024-01-01"],
                methods:
                [
                    CreateMethod(ResourceOperationKind.Read, ResourceScope.ResourceGroup),
                    CreateMethod(ResourceOperationKind.Create, ResourceScope.ResourceGroup)
                ]);
            ProvisioningMockHelpers.LoadMockPlugin(inputModels: () => [baseModel, intermediateModel, leafModel]);
            var baseProvider = CreateResourceProvider(writableResource);
            RegisterResourceProviders(baseProvider);
            var intermediateProvider = new ProvisioningResourceProvider(intermediateModel);
            var leafProvider = new ProvisioningResourceProvider(leafModel);
            var intermediateConstructorBody = intermediateProvider.Constructors.Single().BodyStatements!.ToDisplayString();
            var leafConstructorBody = leafProvider.Constructors.Single().BodyStatements!.ToDisplayString();
            var intermediateBody = intermediateProvider.Methods
                .Single(method => method.Signature.Name == "DefineProvisionableProperties")
                .BodyStatements!
                .ToDisplayString();

            Assert.That(intermediateProvider.Properties.Single().Name, Is.EqualTo("Breed"));
            Assert.That(intermediateProvider.Properties.Single().IsDiscriminator, Is.True);
            Assert.That(intermediateConstructorBody, Does.Contain("Kind.Assign(\"intermediate\");"));
            Assert.That(intermediateBody, Does.Contain("nameof(Breed)"));
            Assert.That(leafConstructorBody, Does.Contain("Breed.Assign(\"leaf\");"));
        }

        private static ArmResourceMetadata CreateMetadata(
            InputModelType model,
            string resourceIdPattern,
            string resourceType,
            ResourceScope scope,
            IReadOnlyList<string> apiVersions,
            IReadOnlyList<ArmResourceRbacRole>? rbacRoles = null,
            string? resourceName = null,
            string? singletonResourceName = null,
            string? parentResourceId = null,
            ArmResourceNameConstraints? nameConstraints = null,
            IReadOnlyList<ResourceMethod>? methods = null)
        {
            var path = new RequestPathPattern(resourceIdPattern);
            return new ArmResourceMetadata(
                path,
                resourceName ?? model.Name,
                new ResourceTypePattern(resourceType),
                model,
                new ArmScopeInfo(scope, RequestPathPattern.GetFromScope(scope, path), null),
                methods ?? [],
                singletonResourceName,
                parentResourceId is null ? null : new RequestPathPattern(parentResourceId),
                [],
                nameConstraints ?? new ArmResourceNameConstraints(null, null, null),
                apiVersions,
                rbacRoles ?? [new ArmResourceRbacRole("FirstRole", "11111111-1111-1111-1111-111111111111")]);
        }

        private static InputModelType CreateModel(
            string name,
            IReadOnlyList<InputModelProperty>? properties = null,
            InputModelType? baseModel = null,
            IReadOnlyList<InputModelType>? derivedModels = null,
            string? discriminatorValue = null,
            InputModelProperty? discriminatorProperty = null,
            string? crossLanguageDefinitionId = null,
            IReadOnlyList<string>? apiVersions = null)
            => new(
                name,
                "Sample.Models",
                crossLanguageDefinitionId ?? $"Sample.Models.{name}",
                "public",
                null,
                string.Empty,
                "Test model.",
                InputModelTypeUsage.Input | InputModelTypeUsage.Output,
                properties ?? [],
                baseModel,
                derivedModels ?? [],
                discriminatorValue,
                discriminatorProperty,
                new Dictionary<string, InputModelType>(),
                null,
                false,
                new InputSerializationOptions(),
                false,
                apiVersions);

        private static ResourceMethod CreateMethod(ResourceOperationKind kind, ResourceScope scope)
        {
            var path = RequestPathPattern.GetFromScope(scope, new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Test/widgets/{widgetName}"));
            var methodName = $"{kind}Widget";
            var operation = new InputOperation(
                methodName,
                string.Empty,
                $"{methodName} description",
                null,
                "public",
                [],
                [new InputOperationResponse([200], null, [], false, ["application/json"])],
                kind == ResourceOperationKind.Read ? "GET" : "PUT",
                string.Empty,
                path.SerializedPath,
                null,
                null,
                false,
                true,
                true,
                $"Sample.{methodName}",
                "Sample");
            var method = new InputBasicServiceMethod(
                methodName,
                "public",
                [],
                null,
                null,
                operation,
                [],
                new InputServiceMethodResponse(null, null),
                null,
                false,
                true,
                true,
                operation.CrossLanguageDefinitionId);
            var client = new InputClient(
                "Widgets",
                "Sample",
                "Sample.Widgets",
                string.Empty,
                "Widgets description",
                isMultiServiceClient: false,
                [method],
                [],
                null,
                [],
                ["2024-01-01"]);
            return new ResourceMethod(kind, method, path, new ArmScopeInfo(scope, path, null), client);
        }

        private static void RegisterResourceProviders(params ProvisioningResourceProvider[] providers)
        {
            var outputLibrary = ProvisioningGenerator.Instance.OutputLibrary;
            var resourceProjections = providers
                .Where(provider => provider.ResourceProjection is not null)
                .Select(provider => provider.ResourceProjection!)
                .ToList();
            var resourcesByModel = providers
                .Where(provider => provider.ResourceProjection is not null)
                .GroupBy(provider => provider.ResourceProjection!.ResourceModel)
                .ToDictionary(
                    group => group.Key,
                    group => group.ToList());
            var resourcesByIdPattern = new Dictionary<string, ProvisioningResourceProvider>();
            foreach (var provider in providers.Where(provider => provider.ResourceProjection is not null))
            {
                foreach (var resourceIdPattern in provider.ResourceProjection!.ResourceIdPatterns)
                {
                    resourcesByIdPattern[resourceIdPattern.SerializedPath] = provider;
                }
            }

            typeof(ProvisioningOutputLibrary)
                .GetField("_resources", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(outputLibrary, providers);
            typeof(ProvisioningOutputLibrary)
                .GetField("_resourcesByIdPattern", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(outputLibrary, resourcesByIdPattern);
            typeof(ProvisioningOutputLibrary)
                .GetField("_resourcesByModel", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(outputLibrary, resourcesByModel);
            RegisterResourceProjections(resourceProjections);
        }

        private static void RegisterResourceProjections(IReadOnlyList<ProvisioningResourceProjection> resourceProjections)
        {
            var inputLibrary = ProvisioningGenerator.Instance.InputLibrary;
            typeof(ProvisioningInputLibrary)
                .GetField("_resourceProjections", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(ProvisioningGenerator.Instance.InputLibrary, resourceProjections);
            typeof(ProvisioningInputLibrary)
                .GetField("_modelSettableUsage", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(inputLibrary, CollectModelSettableUsage(resourceProjections));
        }

        private static Dictionary<string, bool> CollectModelSettableUsage(IReadOnlyList<ProvisioningResourceProjection> projections)
        {
            var projectionsByModel = projections
                .GroupBy(projection => projection.ResourceModel)
                .ToDictionary(group => group.Key, group => group.ToList());
            var usage = new Dictionary<string, bool>();
            var visited = new HashSet<(InputType Type, bool IsSettable)>();
            var queue = new Queue<(InputType Type, bool IsSettable)>(
                projections.Select(projection => ((InputType)projection.ResourceModel, projection.WritableScopes.Count > 0)));

            while (queue.TryDequeue(out var item))
            {
                if (!visited.Add(item))
                {
                    continue;
                }

                switch (item.Type)
                {
                    case InputModelType model:
                        var isSettable = item.IsSettable ||
                            (projectionsByModel.TryGetValue(model, out var modelProjections) &&
                             modelProjections.Any(projection => projection.WritableScopes.Count > 0));
                        usage[model.CrossLanguageDefinitionId] = isSettable ||
                            (usage.TryGetValue(model.CrossLanguageDefinitionId, out var existing) && existing);
                        if (model.BaseModel != null)
                        {
                            queue.Enqueue((model.BaseModel, isSettable));
                        }
                        foreach (var derived in model.DiscriminatedSubtypes.Values)
                        {
                            queue.Enqueue((derived, isSettable));
                        }
                        foreach (var property in GetProperties(model, projectionsByModel.ContainsKey(model)))
                        {
                            queue.Enqueue((property.Type, isSettable && !property.IsReadOnly));
                        }
                        if (!projectionsByModel.ContainsKey(model) && model.AdditionalProperties != null)
                        {
                            queue.Enqueue((model.AdditionalProperties, isSettable));
                        }
                        break;
                    case InputArrayType array:
                        queue.Enqueue((array.ValueType, item.IsSettable));
                        break;
                    case InputDictionaryType dictionary:
                        queue.Enqueue((dictionary.KeyType, item.IsSettable));
                        queue.Enqueue((dictionary.ValueType, item.IsSettable));
                        break;
                    case InputNullableType nullable:
                        queue.Enqueue((nullable.Type, item.IsSettable));
                        break;
                    case InputLiteralType literal:
                        queue.Enqueue((literal.ValueType, item.IsSettable));
                        break;
                    case InputUnionType union:
                        foreach (var variant in union.VariantTypes)
                        {
                            queue.Enqueue((variant, item.IsSettable));
                        }
                        break;
                }
            }

            return usage;
        }

        private static IEnumerable<InputModelProperty> GetProperties(InputModelType model, bool includeBaseProperties)
        {
            if (!includeBaseProperties)
            {
                return model.Properties;
            }

            var hierarchy = new Stack<InputModelType>();
            for (var current = model; current != null; current = current.BaseModel)
            {
                hierarchy.Push(current);
            }
            return hierarchy.SelectMany(type => type.Properties);
        }

        private static void AddDiscriminatedSubtype(InputModelType baseModel, InputModelType derivedModel)
        {
            var discriminatedSubtypes = (IDictionary<string, InputModelType>)baseModel.DiscriminatedSubtypes;
            discriminatedSubtypes[derivedModel.DiscriminatorValue!] = derivedModel;
        }

        private static ProvisioningResourceProvider CreateResourceProvider(ArmResourceMetadata metadata)
        {
            return CreateAndRegisterResourceProviders(metadata)[0];
        }

        private static ProvisioningResourceProvider[] CreateAndRegisterResourceProviders(params ArmResourceMetadata[] metadata)
        {
            var projections = metadata.Select(CreateProjection).ToArray();
            RegisterResourceProjections(projections);
            var providers = projections.Select(projection => new ProvisioningResourceProvider(projection)).ToArray();
            RegisterResourceProviders(providers);
            return providers;
        }

        private static ProvisioningResourceProjection CreateProjection(ArmResourceMetadata metadata)
        {
            var readableScopes = metadata.Methods.Any(method => method.Kind == ResourceOperationKind.Read)
                ? new[] { metadata.Scope.Kind }
                : [];
            var writableScopes = metadata.Methods.Any(method => method.Kind == ResourceOperationKind.Create)
                ? new[] { metadata.Scope.Kind }
                : [];
            return new(
                metadata.ResourceModel,
                metadata.ResourceName,
                metadata.ResourceType,
                metadata.SingletonResourceName,
                metadata.ParentResourceId,
                metadata.NameConstraints,
                [metadata.ResourceIdPattern],
                metadata.ApiVersions,
                metadata.Methods,
                metadata.RbacRoles,
                readableScopes,
                writableScopes,
                readableScopes.Contains(ResourceScope.Extension) || writableScopes.Contains(ResourceScope.Extension));
        }

        private static InputModelProperty CreateProperty(
            string name,
            bool isRequired = false,
            bool isReadOnly = false,
            bool isDiscriminator = false,
            InputType? type = null,
            string? serializedName = null,
            IReadOnlyList<string>? apiVersions = null)
            => new(
                name: name,
                summary: null,
                doc: $"Description for {name}",
                type: type ?? InputPrimitiveType.String,
                isRequired: isRequired,
                isReadOnly: isReadOnly,
                isApiVersion: false,
                defaultValue: null,
                isHttpMetadata: false,
                access: null,
                isDiscriminator: isDiscriminator,
                serializedName: serializedName ?? name.ToVariableName(),
                serializationOptions: new(json: new(serializedName ?? name.ToVariableName())),
                apiVersions: apiVersions);

        private static void AssertExperimental(IReadOnlyList<AttributeStatement> attributes)
        {
            Assert.That(attributes, Has.Count.EqualTo(1));
            Assert.That(attributes[0].ToDisplayString(), Does.Contain("Experimental"));
            Assert.That(attributes[0].ToDisplayString(), Does.Contain("AZPROVISION001"));
        }

        private static InputEnumType CreateStringEnum(
            string name,
            params (string Name, string Value)[] members)
        {
            var values = new List<InputEnumTypeValue>();
            var enumType = new InputEnumType(
                name,
                "Sample.Models",
                $"Sample.Models.{name}",
                "public",
                null,
                string.Empty,
                $"{name} enum.",
                InputModelTypeUsage.Input | InputModelTypeUsage.Output,
                InputPrimitiveType.String,
                values,
                true);
            foreach (var member in members)
            {
                values.Add(new InputEnumTypeValue(
                    member.Name,
                    member.Value,
                    InputPrimitiveType.String,
                    string.Empty,
                    $"{member.Name}.",
                    enumType));
            }
            return enumType;
        }
    }
}

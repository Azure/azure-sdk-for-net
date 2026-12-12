// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Providers;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Microsoft.CodeAnalysis;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using NUnit.Framework;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Azure.Generator.Management.Tests.Providers
{
    internal class ManagementModelReaderWriterContextDefinitionTests
    {
        [Test]
        public void SafeFlattenedInternalModelIsIncludedInContext()
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json;
            var failoverModel = InputFactory.Model(
                "ServiceManagedFailoverProperties",
                usage: usage,
                properties: [InputFactory.Property("failoverState", InputPrimitiveType.String)]);
            var parentModel = InputFactory.Model(
                "ClusterProperties",
                usage: usage,
                properties: [InputFactory.Property("serviceManagedFailover", failoverModel)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [parentModel, failoverModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var failoverProvider = plugin.Object.TypeFactory.CreateModel(failoverModel)!;

            VisitModels(parentProvider, failoverProvider);
            failoverProvider.Update(modifiers: TypeSignatureModifiers.Internal | TypeSignatureModifiers.Partial | TypeSignatureModifiers.Class);

            var content = WriteContext(plugin.Object);

            Assert.That(content, Does.Contain("ModelReaderWriterBuildableAttribute(typeof(global::Samples.Models.ClusterProperties))"));
            Assert.That(content, Does.Contain("ModelReaderWriterBuildableAttribute(typeof(global::Samples.Models.ServiceManagedFailoverProperties))"));
            Assert.That(
                content.IndexOf("ClusterProperties", StringComparison.Ordinal),
                Is.LessThan(content.IndexOf("ServiceManagedFailoverProperties", StringComparison.Ordinal)));
        }

        [Test]
        public void ExplicitFlattenedInternalModelIsIncludedInContext()
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json;
            var innerModel = InputFactory.Model(
                "ExplicitInnerProperties",
                usage: usage,
                properties:
                [
                    InputFactory.Property("first", InputPrimitiveType.String),
                    InputFactory.Property("second", InputPrimitiveType.Int32)
                ]);
            var wrapperProperty = InputFactory.Property("properties", innerModel);
            ApplyFlattenDecorator(wrapperProperty);
            var parentModel = InputFactory.Model(
                "SampleResourceData",
                usage: usage,
                properties: [wrapperProperty]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [parentModel, innerModel]);
            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var innerProvider = plugin.Object.TypeFactory.CreateModel(innerModel)!;

            VisitModels(parentProvider, innerProvider);
            innerProvider.Update(modifiers: TypeSignatureModifiers.Internal | TypeSignatureModifiers.Partial | TypeSignatureModifiers.Class);

            var content = WriteContext(plugin.Object);

            Assert.That(content, Does.Contain("ModelReaderWriterBuildableAttribute(typeof(global::Samples.Models.ExplicitInnerProperties))"));
            Assert.That(content, Does.Contain("ModelReaderWriterBuildableAttribute(typeof(global::Samples.Models.SampleResourceData))"));
        }

        [Test]
        public void UnflattenedInternalModelRemainsExcludedFromContext()
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json;
            var internalModel = InputFactory.Model(
                "InternalOnlyModel",
                usage: usage,
                properties:
                [
                    InputFactory.Property("a", InputPrimitiveType.String),
                    InputFactory.Property("b", InputPrimitiveType.String)
                ]);
            var publicModel = InputFactory.Model(
                "PublicModel",
                usage: usage,
                properties: [InputFactory.Property("name", InputPrimitiveType.String)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [publicModel, internalModel]);
            var publicProvider = plugin.Object.TypeFactory.CreateModel(publicModel)!;
            var internalProvider = plugin.Object.TypeFactory.CreateModel(internalModel)!;

            VisitModels(publicProvider, internalProvider);
            internalProvider.Update(modifiers: TypeSignatureModifiers.Internal | TypeSignatureModifiers.Partial | TypeSignatureModifiers.Class);

            var content = WriteContext(plugin.Object);

            Assert.That(content, Does.Contain("ModelReaderWriterBuildableAttribute(typeof(global::Samples.Models.PublicModel))"));
            Assert.That(content, Does.Not.Contain("InternalOnlyModel"));
        }

        [Test]
        public void FlattenedModelDoesNotDuplicateExistingPublicOrCustomContextAttribute()
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json;
            var customRegisteredWrapper = InputFactory.Model(
                "CustomRegisteredWrapper",
                usage: usage,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);
            var publicWrapper = InputFactory.Model(
                "StillPublicWrapper",
                usage: usage,
                properties: [InputFactory.Property("value", InputPrimitiveType.String)]);
            var parentModel = InputFactory.Model(
                "ContainerModel",
                usage: usage,
                properties:
                [
                    InputFactory.Property("customWrapper", customRegisteredWrapper),
                    InputFactory.Property("publicWrapper", publicWrapper)
                ]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, customRegisteredWrapper, publicWrapper],
                customizationCompilation: () => Helpers.BuildCompilation(
                    [
                        (
                            "Customization.cs",
                            """
                            using System.ClientModel.Primitives;
                            using Samples.Models;

                            namespace Samples.Models
                            {
                                internal partial class CustomRegisteredWrapper
                                {
                                }
                            }

                            namespace Samples
                            {
                                [ModelReaderWriterBuildable(typeof(CustomRegisteredWrapper))]
                                public partial class SamplesContext : ModelReaderWriterContext
                                {
                                }
                            }
                            """
                        )
                    ]).AddReferences(
                        MetadataReference.CreateFromFile(typeof(ModelReaderWriterBuildableAttribute).Assembly.Location),
                        MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location),
                        MetadataReference.CreateFromFile(Assembly.Load("netstandard").Location)));

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var customWrapperProvider = plugin.Object.TypeFactory.CreateModel(customRegisteredWrapper)!;
            var publicWrapperProvider = plugin.Object.TypeFactory.CreateModel(publicWrapper)!;

            VisitModels(parentProvider, customWrapperProvider, publicWrapperProvider);
            customWrapperProvider.Update(modifiers: TypeSignatureModifiers.Internal | TypeSignatureModifiers.Partial | TypeSignatureModifiers.Class);

            var content = WriteContext(plugin.Object);

            Assert.That(content, Does.Not.Contain("CustomRegisteredWrapper"),
                "CustomCodeView already declares ModelReaderWriterBuildable for CustomRegisteredWrapper.");
            Assert.That(
                CountOccurrences(content, "ModelReaderWriterBuildableAttribute(typeof(global::Samples.Models.StillPublicWrapper))"),
                Is.EqualTo(1),
                "A flattened wrapper that remains public should only be emitted once.");
        }

        [Test]
        public void ObsoleteFlattenedInternalModelIsWrappedInSuppression()
        {
            const InputModelTypeUsage usage = InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json;
            var obsoleteWrapper = InputFactory.Model(
                "LegacyFailoverProperties",
                usage: usage,
                properties: [InputFactory.Property("state", InputPrimitiveType.String)]);
            var parentModel = InputFactory.Model(
                "LegacyParentModel",
                usage: usage,
                properties: [InputFactory.Property("failover", obsoleteWrapper)]);

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [parentModel, obsoleteWrapper],
                customizationSources:
                [
                    """
                    using System;

                    namespace Samples.Models
                    {
                        [Obsolete("Use replacement.")]
                        internal partial class LegacyFailoverProperties
                        {
                        }
                    }
                    """
                ]);

            var parentProvider = plugin.Object.TypeFactory.CreateModel(parentModel)!;
            var obsoleteWrapperProvider = plugin.Object.TypeFactory.CreateModel(obsoleteWrapper)!;

            VisitModels(parentProvider, obsoleteWrapperProvider);
            obsoleteWrapperProvider.Update(modifiers: TypeSignatureModifiers.Internal | TypeSignatureModifiers.Partial | TypeSignatureModifiers.Class);

            var content = WriteContext(plugin.Object);

            Assert.That(content, Does.Contain("#pragma warning disable CS0618"));
            Assert.That(content, Does.Contain("ModelReaderWriterBuildableAttribute(typeof(global::Samples.Models.LegacyFailoverProperties))"));
            Assert.That(content, Does.Contain("#pragma warning restore CS0618"));
        }

        [Test]
        public void CompiledContextResolvesSafeFlattenedInternalModel()
        {
            var assembly = typeof(Azure.Generator.MgmtTypeSpec.Tests.AzureGeneratorMgmtTypeSpecTestsContext).Assembly;
            var safeFlattenModelType = assembly.GetType("Azure.Generator.MgmtTypeSpec.Tests.Models.SafeFlattenModel", throwOnError: true)!;
            var safeFlattenInnerType = assembly.GetType("Azure.Generator.MgmtTypeSpec.Tests.Models.SafeFlattenInner", throwOnError: true)!;

            Assert.That(safeFlattenModelType.IsNotPublic, Is.True);
            Assert.That(safeFlattenInnerType.IsNotPublic, Is.True);

            var context = Azure.Generator.MgmtTypeSpec.Tests.AzureGeneratorMgmtTypeSpecTestsContext.Default;
            Assert.That(context.TryGetTypeBuilder(safeFlattenModelType, out var modelBuilder), Is.True);
            Assert.That(modelBuilder, Is.Not.Null);
            Assert.That(context.TryGetTypeBuilder(safeFlattenInnerType, out var innerBuilder), Is.True);
            Assert.That(innerBuilder, Is.Not.Null);
        }

        private static void VisitModels(params ModelProvider[] models)
        {
            var visitTypeCore = typeof(LibraryVisitor).GetMethod(
                "VisitTypeCore",
                BindingFlags.NonPublic | BindingFlags.Instance)!;

            foreach (var visitor in ManagementClientGenerator.Instance.Visitors)
            {
                foreach (var model in models)
                {
                    visitTypeCore.Invoke(visitor, [model]);
                }
            }
        }

        private static string WriteContext(ManagementClientGenerator generator)
        {
            var context = generator.OutputLibrary.TypeProviders
                .OfType<ManagementModelReaderWriterContextDefinition>()
                .Single();
            return new TypeProviderWriter(context).Write().Content;
        }

        private static void ApplyFlattenDecorator(InputModelProperty property)
        {
            var decorators = new List<InputDecoratorInfo>(property.Decorators)
            {
                new InputDecoratorInfo("Azure.ResourceManager.@flattenProperty", new Dictionary<string, BinaryData>())
            };
            property.GetType()
                .GetProperty(nameof(InputModelProperty.Decorators))!
                .SetValue(property, decorators);
        }

        private static int CountOccurrences(string text, string value)
        {
            var count = 0;
            var index = 0;
            while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
            {
                count++;
                index += value.Length;
            }
            return count;
        }
    }
}

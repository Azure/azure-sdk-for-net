// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.WorkloadOrchestration.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.WorkloadOrchestration.Tests
{
    public class ModelFactoryTests
    {
        [Test]
        public void DynamicSchemaPreservesOptionalParameterOrder()
        {
            EdgeSchemaConfigurationType configurationType = EdgeSchemaConfigurationType.Hierarchy;
            var legacy = ArmWorkloadOrchestrationModelFactory.EdgeDynamicSchemaProperties(configurationType);
            var extended = ArmWorkloadOrchestrationModelFactory.EdgeDynamicSchemaProperties(configurationType, displayName: "schema");

            Assert.That(legacy.ConfigurationType, Is.EqualTo(configurationType));
            Assert.That(extended.ConfigurationType, Is.EqualTo(configurationType));
            Assert.That(extended.DisplayName, Is.EqualTo("schema"));
        }

        [Test]
        public void SolutionPreservesOptionalParameterOrder()
        {
            var version = ArmWorkloadOrchestrationModelFactory.AvailableSolutionTemplateVersion("1.0.0");
            var versions = new[] { version };
            var legacy = ArmWorkloadOrchestrationModelFactory.EdgeSolutionProperties("template", versions);
            var extended = ArmWorkloadOrchestrationModelFactory.EdgeSolutionProperties("template", versions, displayName: "solution");

            Assert.That(legacy.AvailableSolutionTemplateVersions, Is.EqualTo(versions));
            Assert.That(extended.AvailableSolutionTemplateVersions, Is.EqualTo(versions));
            Assert.That(extended.DisplayName, Is.EqualTo("solution"));
        }

        [Test]
        public void ContextPreservesOptionalParameterOrder()
        {
            var capabilities = new[] { new ContextCapability("name", "description") };
            var legacy = ArmWorkloadOrchestrationModelFactory.EdgeContextProperties(capabilities);
            var extended = ArmWorkloadOrchestrationModelFactory.EdgeContextProperties(capabilities, uniqueIdentifier: "context");

            Assert.That(legacy.Capabilities, Is.EqualTo(capabilities));
            Assert.That(extended.Capabilities, Is.EqualTo(capabilities));
            Assert.That(extended.UniqueIdentifier, Is.EqualTo("context"));
        }

        [Test]
        public void BinaryDataModelFactoryOverloadsPopulateDataProperties()
        {
            var configData = BinaryData.FromString("""{"setting":42}""");
            var configTemplateVersion = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(
                configurationsData: configData,
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(configTemplateVersion.ConfigurationsData, Is.SameAs(configData));
            Assert.That(configTemplateVersion.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            Assert.Throws<ArgumentException>(() => ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(
                configurations: "yaml: 1",
                configurationsData: configData));

            var schemaData = BinaryData.FromString("""{"rules":{"k":"v"}}""");
            var schemaVersion = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(
                valueData: schemaData,
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(schemaVersion.ValueData, Is.SameAs(schemaData));
            Assert.That(schemaVersion.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            Assert.Throws<ArgumentException>(() => ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(
                value: "schema-text",
                valueData: schemaData));

            var solutionTemplateVersion = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(
                configurationsData: configData,
                orchestratorType: SolutionVersionOrchestratorType.TO,
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded,
                validationState: SolutionTemplateVersionValidationState.Validated);
            Assert.That(solutionTemplateVersion.ConfigurationsData, Is.SameAs(configData));
            Assert.That(solutionTemplateVersion.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            Assert.That(solutionTemplateVersion.ValidationState, Is.EqualTo(SolutionTemplateVersionValidationState.Validated));
            Assert.Throws<ArgumentException>(() => ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(
                configurations: "cfg",
                configurationsData: configData));

            var stage = ArmWorkloadOrchestrationModelFactory.SolutionVersionStage(displayState: "reviewing");
            var solutionVersion = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                solutionTemplateVersionId: "templateVersion",
                revision: 1,
                targetDisplayName: "target",
                configurationData: configData,
                targetLevelConfigurationData: schemaData,
                reviewId: "review",
                externalValidationId: "validation",
                state: SolutionInstanceState.InReview,
                solutionInstanceName: "instance",
                currentStage: stage,
                stages: new[] { stage },
                latestActionTriggeredBy: "caller");
            Assert.That(solutionVersion.ConfigurationData, Is.SameAs(configData));
            Assert.That(solutionVersion.TargetLevelConfigurationData, Is.SameAs(schemaData));
            Assert.That(solutionVersion.SolutionInstanceName, Is.EqualTo("instance"));
            Assert.That(solutionVersion.CurrentStage, Is.SameAs(stage));
            Assert.That(solutionVersion.Stages, Is.EqualTo(new[] { stage }));
            Assert.That(solutionVersion.LatestActionTriggeredBy, Is.EqualTo("caller"));
            Assert.Throws<ArgumentException>(() => ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                configuration: "cfg",
                configurationData: configData));
            Assert.Throws<ArgumentException>(() => ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                targetLevelConfiguration: "line",
                targetLevelConfigurationData: schemaData));
        }

        [Test]
        public void GaModelFactoryCallsPreserveNullOmittedPositionalAndNamedArguments()
        {
            // EdgeConfigTemplateVersionProperties: omitted, null, positional, named
            var configDefault = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties();
            Assert.That(configDefault.ConfigurationsData.ToObjectFromJson<string>(), Is.Null);
            var configNull = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(null);
            Assert.That(configNull.ConfigurationsData.ToObjectFromJson<string>(), Is.Null);
            var configBothNull = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(null, null);
            Assert.That(configBothNull.ConfigurationsData.ToObjectFromJson<string>(), Is.Null);
            var configPositional1 = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties("yaml: 1");
            Assert.That(configPositional1.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("yaml: 1"));
            var configPositional2 = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties("yaml: 1", WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(configPositional2.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            var configNamed1 = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(configurations: "yaml: 2");
            Assert.That(configNamed1.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("yaml: 2"));
            var configNamedNull = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(configurations: null);
            Assert.That(configNamedNull.ConfigurationsData.ToObjectFromJson<string>(), Is.Null);
            var configNamedState = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(configNamedState.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            var configNamedBoth = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(
                configurations: "yaml: 3",
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(configNamedBoth.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("yaml: 3"));

            // EdgeSchemaVersionProperties: omitted, null, positional, named
            var schemaDefault = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties();
            Assert.That(schemaDefault.ValueData.ToObjectFromJson<string>(), Is.Null);
            var schemaNull = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(null);
            Assert.That(schemaNull.ValueData.ToObjectFromJson<string>(), Is.Null);
            var schemaBothNull = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(null, null);
            Assert.That(schemaBothNull.ValueData.ToObjectFromJson<string>(), Is.Null);
            var schemaPositional1 = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties("schema-1");
            Assert.That(schemaPositional1.ValueData.ToObjectFromJson<string>(), Is.EqualTo("schema-1"));
            var schemaPositional2 = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties("schema-1", WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(schemaPositional2.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            var schemaNamed1 = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(value: "schema-2");
            Assert.That(schemaNamed1.ValueData.ToObjectFromJson<string>(), Is.EqualTo("schema-2"));
            var schemaNamedNull = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(value: null);
            Assert.That(schemaNamedNull.ValueData.ToObjectFromJson<string>(), Is.Null);
            var schemaNamedState = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(schemaNamedState.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            var schemaNamedBoth = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(
                value: "schema-3",
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(schemaNamedBoth.ValueData.ToObjectFromJson<string>(), Is.EqualTo("schema-3"));

            // EdgeSolutionTemplateVersionProperties: omitted, null, positional, named
            var stvDefault = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties();
            Assert.That(stvDefault.ConfigurationsData, Is.Null);
            var stvNull1 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(null);
            Assert.That(stvNull1.ConfigurationsData, Is.Null);
            var stvNull2 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(null, null);
            Assert.That(stvNull2.ConfigurationsData, Is.Null);
            var stvNull3 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(null, null, null);
            Assert.That(stvNull3.ConfigurationsData, Is.Null);
            var stvNull4 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(null, null, null, null);
            Assert.That(stvNull4.ConfigurationsData, Is.Null);
            var stvPositional1 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties("cfg");
            Assert.That(stvPositional1.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("cfg"));
            var stvPositional4 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(
                "cfg", null, SolutionVersionOrchestratorType.TO, WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(stvPositional4.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("cfg"));
            Assert.That(stvPositional4.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            var stvNamed = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(configurations: "cfg-named");
            Assert.That(stvNamed.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("cfg-named"));

            // EdgeSolutionVersionProperties: omitted, null, partial positional, full 15-arg positional, named partial
            var svDefault = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties();
            Assert.That(svDefault.ConfigurationData, Is.Null);
            Assert.That(svDefault.Stages, Is.Not.Null);
            var svNull1 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(null);
            Assert.That(svNull1.ConfigurationData, Is.Null);
            var svNull5 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(null, null, null, null, null);
            Assert.That(svNull5.ConfigurationData, Is.Null);
            Assert.That(svNull5.TargetLevelConfigurationData, Is.Null);
            var svNull15 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
            Assert.That(svNull15.Stages, Is.Not.Null);
            Assert.That(svNull15.Stages, Is.Empty);
            var svPartialPositional = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                "templateVersion", 1, "target", "cfg-partial", "line-partial");
            Assert.That(svPartialPositional.ConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("cfg-partial"));
            Assert.That(svPartialPositional.TargetLevelConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("line-partial"));
            var svNamedConfig = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(configuration: "cfg-only");
            Assert.That(svNamedConfig.ConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("cfg-only"));
            var svNamedTargetConfig = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(targetLevelConfiguration: "line-only");
            Assert.That(svNamedTargetConfig.TargetLevelConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("line-only"));
            var svFull15 = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                "templateVersion", 1, "target", "cfg-str", "line-str", null, "review", "validation",
                SolutionInstanceState.InReview, "instance", null, null, "https://contoso.com/track",
                EdgeJobType.Deploy, WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(svFull15.ConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("cfg-str"));
            Assert.That(svFull15.TargetLevelConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("line-str"));
            Assert.That(svFull15.Stages, Is.Not.Null);
            Assert.That(svFull15.Stages, Is.Empty);

#pragma warning disable CS0618
            Assert.That(configNamedBoth.Configurations, Is.EqualTo("yaml: 3"));
            Assert.That(schemaNamedBoth.Value, Is.EqualTo("schema-3"));
            Assert.That(stvPositional4.Configurations, Is.EqualTo("cfg"));
            Assert.That(svFull15.Configuration, Is.EqualTo("cfg-str"));
            Assert.That(svFull15.TargetLevelConfiguration, Is.EqualTo("line-str"));
#pragma warning restore CS0618
        }

        [Test]
        public void CompatibilityOverloadsInitializeCollections()
        {
            var targetId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Edge/targets/t1");
            var targetDetails = ArmWorkloadOrchestrationModelFactory.BulkPublishTargetDetails(targetId, "inst");
            Assert.That(targetDetails.SolutionDependencies, Is.Not.Null);
            Assert.That(targetDetails.SolutionDependencies, Is.Empty);
            targetDetails.SolutionDependencies.Add(new EdgeSolutionDependencyContent());
            Assert.That(targetDetails.SolutionDependencies, Has.Count.EqualTo(1));

            var solutionPatch = ArmWorkloadOrchestrationModelFactory.EdgeSolutionPatchProperties();
            Assert.That(solutionPatch.AvailableSolutionTemplateVersions, Is.Not.Null);
            Assert.That(solutionPatch.AvailableSolutionTemplateVersions, Is.Empty);
        }

        [Test]
        public void OmittedFactoryCollectionsRemainUndefinedUntilPopulated()
        {
            var wireOptions = new ModelReaderWriterOptions("W");
            var targetId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Edge/targets/t1");

            // BulkPublishTargetDetails: omitted via 1.0.1 overload and primary overload vs explicit empty
            var omittedFromCompat = ArmWorkloadOrchestrationModelFactory.BulkPublishTargetDetails(targetId, "inst");
            AssertJsonPropertyPresence(omittedFromCompat, "solutionDependencies", expectedPresent: false, wireOptions);
            AssertJsonPropertyPresence(omittedFromCompat, "solutionDependencies", expectedPresent: false, ModelReaderWriterOptions.Json);
            omittedFromCompat.SolutionDependencies.Add(new EdgeSolutionDependencyContent());
            AssertJsonPropertyPresence(omittedFromCompat, "solutionDependencies", expectedPresent: true, wireOptions);

            var omittedFromPrimary = ArmWorkloadOrchestrationModelFactory.BulkPublishTargetDetails(
                targetId: targetId,
                solutionInstanceName: "inst",
                solutionDependencies: null);
            AssertJsonPropertyPresence(omittedFromPrimary, "solutionDependencies", expectedPresent: false, wireOptions);
            AssertJsonPropertyPresence(omittedFromPrimary, "solutionDependencies", expectedPresent: false, ModelReaderWriterOptions.Json);

            var explicitEmptyTarget = ArmWorkloadOrchestrationModelFactory.BulkPublishTargetDetails(
                targetId: targetId,
                solutionInstanceName: "inst",
                solutionDependencies: Array.Empty<EdgeSolutionDependencyContent>());
            AssertJsonPropertyPresence(explicitEmptyTarget, "solutionDependencies", expectedPresent: true, wireOptions);
            AssertJsonPropertyPresence(explicitEmptyTarget, "solutionDependencies", expectedPresent: true, ModelReaderWriterOptions.Json);

            // EdgeContextProperties: required wire collections remain undefined ChangeTrackingList when omitted vs materialized List when provided
            var omittedContext = ArmWorkloadOrchestrationModelFactory.EdgeContextProperties();
            Assert.That(omittedContext.Capabilities, Is.Not.Null.And.Empty);
            Assert.That(omittedContext.Hierarchies, Is.Not.Null.And.Empty);
            Assert.That(omittedContext.Capabilities.GetType().Name, Does.StartWith("ChangeTrackingList"));
            Assert.That(omittedContext.Hierarchies.GetType().Name, Does.StartWith("ChangeTrackingList"));

            var explicitEmptyContext = ArmWorkloadOrchestrationModelFactory.EdgeContextProperties(
                capabilities: Array.Empty<ContextCapability>(),
                hierarchies: Array.Empty<ContextHierarchy>());
            Assert.That(explicitEmptyContext.Capabilities, Is.TypeOf<List<ContextCapability>>());
            Assert.That(explicitEmptyContext.Hierarchies, Is.TypeOf<List<ContextHierarchy>>());

            // EdgeSolutionProperties: omitted vs explicit empty (Json format writes read-only properties)
            var omittedSolution = ArmWorkloadOrchestrationModelFactory.EdgeSolutionProperties(solutionTemplateId: "tpl");
            AssertJsonPropertyPresence(omittedSolution, "availableSolutionTemplateVersions", expectedPresent: false, ModelReaderWriterOptions.Json);

            var explicitEmptySolution = ArmWorkloadOrchestrationModelFactory.EdgeSolutionProperties(
                solutionTemplateId: "tpl",
                availableSolutionTemplateVersions: Array.Empty<AvailableSolutionTemplateVersion>());
            AssertJsonPropertyPresence(explicitEmptySolution, "availableSolutionTemplateVersions", expectedPresent: true, ModelReaderWriterOptions.Json);

            // EdgeSolutionVersionProperties: omitted vs explicit empty (Json format writes read-only properties)
            var omittedSolutionVersion = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(solutionTemplateVersionId: "stv");
            AssertJsonPropertyPresence(omittedSolutionVersion, "stages", expectedPresent: false, ModelReaderWriterOptions.Json);
            AssertJsonPropertyPresence(omittedSolutionVersion, "solutionDependencies", expectedPresent: false, ModelReaderWriterOptions.Json);

            var explicitEmptySolutionVersion = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                solutionTemplateVersionId: "stv",
                stages: Array.Empty<SolutionVersionStage>(),
                solutionDependencies: Array.Empty<EdgeSolutionDependency>());
            AssertJsonPropertyPresence(explicitEmptySolutionVersion, "stages", expectedPresent: true, ModelReaderWriterOptions.Json);
            AssertJsonPropertyPresence(explicitEmptySolutionVersion, "solutionDependencies", expectedPresent: true, ModelReaderWriterOptions.Json);
        }

        [Test]
        public void MetadataPatchFactoryPreservesHierarchyCollectionPresence(
            [Values("W", "J")] string format,
            [Values(false, true)] bool linkedDefined,
            [Values(false, true)] bool unlinkedDefined)
        {
            var options = new ModelReaderWriterOptions(format);
            var omitted = ArmWorkloadOrchestrationModelFactory.ConfigTemplateMetadataPatchProperties();
            AssertJsonPropertyPresence(omitted, "linkedHierarchies", false, options);
            AssertJsonPropertyPresence(omitted, "unLinkedHierarchies", false, options);

            var properties = ArmWorkloadOrchestrationModelFactory.ConfigTemplateMetadataPatchProperties(
                linkedHierarchies: linkedDefined ? Array.Empty<EdgeConfigTemplateHierarchyMetadata>() : null,
                unlinkedHierarchies: unlinkedDefined ? Array.Empty<EdgeConfigTemplateHierarchyMetadata>() : null);
            AssertJsonPropertyPresence(properties, "linkedHierarchies", linkedDefined, options, expectedCount: 0);
            AssertJsonPropertyPresence(properties, "unLinkedHierarchies", unlinkedDefined, options, expectedCount: 0);

            var patch = ArmWorkloadOrchestrationModelFactory.ConfigTemplateMetadataPatch(properties);
            using var document = JsonDocument.Parse(ModelReaderWriter.Write(patch, options, AzureResourceManagerWorkloadOrchestrationContext.Default));
            var serializedProperties = document.RootElement.GetProperty("properties");
            Assert.That(serializedProperties.TryGetProperty("linkedHierarchies", out _), Is.EqualTo(linkedDefined));
            Assert.That(serializedProperties.TryGetProperty("unLinkedHierarchies", out _), Is.EqualTo(unlinkedDefined));

            properties.LinkedHierarchies.Add(new EdgeConfigTemplateHierarchyMetadata { Level = "level" });
            properties.UnlinkedHierarchies.Add(new EdgeConfigTemplateHierarchyMetadata { Level = "level" });
            AssertJsonPropertyPresence(properties, "linkedHierarchies", true, options, expectedCount: 1);
            AssertJsonPropertyPresence(properties, "unLinkedHierarchies", true, options, expectedCount: 1);
            AssertJsonPropertyPresence(omitted, "linkedHierarchies", false, options);
            AssertJsonPropertyPresence(omitted, "unLinkedHierarchies", false, options);
        }

        [TestCase("W")]
        [TestCase("J")]
        public void BulkReviewSolutionFactoryPreservesDependencyCollectionPresence(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var omitted = ArmWorkloadOrchestrationModelFactory.BulkReviewSolutionContent();
            var explicitNull = ArmWorkloadOrchestrationModelFactory.BulkReviewSolutionContent(solutionDependencies: null);
            var dependencies = new List<EdgeSolutionDependencyContent>();
            var explicitEmpty = ArmWorkloadOrchestrationModelFactory.BulkReviewSolutionContent(solutionDependencies: dependencies);
            AssertJsonPropertyPresence(omitted, "solutionDependencies", false, options);
            AssertJsonPropertyPresence(explicitNull, "solutionDependencies", false, options);
            AssertJsonPropertyPresence(explicitEmpty, "solutionDependencies", true, options, expectedCount: 0);

            dependencies.Add(new EdgeSolutionDependencyContent());
            AssertJsonPropertyPresence(explicitEmpty, "solutionDependencies", true, options, expectedCount: 0);
            var populated = ArmWorkloadOrchestrationModelFactory.BulkReviewSolutionContent(solutionDependencies: dependencies);
            AssertJsonPropertyPresence(populated, "solutionDependencies", true, options, expectedCount: 1);

            omitted.SolutionDependencies.Add(new EdgeSolutionDependencyContent());
            AssertJsonPropertyPresence(omitted, "solutionDependencies", true, options, expectedCount: 1);
            AssertJsonPropertyPresence(explicitNull, "solutionDependencies", false, options);
        }

        [TestCase("W")]
        [TestCase("J")]
        public void BulkReviewTargetFactoryPreservesDependencyCollectionPresence(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var targetId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Edge/targets/t1");
            var omitted = ArmWorkloadOrchestrationModelFactory.BulkReviewTargetDetails(targetId);
            var explicitNull = ArmWorkloadOrchestrationModelFactory.BulkReviewTargetDetails(targetId, solutionDependencies: null);
            var explicitEmpty = ArmWorkloadOrchestrationModelFactory.BulkReviewTargetDetails(targetId, solutionDependencies: Array.Empty<EdgeSolutionDependencyContent>());
            AssertJsonPropertyPresence(omitted, "solutionDependencies", false, options);
            AssertJsonPropertyPresence(explicitNull, "solutionDependencies", false, options);
            AssertJsonPropertyPresence(explicitEmpty, "solutionDependencies", true, options, expectedCount: 0);

            omitted.SolutionDependencies.Add(new EdgeSolutionDependencyContent());
            AssertJsonPropertyPresence(omitted, "solutionDependencies", true, options, expectedCount: 1);
            AssertJsonPropertyPresence(explicitNull, "solutionDependencies", false, options);
        }

        [Test]
        public void HiddenBinaryCompatibilityOverloadsMatchShippedGaSignatures()
        {
            var factoryType = typeof(ArmWorkloadOrchestrationModelFactory);

            var configCompat = factoryType.GetMethod(
                nameof(ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties),
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                new[] { typeof(string), typeof(WorkloadOrchestrationProvisioningState?) },
                modifiers: null);
            Assert.That(configCompat, Is.Not.Null);
            Assert.That(configCompat.GetCustomAttribute<EditorBrowsableAttribute>()?.State, Is.EqualTo(EditorBrowsableState.Never));
            var configResult = (EdgeConfigTemplateVersionProperties)configCompat.Invoke(null, new object[] { "yaml: 1", WorkloadOrchestrationProvisioningState.Succeeded });
            Assert.That(configResult.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("yaml: 1"));
            Assert.That(configResult.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));

            var schemaCompat = factoryType.GetMethod(
                nameof(ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties),
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                new[] { typeof(string), typeof(WorkloadOrchestrationProvisioningState?) },
                modifiers: null);
            Assert.That(schemaCompat, Is.Not.Null);
            Assert.That(schemaCompat.GetCustomAttribute<EditorBrowsableAttribute>()?.State, Is.EqualTo(EditorBrowsableState.Never));
            var schemaResult = (EdgeSchemaVersionProperties)schemaCompat.Invoke(null, new object[] { "schema-1", WorkloadOrchestrationProvisioningState.Succeeded });
            Assert.That(schemaResult.ValueData.ToObjectFromJson<string>(), Is.EqualTo("schema-1"));
            Assert.That(schemaResult.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));

            var stvCompat = factoryType.GetMethod(
                nameof(ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties),
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                new[]
                {
                    typeof(string),
                    typeof(IDictionary<string, BinaryData>),
                    typeof(SolutionVersionOrchestratorType?),
                    typeof(WorkloadOrchestrationProvisioningState?)
                },
                modifiers: null);
            Assert.That(stvCompat, Is.Not.Null);
            Assert.That(stvCompat.GetCustomAttribute<EditorBrowsableAttribute>()?.State, Is.EqualTo(EditorBrowsableState.Never));
            var stvResult = (EdgeSolutionTemplateVersionProperties)stvCompat.Invoke(
                null,
                new object[] { "cfg", null, SolutionVersionOrchestratorType.TO, WorkloadOrchestrationProvisioningState.Succeeded });
            Assert.That(stvResult.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("cfg"));
            Assert.That(stvResult.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));

            var svCompat = factoryType.GetMethod(
                nameof(ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties),
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                new[]
                {
                    typeof(string),
                    typeof(int?),
                    typeof(string),
                    typeof(string),
                    typeof(string),
                    typeof(IDictionary<string, BinaryData>),
                    typeof(string),
                    typeof(string),
                    typeof(SolutionInstanceState?),
                    typeof(string),
                    typeof(IEnumerable<EdgeSolutionDependency>),
                    typeof(ResponseError),
                    typeof(string),
                    typeof(EdgeJobType?),
                    typeof(WorkloadOrchestrationProvisioningState?)
                },
                modifiers: null);
            Assert.That(svCompat, Is.Not.Null);
            Assert.That(svCompat.GetCustomAttribute<EditorBrowsableAttribute>()?.State, Is.EqualTo(EditorBrowsableState.Never));
            var svResult = (EdgeSolutionVersionProperties)svCompat.Invoke(
                null,
                new object[]
                {
                    "tplVer", 1, "target", "cfg-1", "line-1", null, "rev", "val",
                    SolutionInstanceState.InReview, "inst", null, null, "https://contoso.com/track",
                    EdgeJobType.Deploy, WorkloadOrchestrationProvisioningState.Succeeded
                });
            Assert.That(svResult.ConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("cfg-1"));
            Assert.That(svResult.TargetLevelConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("line-1"));
            AssertJsonPropertyPresence(svResult, "stages", expectedPresent: false, ModelReaderWriterOptions.Json);
            AssertJsonPropertyPresence(svResult, "solutionDependencies", expectedPresent: false, ModelReaderWriterOptions.Json);
        }

        private static void AssertJsonPropertyPresence<T>(T model, string propertyName, bool expectedPresent, ModelReaderWriterOptions options = null, int? expectedCount = null)
            where T : IPersistableModel<T>
        {
            var data = ModelReaderWriter.Write(model, options ?? ModelReaderWriterOptions.Json, AzureResourceManagerWorkloadOrchestrationContext.Default);
            using var document = JsonDocument.Parse(data);
            Assert.That(document.RootElement.TryGetProperty(propertyName, out var property), Is.EqualTo(expectedPresent), $"Expected '{propertyName}' presence={expectedPresent} in {data}");
            if (expectedPresent && expectedCount.HasValue)
            {
                Assert.That(property.ValueKind, Is.EqualTo(JsonValueKind.Array));
                Assert.That(property.GetArrayLength(), Is.EqualTo(expectedCount.Value));
            }
        }
    }
}

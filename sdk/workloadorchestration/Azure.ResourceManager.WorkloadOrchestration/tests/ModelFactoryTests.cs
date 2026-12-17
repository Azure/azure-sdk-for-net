// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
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
            Assert.That(configDefault.ConfigurationsData, Is.Null);
            var configNull = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(null);
            Assert.That(configNull.ConfigurationsData, Is.Null);
            var configBothNull = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(null, null);
            Assert.That(configBothNull.ConfigurationsData, Is.Null);
            var configPositional1 = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties("yaml: 1");
            Assert.That(configPositional1.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("yaml: 1"));
            var configPositional2 = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties("yaml: 1", WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(configPositional2.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            var configNamed1 = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(configurations: "yaml: 2");
            Assert.That(configNamed1.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("yaml: 2"));
            var configNamedNull = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(configurations: null);
            Assert.That(configNamedNull.ConfigurationsData, Is.Null);
            var configNamedState = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(configNamedState.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            var configNamedBoth = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(
                configurations: "yaml: 3",
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(configNamedBoth.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("yaml: 3"));

            // EdgeSchemaVersionProperties: omitted, null, positional, named
            var schemaDefault = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties();
            Assert.That(schemaDefault.ValueData, Is.Null);
            var schemaNull = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(null);
            Assert.That(schemaNull.ValueData, Is.Null);
            var schemaBothNull = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(null, null);
            Assert.That(schemaBothNull.ValueData, Is.Null);
            var schemaPositional1 = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties("schema-1");
            Assert.That(schemaPositional1.ValueData.ToObjectFromJson<string>(), Is.EqualTo("schema-1"));
            var schemaPositional2 = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties("schema-1", WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(schemaPositional2.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            var schemaNamed1 = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(value: "schema-2");
            Assert.That(schemaNamed1.ValueData.ToObjectFromJson<string>(), Is.EqualTo("schema-2"));
            var schemaNamedNull = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(value: null);
            Assert.That(schemaNamedNull.ValueData, Is.Null);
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
    }
}

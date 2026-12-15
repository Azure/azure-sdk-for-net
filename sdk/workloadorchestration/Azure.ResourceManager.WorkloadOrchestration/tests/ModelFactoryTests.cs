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
            var defaultConfigTemplateVersion = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties();
            Assert.That(defaultConfigTemplateVersion.ConfigurationsData, Is.Null);
            var configTemplateVersion = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(
                configurationsData: configData,
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(configTemplateVersion.ConfigurationsData, Is.SameAs(configData));
            Assert.That(configTemplateVersion.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));

            var schemaData = BinaryData.FromString("""{"rules":{"k":"v"}}""");
            var defaultSchemaVersion = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties();
            Assert.That(defaultSchemaVersion.ValueData, Is.Null);
            var schemaVersion = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(
                valueData: schemaData,
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(schemaVersion.ValueData, Is.SameAs(schemaData));
            Assert.That(schemaVersion.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));

            var solutionTemplateVersion = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(
                configurationsData: configData,
                orchestratorType: SolutionVersionOrchestratorType.TO,
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded,
                validationState: SolutionTemplateVersionValidationState.Validated);
            Assert.That(solutionTemplateVersion.ConfigurationsData, Is.SameAs(configData));
            Assert.That(solutionTemplateVersion.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));
            Assert.That(solutionTemplateVersion.ValidationState, Is.EqualTo(SolutionTemplateVersionValidationState.Validated));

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
        }

        [Test]
        public void ObsoleteStringModelFactoryOverloadsPreserve101Compatibility()
        {
#pragma warning disable CS0618
            var configTemplateVersion = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplateVersionProperties(
                configurations: "yaml: 1",
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(configTemplateVersion.Configurations, Is.EqualTo("yaml: 1"));
            Assert.That(configTemplateVersion.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("yaml: 1"));

            var schemaVersion = ArmWorkloadOrchestrationModelFactory.EdgeSchemaVersionProperties(
                value: "schema-text",
                provisioningState: WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(schemaVersion.Value, Is.EqualTo("schema-text"));
            Assert.That(schemaVersion.ValueData.ToObjectFromJson<string>(), Is.EqualTo("schema-text"));

            var solutionTemplateVersion = ArmWorkloadOrchestrationModelFactory.EdgeSolutionTemplateVersionProperties(
                "cfg", null, SolutionVersionOrchestratorType.TO, WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(solutionTemplateVersion.Configurations, Is.EqualTo("cfg"));
            Assert.That(solutionTemplateVersion.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("cfg"));
            Assert.That(solutionTemplateVersion.ProvisioningState, Is.EqualTo(WorkloadOrchestrationProvisioningState.Succeeded));

            var solutionVersion = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                "templateVersion", 1, "target", "cfg-str", "line-str", null, "review", "validation",
                SolutionInstanceState.InReview, "instance", null, null, "https://contoso.com/track",
                EdgeJobType.Deploy, WorkloadOrchestrationProvisioningState.Succeeded);
            Assert.That(solutionVersion.Configuration, Is.EqualTo("cfg-str"));
            Assert.That(solutionVersion.TargetLevelConfiguration, Is.EqualTo("line-str"));
            Assert.That(solutionVersion.ConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("cfg-str"));
            Assert.That(solutionVersion.TargetLevelConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("line-str"));
            Assert.That(solutionVersion.Stages, Is.Not.Null);
            Assert.That(solutionVersion.Stages, Is.Empty);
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

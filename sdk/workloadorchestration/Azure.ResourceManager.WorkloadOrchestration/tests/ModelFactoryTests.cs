// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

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
        public void SolutionVersionPreservesOptionalParameterOrder()
        {
            var stage = ArmWorkloadOrchestrationModelFactory.SolutionStageMap(displayState: "reviewing");
            var legacy = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                "templateVersion", 1, "target", "{}", "{}", null, "review", "validation", default(SolutionInstanceState?), "instance");
            var extended = ArmWorkloadOrchestrationModelFactory.EdgeSolutionVersionProperties(
                "templateVersion", 1, "target", "{}", "{}", null, "review", "validation", default(SolutionInstanceState?), "instance",
                currentStage: stage, stages: new[] { stage }, latestActionTriggeredBy: "caller");

            Assert.That(legacy.SolutionInstanceName, Is.EqualTo("instance"));
            Assert.That(extended.SolutionInstanceName, Is.EqualTo("instance"));
            Assert.That(extended.CurrentStage, Is.SameAs(stage));
            Assert.That(extended.Stages, Is.EqualTo(new[] { stage }));
            Assert.That(extended.LatestActionTriggeredBy, Is.EqualTo("caller"));
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.WorkloadOrchestration.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.WorkloadOrchestration.Tests
{
    public class EdgeConfigTemplateFactoryCompatibilityTests
    {
        [Test]
        public void FactoryPreservesOptionalArgumentsAndDescription()
        {
            var patch = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplatePatch(configTemplateUpdateDescription: "description");
            Assert.That(patch.ConfigTemplateUpdateDescription, Is.EqualTo("description"));
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W"), AzureResourceManagerWorkloadOrchestrationContext.Default));
            Assert.That(document.RootElement.GetProperty("properties").GetProperty("description").GetString(), Is.EqualTo("description"));

            var empty = ArmWorkloadOrchestrationModelFactory.EdgeConfigTemplatePatch();
            using JsonDocument emptyDocument = JsonDocument.Parse(ModelReaderWriter.Write(empty, new ModelReaderWriterOptions("W"), AzureResourceManagerWorkloadOrchestrationContext.Default));
            Assert.That(emptyDocument.RootElement.TryGetProperty("properties", out _), Is.False);
        }
    }
}

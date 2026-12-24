// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.FoundryLocal.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.FoundryLocal.Tests
{
    public class FoundryLocalModelTests
    {
        [TestCase("")]
        [TestCase("Model service")]
        public void PatchDisplayNamePreservesWireName(string displayName)
        {
            var patch = new FoundryLocalModelsServicePatch { DisplayName = displayName };
            patch.Tags.Add("environment", "test");

            BinaryData data = ModelReaderWriter.Write(patch, ModelReaderWriterOptions.Json, AzureResourceManagerFoundryLocalContext.Default);
            using JsonDocument document = JsonDocument.Parse(data);
            Assert.That(document.RootElement.GetProperty("properties").GetProperty("displayName").GetString(), Is.EqualTo(displayName));
            Assert.That(document.RootElement.GetProperty("tags").GetProperty("environment").GetString(), Is.EqualTo("test"));
            Assert.That(document.RootElement.TryGetProperty("displayName", out _), Is.False);

            var restored = ModelReaderWriter.Read<FoundryLocalModelsServicePatch>(data, ModelReaderWriterOptions.Json, AzureResourceManagerFoundryLocalContext.Default);
            Assert.That(restored.DisplayName, Is.EqualTo(displayName));
            Assert.That(restored.Tags["environment"], Is.EqualTo("test"));
        }

        [Test]
        public void ReadingUnsetDisplayNameDoesNotCreatePatchProperties()
        {
            var patch = new FoundryLocalModelsServicePatch();
            Assert.That(patch.DisplayName, Is.Null);

            BinaryData data = ModelReaderWriter.Write(patch, ModelReaderWriterOptions.Json, AzureResourceManagerFoundryLocalContext.Default);
            using JsonDocument document = JsonDocument.Parse(data);
            Assert.That(document.RootElement.TryGetProperty("properties", out _), Is.False);
        }

        [Test]
        public void RequestedResourcesPreserveCpuAndMemoryWireNames()
        {
            var resources = new ModelDeploymentRequestedResources { Cpu = "500m", Memory = "512Mi" };

            BinaryData data = ModelReaderWriter.Write(resources, ModelReaderWriterOptions.Json, AzureResourceManagerFoundryLocalContext.Default);
            using JsonDocument document = JsonDocument.Parse(data);
            Assert.That(document.RootElement.GetProperty("cpu").GetString(), Is.EqualTo("500m"));
            Assert.That(document.RootElement.GetProperty("memory").GetString(), Is.EqualTo("512Mi"));

            var restored = ModelReaderWriter.Read<ModelDeploymentRequestedResources>(data, ModelReaderWriterOptions.Json, AzureResourceManagerFoundryLocalContext.Default);
            Assert.That(restored.Cpu, Is.EqualTo(resources.Cpu));
            Assert.That(restored.Memory, Is.EqualTo(resources.Memory));
        }

        [TestCase(0)]
        [TestCase(60)]
        [TestCase(int.MaxValue)]
        public void TolerationDurationPreservesIntegerSeconds(int seconds)
        {
            var toleration = new Toleration("dedicated", TolerationOperator.Exists, TolerationEffect.NoExecute)
            {
                TolerationDuration = TimeSpan.FromSeconds(seconds)
            };

            BinaryData data = ModelReaderWriter.Write(toleration, ModelReaderWriterOptions.Json, AzureResourceManagerFoundryLocalContext.Default);
            using JsonDocument document = JsonDocument.Parse(data);
            Assert.That(document.RootElement.GetProperty("tolerationSeconds").GetInt32(), Is.EqualTo(seconds));
            Assert.That(document.RootElement.TryGetProperty("tolerationDuration", out _), Is.False);

            var restored = ModelReaderWriter.Read<Toleration>(data, ModelReaderWriterOptions.Json, AzureResourceManagerFoundryLocalContext.Default);
            Assert.That(restored.TolerationDuration, Is.EqualTo(toleration.TolerationDuration));
        }

        [Test]
        public void UnsetTolerationDurationPreservesIndefiniteTolerance()
        {
            var toleration = new Toleration("dedicated", TolerationOperator.Exists, TolerationEffect.NoExecute);
            BinaryData data = ModelReaderWriter.Write(toleration, ModelReaderWriterOptions.Json, AzureResourceManagerFoundryLocalContext.Default);
            using JsonDocument document = JsonDocument.Parse(data);
            Assert.That(document.RootElement.TryGetProperty("tolerationSeconds", out _), Is.False);

            var restored = ModelReaderWriter.Read<Toleration>(data, ModelReaderWriterOptions.Json, AzureResourceManagerFoundryLocalContext.Default);
            Assert.That(restored.TolerationDuration, Is.Null);
        }
    }
}

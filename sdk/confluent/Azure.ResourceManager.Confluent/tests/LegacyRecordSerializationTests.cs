// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.Confluent.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Confluent.Tests
{
    public class LegacyRecordSerializationTests
    {
        [TestCase("J")]
        [TestCase("W")]
        public void ClusterPreservesLegacyJson(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var data = BinaryData.FromString("""
                {
                  "kind": "Cluster",
                  "id": "lkc-opaque",
                  "name": "cluster",
                  "properties": {
                    "metadata": {"resourceName": "crn://cluster", "createdTimestamp": "2025-01-02T03:04:05Z"},
                    "spec": {"name": "cluster-spec", "cloud": "AZURE"},
                    "status": {"phase": "PROVISIONED", "cku": 2}
                  },
                  "futureField": {"enabled": true}
                }
                """);

            SCClusterRecord model = ModelReaderWriter.Read<SCClusterRecord>(data, options, AzureResourceManagerConfluentContext.Default);
            Assert.AreEqual("lkc-opaque", model.Id);
            Assert.AreEqual("Cluster", model.Kind);
            Assert.AreEqual("cluster", model.Name);
            Assert.AreEqual("crn://cluster", model.Metadata.ResourceName);
            Assert.AreEqual(new DateTimeOffset(2025, 1, 2, 3, 4, 5, TimeSpan.Zero), model.Metadata.CreatedOn);
            Assert.AreEqual("cluster-spec", model.Spec.Name);
            Assert.AreEqual("PROVISIONED", model.Status.Phase);
            Assert.AreEqual(2, model.Status.Cku);

            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(model, options));
            JsonElement root = document.RootElement;
            Assert.AreEqual("lkc-opaque", root.GetProperty("id").GetString());
            Assert.AreEqual("crn://cluster", root.GetProperty("properties").GetProperty("metadata").GetProperty("resourceName").GetString());
            Assert.AreEqual("cluster-spec", root.GetProperty("properties").GetProperty("spec").GetProperty("name").GetString());
            Assert.AreEqual(2, root.GetProperty("properties").GetProperty("status").GetProperty("cku").GetInt32());
            Assert.AreEqual(format == "J", root.TryGetProperty("futureField", out _));
            if (format == "J")
            {
                Assert.IsTrue(root.GetProperty("futureField").GetProperty("enabled").GetBoolean());
            }

            using JsonDocument wire = JsonDocument.Parse(ModelReaderWriter.Write(model, new ModelReaderWriterOptions("W")));
            Assert.IsFalse(wire.RootElement.TryGetProperty("futureField", out _));
        }

        [TestCase("J")]
        [TestCase("W")]
        public void EnvironmentPreservesLegacyJson(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var data = BinaryData.FromString("""
                {
                  "kind": "Environment",
                  "id": "env-opaque",
                  "name": "environment",
                  "properties": {"metadata": {"self": "https://example.com/environment"}},
                  "futureField": [1, 2]
                }
                """);

            SCEnvironmentRecord model = ModelReaderWriter.Read<SCEnvironmentRecord>(data, options, AzureResourceManagerConfluentContext.Default);
            Assert.AreEqual("env-opaque", model.Id);
            Assert.AreEqual("Environment", model.Kind);
            Assert.AreEqual("environment", model.Name);
            Assert.AreEqual("https://example.com/environment", model.Metadata.Self);

            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(model, options));
            Assert.AreEqual("env-opaque", document.RootElement.GetProperty("id").GetString());
            Assert.AreEqual("https://example.com/environment", document.RootElement.GetProperty("properties").GetProperty("metadata").GetProperty("self").GetString());
            Assert.AreEqual(format == "J", document.RootElement.TryGetProperty("futureField", out _));
            if (format == "J")
            {
                Assert.AreEqual(2, document.RootElement.GetProperty("futureField").GetArrayLength());
            }

            using JsonDocument wire = JsonDocument.Parse(ModelReaderWriter.Write(model, new ModelReaderWriterOptions("W")));
            Assert.IsFalse(wire.RootElement.TryGetProperty("futureField", out _));
        }

        [Test]
        public void NullAndOptionalPropertiesPreserveLegacyBehavior()
        {
            Assert.IsNull(ModelReaderWriter.Read<SCClusterRecord>(BinaryData.FromString("null")));
            Assert.IsNull(ModelReaderWriter.Read<SCEnvironmentRecord>(BinaryData.FromString("null")));

            var data = BinaryData.FromString("""{"properties":{"metadata":null,"spec":null,"status":null}}""");
            SCClusterRecord cluster = ModelReaderWriter.Read<SCClusterRecord>(data);
            SCEnvironmentRecord environment = ModelReaderWriter.Read<SCEnvironmentRecord>(data);
            Assert.IsNull(cluster.Metadata);
            Assert.IsNull(cluster.Spec);
            Assert.IsNull(cluster.Status);
            Assert.IsNull(environment.Metadata);
            Assert.AreEqual("""{"properties":{}}""", ModelReaderWriter.Write(cluster).ToString());
            Assert.AreEqual("""{"properties":{}}""", ModelReaderWriter.Write(environment).ToString());
        }

        [Test]
        public void UnsupportedFormatsThrowFormatException()
        {
            var options = new ModelReaderWriterOptions("X");
            Assert.Throws<FormatException>(() => ModelReaderWriter.Read<SCClusterRecord>(BinaryData.FromString("{}"), options));
            Assert.Throws<FormatException>(() => ModelReaderWriter.Read<SCEnvironmentRecord>(BinaryData.FromString("{}"), options));
            Assert.Throws<FormatException>(() => ModelReaderWriter.Write(new SCClusterRecord(), options));
            Assert.Throws<FormatException>(() => ModelReaderWriter.Write(new SCEnvironmentRecord(), options));
        }

        [Test]
        public void DerivedRecordsRetainSerializationHook()
        {
            using JsonDocument cluster = JsonDocument.Parse(ModelReaderWriter.Write<SCClusterRecord>(new CustomizedCluster()));
            using JsonDocument environment = JsonDocument.Parse(ModelReaderWriter.Write<SCEnvironmentRecord>(new CustomizedEnvironment()));
            Assert.IsTrue(cluster.RootElement.GetProperty("custom").GetBoolean());
            Assert.IsTrue(environment.RootElement.GetProperty("custom").GetBoolean());
        }

        private class CustomizedCluster : SCClusterRecord
        {
            protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                base.JsonModelWriteCore(writer, options);
                writer.WriteBoolean("custom", true);
            }
        }

        private class CustomizedEnvironment : SCEnvironmentRecord
        {
            protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                base.JsonModelWriteCore(writer, options);
                writer.WriteBoolean("custom", true);
            }
        }
    }
}

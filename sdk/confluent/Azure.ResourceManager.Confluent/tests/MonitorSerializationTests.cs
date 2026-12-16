// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.Confluent.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Confluent.Tests
{
    public class MonitorSerializationTests
    {
        [Test]
        public void RenamedLogFlagsPreserveWireNames()
        {
            var options = new ModelReaderWriterOptions("W");
            ConfluentLogRules rules = ModelReaderWriter.Read<ConfluentLogRules>(
                BinaryData.FromString("""{"sendAadLogs":true,"sendSubscriptionLogs":false,"sendActivityLogs":true,"filteringTags":[{"name":"environment","value":"test","action":"Exclude"}]}"""), options);
            Assert.IsTrue(rules.IsAadLogSendingEnabled);
            Assert.IsFalse(rules.IsSubscriptionLogSendingEnabled);
            Assert.IsTrue(rules.IsActivityLogSendingEnabled);
            Assert.AreEqual(ConfluentLogFilterAction.Exclude, rules.FilteringTags[0].Action);

            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(rules, options));
            Assert.IsTrue(document.RootElement.GetProperty("sendAadLogs").GetBoolean());
            Assert.IsFalse(document.RootElement.GetProperty("sendSubscriptionLogs").GetBoolean());
            Assert.IsTrue(document.RootElement.GetProperty("sendActivityLogs").GetBoolean());
            Assert.AreEqual("Exclude", document.RootElement.GetProperty("filteringTags")[0].GetProperty("action").GetString());
        }

        [TestCase("J")]
        [TestCase("W")]
        public void KeyValuePairsPreservesDictionaryWireName(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var properties = new ConfluentMonitorProperties("env-opaque", "lkc-opaque", "logs");
            properties.KeyValuePairs.Add(new ConfluentKeyValuePair("environment", "test"));

            BinaryData json = ModelReaderWriter.Write(properties, options);
            using JsonDocument document = JsonDocument.Parse(json);
            Assert.AreEqual("environment", document.RootElement.GetProperty("dictionary")[0].GetProperty("key").GetString());
            Assert.AreEqual("test", document.RootElement.GetProperty("dictionary")[0].GetProperty("value").GetString());
            Assert.IsFalse(document.RootElement.TryGetProperty("keyValuePairs", out _));
            Assert.IsFalse(document.RootElement.TryGetProperty("additionalProperties", out _));

            ConfluentMonitorProperties roundTrip = ModelReaderWriter.Read<ConfluentMonitorProperties>(
                json, options, AzureResourceManagerConfluentContext.Default);
            Assert.AreEqual(1, roundTrip.KeyValuePairs.Count);
            Assert.AreEqual("environment", roundTrip.KeyValuePairs[0].Key);
            Assert.AreEqual("test", roundTrip.KeyValuePairs[0].Value);
        }

        [TestCase("J", true)]
        [TestCase("W", false)]
        public void MonitorStatusRemainsReadOnlyOnWire(string format, bool containsStatus)
        {
            var options = new ModelReaderWriterOptions(format);
            ConfluentMonitorProperties properties = ModelReaderWriter.Read<ConfluentMonitorProperties>(
                BinaryData.FromString("""{"environmentId":"env-opaque","clusterId":"lkc-opaque","topicName":"logs","monitoringStatus":"Enabled","provisioningState":"Succeeded"}"""), options);
            Assert.AreEqual(ConfluentMonitorStatus.Enabled, properties.MonitoringStatus);

            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(properties, options));
            Assert.AreEqual("env-opaque", document.RootElement.GetProperty("environmentId").GetString());
            Assert.AreEqual("lkc-opaque", document.RootElement.GetProperty("clusterId").GetString());
            Assert.AreEqual(containsStatus, document.RootElement.TryGetProperty("monitoringStatus", out _));
            Assert.AreEqual(containsStatus, document.RootElement.TryGetProperty("provisioningState", out _));
        }
    }
}

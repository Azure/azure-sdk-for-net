// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.Migrate.Collectors.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.Collectors.Tests
{
    public class CollectorModelTests
    {
        [Test]
        public void AgentFactoryPreservesHeartbeatAndAuthorityWireValues()
        {
            var heartbeat = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
            var authority = new Uri("https://login.microsoftonline.com/");
            var details = ArmMigrateCollectorsModelFactory.CollectorAgentSpnPropertiesBase(authority: authority);
            var agent = ArmMigrateCollectorsModelFactory.CollectorAgentPropertiesBase(
                lastHeartbeatOn: heartbeat, spnDetails: details);
            BinaryData serialized = ModelReaderWriter.Write(agent, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateCollectorsContext.Default);
            using JsonDocument json = JsonDocument.Parse(serialized);
            Assert.That(json.RootElement.GetProperty("lastHeartbeatUtc").GetDateTimeOffset(), Is.EqualTo(heartbeat));
            Assert.That(json.RootElement.GetProperty("spnDetails").GetProperty("authority").GetString(), Is.EqualTo(authority.AbsoluteUri));
            var roundTrip = ModelReaderWriter.Read<CollectorAgentPropertiesBase>(serialized, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateCollectorsContext.Default);
            Assert.That(roundTrip.LastHeartbeatOn, Is.EqualTo(heartbeat));
            Assert.That(roundTrip.SpnDetails.Authority, Is.EqualTo(authority));
        }

        [TestCase("{}")]
        [TestCase("{\"lastHeartbeatUtc\":null,\"spnDetails\":{\"authority\":null}}")]
        public void MissingAgentValuesRemainOptional(string json)
        {
            var agent = ModelReaderWriter.Read<CollectorAgentPropertiesBase>(BinaryData.FromString(json),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateCollectorsContext.Default);
            Assert.That(agent.LastHeartbeatOn, Is.Null);
            Assert.That(agent.SpnDetails?.Authority, Is.Null);
        }
    }
}

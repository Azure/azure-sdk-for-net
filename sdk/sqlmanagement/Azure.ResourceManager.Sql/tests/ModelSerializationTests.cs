// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Sql.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Sql.Tests
{
    public class ModelSerializationTests
    {
        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void BackupImmutabilityUsesOriginalWireName(bool? shouldLockImmutability)
        {
            var data = new BackupShortTermRetentionPolicyData
            {
                ShouldLockImmutability = shouldLockImmutability
            };

            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(data, new ModelReaderWriterOptions("W")));
            JsonElement properties = document.RootElement.GetProperty("properties");
            Assert.AreEqual(shouldLockImmutability.HasValue, properties.TryGetProperty("lockImmutability", out JsonElement value));
            if (shouldLockImmutability.HasValue)
            {
                Assert.AreEqual(shouldLockImmutability.Value, value.GetBoolean());
            }
            Assert.IsFalse(properties.TryGetProperty("shouldLockImmutability", out _));
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void ManagedBackupImmutabilityUsesOriginalWireName(bool? shouldLockImmutability)
        {
            var data = new ManagedBackupShortTermRetentionPolicyData
            {
                ShouldLockImmutability = shouldLockImmutability
            };

            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(data, new ModelReaderWriterOptions("W")));
            JsonElement properties = document.RootElement.GetProperty("properties");
            Assert.AreEqual(shouldLockImmutability.HasValue, properties.TryGetProperty("lockImmutability", out JsonElement value));
            if (shouldLockImmutability.HasValue)
            {
                Assert.AreEqual(shouldLockImmutability.Value, value.GetBoolean());
            }
            Assert.IsFalse(properties.TryGetProperty("shouldLockImmutability", out _));
        }

        [Test]
        public void DistributedAvailabilityGroupReadsErrorCodeFromOriginalWireName()
        {
            var json = BinaryData.FromString("{\"properties\":{\"mostRecentError\":\"12345\",\"mostRecentErrorMessage\":\"Replication failed\"}}");

            var data = ModelReaderWriter.Read<SqlDistributedAvailabilityGroupData>(json, new ModelReaderWriterOptions("W"));

            Assert.AreEqual("12345", data.MostRecentErrorCode);
            Assert.AreEqual("Replication failed", data.MostRecentErrorMessage);
        }

        [Test]
        public void ReaderEndpointDeserializesAzureLocationFromLocationWireName()
        {
            var json = BinaryData.FromString("{\"location\":\"eastus\"}");
            var data = ModelReaderWriter.Read<ReaderEndpointData>(json, new ModelReaderWriterOptions("W"));

            Assert.AreEqual(AzureLocation.EastUS, data.Location);

            var empty = ModelReaderWriter.Read<ReaderEndpointData>(BinaryData.FromString("{}"), new ModelReaderWriterOptions("W"));
            Assert.IsNull(empty.Location);
        }

        [Test]
        public void RestorableDroppedManagedInstancePropertiesUsesOriginalWireNames()
        {
            var json = BinaryData.FromString("{\"zoneRedundant\":true,\"reservedStorageSizeGB\":128}");
            var properties = ModelReaderWriter.Read<RestorableDroppedManagedInstanceProperties>(json, new ModelReaderWriterOptions("W"));

            Assert.AreEqual(true, properties.IsZoneRedundant);
            Assert.AreEqual(128, properties.ReservedStorageSizeInGB);
        }

        [Test]
        public void QueryModelsDeserializeResourceTypeFromTypeWireName()
        {
            var queryTextJson = BinaryData.FromString("{\"type\":\"Microsoft.Sql/servers/databases/topQueries/queryText\",\"name\":\"current\",\"queryText\":\"SELECT 1\"}");
            var queryText = ModelReaderWriter.Read<QueryTextDatabase>(queryTextJson, new ModelReaderWriterOptions("W"));
            Assert.AreEqual(new ResourceType("Microsoft.Sql/servers/databases/topQueries/queryText"), queryText.ResourceType);

            var topQueriesJson = BinaryData.FromString("{\"type\":\"Microsoft.Sql/servers/databases/topQueries\",\"numberOfTopQueries\":5}");
            var topQueries = ModelReaderWriter.Read<TopQueriesDatabase>(topQueriesJson, new ModelReaderWriterOptions("W"));
            Assert.AreEqual(new ResourceType("Microsoft.Sql/servers/databases/topQueries"), topQueries.ResourceType);
        }

        [Test]
        public void BackupShortTermRetentionPolicyResourceIdentifiersRemainDistinct()
        {
            ResourceIdentifier liveId = ManagedBackupShortTermRetentionPolicyResource.CreateResourceIdentifier(
                "00000000-0000-0000-0000-000000000000",
                "rg",
                "mi",
                "db",
                ManagedShortTermRetentionPolicyName.Default);
            ResourceIdentifier droppedId = ManagedDatabaseFromDroppedManagedInstanceBackupShortTermRetentionPolicyResource.CreateResourceIdentifier(
                "00000000-0000-0000-0000-000000000000",
                AzureLocation.EastUS,
                "mi,131403269876900000",
                "db,131403269876900000",
                ManagedShortTermRetentionPolicyName.Default);

            Assert.AreEqual(ManagedBackupShortTermRetentionPolicyResource.ResourceType, liveId.ResourceType);
            Assert.AreEqual(ManagedDatabaseFromDroppedManagedInstanceBackupShortTermRetentionPolicyResource.ResourceType, droppedId.ResourceType);
            Assert.AreNotEqual(liveId.ResourceType, droppedId.ResourceType);
        }

        [Test]
        public void ReaderEndpointPrimaryInfoUsesOriginalWireName()
        {
            var primaryDbId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Sql/servers/srv/databases/db");
            var primaryServerId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Sql/servers/srv");
            var data = new ReaderEndpointData
            {
                PrimaryInfo = new ReaderEndpointPrimaryInfo(primaryDbId, primaryServerId)
            };

            BinaryData serialized = ModelReaderWriter.Write(data, new ModelReaderWriterOptions("W"));
            using JsonDocument document = JsonDocument.Parse(serialized);
            JsonElement properties = document.RootElement.GetProperty("properties");
            Assert.IsTrue(properties.TryGetProperty("readerEndpointPrimaryInfo", out JsonElement primaryInfoElement));
            Assert.IsFalse(properties.TryGetProperty("primaryInfo", out _));
            Assert.AreEqual(primaryDbId.ToString(), primaryInfoElement.GetProperty("primaryDatabaseId").GetString());
            Assert.AreEqual(primaryServerId.ToString(), primaryInfoElement.GetProperty("primaryServerId").GetString());

            ReaderEndpointData roundTripped = ModelReaderWriter.Read<ReaderEndpointData>(serialized, new ModelReaderWriterOptions("W"));
            Assert.AreEqual(primaryDbId, roundTripped.PrimaryInfo.PrimaryDatabaseId);
            Assert.AreEqual(primaryServerId, roundTripped.PrimaryInfo.PrimaryServerId);
        }

        [Test]
        public void ExternalAdministratorStatusDeserializesWithRenamedType()
        {
            var json = BinaryData.FromString("{\"properties\":{\"administratorType\":\"ActiveDirectory\",\"status\":\"Enabled\"}}");
            SqlServerAzureADAdministratorData data = ModelReaderWriter.Read<SqlServerAzureADAdministratorData>(json, new ModelReaderWriterOptions("W"));

            Assert.AreEqual(SqlExternalAdministratorStatus.Enabled, data.Status);
        }
    }
}

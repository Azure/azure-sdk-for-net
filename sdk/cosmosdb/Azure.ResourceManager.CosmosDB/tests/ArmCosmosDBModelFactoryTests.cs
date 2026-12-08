// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.CosmosDB.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.CosmosDB.Tests
{
    public class ArmCosmosDBModelFactoryTests
    {
        [TestCase(null)]
        [TestCase("Periodic")]
        [TestCase("Continuous")]
        [TestCase("FuturePolicy")]
        public void LegacyBackupPolicyPreservesGaFallback(string backupPolicyType)
        {
            BackupPolicyMigrationState migrationState = ArmCosmosDBModelFactory.BackupPolicyMigrationState();

            CosmosDBAccountBackupPolicy policy = ArmCosmosDBModelFactory.CosmosDBAccountBackupPolicy(backupPolicyType, migrationState);

            Assert.That(policy.MigrationState, Is.SameAs(migrationState));
            Assert.That(policy.BackupRetentionLockExpiresOn, Is.Null);
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(policy));
            Assert.That(document.RootElement.GetProperty("type").GetString(), Is.EqualTo("unknown"));
        }

        [Test]
        public void BackupPolicyWithRetentionLockPreservesDiscriminator()
        {
            DateTimeOffset expiresOn = new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero);
            BackupPolicyMigrationState migrationState = ArmCosmosDBModelFactory.BackupPolicyMigrationState();

            CosmosDBAccountBackupPolicy policy = ArmCosmosDBModelFactory.CosmosDBAccountBackupPolicy("FuturePolicy", migrationState, expiresOn);

            Assert.That(policy.MigrationState, Is.SameAs(migrationState));
            Assert.That(policy.BackupRetentionLockExpiresOn, Is.EqualTo(expiresOn));
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(policy));
            Assert.That(document.RootElement.GetProperty("type").GetString(), Is.EqualTo("FuturePolicy"));
            Assert.That(document.RootElement.GetProperty("backupRetentionLockExpirationTimestamp").GetDateTimeOffset(), Is.EqualTo(expiresOn));
        }
    }
}

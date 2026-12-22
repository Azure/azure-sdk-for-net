// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.NetApp.Models;
using NUnit.Framework;
using NetAppDayOfWeek = Azure.ResourceManager.NetApp.Models.DayOfWeek;

namespace Azure.ResourceManager.NetApp.Tests
{
    public class ElasticConstructorCompatibilityTests
    {
        private static readonly ResourceIdentifier SampleResourceId =
            new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg/providers/Microsoft.NetApp/elasticAccounts/acct");

        [Test]
        public void ConstructorsWithoutParameterlessOverloadAllowDefaultsAndNulls()
        {
            var changeZone = new ChangeZoneContent();
            Assert.That(changeZone.NewZone, Is.Null);
            Assert.That(new ChangeZoneContent(newZone: null).NewZone, Is.Null);

            var checkPath = new CheckElasticVolumeFilePathAvailabilityContent();
            Assert.That(checkPath.FilePath, Is.Null);
            Assert.That(new CheckElasticVolumeFilePathAvailabilityContent(filePath: null).FilePath, Is.Null);

            var encryptionConfig = new ElasticEncryptionConfiguration();
            Assert.That(encryptionConfig.ElasticPoolEncryptionKeySource, Is.EqualTo(default(ElasticPoolEncryptionKeySource)));
            Assert.That(encryptionConfig.KeyVaultPrivateEndpointResourceId, Is.Null);
            Assert.That(new ElasticEncryptionConfiguration(keyVaultPrivateEndpointResourceId: null).KeyVaultPrivateEndpointResourceId, Is.Null);

            var backupProps = new ElasticBackupProperties();
            Assert.That(backupProps.ElasticVolumeResourceId, Is.Null);
            Assert.That(new ElasticBackupProperties(label: "daily", elasticVolumeResourceId: null).Label, Is.EqualTo("daily"));

            var poolProps = new ElasticCapacityPoolProperties();
            Assert.That(poolProps.Size, Is.EqualTo(0));
            Assert.That(poolProps.SubnetResourceId, Is.Null);
            Assert.That(new ElasticCapacityPoolProperties(currentZone: "1", subnetResourceId: null).CurrentZone, Is.EqualTo("1"));
        }

        [Test]
        public void CollectionConstructorsInitializeEmptyMutableListOnNull()
        {
            var rule = new ElasticExportPolicyRule(ruleIndex: 1, allowedClients: null);
            Assert.That(rule.AllowedClients, Is.Not.Null);
            Assert.That(rule.AllowedClients, Is.Empty);
            rule.AllowedClients.Add("10.0.0.0/24");
            Assert.That(rule.AllowedClients, Is.EqualTo(new[] { "10.0.0.0/24" }));

            var ruleWithItems = new ElasticExportPolicyRule(allowedClients: new[] { "10.0.0.1" });
            Assert.That(ruleWithItems.AllowedClients, Is.EqualTo(new[] { "10.0.0.1" }));

            var monthly = new ElasticSnapshotPolicyMonthlySchedule(snapshotsToKeep: 5, daysOfMonth: null);
            Assert.That(monthly.DaysOfMonth, Is.Not.Null);
            Assert.That(monthly.DaysOfMonth, Is.Empty);
            monthly.DaysOfMonth.Add(15);
            Assert.That(monthly.DaysOfMonth, Is.EqualTo(new[] { 15 }));

            var monthlyWithItems = new ElasticSnapshotPolicyMonthlySchedule(daysOfMonth: new[] { 1, 15 });
            Assert.That(monthlyWithItems.DaysOfMonth, Is.EqualTo(new[] { 1, 15 }));

            var weekly = new ElasticSnapshotPolicyWeeklySchedule(snapshotsToKeep: 3, days: null);
            Assert.That(weekly.Days, Is.Not.Null);
            Assert.That(weekly.Days, Is.Empty);
            weekly.Days.Add(new NetAppDayOfWeek("Monday"));
            Assert.That(weekly.Days.Count, Is.EqualTo(1));

            var weeklyWithItems = new ElasticSnapshotPolicyWeeklySchedule(days: new[] { new NetAppDayOfWeek("Friday") });
            Assert.That(weeklyWithItems.Days.Count, Is.EqualTo(1));
        }

        [Test]
        public void PatchConstructorsInitializeMutableTagsDictionaryOnNull()
        {
            var accountPatch = new NetAppElasticAccountPatch(tags: null, elasticAccountUpdateEncryption: null);
            Assert.That(accountPatch.Tags, Is.Not.Null);
            accountPatch.Tags["env"] = "prod";
            Assert.That(accountPatch.Tags["env"], Is.EqualTo("prod"));

            var backupPolicyPatch = new NetAppElasticBackupPolicyPatch(tags: null);
            Assert.That(backupPolicyPatch.Tags, Is.Not.Null);
            backupPolicyPatch.Tags["a"] = "1";
            Assert.That(backupPolicyPatch.Tags["a"], Is.EqualTo("1"));

            var backupVaultPatch = new NetAppElasticBackupVaultPatch(tags: null);
            Assert.That(backupVaultPatch.Tags, Is.Not.Null);
            backupVaultPatch.Tags["b"] = "2";
            Assert.That(backupVaultPatch.Tags["b"], Is.EqualTo("2"));

            var poolPatch = new NetAppElasticCapacityPoolPatch(tags: null);
            Assert.That(poolPatch.Tags, Is.Not.Null);
            poolPatch.Tags["c"] = "3";
            Assert.That(poolPatch.Tags["c"], Is.EqualTo("3"));

            var snapshotPolicyPatch = new NetAppElasticSnapshotPolicyPatch(tags: null);
            Assert.That(snapshotPolicyPatch.Tags, Is.Not.Null);
            snapshotPolicyPatch.Tags["d"] = "4";
            Assert.That(snapshotPolicyPatch.Tags["d"], Is.EqualTo("4"));

            var volumePatch = new NetAppElasticVolumePatch(tags: null);
            Assert.That(volumePatch.Tags, Is.Not.Null);
            volumePatch.Tags["e"] = "5";
            Assert.That(volumePatch.Tags["e"], Is.EqualTo("5"));

            var tags = new Dictionary<string, string> { ["k"] = "v" };
            Assert.That(new NetAppElasticBackupVaultPatch(tags: tags).Tags["k"], Is.EqualTo("v"));
        }

        [Test]
        public void RemainingElasticConstructorsPreserveOptionalDefaults()
        {
            Assert.That(new ElasticAccountProperties(provisioningState: NetAppProvisioningState.Succeeded).ProvisioningState, Is.EqualTo(NetAppProvisioningState.Succeeded));
            Assert.That(new ElasticBackupPolicyProperties(dailyBackupsToKeep: 7).DailyBackupsToKeep, Is.EqualTo(7));
            Assert.That(new ElasticEncryption(keySource: NetAppKeySource.MicrosoftNetApp).KeySource, Is.EqualTo(NetAppKeySource.MicrosoftNetApp));
            Assert.That(new ElasticEncryptionIdentity(principalId: "pid").PrincipalId, Is.EqualTo("pid"));
            Assert.That(new ElasticKeyVaultProperties(keyName: "k1").KeyName, Is.EqualTo("k1"));
            Assert.That(new ElasticSnapshotPolicyDailySchedule(hour: 2).Hour, Is.EqualTo(2));
            Assert.That(new ElasticSnapshotPolicyHourlySchedule(minute: 30).Minute, Is.EqualTo(30));
            Assert.That(new ElasticSnapshotPolicyProperties(policyStatus: ElasticSnapshotPolicyStatus.Enabled).PolicyStatus, Is.EqualTo(ElasticSnapshotPolicyStatus.Enabled));
            Assert.That(new ElasticVolumeBackupProperties(elasticBackupVaultResourceId: SampleResourceId).ElasticBackupVaultResourceId, Is.EqualTo(SampleResourceId));
            Assert.That(new ElasticVolumeDataProtectionPatchProperties(snapshotPolicyResourceId: SampleResourceId).SnapshotPolicyResourceId, Is.EqualTo(SampleResourceId));
            Assert.That(new ElasticVolumeDataProtectionProperties(snapshotPolicyResourceId: SampleResourceId).SnapshotPolicyResourceId, Is.EqualTo(SampleResourceId));
            Assert.That(new ElasticVolumeRevert(snapshotResourceId: SampleResourceId).SnapshotResourceId, Is.EqualTo(SampleResourceId));
            Assert.That(new NetAppElasticBackupPolicyPatchProperties(monthlyBackupsToKeep: 4).MonthlyBackupsToKeep, Is.EqualTo(4));
            Assert.That(new NetAppElasticCapacityPoolPatchProperties(size: 1024).Size, Is.EqualTo(1024));
            Assert.That(new NetAppElasticSnapshotPolicyPatchProperties(policyStatus: ElasticSnapshotPolicyStatus.Disabled).PolicyStatus, Is.EqualTo(ElasticSnapshotPolicyStatus.Disabled));
        }

        [Test]
        public void AccountPatchEncryptionCompatibilityPropertySerializes()
        {
            var encryption = new ElasticEncryption(keySource: NetAppKeySource.MicrosoftNetApp);
            var patch = new NetAppElasticAccountPatch(elasticAccountUpdateEncryption: encryption);

            Assert.That(patch.ElasticAccountUpdateEncryption, Is.SameAs(encryption));
            patch.ElasticAccountUpdateEncryption = encryption;
            using JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W"), AzureResourceManagerNetAppContext.Default));
            Assert.That(doc.RootElement.GetProperty("properties").GetProperty("encryption").GetProperty("keySource").GetString(), Is.EqualTo(NetAppKeySource.MicrosoftNetApp.ToString()));
        }

        [Test]
        public void AccountPatchFactoryPreservesEncryptionAndWirePayload()
        {
            var encryption = new ElasticEncryption(keySource: NetAppKeySource.MicrosoftNetApp);
            var patch = ArmNetAppModelFactory.NetAppElasticAccountPatch(elasticAccountUpdateEncryption: encryption);
            Assert.That(patch.ElasticAccountUpdateEncryption, Is.SameAs(encryption));
            using JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W"), AzureResourceManagerNetAppContext.Default));
            Assert.That(doc.RootElement.GetProperty("properties").GetProperty("encryption").GetProperty("keySource").GetString(), Is.EqualTo(NetAppKeySource.MicrosoftNetApp.ToString()));

            var empty = ArmNetAppModelFactory.NetAppElasticAccountPatch();
            Assert.That(empty.ElasticAccountUpdateEncryption, Is.Null);
            Assert.That(empty.Tags, Is.Not.Null);
            using JsonDocument emptyDoc = JsonDocument.Parse(ModelReaderWriter.Write(empty, new ModelReaderWriterOptions("W"), AzureResourceManagerNetAppContext.Default));
            Assert.That(emptyDoc.RootElement.TryGetProperty("properties", out _), Is.False);
        }

        [Test]
        public void FlattenedConstructorsDoNotSerializeEmptyWrappersWhenNull()
        {
            var accountPatch = new NetAppElasticAccountPatch(identity: null, tags: null, elasticAccountUpdateEncryption: null);
            using (JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(accountPatch, new ModelReaderWriterOptions("W"), AzureResourceManagerNetAppContext.Default)))
            {
                Assert.That(doc.RootElement.TryGetProperty("properties", out _), Is.False);
                Assert.That(doc.RootElement.TryGetProperty("tags", out _), Is.False);
            }

            var dataProtection = new ElasticVolumeDataProtectionProperties(snapshotPolicyResourceId: null, backup: null);
            using (JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(dataProtection, new ModelReaderWriterOptions("W"), AzureResourceManagerNetAppContext.Default)))
            {
                Assert.That(doc.RootElement.TryGetProperty("snapshot", out _), Is.False);
            }

            var dataProtectionPatch = new ElasticVolumeDataProtectionPatchProperties(snapshotPolicyResourceId: null, backup: null);
            using (JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(dataProtectionPatch, new ModelReaderWriterOptions("W"), AzureResourceManagerNetAppContext.Default)))
            {
                Assert.That(doc.RootElement.TryGetProperty("snapshot", out _), Is.False);
            }
        }
    }
}

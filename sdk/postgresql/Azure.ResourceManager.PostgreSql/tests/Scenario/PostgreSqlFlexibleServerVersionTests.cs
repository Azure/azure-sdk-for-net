// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Reflection;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.PostgreSql.FlexibleServers;
using Azure.ResourceManager.PostgreSql.FlexibleServers.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.PostgreSql.Tests
{
    public class PostgreSqlFlexibleServerVersionTests
    {
        [TestCase("16", "J")]
        [TestCase("16", "W")]
        [TestCase("19-preview", "J")]
        [TestCase("19-preview", "W")]
        public void ServerAndPatchVersionsRoundTripAsStrings(string value, string format)
        {
            var version = new PostgreSqlFlexibleServerVersion(value);
            var options = new ModelReaderWriterOptions(format);
            var server = new PostgreSqlFlexibleServerData(AzureLocation.WestUS) { Version = version };
            BinaryData serverData = ModelReaderWriter.Write(server, options);
            using JsonDocument serverJson = JsonDocument.Parse(serverData);
            Assert.That(serverJson.RootElement.GetProperty("properties").GetProperty("version").GetString(), Is.EqualTo(value));
            Assert.That(ModelReaderWriter.Read<PostgreSqlFlexibleServerData>(serverData, options).Version, Is.EqualTo(version));

            var patch = new PostgreSqlFlexibleServerPatch { Version = version };
            BinaryData patchData = ModelReaderWriter.Write(patch, options);
            using JsonDocument patchJson = JsonDocument.Parse(patchData);
            Assert.That(patchJson.RootElement.GetProperty("properties").GetProperty("version").GetString(), Is.EqualTo(value));
            Assert.That(ModelReaderWriter.Read<PostgreSqlFlexibleServerPatch>(patchData, options).Version, Is.EqualTo(version));
        }

        [TestCase("{}")]
        [TestCase("{\"properties\":{}}")]
        [TestCase("{\"properties\":{\"version\":null}}")]
        public void ServerAndPatchVersionsCanBeOmittedOrNull(string json)
        {
            var server = ModelReaderWriter.Read<PostgreSqlFlexibleServerData>(BinaryData.FromString(json));
            Assert.That(server.Version, Is.Null);
            using JsonDocument serverJson = JsonDocument.Parse(ModelReaderWriter.Write(server));
            Assert.That(serverJson.RootElement.TryGetProperty("properties", out JsonElement serverProperties)
                && serverProperties.TryGetProperty("version", out _), Is.False);

            var patch = ModelReaderWriter.Read<PostgreSqlFlexibleServerPatch>(BinaryData.FromString(json));
            Assert.That(patch.Version, Is.Null);
            using JsonDocument patchJson = JsonDocument.Parse(ModelReaderWriter.Write(patch));
            Assert.That(patchJson.RootElement.TryGetProperty("properties", out JsonElement patchProperties)
                && patchProperties.TryGetProperty("version", out _), Is.False);
        }

        [TestCase("16")]
        [TestCase("19-preview")]
        public void UpgradeVersionsRoundTripAsStrings(string value)
        {
            var version = new PostgreSqlFlexibleServerVersion(value);
            var content = new PostgreSqlFlexibleServerStartMajorVersionUpgradePrecheckContent(version);
            var wireOptions = new ModelReaderWriterOptions("W");
            BinaryData contentData = ModelReaderWriter.Write(content, wireOptions);
            using JsonDocument contentJson = JsonDocument.Parse(contentData);
            Assert.That(contentJson.RootElement.GetProperty("targetVersion").GetString(), Is.EqualTo(value));
            Assert.That(ModelReaderWriter.Read<PostgreSqlFlexibleServerStartMajorVersionUpgradePrecheckContent>(contentData, wireOptions).TargetVersion, Is.EqualTo(version));

            var precheck = ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlFlexibleServerMajorVersionUpgradePrecheckProperties(targetVersion: version);
            BinaryData precheckData = ModelReaderWriter.Write(precheck);
            using JsonDocument precheckJson = JsonDocument.Parse(precheckData);
            Assert.That(precheckJson.RootElement.GetProperty("targetVersion").GetString(), Is.EqualTo(value));
            Assert.That(ModelReaderWriter.Read<PostgreSqlFlexibleServerMajorVersionUpgradePrecheckProperties>(precheckData).TargetVersion, Is.EqualTo(version));

            var sequence = ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlMajorVersionUpgradeSequence(
                sourceVersion: PostgreSqlFlexibleServerVersion.Ver15, targetVersion: version);
            BinaryData sequenceData = ModelReaderWriter.Write(sequence);
            using JsonDocument sequenceJson = JsonDocument.Parse(sequenceData);
            Assert.That(sequenceJson.RootElement.GetProperty("sourceVersion").GetString(), Is.EqualTo("15"));
            Assert.That(sequenceJson.RootElement.GetProperty("targetVersion").GetString(), Is.EqualTo(value));
            var restoredSequence = ModelReaderWriter.Read<PostgreSqlMajorVersionUpgradeSequence>(sequenceData);
            Assert.That(restoredSequence.SourceVersion, Is.EqualTo(PostgreSqlFlexibleServerVersion.Ver15));
            Assert.That(restoredSequence.TargetVersion, Is.EqualTo(version));
        }

        [TestCase("{}")]
        [TestCase("{\"sourceVersion\":null,\"targetVersion\":null}")]
        public void UpgradeResponseVersionsCanBeOmittedOrNull(string json)
        {
            var precheck = ModelReaderWriter.Read<PostgreSqlFlexibleServerMajorVersionUpgradePrecheckProperties>(BinaryData.FromString(json));
            Assert.That(precheck.TargetVersion, Is.Null);
            var sequence = ModelReaderWriter.Read<PostgreSqlMajorVersionUpgradeSequence>(BinaryData.FromString(json));
            Assert.That(sequence.SourceVersion, Is.Null);
            Assert.That(sequence.TargetVersion, Is.Null);
        }

        [Test]
        public void HistoricalModelFactoriesPreserveVersionWhenOtherPropertiesAreNull()
        {
            var version = new PostgreSqlFlexibleServerVersion("19-preview");
            var servers = new[]
            {
                ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlFlexibleServerData(
                    default, default, default, default, default, default, default, default, default, default,
                    version, default, default, default, storageSizeInGB: default,
                    default, default, default, default, default, default,
                    default, default, default, default, default, default),
                ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlFlexibleServerData(
                    default, default, default, default, default, default, default, default, default, default,
                    version, default, default, default, storage: default,
                    default, default, default, default, default, default,
                    default, default, default, default, default, default, default, default),
                ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlFlexibleServerData(
                    default, default, default, default, default, default, default, default, default, default,
                    version, default, default, default, storage: default,
                    default, default, default, default, default, default,
                    default, default, default, default, default, default, default, default, cluster: default)
            };

            foreach (PostgreSqlFlexibleServerData server in servers)
            {
                Assert.That(server.Version, Is.EqualTo(version));
            }
        }

        [Test]
        public void ModelFactoryArgumentsCanBeOmitted()
        {
            var server = ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlFlexibleServerData();

            Assert.That(server.Version, Is.Null);
            Assert.That(server.Tags, Is.Empty);
            Assert.That(server.PrivateEndpointConnections, Is.Empty);
        }

        [Test]
        public void ModelFactoryPreservesNamedArguments()
        {
            var version = new PostgreSqlFlexibleServerVersion("19-preview");
            var cluster = new PostgreSqlFlexibleServerClusterProperties { ClusterSize = 2 };
            var server = ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlFlexibleServerData(
                location: AzureLocation.WestUS, version: version, cluster: cluster);

            Assert.That(server.Location, Is.EqualTo(AzureLocation.WestUS));
            Assert.That(server.Version, Is.EqualTo(version));
            Assert.That(server.Cluster, Is.SameAs(cluster));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(server));
            Assert.That(json.RootElement.GetProperty("properties").GetProperty("version").GetString(), Is.EqualTo("19-preview"));
            Assert.That(json.RootElement.GetProperty("properties").GetProperty("cluster").GetProperty("clusterSize").GetInt32(), Is.EqualTo(2));
        }

        [TestCase(null)]
        [TestCase("Enabled")]
        [TestCase("future-mode")]
        public void NullableModesPreserveStringValues(string value)
        {
            PostgreSqlFlexibleServerFipsMode? fipsMode = value;
            PostgreSqlFlexibleServerImmutableBackupMode? immutableBackupMode = value;

            Assert.That(fipsMode.HasValue, Is.EqualTo(value != null));
            Assert.That(fipsMode?.ToString(), Is.EqualTo(value));
            Assert.That(immutableBackupMode.HasValue, Is.EqualTo(value != null));
            Assert.That(immutableBackupMode?.ToString(), Is.EqualTo(value));
        }

        [TestCase("Enabled")]
        [TestCase("future-mode")]
        public void NewSettingsRoundTripOnCreateAndPatch(string value)
        {
            var fipsMode = new PostgreSqlFlexibleServerFipsMode(value);
            var immutableBackup = new PostgreSqlFlexibleServerImmutableBackupMode(value);
            var backup = new PostgreSqlFlexibleServerBackupProperties { ImmutableBackup = immutableBackup };
            var server = new PostgreSqlFlexibleServerData(AzureLocation.WestUS) { FipsMode = fipsMode, Backup = backup };
            var patch = new PostgreSqlFlexibleServerPatch { FipsMode = fipsMode, Backup = backup };
            var options = new ModelReaderWriterOptions("W");

            BinaryData serverData = ModelReaderWriter.Write(server, options);
            BinaryData patchData = ModelReaderWriter.Write(patch, options);
            foreach (BinaryData data in new[] { serverData, patchData })
            {
                using JsonDocument json = JsonDocument.Parse(data);
                JsonElement properties = json.RootElement.GetProperty("properties");
                Assert.That(properties.GetProperty("fipsMode").GetString(), Is.EqualTo(value));
                Assert.That(properties.GetProperty("backup").GetProperty("immutableBackup").GetString(), Is.EqualTo(value));
            }

            var restoredServer = ModelReaderWriter.Read<PostgreSqlFlexibleServerData>(serverData, options);
            var restoredPatch = ModelReaderWriter.Read<PostgreSqlFlexibleServerPatch>(patchData, options);
            Assert.That(restoredServer.FipsMode, Is.EqualTo(fipsMode));
            Assert.That(restoredServer.Backup.ImmutableBackup, Is.EqualTo(immutableBackup));
            Assert.That(restoredPatch.FipsMode, Is.EqualTo(fipsMode));
            Assert.That(restoredPatch.Backup.ImmutableBackup, Is.EqualTo(immutableBackup));
        }

        [Test]
        public void TuningOptionDataModelFactoryDoesNotRecurse()
        {
            var tuningOption = ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlFlexibleServerTuningOptionData(name: "index");
            Assert.That(tuningOption, Is.Not.Null);
            Assert.That(tuningOption.Name, Is.EqualTo("index"));

            var gaTuningOption = ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlFlexibleServerTuningOptionData(null, "index", default, null);
            Assert.That(gaTuningOption, Is.Not.Null);
            Assert.That(gaTuningOption.Name, Is.EqualTo("index"));
        }

        [Test]
        public void DatabaseDataModelFactoryDoesNotRecurse()
        {
            var database = ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlFlexibleServerDatabaseData(name: "db1", charset: "UTF8");
            Assert.That(database, Is.Not.Null);
            Assert.That(database.Name, Is.EqualTo("db1"));
            Assert.That(database.Charset, Is.EqualTo("UTF8"));
        }

        [Test]
        public void MigrationDataModelFactoryArgumentsCanBeOmitted()
        {
            var migration = ArmPostgreSqlFlexibleServersModelFactory.PostgreSqlMigrationData(name: "m1");
            Assert.That(migration, Is.Not.Null);
            Assert.That(migration.Name, Is.EqualTo("m1"));
            Assert.That(migration.Tags, Is.Empty);
        }

        [Test]
        public void AllPublicModelFactoryMethodsSucceedWithDefaultArguments()
        {
            MethodInfo[] methods = typeof(ArmPostgreSqlFlexibleServersModelFactory).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
            Assert.That(methods.Length, Is.GreaterThan(100));

            foreach (MethodInfo method in methods)
            {
                ParameterInfo[] parameters = method.GetParameters();
                object[] args = new object[parameters.Length];
                for (int i = 0; i < parameters.Length; i++)
                {
                    Type parameterType = parameters[i].ParameterType;
                    args[i] = parameterType.IsValueType ? Activator.CreateInstance(parameterType) : null;
                }

                object result = method.Invoke(null, args);
                Assert.That(result, Is.Not.Null, $"Model factory method {method} returned null.");
            }
        }

        [Test]
        public void MaintenanceEventEstimatedDowntimeAndAutoGrowMaxSizeRoundTrip()
        {
            var maintenanceProps = ModelReaderWriter.Read<PostgreSqlFlexibleServerMaintenanceEventProperties>(
                BinaryData.FromString("{\"maintenanceType\":\"PlannedMaintenance\",\"status\":\"Planned\",\"startTime\":\"2026-12-10T00:00:00Z\",\"endTime\":\"2026-12-10T01:00:00Z\",\"estimatedDowntime\":\"PT60S\",\"deferrable\":true,\"originalStartTime\":\"2026-12-10T00:00:00Z\"}"));
            Assert.That(maintenanceProps.EstimatedDowntime, Is.EqualTo(TimeSpan.FromSeconds(60)));

            var storage = new PostgreSqlFlexibleServerStorage { AutoGrowMaxSizeInMB = 65536 };
            using JsonDocument storageJson = JsonDocument.Parse(ModelReaderWriter.Write(storage));
            Assert.That(storageJson.RootElement.GetProperty("autoGrowMaxThresholdMb").GetInt32(), Is.EqualTo(65536));
        }
    }
}

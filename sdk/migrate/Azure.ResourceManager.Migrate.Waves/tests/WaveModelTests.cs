// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Linq;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Migrate.Waves.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.Waves.Tests
{
    public class WaveModelTests
    {
        private const string ProjectId = "/subscriptions/00000000-0000-0000-0000-000000000001" +
            "/resourceGroups/group/providers/Microsoft.Migrate/migrateProjects/project";
        private const string AssessmentId = "/subscriptions/00000000-0000-0000-0000-000000000001" +
            "/resourceGroups/group/providers/Microsoft.Migrate/assessmentProjects/project/assessments/assessment";

        [TestCase("\"version-1\"")]
        [TestCase("W/\"version-1\"")]
        public void WaveETagPreservesQuotedWireValue(string eTag)
        {
            var data = ModelReaderWriter.Read<MigrateWaveData>(
                BinaryData.FromString("{\"eTag\":" + JsonSerializer.Serialize(eTag) + "}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);

            Assert.That(data.ETag, Is.EqualTo(new ETag(eTag)));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(data, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWavesContext.Default));
            Assert.That(json.RootElement.GetProperty("eTag").GetString(), Is.EqualTo(eTag));
            Assert.That(json.RootElement.TryGetProperty("etag", out _), Is.False);
        }

        [TestCase("{}")]
        [TestCase("{\"eTag\":null}")]
        public void MissingWaveETagRemainsNull(string json)
        {
            var data = ModelReaderWriter.Read<MigrateWaveData>(BinaryData.FromString(json),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);

            Assert.That(data.ETag, Is.Null);
        }

        [Test]
        public void AssessmentArmIdUsesResourceIdentifierAndKeepsStringWireValue()
        {
            var content = ModelReaderWriter.Read<GenerateWavePlanContent>(
                BinaryData.FromString("{\"assessmentArmId\":\"" + AssessmentId + "\",\"migrationPath\":\"VMwareToAzureVM\"}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);

            Assert.That(content.AssessmentArmId, Is.EqualTo(new ResourceIdentifier(AssessmentId)));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(content, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWavesContext.Default));
            Assert.That(json.RootElement.GetProperty("assessmentArmId").GetString(), Is.EqualTo(AssessmentId));
        }

        [Test]
        public void MigrationResourceIdentifiersAndPolymorphicPropertiesRoundTrip()
        {
            string partnerId = ProjectId + "/migrationEntities/partner";
            const string targetId = "/subscriptions/00000000-0000-0000-0000-000000000001" +
                "/resourceGroups/group/providers/Microsoft.Compute/virtualMachines/target";
            string entityId = ProjectId + "/migrationEntities/entity";
            string waveId = ProjectId + "/waves/wave";
            string groupId = ProjectId + "/migrationEntityGroups/group";
            string applianceId = ProjectId + "/appliances/appliance";
            string jobId = ProjectId + "/jobs/job";
            var properties = ModelReaderWriter.Read<MigrationEntityProperties>(
                BinaryData.FromString("{\"associatedInventoryResourceId\":\"opaque-inventory-id\",\"inventoryDisplayName\":\"server\"," +
                    "\"partnerResourceArmId\":\"" + partnerId + "\",\"targetAzureResourceArmId\":\"" + targetId + "\"," +
                    "\"associatedAssessmentId\":\"" + AssessmentId + "\",\"assessedEntityArmId\":\"" + entityId + "\"," +
                    "\"associatedWaveId\":\"" + waveId + "\",\"associatedMigrationEntityGroupIds\":[\"" + groupId + "\"]," +
                    "\"migrationSpecificProperties\":{\"instanceType\":\"ServerMigration\"," +
                    "\"drApplianceInventoryId\":\"" + applianceId + "\",\"currentJobId\":\"" + jobId + "\"}}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);

            Assert.That(properties.PartnerResourceArmId, Is.EqualTo(new ResourceIdentifier(partnerId)));
            Assert.That(properties.TargetAzureResourceArmId, Is.EqualTo(new ResourceIdentifier(targetId)));
            Assert.That(properties.AssociatedAssessmentId, Is.EqualTo(new ResourceIdentifier(AssessmentId)));
            Assert.That(properties.AssessedEntityArmId, Is.EqualTo(new ResourceIdentifier(entityId)));
            Assert.That(properties.AssociatedWaveId, Is.EqualTo(new ResourceIdentifier(waveId)));
            Assert.That(properties.AssociatedMigrationEntityGroupIds, Is.EqualTo(new[] { new ResourceIdentifier(groupId) }));
            Assert.That(properties.AssociatedInventoryResourceId, Is.EqualTo("opaque-inventory-id"));
            Assert.That(properties.MigrationSpecificProperties, Is.TypeOf<ServerMigrationSpecificProperties>());
            var migration = (ServerMigrationSpecificProperties)properties.MigrationSpecificProperties;
            Assert.That(migration.DrApplianceInventoryId, Is.EqualTo(new ResourceIdentifier(applianceId)));
            Assert.That(migration.CurrentJobId, Is.EqualTo(new ResourceIdentifier(jobId)));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(properties, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWavesContext.Default));
            Assert.That(json.RootElement.GetProperty("partnerResourceArmId").GetString(), Is.EqualTo(partnerId));
            Assert.That(json.RootElement.GetProperty("targetAzureResourceArmId").GetString(), Is.EqualTo(targetId));
            Assert.That(json.RootElement.GetProperty("associatedAssessmentId").GetString(), Is.EqualTo(AssessmentId));
            Assert.That(json.RootElement.GetProperty("assessedEntityArmId").GetString(), Is.EqualTo(entityId));
            Assert.That(json.RootElement.GetProperty("associatedWaveId").GetString(), Is.EqualTo(waveId));
            Assert.That(json.RootElement.GetProperty("associatedMigrationEntityGroupIds")[0].GetString(), Is.EqualTo(groupId));
            JsonElement migrationJson = json.RootElement.GetProperty("migrationSpecificProperties");
            Assert.That(migrationJson.GetProperty("instanceType").GetString(), Is.EqualTo("ServerMigration"));
            Assert.That(migrationJson.GetProperty("drApplianceInventoryId").GetString(), Is.EqualTo(applianceId));
            Assert.That(migrationJson.GetProperty("currentJobId").GetString(), Is.EqualTo(jobId));
        }

        [Test]
        public void WavePlanArtifactVersionRemainsAnOpaqueString()
        {
            string artifactId = ProjectId + "/artifacts/plan";
            const string versionId = "2026-06-01T10:20:30Z+opaque-version";
            var result = ModelReaderWriter.Read<GenerateWavePlanResult>(
                BinaryData.FromString("{\"wavePlanName\":\"plan\",\"provisioningState\":\"Succeeded\"," +
                    "\"planSource\":\"SystemGenerated\",\"assessmentArmId\":\"" + AssessmentId + "\"," +
                    "\"migrationPath\":\"VMwareToAzureVM\",\"artifactProperties\":{\"artifactId\":\"" + artifactId +
                    "\",\"versionId\":\"" + versionId + "\"}}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);

            Assert.That(result.AssessmentArmId, Is.EqualTo(new ResourceIdentifier(AssessmentId)));
            Assert.That(result.ArtifactProperties.ArtifactId, Is.EqualTo(new ResourceIdentifier(artifactId)));
            Assert.That(result.ArtifactProperties.VersionId, Is.TypeOf<string>().And.EqualTo(versionId));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(result, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWavesContext.Default));
            Assert.That(json.RootElement.GetProperty("assessmentArmId").GetString(), Is.EqualTo(AssessmentId));
            JsonElement artifact = json.RootElement.GetProperty("artifactProperties");
            Assert.That(artifact.GetProperty("artifactId").GetString(), Is.EqualTo(artifactId));
            Assert.That(artifact.GetProperty("versionId").GetString(), Is.EqualTo(versionId));
        }

        [Test]
        public void WavePlanUploadSasUriPreservesEscapedAddress()
        {
            const string address = "https://example.test/wave%20plan.csv?sp=w&sig=fake%2Bsignature%3D";
            var result = ModelReaderWriter.Read<WavePlanUploadUriResult>(
                BinaryData.FromString("{\"sasUri\":\"" + address + "\",\"expirationTime\":\"2026-12-23T12:00:00Z\"}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);

            Assert.That(result.SasUri.AbsoluteUri, Is.EqualTo(address));
            var factoryResult = ArmMigrateWavesModelFactory.WavePlanUploadUriResult(
                sasUri: result.SasUri, expiresOn: result.ExpiresOn);
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(factoryResult, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWavesContext.Default));
            Assert.That(json.RootElement.GetProperty("sasUri").GetString(), Is.EqualTo(address));
        }

        [Test]
        public void CreateWavesErrorReportSasUriPreservesEscapedAddress()
        {
            const string address = "https://example.test/error%20report.csv?sp=r&sig=fake%2Bsignature%3D";
            var result = ModelReaderWriter.Read<CreateWavesFromPlanResult>(
                BinaryData.FromString("{\"totalWaves\":1,\"succeededWaves\":0,\"failedWaves\":1,\"skippedWaves\":0," +
                    "\"sasUri\":\"" + address + "\"}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);

            Assert.That(result.SasUri.AbsoluteUri, Is.EqualTo(address));
            var factoryResult = ArmMigrateWavesModelFactory.CreateWavesFromPlanResult(sasUri: result.SasUri);
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(factoryResult, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWavesContext.Default));
            Assert.That(json.RootElement.GetProperty("sasUri").GetString(), Is.EqualTo(address));
        }

        [TestCase("{}")]
        [TestCase("{\"sasUri\":null}")]
        public void MissingCreateWavesErrorReportSasUriRemainsNull(string json)
        {
            var result = ModelReaderWriter.Read<CreateWavesFromPlanResult>(BinaryData.FromString(json),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);

            Assert.That(result.SasUri, Is.Null);
        }

        [Test]
        public void TaskSummaryFlattensNestedStatusCountsWithoutChangingWireShape()
        {
            string taskId = ProjectId + "/tasks/task";
            var result = ModelReaderWriter.Read<MigrateTaskSummaryResult>(
                BinaryData.FromString("{\"items\":[{\"stage\":\"Prepare\",\"aggregatedStatus\":\"InProgress\"," +
                    "\"statusCounts\":{\"statusCounts\":[{\"status\":\"Succeeded\",\"count\":2},{\"status\":\"Failed\",\"count\":1}]}," +
                    "\"tasks\":[{\"id\":\"" + taskId + "\",\"name\":\"task\",\"type\":\"Microsoft.Migrate/migrateProjects/tasks\"}]}]}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);

            MigrateTaskSummaryItem item = result.Items.Single();
            Assert.That(item.StatusCounts.Select(count => count.Status), Is.EqualTo(new[] { "Succeeded", "Failed" }));
            Assert.That(item.StatusCounts.Select(count => count.Count), Is.EqualTo(new[] { 2, 1 }));
            Assert.That(item.Tasks.Single().Id, Is.EqualTo(new ResourceIdentifier(taskId)));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(result, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWavesContext.Default));
            JsonElement summary = json.RootElement.GetProperty("items")[0];
            JsonElement counts = summary.GetProperty("statusCounts").GetProperty("statusCounts");
            Assert.That(counts.GetArrayLength(), Is.EqualTo(2));
            Assert.That(counts[0].GetProperty("status").GetString(), Is.EqualTo("Succeeded"));
            Assert.That(counts[0].GetProperty("count").GetInt32(), Is.EqualTo(2));
            Assert.That(counts[1].GetProperty("status").GetString(), Is.EqualTo("Failed"));
            Assert.That(counts[1].GetProperty("count").GetInt32(), Is.EqualTo(1));
            Assert.That(summary.TryGetProperty("statusCountSummary", out _), Is.False);
            Assert.That(summary.GetProperty("tasks")[0].GetProperty("id").GetString(), Is.EqualTo(taskId));
        }

        [Test]
        public void RenamedWaveTimestampsKeepOriginalWireNamesAndInstants()
        {
            var properties = ModelReaderWriter.Read<MigrateWaveProperties>(
                BinaryData.FromString("{\"displayName\":\"First wave\",\"arg\":{\"query\":\"Resources\"}," +
                    "\"plannedStartDate\":\"2026-07-01T10:00:00+02:00\",\"plannedCompletionDate\":\"2026-07-02T10:00:00+02:00\"," +
                    "\"actualStartDate\":\"2026-07-01T10:30:00+02:00\"}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateWavesContext.Default);
            var start = new DateTimeOffset(2026, 7, 1, 8, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2026, 7, 2, 8, 0, 0, TimeSpan.Zero);
            var actual = new DateTimeOffset(2026, 7, 1, 8, 30, 0, TimeSpan.Zero);

            Assert.That(properties.PlannedStartsOn, Is.EqualTo(start));
            Assert.That(properties.PlannedEndsOn, Is.EqualTo(end));
            Assert.That(properties.ActualStartedOn, Is.EqualTo(actual));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(properties, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWavesContext.Default));
            Assert.That(json.RootElement.GetProperty("plannedStartDate").GetDateTimeOffset(), Is.EqualTo(start));
            Assert.That(json.RootElement.GetProperty("plannedCompletionDate").GetDateTimeOffset(), Is.EqualTo(end));
            Assert.That(json.RootElement.GetProperty("actualStartDate").GetDateTimeOffset(), Is.EqualTo(actual));
            Assert.That(json.RootElement.TryGetProperty("plannedEndsOn", out _), Is.False);
            Assert.That(json.RootElement.TryGetProperty("actualStartedOn", out _), Is.False);
        }
    }
}

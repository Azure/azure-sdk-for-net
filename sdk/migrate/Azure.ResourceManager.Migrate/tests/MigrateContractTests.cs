// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Migrate.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.Tests
{
    [TestFixture]
    public class MigrateContractTests
    {
        private const string SubscriptionId = "11111111-2222-3333-4444-555555555555";
        private const string ResourceGroupName = "test-rg";
        private const string ProjectName = "test-project";
        private const string ApiVersion = "2026-06-01-preview";

        private static readonly ResourceIdentifier ResourceGroupId =
            ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName);

        private static readonly ResourceIdentifier AssessmentId = new ResourceIdentifier(
            $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.Migrate/assessmentProjects/assess-proj/groups/grp1/assessments/assess1");

        private static readonly ResourceIdentifier WaveId =
            MigrateWaveResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ProjectName, "wave1");

        private static readonly ResourceIdentifier TaskId =
            MigrateTaskResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ProjectName, "task1");

        private static readonly ResourceIdentifier EntityId =
            MigrationEntityResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ProjectName, "entity1");

        private static readonly ResourceIdentifier EntityGroupId =
            MigrationEntityGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ProjectName, "group1");

        private static readonly ResourceIdentifier InventoryId = new ResourceIdentifier(
            $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.OffAzure/vmwareSites/site1/machines/machine1");

        private static ArmClient CreateClient(MockTransport transport)
        {
            ArmClientOptions options = new ArmClientOptions
            {
                Transport = transport,
            };
            options.Retry.Delay = TimeSpan.Zero;
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static MockResponse JsonResponse(int statusCode, string json)
        {
            MockResponse response = new MockResponse(statusCode);
            response.AddHeader("Content-Type", "application/json");
            response.SetContent(json);
            return response;
        }

        private static string ReadRequestBody(MockRequest request)
        {
            if (request.Content == null)
            {
                return string.Empty;
            }

            using MemoryStream stream = new MemoryStream();
            request.Content.WriteTo(stream, default);
            return Encoding.UTF8.GetString(stream.ToArray());
        }

        [Test]
        public void MigrateTaskSummaryItem_DeserializesAndRoundTripsStatusCountsProjection()
        {
            string json = $$"""
                {
                  "stage": "Discover",
                  "aggregatedStatus": "InProgress",
                  "statusCounts": {
                    "statusCounts": [
                      { "status": "Completed", "count": 3 },
                      { "status": "InProgress", "count": 1 }
                    ]
                  },
                  "tasks": [
                    {
                      "id": "{{TaskId}}",
                      "name": "task1",
                      "type": "Microsoft.Migrate/migrateProjects/tasks",
                      "eTag": "\"task-etag-1\"",
                      "properties": {
                        "provisioningState": "Succeeded",
                        "scopeId": "{{WaveId}}",
                        "stage": "Discover",
                        "taskType": "UserDefined",
                        "displayName": "Verify dependencies",
                        "isEditable": true,
                        "status": "InProgress",
                        "scope": "Wave",
                        "description": "Check server dependencies",
                        "completionDate": "2026-06-15T10:30:00Z"
                      }
                    }
                  ]
                }
                """;

            MigrateTaskSummaryItem item = ModelReaderWriter.Read<MigrateTaskSummaryItem>(
                BinaryData.FromString(json),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContext.Default);

            Assert.That(item, Is.Not.Null);
            Assert.That(item.Stage, Is.EqualTo("Discover"));
            Assert.That(item.AggregatedStatus, Is.EqualTo("InProgress"));
            Assert.That(item.StatusCounts, Is.Not.Null);
            Assert.That(item.StatusCounts.Count, Is.EqualTo(2));
            Assert.That(item.StatusCounts[0].Status, Is.EqualTo("Completed"));
            Assert.That(item.StatusCounts[0].Count, Is.EqualTo(3));
            Assert.That(item.StatusCounts[1].Status, Is.EqualTo("InProgress"));
            Assert.That(item.StatusCounts[1].Count, Is.EqualTo(1));

            Assert.That(item.Tasks, Has.Count.EqualTo(1));
            MigrateTaskData task = item.Tasks[0];
            Assert.That(task.Id, Is.EqualTo(TaskId));
            Assert.That(task.ETag, Is.EqualTo(new ETag("\"task-etag-1\"")));
            Assert.That(task.Properties.ScopeId, Is.EqualTo(WaveId));
            Assert.That(task.Properties.Scope, Is.EqualTo(MigrateTaskScope.Wave));
            Assert.That(task.Properties.TaskType, Is.EqualTo(MigrateTaskType.UserDefined));
            Assert.That(task.Properties.IsEditable, Is.True);
            Assert.That(task.Properties.CompletedOn, Is.EqualTo(DateTimeOffset.Parse("2026-06-15T10:30:00Z")));

            BinaryData serialized = ModelReaderWriter.Write(
                item,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContext.Default);

            using JsonDocument doc = JsonDocument.Parse(serialized);
            JsonElement root = doc.RootElement;
            Assert.That(root.GetProperty("stage").GetString(), Is.EqualTo("Discover"));
            Assert.That(root.GetProperty("aggregatedStatus").GetString(), Is.EqualTo("InProgress"));
            JsonElement nestedCounts = root.GetProperty("statusCounts").GetProperty("statusCounts");
            Assert.That(nestedCounts.GetArrayLength(), Is.EqualTo(2));
            Assert.That(nestedCounts[0].GetProperty("status").GetString(), Is.EqualTo("Completed"));
            Assert.That(nestedCounts[0].GetProperty("count").GetInt32(), Is.EqualTo(3));
        }

        [Test]
        public void MigrateTaskSummaryItem_HandlesNullOrOmittedStatusCountsAndModelFactory()
        {
            string omittedJson = """
                {
                  "stage": "Assess",
                  "aggregatedStatus": "NotStarted",
                  "tasks": []
                }
                """;
            string nullJson = """
                {
                  "stage": "Assess",
                  "aggregatedStatus": "NotStarted",
                  "statusCounts": null,
                  "tasks": []
                }
                """;

            MigrateTaskSummaryItem omittedItem = ModelReaderWriter.Read<MigrateTaskSummaryItem>(
                BinaryData.FromString(omittedJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContext.Default);
            MigrateTaskSummaryItem nullItem = ModelReaderWriter.Read<MigrateTaskSummaryItem>(
                BinaryData.FromString(nullJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContext.Default);

            Assert.That(omittedItem.StatusCounts, Is.Null);
            Assert.That(nullItem.StatusCounts, Is.Null);

            MigrateTaskSummaryItem factoryPopulated = ArmMigrateModelFactory.MigrateTaskSummaryItem(
                stage: "Migrate",
                aggregatedStatus: "Completed",
                statusCounts: new[] { ArmMigrateModelFactory.MigrateTaskStatusCount("Completed", 5) },
                tasks: Array.Empty<MigrateTaskData>());

            Assert.That(factoryPopulated.StatusCounts, Is.Not.Null);
            Assert.That(factoryPopulated.StatusCounts.Count, Is.EqualTo(1));
            Assert.That(factoryPopulated.StatusCounts[0].Status, Is.EqualTo("Completed"));
            Assert.That(factoryPopulated.StatusCounts[0].Count, Is.EqualTo(5));

            MigrateTaskSummaryItem factoryEmpty = ArmMigrateModelFactory.MigrateTaskSummaryItem(
                stage: "Migrate",
                aggregatedStatus: "NotStarted",
                statusCounts: null,
                tasks: null);

            Assert.That(factoryEmpty.StatusCounts, Is.Null);
            Assert.That(factoryEmpty.Tasks, Is.Empty);
        }

        [Test]
        public void MigrateWaveProperties_ProjectsResourceGraphQueryAndRoundTripsWireFormat()
        {
            DateTimeOffset plannedStart = DateTimeOffset.Parse("2026-07-01T00:00:00Z");
            DateTimeOffset plannedComplete = DateTimeOffset.Parse("2026-07-15T00:00:00Z");

            Assert.Throws<ArgumentNullException>(() => new MigrateWaveProperties(null, "resources | limit 5", plannedStart));
            Assert.Throws<ArgumentNullException>(() => new MigrateWaveProperties("Wave 1", null, plannedStart));

            MigrateWaveProperties properties = new MigrateWaveProperties("Wave 1", "resources | where type =~ 'microsoft.compute/virtualmachines'", plannedStart)
            {
                Description = "Initial server wave",
                PlannedCompletedOn = plannedComplete,
            };

            Assert.That(properties.ResourceGraphQuery, Is.EqualTo("resources | where type =~ 'microsoft.compute/virtualmachines'"));

            properties.ResourceGraphQuery = "resources | where resourceGroup == 'app-rg'";
            Assert.That(properties.ResourceGraphQuery, Is.EqualTo("resources | where resourceGroup == 'app-rg'"));

            BinaryData wire = ModelReaderWriter.Write(
                properties,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContext.Default);

            using (JsonDocument doc = JsonDocument.Parse(wire))
            {
                JsonElement root = doc.RootElement;
                Assert.That(root.GetProperty("displayName").GetString(), Is.EqualTo("Wave 1"));
                Assert.That(root.GetProperty("description").GetString(), Is.EqualTo("Initial server wave"));
                Assert.That(root.GetProperty("arg").GetProperty("query").GetString(), Is.EqualTo("resources | where resourceGroup == 'app-rg'"));
                Assert.That(root.GetProperty("plannedStartDate").GetDateTimeOffset(), Is.EqualTo(plannedStart));
                Assert.That(root.GetProperty("plannedCompletionDate").GetDateTimeOffset(), Is.EqualTo(plannedComplete));
            }

            string serverJson = """
                {
                  "provisioningState": "Succeeded",
                  "displayName": "Wave 1",
                  "description": "Initial server wave",
                  "arg": {
                    "query": "resources | where resourceGroup == 'app-rg'"
                  },
                  "status": "InProgress",
                  "plannedStartDate": "2026-07-01T00:00:00Z",
                  "plannedCompletionDate": "2026-07-15T00:00:00Z",
                  "actualStartDate": "2026-07-02T08:00:00Z",
                  "stage": "Replicate"
                }
                """;

            MigrateWaveProperties deserialized = ModelReaderWriter.Read<MigrateWaveProperties>(
                BinaryData.FromString(serverJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContext.Default);

            Assert.That(deserialized.ProvisioningState, Is.EqualTo(MigrateProvisioningState.Succeeded));
            Assert.That(deserialized.ResourceGraphQuery, Is.EqualTo("resources | where resourceGroup == 'app-rg'"));
            Assert.That(deserialized.Status, Is.EqualTo("InProgress"));
            Assert.That(deserialized.Stage, Is.EqualTo("Replicate"));
            Assert.That(deserialized.PlannedStartsOn, Is.EqualTo(plannedStart));
            Assert.That(deserialized.PlannedCompletedOn, Is.EqualTo(plannedComplete));
            Assert.That(deserialized.ActualStartedOn, Is.EqualTo(DateTimeOffset.Parse("2026-07-02T08:00:00Z")));

            MigrateWaveProperties factoryWave = ArmMigrateModelFactory.MigrateWaveProperties(
                provisioningState: MigrateProvisioningState.Succeeded,
                description: "Factory wave",
                displayName: "Wave F",
                resourceGraphQuery: "resources | take 1",
                status: "Ready",
                plannedStartsOn: plannedStart,
                plannedCompletedOn: plannedComplete,
                actualStartedOn: null,
                stage: "Plan");

            Assert.That(factoryWave.ResourceGraphQuery, Is.EqualTo("resources | take 1"));
            Assert.That(factoryWave.PlannedCompletedOn, Is.EqualTo(plannedComplete));
            Assert.That(factoryWave.ActualStartedOn, Is.Null);
        }

        [Test]
        public void MigrationEntityProperties_DeserializesPolymorphicSpecificPropertiesAndSemanticTypes()
        {
            ResourceIdentifier applianceId = new ResourceIdentifier(
                $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.OffAzure/vmwareSites/site1/machines/dr-appliance");
            ResourceIdentifier jobId = new ResourceIdentifier(
                $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.RecoveryServices/vaults/vault1/replicationJobs/job1");

            string serverEntityJson = $$"""
                {
                  "id": "{{EntityId}}",
                  "name": "entity1",
                  "type": "Microsoft.Migrate/migrateProjects/migrationEntities",
                  "eTag": "\"entity-etag-1\"",
                  "properties": {
                    "provisioningState": "Succeeded",
                    "associatedInventoryResourceId": "{{InventoryId}}",
                    "inventoryDisplayName": "web-vm-01",
                    "associatedAssessmentId": "{{AssessmentId}}",
                    "associatedWaveId": "{{WaveId}}",
                    "associatedMigrationEntityGroupIds": ["{{EntityGroupId}}"],
                    "executionStartDate": "2026-07-03T09:30:00Z",
                    "migrationStrategy": "Rehost",
                    "executionStage": "Replicating",
                    "executionStatus": "Healthy",
                    "migrationTool": "AzureMigrate",
                    "migrationPath": "AzureVM",
                    "migrationSpecificProperties": {
                      "instanceType": "ServerMigration",
                      "drApplianceInventoryId": "{{applianceId}}",
                      "currentJobId": "{{jobId}}"
                    }
                  }
                }
                """;

            MigrationEntityData entity = ModelReaderWriter.Read<MigrationEntityData>(
                BinaryData.FromString(serverEntityJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContext.Default);

            Assert.That(entity.Id, Is.EqualTo(EntityId));
            Assert.That(entity.ETag, Is.EqualTo(new ETag("\"entity-etag-1\"")));
            Assert.That(entity.Properties.AssociatedInventoryResourceId, Is.EqualTo(InventoryId));
            Assert.That(entity.Properties.AssociatedWaveId, Is.EqualTo(WaveId));
            Assert.That(entity.Properties.AssociatedMigrationEntityGroupIds, Is.EqualTo(new[] { EntityGroupId }));
            Assert.That(entity.Properties.ExecutionStartedOn, Is.EqualTo(DateTimeOffset.Parse("2026-07-03T09:30:00Z")));
            Assert.That(entity.Properties.MigrationStrategy, Is.EqualTo(MigrationStrategy.Rehost));
            Assert.That(entity.Properties.MigrationSpecificProperties, Is.InstanceOf<ServerMigrationSpecificProperties>());

            DateTimeOffset executionStarted = DateTimeOffset.Parse("2026-07-04T10:15:00Z");
            MigrationEntityProperties factoryEntity = ArmMigrateModelFactory.MigrationEntityProperties(
                associatedInventoryResourceId: InventoryId,
                inventoryDisplayName: "web-vm-02",
                executionStartedOn: executionStarted);
            Assert.That(factoryEntity.ExecutionStartedOn, Is.EqualTo(executionStarted));

            string entityGroupJson = """
                {
                  "applicationId": "app-001",
                  "applicationDisplayName": "Contoso Billing",
                  "executionStatus": "InProgress",
                  "executionStartDate": "2026-07-04T10:15:00Z"
                }
                """;
            MigrationEntityGroupProperties deserializedGroup = ModelReaderWriter.Read<MigrationEntityGroupProperties>(
                BinaryData.FromString(entityGroupJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContext.Default);
            Assert.That(deserializedGroup.ExecutionStartedOn, Is.EqualTo(executionStarted));

            MigrationEntityGroupProperties factoryGroup = ArmMigrateModelFactory.MigrationEntityGroupProperties(
                applicationId: "app-001",
                applicationDisplayName: "Contoso Billing",
                executionStartedOn: executionStarted);
            Assert.That(factoryGroup.ExecutionStartedOn, Is.EqualTo(executionStarted));

            ServerMigrationSpecificProperties serverProps = (ServerMigrationSpecificProperties)entity.Properties.MigrationSpecificProperties;
            Assert.That(serverProps.DataReplicationApplianceInventoryId, Is.EqualTo(applianceId));
            Assert.That(serverProps.CurrentJobId, Is.EqualTo(jobId));

            ServerMigrationSpecificProperties factoryServerProps = ArmMigrateModelFactory.ServerMigrationSpecificProperties(
                dataReplicationApplianceInventoryId: applianceId,
                currentJobId: jobId);
            Assert.That(factoryServerProps.DataReplicationApplianceInventoryId, Is.EqualTo(applianceId));
            Assert.That(factoryServerProps.CurrentJobId, Is.EqualTo(jobId));

            string unknownDiscriminatorJson = """
                {
                  "instanceType": "FutureMigrationType",
                  "customField": "preserved"
                }
                """;

            MigrationSpecificProperties unknownProps = ModelReaderWriter.Read<MigrationSpecificProperties>(
                BinaryData.FromString(unknownDiscriminatorJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContext.Default);

            Assert.That(unknownProps, Is.Not.Null);
            Assert.That(unknownProps, Is.Not.InstanceOf<ServerMigrationSpecificProperties>());
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task MigrateWave_CreateOrUpdateTriggerRefreshAndDelete_FollowsWireAndLroContract(bool isAsync)
        {
            string asyncOpUrl = $"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Migrate/operationStatuses/wave-create-1?api-version={ApiVersion}";
            string deleteLocationUrl = $"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Migrate/operationResults/wave-delete-1?api-version={ApiVersion}";

            string waveBodyAccepted = $$"""
                {
                  "id": "{{WaveId}}",
                  "name": "wave1",
                  "type": "Microsoft.Migrate/migrateProjects/waves",
                  "eTag": "\"wave-etag-0\"",
                  "properties": {
                    "provisioningState": "Accepted",
                    "displayName": "Wave 1",
                    "arg": { "query": "resources | limit 10" },
                    "plannedStartDate": "2026-07-01T00:00:00Z"
                  }
                }
                """;

            string waveBodySucceeded = $$"""
                {
                  "id": "{{WaveId}}",
                  "name": "wave1",
                  "type": "Microsoft.Migrate/migrateProjects/waves",
                  "eTag": "\"wave-etag-1\"",
                  "properties": {
                    "provisioningState": "Succeeded",
                    "displayName": "Wave 1",
                    "arg": { "query": "resources | limit 10" },
                    "status": "Planned",
                    "plannedStartDate": "2026-07-01T00:00:00Z",
                    "plannedCompletionDate": "2026-07-15T00:00:00Z"
                  }
                }
                """;

            string refreshBody = """
                {
                  "provisioningState": "Succeeded",
                  "displayName": "Wave 1",
                  "arg": { "query": "resources | limit 10" },
                  "status": "Refreshed",
                  "plannedStartDate": "2026-07-01T00:00:00Z"
                }
                """;

            MockResponse putResponse = JsonResponse(201, waveBodyAccepted);
            putResponse.AddHeader("Azure-AsyncOperation", asyncOpUrl);
            putResponse.AddHeader("Retry-After", "0");

            MockResponse pollInProgress = JsonResponse(200, """{"status":"InProgress"}""");
            pollInProgress.AddHeader("Retry-After", "0");

            MockResponse pollSucceeded = JsonResponse(200, """{"status":"Succeeded"}""");
            MockResponse finalGet = JsonResponse(200, waveBodySucceeded);
            MockResponse refreshResponse = JsonResponse(200, refreshBody);

            MockResponse deleteAccepted = new MockResponse(202);
            deleteAccepted.AddHeader("Location", deleteLocationUrl);
            deleteAccepted.AddHeader("Retry-After", "0");

            MockResponse deletePollInProgress = new MockResponse(202);
            deletePollInProgress.AddHeader("Location", deleteLocationUrl);
            deletePollInProgress.AddHeader("Retry-After", "0");

            MockResponse deletePollDone = new MockResponse(204);

            MockTransport transport = new MockTransport(
                putResponse,
                pollInProgress,
                pollSucceeded,
                finalGet,
                refreshResponse,
                deleteAccepted,
                deletePollInProgress,
                deletePollDone);

            ArmClient client = CreateClient(transport);
            ResourceGroupResource rg = client.GetResourceGroupResource(ResourceGroupId);
            MigrateWaveCollection waves = rg.GetMigrateWaves(ProjectName);

            MigrateWaveData input = new MigrateWaveData
            {
                Properties = new MigrateWaveProperties("Wave 1", "resources | limit 10", DateTimeOffset.Parse("2026-07-01T00:00:00Z"))
                {
                    PlannedCompletedOn = DateTimeOffset.Parse("2026-07-15T00:00:00Z"),
                },
            };

            ArmOperation<MigrateWaveResource> createOp = isAsync
                ? await waves.CreateOrUpdateAsync(WaitUntil.Completed, "wave1", input)
                : waves.CreateOrUpdate(WaitUntil.Completed, "wave1", input);

            Assert.That(createOp.HasCompleted, Is.True);
            Assert.That(createOp.HasValue, Is.True);
            MigrateWaveResource wave = createOp.Value;
            Assert.That(wave.Data.Id, Is.EqualTo(WaveId));
            Assert.That(wave.Data.ETag, Is.EqualTo(new ETag("\"wave-etag-1\"")));
            Assert.That(wave.Data.Properties.ProvisioningState, Is.EqualTo(MigrateProvisioningState.Succeeded));
            Assert.That(wave.Data.Properties.ResourceGraphQuery, Is.EqualTo("resources | limit 10"));

            Response<MigrateWaveProperties> refreshed = isAsync
                ? await wave.TriggerRefreshAsync()
                : wave.TriggerRefresh();
            Assert.That(refreshed.Value.Status, Is.EqualTo("Refreshed"));
            Assert.That(refreshed.Value.ResourceGraphQuery, Is.EqualTo("resources | limit 10"));

            ArmOperation deleteOp = isAsync
                ? await wave.DeleteAsync(WaitUntil.Completed)
                : wave.Delete(WaitUntil.Completed);
            Assert.That(deleteOp.HasCompleted, Is.True);

            Assert.That(transport.Requests, Has.Count.EqualTo(8));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Put));
            Assert.That(transport.Requests[0].Uri.ToString(), Does.Contain($"/migrateProjects/{ProjectName}/waves/wave1?api-version={ApiVersion}"));
            using (JsonDocument putDoc = JsonDocument.Parse(ReadRequestBody(transport.Requests[0])))
            {
                Assert.That(putDoc.RootElement.GetProperty("properties").GetProperty("arg").GetProperty("query").GetString(), Is.EqualTo("resources | limit 10"));
            }
            Assert.That(transport.Requests[1].Uri.ToString(), Is.EqualTo(asyncOpUrl));
            Assert.That(transport.Requests[4].Method, Is.EqualTo(RequestMethod.Post));
            Assert.That(transport.Requests[4].Uri.ToString(), Does.Contain($"/waves/wave1/refresh?api-version={ApiVersion}"));
            Assert.That(transport.Requests[5].Method, Is.EqualTo(RequestMethod.Delete));
            Assert.That(transport.Requests[6].Uri.ToString(), Is.EqualTo(deleteLocationUrl));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task MigrateTask_CreateOrUpdateAndTaskSummary_ExercisesWireContract(bool isAsync)
        {
            string asyncOpUrl = $"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Migrate/operationStatuses/task-create-1?api-version={ApiVersion}";
            string taskBody = $$"""
                {
                  "id": "{{TaskId}}",
                  "name": "task1",
                  "type": "Microsoft.Migrate/migrateProjects/tasks",
                  "eTag": "\"task-etag-1\"",
                  "properties": {
                    "provisioningState": "Succeeded",
                    "scopeId": "{{WaveId}}",
                    "stage": "Discover",
                    "taskType": "UserDefined",
                    "displayName": "Confirm network",
                    "isEditable": true,
                    "status": "NotStarted",
                    "scope": "Wave"
                  }
                }
                """;
            string summaryBody = $$"""
                {
                  "items": [
                    {
                      "stage": "Discover",
                      "aggregatedStatus": "NotStarted",
                      "statusCounts": {
                        "statusCounts": [
                          { "status": "NotStarted", "count": 1 }
                        ]
                      },
                      "tasks": [{{taskBody}}]
                    }
                  ]
                }
                """;

            MockResponse putResponse = JsonResponse(201, taskBody);
            putResponse.AddHeader("Azure-AsyncOperation", asyncOpUrl);
            putResponse.AddHeader("Retry-After", "0");

            MockResponse pollSucceeded = JsonResponse(200, """{"status":"Succeeded"}""");
            MockResponse finalGet = JsonResponse(200, taskBody);
            MockResponse summaryResponse = JsonResponse(200, summaryBody);

            MockTransport transport = new MockTransport(putResponse, pollSucceeded, finalGet, summaryResponse);
            ArmClient client = CreateClient(transport);
            ResourceGroupResource rg = client.GetResourceGroupResource(ResourceGroupId);

            MigrateTaskData input = new MigrateTaskData
            {
                Properties = new MigrateTaskProperties(WaveId, "Confirm network", "NotStarted", MigrateTaskScope.Wave)
                {
                    Stage = "Discover",
                },
            };

            MigrateTaskCollection tasks = rg.GetMigrateTasks(ProjectName);
            ArmOperation<MigrateTaskResource> createOp = isAsync
                ? await tasks.CreateOrUpdateAsync(WaitUntil.Completed, "task1", input)
                : tasks.CreateOrUpdate(WaitUntil.Completed, "task1", input);

            Assert.That(createOp.Value.Data.Properties.DisplayName, Is.EqualTo("Confirm network"));
            Assert.That(createOp.Value.Data.Properties.ScopeId, Is.EqualTo(WaveId));

            MigrateTaskSummaryContent summaryContent = new MigrateTaskSummaryContent(WaveId);
            Response<MigrateTaskSummaryResult> summary = isAsync
                ? await rg.GetMigrateTaskSummaryAsync(ProjectName, summaryContent)
                : rg.GetMigrateTaskSummary(ProjectName, summaryContent);

            Assert.That(summary.Value.Items, Has.Count.EqualTo(1));
            Assert.That(summary.Value.Items[0].StatusCounts, Has.Count.EqualTo(1));
            Assert.That(summary.Value.Items[0].StatusCounts[0].Status, Is.EqualTo("NotStarted"));
            Assert.That(summary.Value.Items[0].StatusCounts[0].Count, Is.EqualTo(1));
            Assert.That(summary.Value.Items[0].Tasks, Has.Count.EqualTo(1));

            Assert.That(transport.Requests[3].Method, Is.EqualTo(RequestMethod.Post));
            Assert.That(transport.Requests[3].Uri.ToString(), Does.Contain($"/migrateProjects/{ProjectName}/taskSummary?api-version={ApiVersion}"));
            using JsonDocument reqDoc = JsonDocument.Parse(ReadRequestBody(transport.Requests[3]));
            Assert.That(reqDoc.RootElement.GetProperty("scopeId").GetString(), Is.EqualTo(WaveId.ToString()));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task MigrationEntityAndGroup_CreateOrUpdateGetIfExistsAndPagination_FollowsNextLink(bool isAsync)
        {
            string entityAsyncOp = $"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Migrate/operationStatuses/entity-op?api-version={ApiVersion}";
            string groupAsyncOp = $"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Migrate/operationStatuses/group-op?api-version={ApiVersion}";
            string nextPageUrl = $"https://management.azure.com/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.Migrate/migrateProjects/{ProjectName}/migrationEntities?api-version={ApiVersion}&skiptoken=page2";

            ResourceIdentifier entity2Id = MigrationEntityResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ProjectName, "entity2");

            string entity1Json = $$"""
                {
                  "id": "{{EntityId}}",
                  "name": "entity1",
                  "type": "Microsoft.Migrate/migrateProjects/migrationEntities",
                  "properties": {
                    "provisioningState": "Succeeded",
                    "associatedInventoryResourceId": "{{InventoryId}}",
                    "inventoryDisplayName": "app-vm-01"
                  }
                }
                """;
            string entity2Json = $$"""
                {
                  "id": "{{entity2Id}}",
                  "name": "entity2",
                  "type": "Microsoft.Migrate/migrateProjects/migrationEntities",
                  "properties": {
                    "provisioningState": "Succeeded",
                    "associatedInventoryResourceId": "{{InventoryId}}",
                    "inventoryDisplayName": "app-vm-02"
                  }
                }
                """;
            string groupJson = $$"""
                {
                  "id": "{{EntityGroupId}}",
                  "name": "group1",
                  "type": "Microsoft.Migrate/migrateProjects/migrationEntityGroups",
                  "properties": {
                    "provisioningState": "Succeeded",
                    "applicationId": "app-001",
                    "applicationDisplayName": "Contoso Billing",
                    "associatedWaveIds": ["{{WaveId}}"]
                  }
                }
                """;

            MockResponse entityPut = JsonResponse(201, entity1Json);
            entityPut.AddHeader("Azure-AsyncOperation", entityAsyncOp);
            entityPut.AddHeader("Retry-After", "0");

            MockResponse groupPut = JsonResponse(201, groupJson);
            groupPut.AddHeader("Azure-AsyncOperation", groupAsyncOp);
            groupPut.AddHeader("Retry-After", "0");

            MockTransport transport = new MockTransport(
                entityPut,
                JsonResponse(200, """{"status":"Succeeded"}"""),
                JsonResponse(200, entity1Json),
                groupPut,
                JsonResponse(200, """{"status":"Succeeded"}"""),
                JsonResponse(200, groupJson),
                JsonResponse(200, $$"""{"value":[{{entity1Json}}],"nextLink":"{{nextPageUrl}}"}"""),
                JsonResponse(200, $$"""{"value":[{{entity2Json}}]}"""),
                new MockResponse(404));

            ArmClient client = CreateClient(transport);
            ResourceGroupResource rg = client.GetResourceGroupResource(ResourceGroupId);

            MigrationEntityCollection entities = rg.GetMigrationEntities(ProjectName);
            MigrationEntityData entityInput = new MigrationEntityData
            {
                Properties = new MigrationEntityProperties(InventoryId, "app-vm-01"),
            };
            ArmOperation<MigrationEntityResource> entityOp = isAsync
                ? await entities.CreateOrUpdateAsync(WaitUntil.Completed, "entity1", entityInput)
                : entities.CreateOrUpdate(WaitUntil.Completed, "entity1", entityInput);
            Assert.That(entityOp.Value.Data.Properties.InventoryDisplayName, Is.EqualTo("app-vm-01"));

            MigrationEntityGroupCollection groups = rg.GetMigrationEntityGroups(ProjectName);
            MigrationEntityGroupData groupInput = new MigrationEntityGroupData
            {
                Properties = new MigrationEntityGroupProperties("app-001", "Contoso Billing"),
            };
            ArmOperation<MigrationEntityGroupResource> groupOp = isAsync
                ? await groups.CreateOrUpdateAsync(WaitUntil.Completed, "group1", groupInput)
                : groups.CreateOrUpdate(WaitUntil.Completed, "group1", groupInput);
            Assert.That(groupOp.Value.Data.Properties.ApplicationDisplayName, Is.EqualTo("Contoso Billing"));
            Assert.That(groupOp.Value.Data.Properties.AssociatedWaveIds, Is.EqualTo(new[] { WaveId }));

            List<string> pageNames = new List<string>();
            if (isAsync)
            {
                await foreach (MigrationEntityResource item in entities.GetAllAsync())
                {
                    pageNames.Add(item.Data.Name);
                }
            }
            else
            {
                foreach (MigrationEntityResource item in entities.GetAll())
                {
                    pageNames.Add(item.Data.Name);
                }
            }
            Assert.That(pageNames, Is.EqualTo(new[] { "entity1", "entity2" }));

            NullableResponse<MigrationEntityResource> missing = isAsync
                ? await entities.GetIfExistsAsync("missing-entity")
                : entities.GetIfExists("missing-entity");
            Assert.That(missing.HasValue, Is.False);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task ResourceGroupExtensions_WavePlanAndRefreshLroActions_FollowLocationPollingContract(bool isAsync)
        {
            ResourceIdentifier artifactId = new ResourceIdentifier(
                $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.Migrate/migrateProjects/{ProjectName}/artifacts/plan-v1");
            Uri expectedSasUri = new Uri("https://contosomigrate.blob.core.windows.net/plans/waveplan.xlsx?sv=2025-01-01");
            DateTimeOffset expectedExpiresOn = DateTimeOffset.Parse("2026-08-01T12:00:00Z");

            string generateLoc = $"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Migrate/operationResults/gen-1?api-version={ApiVersion}";
            string importLoc = $"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Migrate/operationResults/imp-1?api-version={ApiVersion}";
            string createWavesLoc = $"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Migrate/operationResults/cw-1?api-version={ApiVersion}";
            string refreshLoc = $"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Migrate/operationResults/ref-1?api-version={ApiVersion}";

            MockResponse AcceptedWithLocation(string location)
            {
                MockResponse r = new MockResponse(202);
                r.AddHeader("Location", location);
                r.AddHeader("Retry-After", "0");
                return r;
            }

            string generateResultJson = $$"""
                {
                  "wavePlanName": "plan-1",
                  "provisioningState": "Succeeded",
                  "planSource": "SystemGenerated",
                  "assessmentArmId": "{{AssessmentId}}",
                  "migrationPath": "AzureVM",
                  "artifactProperties": {
                    "artifactId": "{{artifactId}}",
                    "versionId": "v1"
                  },
                  "summary": {
                    "numberOfWaves": 3,
                    "risk": "Low",
                    "confidence": "High"
                  }
                }
                """;
            string importResultJson = $$"""
                {
                  "wavePlanName": "plan-imported",
                  "assessmentArmId": "{{AssessmentId}}",
                  "migrationPath": "AzureVM",
                  "provisioningState": "Succeeded",
                  "planSource": "Imported",
                  "artifactProperties": {
                    "artifactId": "{{artifactId}}",
                    "versionId": "v2"
                  }
                }
                """;
            string createWavesResultJson = $$"""
                {
                  "totalWaves": 3,
                  "succeededWaves": 2,
                  "failedWaves": 0,
                  "skippedWaves": 1,
                  "sasUri": "{{expectedSasUri}}",
                  "expirationTime": "2026-08-01T12:00:00Z"
                }
                """;
            string refreshResultJson = $$"""
                {
                  "migrationEntityIds": ["{{EntityId}}"],
                  "migrationEntityGroupIds": ["{{EntityGroupId}}"]
                }
                """;

            MockTransport transport = new MockTransport(
                AcceptedWithLocation(generateLoc),
                AcceptedWithLocation(generateLoc),
                JsonResponse(200, generateResultJson),
                AcceptedWithLocation(importLoc),
                JsonResponse(200, importResultJson),
                AcceptedWithLocation(createWavesLoc),
                JsonResponse(200, createWavesResultJson),
                AcceptedWithLocation(refreshLoc),
                JsonResponse(200, refreshResultJson));

            ArmClient client = CreateClient(transport);
            ResourceGroupResource rg = client.GetResourceGroupResource(ResourceGroupId);

            GenerateWavePlanContent genContent = new GenerateWavePlanContent
            {
                AssessmentArmId = AssessmentId,
                MigrationPath = "AzureVM",
            };
            ArmOperation<GenerateWavePlanResult> genOp = isAsync
                ? await rg.GenerateWavePlanAsync(WaitUntil.Completed, ProjectName, genContent)
                : rg.GenerateWavePlan(WaitUntil.Completed, ProjectName, genContent);
            Assert.That(genOp.Value.WavePlanName, Is.EqualTo("plan-1"));
            Assert.That(genOp.Value.PlanSource, Is.EqualTo(MigrateWavePlanSource.SystemGenerated));
            Assert.That(genOp.Value.ArtifactProperties.ArtifactId, Is.EqualTo(artifactId));
            Assert.That(genOp.Value.Summary.NumberOfWaves, Is.EqualTo(3));

            ImportWavePlanContent importContent = new ImportWavePlanContent(AssessmentId, "AzureVM")
            {
                SasVersionId = "v2",
            };
            ArmOperation<ImportWavePlanResult> importOp = isAsync
                ? await rg.ImportWavePlanAsync(WaitUntil.Completed, ProjectName, importContent)
                : rg.ImportWavePlan(WaitUntil.Completed, ProjectName, importContent);
            Assert.That(importOp.Value.WavePlanName, Is.EqualTo("plan-imported"));
            Assert.That(importOp.Value.PlanSource, Is.EqualTo(MigrateWavePlanSource.Imported));

            CreateWavesFromPlanContent createWavesContent = new CreateWavesFromPlanContent(AssessmentId, "AzureVM");
            createWavesContent.WaveSelection.Add(new MigrateWaveSelectionItem("wave1") { WaveDisplayName = "Wave 1" });
            ArmOperation<CreateWavesFromPlanResult> createWavesOp = isAsync
                ? await rg.CreateWavesFromPlanAsync(WaitUntil.Completed, ProjectName, createWavesContent)
                : rg.CreateWavesFromPlan(WaitUntil.Completed, ProjectName, createWavesContent);
            Assert.That(createWavesOp.Value.TotalWaves, Is.EqualTo(3));
            Assert.That(createWavesOp.Value.SucceededWaves, Is.EqualTo(2));
            Assert.That(createWavesOp.Value.SkippedWaves, Is.EqualTo(1));
            Assert.That(createWavesOp.Value.SasUri, Is.EqualTo(expectedSasUri));
            Assert.That(createWavesOp.Value.ExpiresOn, Is.EqualTo(expectedExpiresOn));

            RefreshMigrationEntitiesContent refreshContent = new RefreshMigrationEntitiesContent();
            refreshContent.MigrationEntityIds.Add(EntityId);
            refreshContent.MigrationEntityGroupIds.Add(EntityGroupId);
            ArmOperation<RefreshMigrationEntitiesResult> refreshOp = isAsync
                ? await rg.RefreshMigrationEntitiesAsync(WaitUntil.Completed, ProjectName, refreshContent)
                : rg.RefreshMigrationEntities(WaitUntil.Completed, ProjectName, refreshContent);
            Assert.That(refreshOp.Value.MigrationEntityIds, Is.EqualTo(new[] { EntityId }));
            Assert.That(refreshOp.Value.MigrationEntityGroupIds, Is.EqualTo(new[] { EntityGroupId }));

            Assert.That(transport.Requests[0].Uri.ToString(), Does.Contain($"/migrateProjects/{ProjectName}/generateWavePlan?api-version={ApiVersion}"));
            Assert.That(transport.Requests[3].Uri.ToString(), Does.Contain($"/migrateProjects/{ProjectName}/importWavePlan?api-version={ApiVersion}"));
            Assert.That(transport.Requests[5].Uri.ToString(), Does.Contain($"/migrateProjects/{ProjectName}/createWavesFromPlan?api-version={ApiVersion}"));
            Assert.That(transport.Requests[7].Uri.ToString(), Does.Contain($"/migrateProjects/{ProjectName}/refreshEntities?api-version={ApiVersion}"));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task ResourceGroupExtensions_GetWavePlansAndSasUri_DeserializesWireContract(bool isAsync)
        {
            Uri expectedSasUri = new Uri("https://contosomigrate.blob.core.windows.net/plans/download.xlsx?sv=2025-01-01");
            DateTimeOffset expectedExpiresOn = DateTimeOffset.Parse("2026-08-02T09:00:00Z");
            ResourceIdentifier artifactId = new ResourceIdentifier(
                $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.Migrate/migrateProjects/{ProjectName}/artifacts/plan-v1");

            string wavePlansJson = $$"""
                {
                  "value": [
                    {
                      "wavePlanName": "plan-1",
                      "assessmentArmId": "{{AssessmentId}}",
                      "migrationPath": "AzureVM",
                      "provisioningState": "Succeeded",
                      "planSource": "SystemGenerated",
                      "artifactProperties": {
                        "artifactId": "{{artifactId}}",
                        "versionId": "v1"
                      },
                      "summary": {
                        "numberOfWaves": 2,
                        "risk": "Low",
                        "confidence": "High"
                      }
                    }
                  ]
                }
                """;

            string sasUriJson = $$"""
                {
                  "sasUri": "{{expectedSasUri}}",
                  "expirationTime": "2026-08-02T09:00:00Z"
                }
                """;

            MockTransport transport = new MockTransport(
                JsonResponse(200, wavePlansJson),
                JsonResponse(200, sasUriJson));

            ArmClient client = CreateClient(transport);
            ResourceGroupResource rg = client.GetResourceGroupResource(ResourceGroupId);

            GetWavePlansContent plansContent = new GetWavePlansContent(AssessmentId) { MigrationPath = "AzureVM" };
            Response<GetWavePlansResult> plans = isAsync
                ? await rg.GetWavePlansAsync(ProjectName, plansContent)
                : rg.GetWavePlans(ProjectName, plansContent);
            Assert.That(plans.Value.Value, Has.Count.EqualTo(1));
            Assert.That(plans.Value.Value[0].WavePlanName, Is.EqualTo("plan-1"));
            Assert.That(plans.Value.Value[0].Summary.NumberOfWaves, Is.EqualTo(2));

            MigrateWavePlanSasUriContent sasContent = new MigrateWavePlanSasUriContent(AssessmentId, "AzureVM") { SasVersionId = "v1" };
            Response<MigrateWavePlanSasUriResult> sas = isAsync
                ? await rg.GetMigrateWavePlanSasUriAsync(ProjectName, sasContent)
                : rg.GetMigrateWavePlanSasUri(ProjectName, sasContent);
            Assert.That(sas.Value.SasUri, Is.EqualTo(expectedSasUri));
            Assert.That(sas.Value.ExpiresOn, Is.EqualTo(expectedExpiresOn));

            Assert.That(transport.Requests[0].Uri.ToString(), Does.Contain($"/migrateProjects/{ProjectName}/getWavePlans?api-version={ApiVersion}"));
            Assert.That(transport.Requests[1].Uri.ToString(), Does.Contain($"/migrateProjects/{ProjectName}/fetchSASUri?api-version={ApiVersion}"));
        }

        [Test]
        public void ResourceIdentifiers_ResolveExpectedResourceTypesAndClientHandles()
        {
            ArmClient client = CreateClient(new MockTransport());

            MigrateWaveResource wave = client.GetMigrateWaveResource(WaveId);
            MigrateTaskResource task = client.GetMigrateTaskResource(TaskId);
            MigrationEntityResource entity = client.GetMigrationEntityResource(EntityId);
            MigrationEntityGroupResource group = client.GetMigrationEntityGroupResource(EntityGroupId);

            Assert.That(wave.Id, Is.EqualTo(WaveId));
            Assert.That(wave.Id.ResourceType, Is.EqualTo(MigrateWaveResource.ResourceType));
            Assert.That(task.Id, Is.EqualTo(TaskId));
            Assert.That(task.Id.ResourceType, Is.EqualTo(MigrateTaskResource.ResourceType));
            Assert.That(entity.Id, Is.EqualTo(EntityId));
            Assert.That(entity.Id.ResourceType, Is.EqualTo(MigrationEntityResource.ResourceType));
            Assert.That(group.Id, Is.EqualTo(EntityGroupId));
            Assert.That(group.Id.ResourceType, Is.EqualTo(MigrationEntityGroupResource.ResourceType));
        }
    }
}

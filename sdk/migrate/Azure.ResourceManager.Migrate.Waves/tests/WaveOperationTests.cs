// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Migrate.Waves.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.Waves.Tests
{
    public class WaveOperationTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string ProjectId = "/subscriptions/" + SubscriptionId +
            "/resourceGroups/group/providers/Microsoft.Migrate/migrateProjects/project";
        private const string AssessmentId = "/subscriptions/" + SubscriptionId +
            "/resourceGroups/group/providers/Microsoft.Migrate/assessmentProjects/project/assessments/assessment";
        private static readonly ResourceIdentifier WaveId =
            MigrateWaveResource.CreateResourceIdentifier(SubscriptionId, "group", "project", "wave");

        [TestCase(false)]
        [TestCase(true)]
        public async Task WaveLifecyclePreservesPathsAndRequestBody(bool isAsync)
        {
            string wave = "{\"id\":\"" + WaveId + "\",\"name\":\"wave\"," +
                "\"type\":\"Microsoft.Migrate/migrateProjects/waves\"," +
                "\"properties\":{\"provisioningState\":\"Succeeded\",\"displayName\":\"First wave\"," +
                "\"arg\":{\"query\":\"Resources | take 1\"},\"plannedStartDate\":\"2026-07-01T00:00:00Z\"}}";
            var transport = new MockTransport(
                new MockResponse(201).SetContent(wave),
                new MockResponse(200).SetContent(wave),
                new MockResponse(204));
            MigrateWaveCollection waves = CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group")).GetMigrateWaves("project");
            var plannedStart = new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero);
            var data = new MigrateWaveData
            {
                Properties = new MigrateWaveProperties("First wave", "Resources | take 1", plannedStart)
                {
                    Description = "Offline test wave"
                }
            };

            var operation = isAsync
                ? await waves.CreateOrUpdateAsync(WaitUntil.Completed, "wave", data)
                : waves.CreateOrUpdate(WaitUntil.Completed, "wave", data);
            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Id, Is.EqualTo(WaveId));
            var fetched = isAsync ? await operation.Value.GetAsync() : operation.Value.Get();
            Assert.That(fetched.Value.Data.Properties.ProvisioningState, Is.EqualTo(MigrateWavesProvisioningState.Succeeded));
            Assert.That(fetched.Value.Data.Properties.ResourceGraphQuery, Is.EqualTo("Resources | take 1"));
            Assert.That(fetched.Value.Data.Properties.PlannedStartsOn, Is.EqualTo(plannedStart));
            var deletion = isAsync
                ? await operation.Value.DeleteAsync(WaitUntil.Completed)
                : operation.Value.Delete(WaitUntil.Completed);
            Assert.That(deletion.HasCompleted, Is.True);
            Assert.That(transport.Requests.Select(request => request.Method),
                Is.EqualTo(new[] { RequestMethod.Put, RequestMethod.Get, RequestMethod.Delete }));
            foreach (var request in transport.Requests)
            {
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(WaveId.ToString()));
                Assert.That(request.Uri.ToUri().Query, Is.EqualTo("?api-version=2026-06-01-preview"));
            }
            using var stream = new MemoryStream();
            transport.Requests[0].Content.WriteTo(stream, default);
            using JsonDocument body = JsonDocument.Parse(stream.ToArray());
            JsonElement properties = body.RootElement.GetProperty("properties");
            Assert.That(properties.GetProperty("displayName").GetString(), Is.EqualTo("First wave"));
            Assert.That(properties.GetProperty("description").GetString(), Is.EqualTo("Offline test wave"));
            Assert.That(properties.GetProperty("arg").GetProperty("query").GetString(), Is.EqualTo("Resources | take 1"));
            Assert.That(properties.GetProperty("plannedStartDate").GetDateTimeOffset(), Is.EqualTo(plannedStart));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ListWavesFollowsRelativeNextLink(bool isAsync)
        {
            var transport = new MockTransport(
                new MockResponse(200).SetContent("{\"value\":[],\"nextLink\":\"/next?$skiptoken=second\"}"),
                new MockResponse(200).SetContent("{\"value\":[{\"id\":\"" + WaveId +
                    "\",\"name\":\"wave\",\"type\":\"Microsoft.Migrate/migrateProjects/waves\"}]}"));
            MigrateWaveCollection waves = CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group")).GetMigrateWaves("project");
            var ids = new List<ResourceIdentifier>();
            if (isAsync)
            {
                await foreach (MigrateWaveResource wave in waves.GetAllAsync())
                {
                    ids.Add(wave.Id);
                }
            }
            else
            {
                ids.AddRange(waves.GetAll().Select(wave => wave.Id));
            }
            Assert.That(ids, Is.EqualTo(new[] { WaveId }));
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests.All(request => request.Method == RequestMethod.Get), Is.True);
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo(ProjectId + "/waves"));
            Assert.That(transport.Requests[0].Uri.ToUri().Query, Is.EqualTo("?api-version=2026-06-01-preview"));
            Assert.That(transport.Requests[1].Uri.ToUri().Host, Is.EqualTo("management.azure.com"));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsolutePath, Is.EqualTo("/next"));
            Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("$skiptoken=second"));
            Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("api-version=2026-06-01-preview"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task GenerateWavePlanPollsLocationAndDeserializesResult(bool isAsync)
        {
            var transport = new MockTransport(
                new MockResponse(202).AddHeader("Location", "https://management.azure.com/planOperation"),
                new MockResponse(200).SetContent(
                    "{\"wavePlanName\":\"plan\",\"provisioningState\":\"Succeeded\",\"planSource\":\"SystemGenerated\"," +
                    "\"assessmentArmId\":\"" + AssessmentId + "\",\"migrationPath\":\"VMwareToAzureVM\"," +
                    "\"summary\":{\"numberOfWaves\":2,\"risk\":\"Low\",\"confidence\":\"High\"}}"));
            ResourceGroupResource group = CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group"));
            var content = new GenerateWavePlanContent
            {
                AssessmentArmId = new ResourceIdentifier(AssessmentId),
                MigrationPath = "VMwareToAzureVM"
            };

            var operation = isAsync
                ? await group.GenerateWavePlanAsync(WaitUntil.Completed, "project", content)
                : group.GenerateWavePlan(WaitUntil.Completed, "project", content);

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.WavePlanName, Is.EqualTo("plan"));
            Assert.That(operation.Value.ProvisioningState, Is.EqualTo(MigrateWavesProvisioningState.Succeeded));
            Assert.That(operation.Value.AssessmentArmId, Is.EqualTo(new ResourceIdentifier(AssessmentId)));
            Assert.That(operation.Value.Summary.NumberOfWaves, Is.EqualTo(2));
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Post));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo(ProjectId + "/generateWavePlan"));
            Assert.That(transport.Requests[0].Uri.ToUri().Query, Is.EqualTo("?api-version=2026-06-01-preview"));
            Assert.That(transport.Requests[1].Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsolutePath, Is.EqualTo("/planOperation"));
            using var stream = new MemoryStream();
            transport.Requests[0].Content.WriteTo(stream, default);
            using JsonDocument body = JsonDocument.Parse(stream.ToArray());
            Assert.That(body.RootElement.GetProperty("assessmentArmId").GetString(), Is.EqualTo(AssessmentId));
            Assert.That(body.RootElement.GetProperty("migrationPath").GetString(), Is.EqualTo("VMwareToAzureVM"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task TaskSummaryPreservesScopeAndReadsNestedStatusCounts(bool isAsync)
        {
            var transport = new MockTransport(new MockResponse(200).SetContent(
                "{\"items\":[{\"stage\":\"Prepare\",\"aggregatedStatus\":\"InProgress\"," +
                "\"statusCounts\":{\"statusCounts\":[{\"status\":\"Succeeded\",\"count\":2}]}," +
                "\"tasks\":[]}]}"));
            ResourceGroupResource group = CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group"));
            var content = new MigrateTaskSummaryContent(WaveId);

            var response = isAsync
                ? await group.GetMigrateTaskSummaryAsync("project", content)
                : group.GetMigrateTaskSummary("project", content);

            MigrateTaskSummaryItem item = response.Value.Items.Single();
            Assert.That(item.Stage, Is.EqualTo("Prepare"));
            Assert.That(item.AggregatedStatus, Is.EqualTo("InProgress"));
            Assert.That(item.StatusCounts.Single().Status, Is.EqualTo("Succeeded"));
            Assert.That(item.StatusCounts.Single().Count, Is.EqualTo(2));
            Assert.That(item.Tasks, Is.Empty);
            Assert.That(transport.Requests, Has.Count.EqualTo(1));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Post));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo(ProjectId + "/taskSummary"));
            Assert.That(transport.Requests[0].Uri.ToUri().Query, Is.EqualTo("?api-version=2026-06-01-preview"));
            using var stream = new MemoryStream();
            transport.Requests[0].Content.WriteTo(stream, default);
            using JsonDocument body = JsonDocument.Parse(stream.ToArray());
            Assert.That(body.RootElement.GetProperty("scopeId").GetString(), Is.EqualTo(WaveId.ToString()));
        }

        [TestCase(false)]
        [TestCase(true)]
        public Task FailedGetSurfacesServiceError(bool isAsync)
        {
            var transport = new MockTransport(new MockResponse(403).SetContent(
                "{\"error\":{\"code\":\"AuthorizationFailed\",\"message\":\"test error\"}}"));
            MigrateWaveResource resource = CreateClient(transport).GetMigrateWaveResource(WaveId);
            RequestFailedException exception = isAsync
                ? Assert.ThrowsAsync<RequestFailedException>(async () => await resource.GetAsync())
                : Assert.Throws<RequestFailedException>(() => resource.Get());

            Assert.That(exception.Status, Is.EqualTo(403));
            Assert.That(exception.ErrorCode, Is.EqualTo("AuthorizationFailed"));
            Assert.That(exception.Message, Does.Contain("test error"));
            Assert.That(transport.Requests, Has.Count.EqualTo(1));
            return Task.CompletedTask;
        }

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }
    }
}

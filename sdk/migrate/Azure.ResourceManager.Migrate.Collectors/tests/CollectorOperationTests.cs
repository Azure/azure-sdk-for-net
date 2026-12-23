// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Migrate.Collectors.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.Collectors.Tests
{
    public class CollectorOperationTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private static readonly ResourceIdentifier CollectorId =
            HypervCollectorResource.CreateResourceIdentifier(SubscriptionId, "group", "project", "collector");

        [TestCase(false)]
        [TestCase(true)]
        public async Task HypervCollectorLifecyclePreservesPathsAndWireNames(bool isAsync)
        {
            string response = "{\"id\":\"" + CollectorId + "\",\"name\":\"collector\"," +
                "\"type\":\"Microsoft.Migrate/assessmentProjects/hypervcollectors\"," +
                "\"properties\":{\"provisioningState\":\"Succeeded\",\"agentProperties\":{" +
                "\"lastHeartbeatUtc\":\"2026-12-01T00:00:00Z\",\"spnDetails\":{\"authority\":\"https://login.microsoftonline.com/\"}}}}";
            var transport = new MockTransport(
                new MockResponse(201).SetContent(response),
                new MockResponse(200).SetContent(response),
                new MockResponse(204));
            HypervCollectorCollection collectors = GetResourceGroup(transport).GetHypervCollectors("project");
            var heartbeat = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
            var authority = new Uri("https://login.microsoftonline.com/");
            var data = new HypervCollectorData
            {
                Properties = new CollectorPropertiesBaseWithAgent
                {
                    DiscoverySiteId = "site",
                    AgentProperties = new CollectorAgentPropertiesBase
                    {
                        LastHeartbeatOn = heartbeat,
                        SpnDetails = new CollectorAgentSpnPropertiesBase { Authority = authority }
                    }
                }
            };

            var creation = isAsync
                ? await collectors.CreateOrUpdateAsync(WaitUntil.Completed, "collector", data)
                : collectors.CreateOrUpdate(WaitUntil.Completed, "collector", data);
            Assert.That(creation.HasCompleted, Is.True);
            Assert.That(creation.Value.Id, Is.EqualTo(CollectorId));
            var fetched = isAsync ? await creation.Value.GetAsync() : creation.Value.Get();
            Assert.That(fetched.Value.Data.Properties.ProvisioningState, Is.EqualTo(ProvisioningState.Succeeded));
            Assert.That(fetched.Value.Data.Properties.AgentProperties.LastHeartbeatOn, Is.EqualTo(heartbeat));
            Assert.That(fetched.Value.Data.Properties.AgentProperties.SpnDetails.Authority, Is.EqualTo(authority));
            var deletion = isAsync
                ? await creation.Value.DeleteAsync(WaitUntil.Completed)
                : creation.Value.Delete(WaitUntil.Completed);
            Assert.That(deletion.HasCompleted, Is.True);
            Assert.That(transport.Requests.Select(request => request.Method),
                Is.EqualTo(new[] { RequestMethod.Put, RequestMethod.Get, RequestMethod.Delete }));
            foreach (var request in transport.Requests)
            {
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(CollectorId.ToString()));
                Assert.That(request.Uri.ToUri().Query, Is.EqualTo("?api-version=2024-03-03-preview"));
            }
            using var stream = new MemoryStream();
            transport.Requests[0].Content.WriteTo(stream, default);
            using JsonDocument body = JsonDocument.Parse(stream.ToArray());
            JsonElement properties = body.RootElement.GetProperty("properties");
            Assert.That(properties.GetProperty("discoverySiteId").GetString(), Is.EqualTo("site"));
            JsonElement agent = properties.GetProperty("agentProperties");
            Assert.That(agent.GetProperty("lastHeartbeatUtc").GetDateTimeOffset(), Is.EqualTo(heartbeat));
            Assert.That(agent.TryGetProperty("lastHeartbeatOn", out _), Is.False);
            Assert.That(agent.GetProperty("spnDetails").GetProperty("authority").GetString(), Is.EqualTo(authority.AbsoluteUri));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ImportCollectorsFollowNextLinkAfterEmptyPage(bool isAsync)
        {
            ResourceIdentifier id = ImportCollectorResource.CreateResourceIdentifier(SubscriptionId, "group", "project", "import");
            var transport = new MockTransport(
                new MockResponse(200).SetContent("{\"value\":[],\"nextLink\":\"https://management.azure.com/next?$skiptoken=second\"}"),
                new MockResponse(200).SetContent("{\"value\":[{\"id\":\"" + id +
                    "\",\"name\":\"import\",\"type\":\"Microsoft.Migrate/assessmentProjects/importcollectors\"," +
                    "\"properties\":{\"discoverySiteId\":\"site\",\"provisioningState\":\"Succeeded\"}}]}"));
            ImportCollectorCollection collectors = GetResourceGroup(transport).GetImportCollectors("project");
            if (isAsync)
            {
                int count = 0;
                await foreach (ImportCollectorResource collector in collectors.GetAllAsync())
                {
                    Assert.That(collector.Id, Is.EqualTo(id));
                    Assert.That(collector.Data.Properties.DiscoverySiteId, Is.EqualTo("site"));
                    count++;
                }
                Assert.That(count, Is.EqualTo(1));
            }
            else
            {
                ImportCollectorResource collector = collectors.GetAll().Single();
                Assert.That(collector.Id, Is.EqualTo(id));
                Assert.That(collector.Data.Properties.DiscoverySiteId, Is.EqualTo("site"));
            }
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath,
                Is.EqualTo(id.Parent + "/importcollectors"));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsolutePath, Is.EqualTo("/next"));
            Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("$skiptoken=second"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FailedCollectorGetSurfacesServiceError(bool isAsync)
        {
            var transport = new MockTransport(new MockResponse(403).SetContent(
                "{\"error\":{\"code\":\"AuthorizationFailed\",\"message\":\"test error\"}}"));
            HypervCollectorResource collector = CreateClient(transport).GetHypervCollectorResource(CollectorId);
            RequestFailedException exception = isAsync
                ? Assert.ThrowsAsync<RequestFailedException>(async () => await collector.GetAsync())
                : Assert.Throws<RequestFailedException>(() => collector.Get());
            Assert.That(exception.Status, Is.EqualTo(403));
            Assert.That(exception.ErrorCode, Is.EqualTo("AuthorizationFailed"));
            Assert.That(transport.Requests, Has.Count.EqualTo(1));
        }

        private static ResourceGroupResource GetResourceGroup(MockTransport transport) =>
            CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group"));

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }
    }
}

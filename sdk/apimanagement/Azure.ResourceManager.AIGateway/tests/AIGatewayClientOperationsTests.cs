// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.AIGateway.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.AIGateway.Tests
{
    public class AIGatewayClientOperationsTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000000";
        private const string ResourceGroupName = "rg-aigateway";
        private const string GatewayName = "gw-demo";

        private static ArmClient CreateMockArmClient(MockTransport transport)
        {
            ArmClientOptions options = new ArmClientOptions
            {
                Transport = transport
            };
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static MockResponse CreateJsonResponse(int status, string json)
        {
            MockResponse response = new MockResponse(status);
            response.AddHeader("Content-Type", "application/json");
            response.SetContent(json);
            return response;
        }

        private static string CreateGatewayJson(string name = GatewayName, string eTag = "\"etag-1\"", string skuName = "Standard")
        {
            return $$"""
                {
                  "id": "/subscriptions/{{SubscriptionId}}/resourceGroups/{{ResourceGroupName}}/providers/Microsoft.ApiManagement/aigateways/{{name}}",
                  "name": "{{name}}",
                  "type": "Microsoft.ApiManagement/aigateways",
                  "location": "eastus",
                  "eTag": {{JsonSerializer.Serialize(eTag)}},
                  "sku": {
                    "name": "{{skuName}}",
                    "tier": "Standard",
                    "capacity": 1
                  },
                  "properties": {
                    "provisioningState": "Succeeded",
                    "frontend": {
                      "defaultHostname": "{{name}}.azure-api.net"
                    }
                  }
                }
                """;
        }

        private static string ReadRequestBody(MockRequest request)
        {
            using MemoryStream stream = new MemoryStream();
            request.Content.WriteTo(stream, CancellationToken.None);
            return Encoding.UTF8.GetString(stream.ToArray());
        }

        [Test]
        public async Task CreateOrUpdateGetUpdateAndDeleteOperations()
        {
            MockTransport transport = new MockTransport(request =>
            {
                string path = request.Uri.Path;
                if (request.Method == RequestMethod.Put && path.EndsWith($"/aigateways/{GatewayName}", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, CreateGatewayJson());
                }
                if (request.Method == RequestMethod.Get && path.EndsWith($"/aigateways/{GatewayName}", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, CreateGatewayJson());
                }
                if (request.Method == RequestMethod.Patch && path.EndsWith($"/aigateways/{GatewayName}", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, CreateGatewayJson(eTag: "\"etag-2\"", skuName: "Premium"));
                }
                if (request.Method == RequestMethod.Delete && path.EndsWith($"/aigateways/{GatewayName}", StringComparison.Ordinal))
                {
                    return new MockResponse(204);
                }
                return new MockResponse(404);
            });

            ArmClient client = CreateMockArmClient(transport);
            ResourceGroupResource resourceGroup = client.GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName));
            ApiManagementAIGatewayCollection collection = resourceGroup.GetApiManagementAIGateways();

            ApiManagementAIGatewayData input = new ApiManagementAIGatewayData(AzureLocation.EastUS, new ApiManagementAIGatewayProperties())
            {
                Sku = new ApiManagementAIGatewaySku("Standard") { Tier = ApiManagementAIGatewaySkuTier.Standard, Capacity = 1 }
            };

            ArmOperation<ApiManagementAIGatewayResource> createOp = await collection.CreateOrUpdateAsync(WaitUntil.Completed, GatewayName, input);
            Assert.That(createOp.HasValue, Is.True);
            Assert.That(createOp.Value.HasData, Is.True);
            Assert.That(createOp.Value.Data.Name, Is.EqualTo(GatewayName));
            Assert.That(createOp.Value.Data.ETag, Is.EqualTo(new ETag("\"etag-1\"")));
            Assert.That(transport.Requests[0].Uri.Query, Does.Contain("api-version=2026-09-01-preview"));

            Response<ApiManagementAIGatewayResource> fetched = await resourceGroup.GetApiManagementAIGatewayAsync(GatewayName);
            Assert.That(fetched.Value.Data.ETag, Is.EqualTo(new ETag("\"etag-1\"")));
            Assert.That(fetched.Value.Data.Properties.FrontendDefaultHostname, Is.EqualTo($"{GatewayName}.azure-api.net"));

            ApiManagementAIGatewayPatch patch = new ApiManagementAIGatewayPatch
            {
                Sku = new ApiManagementAIGatewaySkuPatch { Name = "Premium", Capacity = 2 }
            };
            patch.Tags["env"] = "prod";

            ArmOperation<ApiManagementAIGatewayResource> updateOp = await fetched.Value.UpdateAsync(
                WaitUntil.Completed,
                fetched.Value.Data.ETag.Value,
                patch);
            Assert.That(updateOp.Value.Data.ETag, Is.EqualTo(new ETag("\"etag-2\"")));
            Assert.That(updateOp.Value.Data.Sku.Name, Is.EqualTo("Premium"));

            MockRequest patchRequest = transport.Requests[2];
            Assert.That(patchRequest.Headers.TryGetValue("If-Match", out string patchIfMatch), Is.True);
            Assert.That(patchIfMatch, Is.EqualTo("\"etag-1\""));
            Assert.That(ReadRequestBody(patchRequest), Does.Contain("\"Premium\""));

            ArmOperation deleteOp = await updateOp.Value.DeleteAsync(
                WaitUntil.Completed,
                updateOp.Value.Data.ETag.Value);
            Assert.That(deleteOp.HasCompleted, Is.True);

            MockRequest deleteRequest = transport.Requests[3];
            Assert.That(deleteRequest.Headers.TryGetValue("If-Match", out string deleteIfMatch), Is.True);
            Assert.That(deleteIfMatch, Is.EqualTo("\"etag-2\""));
        }

        [Test]
        public async Task ExistsAndGetIfExistsHandleFoundAndNotFound()
        {
            MockTransport transport = new MockTransport(request =>
            {
                if (request.Uri.Path.EndsWith("/aigateways/existing-gw", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, CreateGatewayJson("existing-gw"));
                }
                return new MockResponse(404);
            });

            ArmClient client = CreateMockArmClient(transport);
            ResourceGroupResource resourceGroup = client.GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName));
            ApiManagementAIGatewayCollection collection = resourceGroup.GetApiManagementAIGateways();

            Response<bool> exists = await collection.ExistsAsync("existing-gw");
            Assert.That(exists.Value, Is.True);

            Response<bool> missing = await collection.ExistsAsync("missing-gw");
            Assert.That(missing.Value, Is.False);

            NullableResponse<ApiManagementAIGatewayResource> found = await collection.GetIfExistsAsync("existing-gw");
            Assert.That(found.HasValue, Is.True);
            Assert.That(found.Value.Data.Name, Is.EqualTo("existing-gw"));

            NullableResponse<ApiManagementAIGatewayResource> notFound = await collection.GetIfExistsAsync("missing-gw");
            Assert.That(notFound.HasValue, Is.False);
        }

        [Test]
        public async Task ListOperationsFollowNextLinkAcrossResourceGroupAndSubscription()
        {
            const string rgNextLink = "https://management.azure.com/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-aigateway/providers/Microsoft.ApiManagement/aigateways?api-version=2026-09-01-preview&skiptoken=page2";
            const string subNextLink = "https://management.azure.com/subscriptions/00000000-0000-0000-0000-000000000000/providers/Microsoft.ApiManagement/aigateways?api-version=2026-09-01-preview&skiptoken=page2";

            MockTransport transport = new MockTransport(request =>
            {
                string fullUri = request.Uri.ToString();
                if (fullUri.IndexOf("/resourceGroups/", StringComparison.Ordinal) >= 0)
                {
                    if (fullUri.IndexOf("skiptoken=page2", StringComparison.Ordinal) >= 0)
                    {
                        return CreateJsonResponse(200, $$"""{"value":[{{CreateGatewayJson("gw-2")}}]}""");
                    }
                    return CreateJsonResponse(200, $$"""{"value":[{{CreateGatewayJson("gw-1")}}],"nextLink":"{{rgNextLink}}"}""");
                }
                if (fullUri.IndexOf("skiptoken=page2", StringComparison.Ordinal) >= 0)
                {
                    return CreateJsonResponse(200, $$"""{"value":[{{CreateGatewayJson("sub-gw-2")}}]}""");
                }
                return CreateJsonResponse(200, $$"""{"value":[{{CreateGatewayJson("sub-gw-1")}}],"nextLink":"{{subNextLink}}"}""");
            });

            ArmClient client = CreateMockArmClient(transport);
            ResourceGroupResource resourceGroup = client.GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName));

            List<string> rgNames = new List<string>();
            await foreach (ApiManagementAIGatewayResource gateway in resourceGroup.GetApiManagementAIGateways().GetAllAsync())
            {
                rgNames.Add(gateway.Data.Name);
            }
            Assert.That(rgNames, Is.EqualTo(new[] { "gw-1", "gw-2" }));

            SubscriptionResource subscription = client.GetSubscriptionResource(
                SubscriptionResource.CreateResourceIdentifier(SubscriptionId));

            List<string> subNames = new List<string>();
            await foreach (ApiManagementAIGatewayResource gateway in subscription.GetApiManagementAIGatewaysAsync())
            {
                subNames.Add(gateway.Data.Name);
            }
            Assert.That(subNames, Is.EqualTo(new[] { "sub-gw-1", "sub-gw-2" }));
        }

        [Test]
        public void AsyncPagingRespectsCancellationToken()
        {
            MockTransport transport = MockTransport.FromMessageCallback(message =>
            {
                message.CancellationToken.ThrowIfCancellationRequested();
                return CreateJsonResponse(200, $$"""{"value":[{{CreateGatewayJson("gw-1")}}]}""");
            });

            ArmClient client = CreateMockArmClient(transport);
            ResourceGroupResource resourceGroup = client.GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName));
            SubscriptionResource subscription = client.GetSubscriptionResource(
                SubscriptionResource.CreateResourceIdentifier(SubscriptionId));

            using CancellationTokenSource cts = new CancellationTokenSource();
            cts.Cancel();

            Assert.CatchAsync<OperationCanceledException>(async () =>
            {
                await foreach (ApiManagementAIGatewayResource _ in resourceGroup.GetApiManagementAIGateways().GetAllAsync().WithCancellation(cts.Token))
                {
                }
            });

            Assert.CatchAsync<OperationCanceledException>(async () =>
            {
                await foreach (ApiManagementAIGatewayResource _ in resourceGroup.GetApiManagementAIGateways().GetAllAsync(cts.Token))
                {
                }
            });

            Assert.CatchAsync<OperationCanceledException>(async () =>
            {
                await foreach (ApiManagementAIGatewayResource _ in subscription.GetApiManagementAIGatewaysAsync().WithCancellation(cts.Token))
                {
                }
            });
        }

        [Test]
        public void SyncClientOperationsWorkWithMockTransport()
        {
            MockTransport transport = new MockTransport(request =>
            {
                if (request.Method == RequestMethod.Get && request.Uri.Path.EndsWith($"/aigateways/{GatewayName}", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, CreateGatewayJson());
                }
                return new MockResponse(404);
            });

            ArmClient client = CreateMockArmClient(transport);
            ResourceIdentifier id = ApiManagementAIGatewayResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, GatewayName);
            ApiManagementAIGatewayResource resource = client.GetApiManagementAIGatewayResource(id);
            Assert.That(resource.HasData, Is.False);

            Response<ApiManagementAIGatewayResource> loaded = resource.Get();
            Assert.That(loaded.Value.HasData, Is.True);
            Assert.That(loaded.Value.Data.Name, Is.EqualTo(GatewayName));
            Assert.That(loaded.Value.Data.ETag, Is.EqualTo(new ETag("\"etag-1\"")));
        }

        [Test]
        public async Task UpdateAndDeleteFormatIfMatchETagUsingHeaderFormat()
        {
            MockTransport transport = new MockTransport(request =>
            {
                if (request.Method == RequestMethod.Get)
                {
                    MockResponse getResponse = CreateJsonResponse(200, CreateGatewayJson(eTag: "etag-unquoted"));
                    getResponse.AddHeader("ETag", "\"etag-from-header\"");
                    return getResponse;
                }
                if (request.Method == RequestMethod.Patch)
                {
                    return CreateJsonResponse(200, CreateGatewayJson(eTag: "etag-updated"));
                }
                if (request.Method == RequestMethod.Delete)
                {
                    return new MockResponse(204);
                }
                return new MockResponse(404);
            });

            ArmClient client = CreateMockArmClient(transport);
            ResourceIdentifier id = ApiManagementAIGatewayResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, GatewayName);
            ApiManagementAIGatewayResource resource = client.GetApiManagementAIGatewayResource(id);

            Response<ApiManagementAIGatewayResource> fetched = await resource.GetAsync();
            ETag headerETag = fetched.GetRawResponse().Headers.ETag.Value;
            Assert.That(headerETag.ToString("G"), Is.EqualTo("etag-from-header"));

            await fetched.Value.UpdateAsync(WaitUntil.Completed, headerETag, new ApiManagementAIGatewayPatch());
            Assert.That(transport.Requests[1].Headers.TryGetValue("If-Match", out string headerIfMatch), Is.True);
            Assert.That(headerIfMatch, Is.EqualTo("\"etag-from-header\""));

            await fetched.Value.DeleteAsync(WaitUntil.Completed, new ETag("etag-1"));
            Assert.That(transport.Requests[2].Headers.TryGetValue("If-Match", out string unquotedIfMatch), Is.True);
            Assert.That(unquotedIfMatch, Is.EqualTo("\"etag-1\""));

            fetched.Value.Update(WaitUntil.Completed, new ETag("W/\"etag-weak\""), new ApiManagementAIGatewayPatch());
            Assert.That(transport.Requests[3].Headers.TryGetValue("If-Match", out string weakIfMatch), Is.True);
            Assert.That(weakIfMatch, Is.EqualTo("W/\"etag-weak\""));

            fetched.Value.Delete(WaitUntil.Completed, ETag.All);
            Assert.That(transport.Requests[4].Headers.TryGetValue("If-Match", out string wildcardIfMatch), Is.True);
            Assert.That(wildcardIfMatch, Is.EqualTo("*"));
        }
    }
}

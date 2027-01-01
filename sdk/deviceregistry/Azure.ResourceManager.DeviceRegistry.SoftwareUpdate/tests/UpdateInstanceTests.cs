// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Tests
{
    [TestFixture(true)]
    [TestFixture(false)]
    public class UpdateInstanceTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000000";
        private const string ResourceGroupName = "test-rg";
        private const string InstanceName = "test-instance";
        private const string ApiVersion = "2026-11-02-preview";

        private readonly bool _isAsync;

        public UpdateInstanceTests(bool isAsync)
        {
            _isAsync = isAsync;
        }

        [Test]
        public async Task CreateOrUpdateAndGetUpdateInstance()
        {
            var requests = new List<(RequestMethod Method, string PathAndQuery, string Body)>();
            var transport = new MockTransport(request =>
            {
                requests.Add((request.Method, request.Uri.ToUri().PathAndQuery, ReadBody(request)));
                return CreateJsonResponse(200, CreateUpdateInstanceJson(InstanceName, new Dictionary<string, string> { ["env"] = "test" }));
            });

            ArmClient client = CreateArmClient(transport);
            ResourceGroupResource rg = client.GetResourceGroupResource(ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName));
            UpdateInstanceCollection collection = rg.GetUpdateInstances();

            var input = new UpdateInstanceData(AzureLocation.EastUS)
            {
                Tags = { ["env"] = "test" },
            };

            ArmOperation<UpdateInstanceResource> lro = _isAsync
                ? await collection.CreateOrUpdateAsync(WaitUntil.Completed, InstanceName, input)
                : collection.CreateOrUpdate(WaitUntil.Completed, InstanceName, input);

            Assert.That(lro.HasValue, Is.True);
            UpdateInstanceResource created = lro.Value;
            Assert.That(created.Data.Name, Is.EqualTo(InstanceName));
            Assert.That(created.Data.Location, Is.EqualTo(AzureLocation.EastUS));
            Assert.That(created.Data.Properties.ProvisioningState, Is.EqualTo(UpdateInstanceProvisioningState.Succeeded));
            Assert.That(created.Data.Properties.ServiceAddress, Is.EqualTo("contoso.api.adu.microsoft.com"));
            Assert.That(created.Data.Properties.Linking, Is.Not.Null);
            Assert.That(created.Data.Properties.Linking.LinkingState, Is.EqualTo(AccountLinkingState.Succeeded));
            Assert.That(created.Data.Tags["env"], Is.EqualTo("test"));

            Response<UpdateInstanceResource> fromCollection = _isAsync
                ? await collection.GetAsync(InstanceName)
                : collection.Get(InstanceName);
            Assert.That(fromCollection.Value.Data.Name, Is.EqualTo(InstanceName));

            Response<UpdateInstanceResource> fromExtension = _isAsync
                ? await rg.GetUpdateInstanceAsync(InstanceName)
                : rg.GetUpdateInstance(InstanceName);
            Assert.That(fromExtension.Value.Data.Name, Is.EqualTo(InstanceName));

            UpdateInstanceResource handle = client.GetUpdateInstanceResource(
                UpdateInstanceResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, InstanceName));
            Response<UpdateInstanceResource> fromResource = _isAsync
                ? await handle.GetAsync()
                : handle.Get();
            Assert.That(fromResource.Value.Data.Name, Is.EqualTo(InstanceName));

            Assert.That(requests.Count, Is.EqualTo(4));
            Assert.That(requests[0].Method, Is.EqualTo(RequestMethod.Put));
            Assert.That(
                requests[0].PathAndQuery,
                Is.EqualTo($"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.DeviceUpdate/updateInstances/{InstanceName}?api-version={ApiVersion}"));
            using JsonDocument putBody = JsonDocument.Parse(requests[0].Body);
            Assert.That(putBody.RootElement.GetProperty("location").GetString(), Is.EqualTo("eastus"));
            Assert.That(putBody.RootElement.GetProperty("tags").GetProperty("env").GetString(), Is.EqualTo("test"));
        }

        [Test]
        public async Task ExistsAndGetIfExistsHandleFoundAndNotFound()
        {
            var transport = new MockTransport(request =>
            {
                if (request.Uri.Path.EndsWith("/existing-instance", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, CreateUpdateInstanceJson("existing-instance"));
                }

                return CreateJsonResponse(404, """{"error":{"code":"ResourceNotFound","message":"Not found"}}""");
            });

            ArmClient client = CreateArmClient(transport);
            ResourceGroupResource rg = client.GetResourceGroupResource(ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName));
            UpdateInstanceCollection collection = rg.GetUpdateInstances();

            Response<bool> existsFound = _isAsync
                ? await collection.ExistsAsync("existing-instance")
                : collection.Exists("existing-instance");
            Assert.That(existsFound.Value, Is.True);

            Response<bool> existsMissing = _isAsync
                ? await collection.ExistsAsync("missing-instance")
                : collection.Exists("missing-instance");
            Assert.That(existsMissing.Value, Is.False);

            NullableResponse<UpdateInstanceResource> getFound = _isAsync
                ? await collection.GetIfExistsAsync("existing-instance")
                : collection.GetIfExists("existing-instance");
            Assert.That(getFound.HasValue, Is.True);
            Assert.That(getFound.Value.Data.Name, Is.EqualTo("existing-instance"));

            NullableResponse<UpdateInstanceResource> getMissing = _isAsync
                ? await collection.GetIfExistsAsync("missing-instance")
                : collection.GetIfExists("missing-instance");
            Assert.That(getMissing.HasValue, Is.False);
        }

        [Test]
        public async Task GetAllByResourceGroupAndSubscriptionSupportsPaging()
        {
            var transport = new MockTransport(request =>
            {
                string uri = request.Uri.ToUri().AbsoluteUri;
                if (uri.Contains("page=2"))
                {
                    string page2 = $$"""{"value":[{{CreateUpdateInstanceJson("instance-2")}}]}""";
                    return CreateJsonResponse(200, page2);
                }

                string nextLink = $"https://management.azure.com{request.Uri.Path}?api-version={ApiVersion}&page=2";
                string page1 = $$"""{"value":[{{CreateUpdateInstanceJson("instance-1")}}],"nextLink":"{{nextLink}}"}""";
                return CreateJsonResponse(200, page1);
            });

            ArmClient client = CreateArmClient(transport);
            ResourceGroupResource rg = client.GetResourceGroupResource(ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName));
            SubscriptionResource subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));

            List<string> rgNames = await CollectNamesAsync(
                () => rg.GetUpdateInstances().GetAllAsync(),
                () => rg.GetUpdateInstances().GetAll());
            Assert.That(rgNames, Is.EqualTo(new[] { "instance-1", "instance-2" }));

            List<string> subNames = await CollectNamesAsync(
                () => subscription.GetUpdateInstancesAsync(),
                () => subscription.GetUpdateInstances());
            Assert.That(subNames, Is.EqualTo(new[] { "instance-1", "instance-2" }));
        }

        [Test]
        public async Task UpdateAndDeleteUpdateInstance()
        {
            var requests = new List<(RequestMethod Method, string PathAndQuery, string Body)>();
            var transport = new MockTransport(request =>
            {
                requests.Add((request.Method, request.Uri.ToUri().PathAndQuery, ReadBody(request)));
                if (request.Method == RequestMethod.Patch)
                {
                    return CreateJsonResponse(200, CreateUpdateInstanceJson(InstanceName, new Dictionary<string, string> { ["stage"] = "prod" }));
                }

                if (request.Method == RequestMethod.Delete)
                {
                    return new MockResponse(200);
                }

                return new MockResponse(500);
            });

            ArmClient client = CreateArmClient(transport);
            UpdateInstanceResource resource = client.GetUpdateInstanceResource(
                UpdateInstanceResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, InstanceName));

            var patch = new UpdateInstancePatch
            {
                Tags = { ["stage"] = "prod" },
                Identity = new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssigned),
            };

            ArmOperation<UpdateInstanceResource> updateOp = _isAsync
                ? await resource.UpdateAsync(WaitUntil.Completed, patch)
                : resource.Update(WaitUntil.Completed, patch);
            Assert.That(updateOp.HasValue, Is.True);
            Assert.That(updateOp.Value.Data.Tags["stage"], Is.EqualTo("prod"));

            ArmOperation deleteOp = _isAsync
                ? await resource.DeleteAsync(WaitUntil.Completed)
                : resource.Delete(WaitUntil.Completed);
            Assert.That(deleteOp.HasCompleted, Is.True);

            Assert.That(requests.Count, Is.EqualTo(2));
            Assert.That(requests[0].Method, Is.EqualTo(RequestMethod.Patch));
            using JsonDocument patchBody = JsonDocument.Parse(requests[0].Body);
            Assert.That(patchBody.RootElement.GetProperty("tags").GetProperty("stage").GetString(), Is.EqualTo("prod"));
            Assert.That(patchBody.RootElement.GetProperty("identity").GetProperty("type").GetString(), Is.EqualTo("SystemAssigned"));
            Assert.That(requests[1].Method, Is.EqualTo(RequestMethod.Delete));
        }

        [Test]
        public async Task TagOperationsMutateResourceTags()
        {
            var currentTags = new Dictionary<string, string> { ["initial"] = "v1" };
            var transport = new MockTransport(request =>
            {
                if (request.Uri.Path.EndsWith("/providers/Microsoft.Resources", StringComparison.OrdinalIgnoreCase))
                {
                    return CreateJsonResponse(200, $$"""{"id":"/subscriptions/{{SubscriptionId}}/providers/Microsoft.Resources","namespace":"Microsoft.Resources","resourceTypes":[]}""");
                }

                if (request.Method == RequestMethod.Get)
                {
                    return CreateJsonResponse(200, CreateUpdateInstanceJson(InstanceName, currentTags));
                }

                if (request.Method == RequestMethod.Patch)
                {
                    using JsonDocument doc = JsonDocument.Parse(ReadBody(request));
                    currentTags.Clear();
                    if (doc.RootElement.TryGetProperty("tags", out JsonElement tagsElement))
                    {
                        foreach (JsonProperty prop in tagsElement.EnumerateObject())
                        {
                            currentTags[prop.Name] = prop.Value.GetString();
                        }
                    }

                    return CreateJsonResponse(200, CreateUpdateInstanceJson(InstanceName, currentTags));
                }

                return new MockResponse(500);
            });

            ArmClient client = CreateArmClient(transport);
            UpdateInstanceResource resource = client.GetUpdateInstanceResource(
                UpdateInstanceResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, InstanceName));

            Response<UpdateInstanceResource> added = _isAsync
                ? await resource.AddTagAsync("added", "v2")
                : resource.AddTag("added", "v2");
            Assert.That(added.Value.Data.Tags["initial"], Is.EqualTo("v1"));
            Assert.That(added.Value.Data.Tags["added"], Is.EqualTo("v2"));

            Response<UpdateInstanceResource> replaced = _isAsync
                ? await resource.SetTagsAsync(new Dictionary<string, string> { ["only"] = "v3" })
                : resource.SetTags(new Dictionary<string, string> { ["only"] = "v3" });
            Assert.That(replaced.Value.Data.Tags.Count, Is.EqualTo(1));
            Assert.That(replaced.Value.Data.Tags["only"], Is.EqualTo("v3"));

            Response<UpdateInstanceResource> removed = _isAsync
                ? await resource.RemoveTagAsync("only")
                : resource.RemoveTag("only");
            Assert.That(removed.Value.Data.Tags.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task CheckUpdateInstanceNameAvailabilitySerializesResourceTypeAndDeserializesResult()
        {
            string capturedPathAndQuery = null;
            string capturedBody = null;
            var transport = new MockTransport(request =>
            {
                capturedPathAndQuery = request.Uri.ToUri().PathAndQuery;
                capturedBody = ReadBody(request);
                return CreateJsonResponse(200, """{"nameAvailable":false,"reason":"AlreadyExists","message":"The name is already in use."}""");
            });

            ArmClient client = CreateArmClient(transport);
            SubscriptionResource subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));

            var content = new UpdateInstanceNameAvailabilityContent
            {
                Name = InstanceName,
                ResourceType = UpdateInstanceResource.ResourceType,
            };

            Response<UpdateInstanceNameAvailabilityResult> response = _isAsync
                ? await subscription.CheckUpdateInstanceNameAvailabilityAsync(content)
                : subscription.CheckUpdateInstanceNameAvailability(content);

            Assert.That(
                capturedPathAndQuery,
                Is.EqualTo($"/subscriptions/{SubscriptionId}/providers/Microsoft.DeviceUpdate/checkNameAvailability?api-version={ApiVersion}"));
            using JsonDocument body = JsonDocument.Parse(capturedBody);
            Assert.That(body.RootElement.GetProperty("name").GetString(), Is.EqualTo(InstanceName));
            Assert.That(body.RootElement.GetProperty("type").GetString(), Is.EqualTo("Microsoft.DeviceUpdate/updateInstances"));

            Assert.That(response.Value.IsNameAvailable, Is.False);
            Assert.That(response.Value.Reason, Is.EqualTo(UpdateInstanceNameUnavailableReason.AlreadyExists));
            Assert.That(response.Value.Message, Is.EqualTo("The name is already in use."));
        }

        private async Task<List<string>> CollectNamesAsync(
            Func<AsyncPageable<UpdateInstanceResource>> getAsync,
            Func<Pageable<UpdateInstanceResource>> getSync)
        {
            var names = new List<string>();
            if (_isAsync)
            {
                await foreach (UpdateInstanceResource item in getAsync())
                {
                    names.Add(item.Data.Name);
                }
            }
            else
            {
                foreach (UpdateInstanceResource item in getSync())
                {
                    names.Add(item.Data.Name);
                }
            }

            return names;
        }

        private static ArmClient CreateArmClient(MockTransport transport)
        {
            var options = new ArmClientOptions
            {
                Transport = transport,
            };
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static MockResponse CreateJsonResponse(int status, string json)
        {
            var response = new MockResponse(status);
            response.AddHeader(new HttpHeader("Content-Type", "application/json"));
            response.SetContent(json);
            return response;
        }

        private static string ReadBody(Request request)
        {
            if (request.Content == null)
            {
                return string.Empty;
            }

            using var stream = new MemoryStream();
            request.Content.WriteTo(stream, default);
            return Encoding.UTF8.GetString(stream.ToArray());
        }

        private static string CreateUpdateInstanceJson(string name, IDictionary<string, string> tags = null)
        {
            string tagsJson = tags == null || tags.Count == 0
                ? "{}"
                : JsonSerializer.Serialize(tags);
            string id = $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.DeviceUpdate/updateInstances/{name}";
            string nsId = $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.DeviceRegistry/namespaces/test-ns";
            return $$"""
            {
              "id": "{{id}}",
              "name": "{{name}}",
              "type": "Microsoft.DeviceUpdate/updateInstances",
              "location": "eastus",
              "tags": {{tagsJson}},
              "properties": {
                "provisioningState": "Succeeded",
                "serviceAddress": "contoso.api.adu.microsoft.com",
                "linking": {
                  "namespaceResourceId": "{{nsId}}",
                  "linkingState": "Succeeded"
                }
              }
            }
            """;
        }
    }
}

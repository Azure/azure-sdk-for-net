// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.NetworkSecurity.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.NetworkSecurity.Tests
{
    public class AgentFabricWireTests
    {
        private const string SubscriptionId = "11111111-1111-1111-1111-111111111111";
        private const string ApiVersion = "2026-11-03-preview";
        private const string FabricId = "/subscriptions/" + SubscriptionId + "/resourceGroups/test-rg/providers/Microsoft.NetworkSecurity/agentFabrics/test-fabric";
        private const string AssociationId = FabricId + "/clusterAssociations/test-association";
        private const string ClusterId = "/subscriptions/" + SubscriptionId + "/resourceGroups/test-rg/providers/Microsoft.ContainerService/managedClusters/test-cluster";
        private const string PollingUri = "https://management.azure.com/subscriptions/" + SubscriptionId + "/providers/Microsoft.NetworkSecurity/locations/eastus/operationStatuses/test-operation?api-version=" + ApiVersion;

        [TestCase(false)]
        [TestCase(true)]
        public async Task ClusterAssociationUpdateWaitsForLocationResourceResult(bool isAsync)
        {
            string response = $$$"""
                {"id":"{{{AssociationId}}}","name":"test-association","type":"Microsoft.NetworkSecurity/agentFabrics/clusterAssociations","location":"eastus","properties":{"clusterResourceId":"{{{ClusterId}}}","sku":"Premium","provisioningState":"Succeeded"}}
                """;
            var transport = new MockTransport(
                AcceptedResponse(),
                AcceptedResponse(),
                new MockResponse(200).SetContent(response));
            var resource = CreateClient(transport).GetClusterAssociationResource(new ResourceIdentifier(AssociationId));
            var patch = new ClusterAssociationPatch(new ClusterAssociationUpdateProperties
            {
                ClusterResourceId = new ResourceIdentifier(ClusterId),
                Sku = ClusterAssociationSkuName.Premium
            });

            ArmOperation<ClusterAssociationResource> operation = isAsync
                ? await resource.UpdateAsync(WaitUntil.Completed, patch)
                : resource.Update(WaitUntil.Completed, patch);

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Data.Id.ToString(), Is.EqualTo(AssociationId));
            Assert.That(operation.Value.Data.Properties.Sku, Is.EqualTo(ClusterAssociationSkuName.Premium));
            Assert.That(transport.Requests, Has.Count.EqualTo(3));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Patch));
            Assert.That(transport.Requests[0].Uri.ToString(), Is.EqualTo($"https://management.azure.com{AssociationId}?api-version={ApiVersion}"));
            for (int i = 1; i < transport.Requests.Count; i++)
            {
                Assert.That(transport.Requests[i].Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(transport.Requests[i].Uri.ToString(), Is.EqualTo(PollingUri));
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ClusterAssociationUpdatePropagatesLocationHttpFailure(bool isAsync)
        {
            var transport = new MockTransport(
                AcceptedResponse(),
                new MockResponse(400).SetContent("""{"error":{"code":"AssociationUpdateFailed","message":"The association update failed."}}"""));
            var resource = CreateClient(transport).GetClusterAssociationResource(new ResourceIdentifier(AssociationId));
            var patch = new ClusterAssociationPatch(new ClusterAssociationUpdateProperties
            {
                ClusterResourceId = new ResourceIdentifier(ClusterId),
                Sku = ClusterAssociationSkuName.Premium
            });

            var error = Assert.ThrowsAsync<RequestFailedException>(async () =>
            {
                if (isAsync)
                {
                    await resource.UpdateAsync(WaitUntil.Completed, patch);
                }
                else
                {
                    resource.Update(WaitUntil.Completed, patch);
                }
            });

            Assert.That(error.Status, Is.EqualTo(400));
            Assert.That(error.ErrorCode, Is.EqualTo("AssociationUpdateFailed"));
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[1].Uri.ToString(), Is.EqualTo(PollingUri));
        }

        [TestCase(false, "omit")]
        [TestCase(true, "omit")]
        [TestCase(false, "empty")]
        [TestCase(true, "empty")]
        [TestCase(false, "credentials")]
        [TestCase(true, "credentials")]
        public async Task FabricReadModifyPutSupportsExplicitConnectionUpdateIntent(bool isAsync, string intent)
        {
            string response = $$$"""
                {"id":"{{{FabricId}}}","name":"test-fabric","type":"Microsoft.NetworkSecurity/agentFabrics","location":"eastus","properties":{"contentInspectionProfile":{"endpoint":"https://contoso.cognitiveservices.azure.com/"},"provisioningState":"Succeeded"}}
                """;
            var transport = new MockTransport(
                new MockResponse(200).SetContent(response),
                new MockResponse(200).SetContent(response));
            var client = CreateClient(transport);
            var resource = client.GetAgentFabricResource(new ResourceIdentifier(FabricId));
            Response<AgentFabricResource> read = isAsync ? await resource.GetAsync() : resource.Get();
            var data = read.Value.Data;
            Assert.That(data.Properties.ContentInspectionProfile.Endpoint, Is.EqualTo(new Uri("https://contoso.cognitiveservices.azure.com/")));
            Assert.That(data.Properties.ContentInspectionProfile.ApiKey, Is.Null);
            var policyGroup = new ResourceIdentifier("/subscriptions/" + SubscriptionId + "/resourceGroups/test-rg/providers/Microsoft.NetworkSecurity/policyGroups/test-policy");
            data.Properties.DefaultPolicyGroups.Add(policyGroup);
            switch (intent)
            {
                case "omit":
                    data.Properties.ContentInspectionProfile = null;
                    break;
                case "empty":
                    data.Properties.ContentInspectionProfile = new ContentInspectionProfile();
                    break;
                case "credentials":
                    data.Properties.ContentInspectionProfile.ApiKey = "test-only-key";
                    break;
            }
            var collection = new AgentFabricCollection(client, new ResourceIdentifier("/subscriptions/" + SubscriptionId + "/resourceGroups/test-rg"));

            ArmOperation<AgentFabricResource> operation = isAsync
                ? await collection.CreateOrUpdateAsync(WaitUntil.Completed, "test-fabric", data)
                : collection.CreateOrUpdate(WaitUntil.Completed, "test-fabric", data);

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            var request = transport.Requests[1];
            Assert.That(request.Method, Is.EqualTo(RequestMethod.Put));
            Assert.That(request.Uri.ToString(), Is.EqualTo($"https://management.azure.com{FabricId}?api-version={ApiVersion}"));
            using var stream = new MemoryStream();
            request.Content.WriteTo(stream, CancellationToken.None);
            using var document = JsonDocument.Parse(stream.ToArray());
            var properties = document.RootElement.GetProperty("properties");
            Assert.That(properties.GetProperty("defaultPolicyGroups")[0].GetString(), Is.EqualTo(policyGroup.ToString()));
            if (intent == "omit")
            {
                Assert.That(properties.TryGetProperty("contentInspectionProfile", out _), Is.False);
            }
            else
            {
                var profile = properties.GetProperty("contentInspectionProfile");
                if (intent == "empty")
                {
                    Assert.That(profile.EnumerateObject().MoveNext(), Is.False);
                }
                else
                {
                    Assert.That(profile.GetProperty("endpoint").GetString(), Is.EqualTo("https://contoso.cognitiveservices.azure.com/"));
                    Assert.That(profile.GetProperty("apiKey").GetString(), Is.EqualTo("test-only-key"));
                }
            }
        }

        private static MockResponse AcceptedResponse()
        {
            var response = new MockResponse(202);
            response.AddHeader("Location", PollingUri);
            response.AddHeader("Retry-After", "0");
            return response;
        }

        private static ArmClient CreateClient(MockTransport transport)
        {
            return new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
        }
    }
}

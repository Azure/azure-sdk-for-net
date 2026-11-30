// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Enclave.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Enclave.Tests
{
    public class EnclaveOperationsTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string CommunityId = "/subscriptions/" + SubscriptionId + "/resourceGroups/rg/providers/Microsoft.Mission/communities/community";
        private const string EndpointId = CommunityId + "/communityEndpoints/endpoint";

        [TestCase(false)]
        [TestCase(true)]
        public async Task GaAddressAvailabilityPreservesNetworkingRequest(bool isAsync)
        {
            var transport = new MockTransport(JsonResponse("""{"value":true}"""));
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(VirtualEnclaveCommunityResource.ResourceType, "2026-04-01");
            var resource = new ArmClient(new MockCredential(), SubscriptionId, options)
                .GetVirtualEnclaveCommunityResource(new ResourceIdentifier(CommunityId));
            var network = new EnclaveVirtualNetwork
            {
                NetworkName = "network",
                NetworkSize = "23",
                CustomCidrRange = "10.0.0.0/23"
            };
            var content = new CheckAddressSpaceAvailabilityContent(new ResourceIdentifier(CommunityId), network);

            Response<CheckAddressSpaceAvailabilityResult> response = isAsync
                ? await resource.CheckAddressSpaceAvailabilityAsync(content)
                : resource.CheckAddressSpaceAvailability(content);

            Assert.That(response.Value.IsAvailable, Is.True);
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Post));
            Assert.That(transport.SingleRequest.Uri.ToString(), Does.Contain("api-version=2026-04-01"));
            using var stream = new MemoryStream();
            transport.SingleRequest.Content.WriteTo(stream, CancellationToken.None);
            using var document = JsonDocument.Parse(stream.ToArray());
            var body = document.RootElement;
            Assert.That(body.GetProperty("communityResourceId").GetString(), Is.EqualTo(CommunityId));
            var serializedNetwork = body.GetProperty("enclaveVirtualNetwork");
            Assert.That(serializedNetwork.GetProperty("networkName").GetString(), Is.EqualTo("network"));
            Assert.That(serializedNetwork.GetProperty("networkSize").GetString(), Is.EqualTo("23"));
            Assert.That(serializedNetwork.GetProperty("customCidrRange").GetString(), Is.EqualTo("10.0.0.0/23"));
            Assert.That(body.TryGetProperty("prefixLength", out _), Is.False);
        }

        [Test]
        public void GaNetworkingResponseAndFactoryRetainAddressSpaces()
        {
            string id = VirtualEnclaveResource.CreateResourceIdentifier(SubscriptionId, "rg", "enclave").ToString();
            string responseJson = "{\"id\":\"" + id + "\",\"name\":\"enclave\",\"type\":\"Microsoft.Mission/virtualEnclaves\",\"location\":\"westus\","
                + "\"properties\":{\"communityResourceId\":\"" + CommunityId + "\","
                + "\"enclaveVirtualNetwork\":{\"networkName\":\"network\",\"networkSize\":\"23\",\"customCidrRange\":\"10.0.0.0/23\"},"
                + "\"enclaveAddressSpaces\":{\"enclaveAddressSpace\":\"10.0.0.0/23\",\"managedAddressSpace\":\"10.1.0.0/23\"}}}";
            var transport = new MockTransport(JsonResponse(responseJson), JsonResponse(responseJson));
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(VirtualEnclaveResource.ResourceType, "2026-04-01");
            var resource = new ArmClient(new MockCredential(), SubscriptionId, options)
                .GetVirtualEnclaveResource(new ResourceIdentifier(id));

            var properties = resource.Get().Value.Data.Properties;
            Assert.That(properties.EnclaveVirtualNetwork.NetworkName, Is.EqualTo("network"));
            Assert.That(properties.EnclaveVirtualNetwork.NetworkSize, Is.EqualTo("23"));
            Assert.That(properties.EnclaveAddressSpaces.EnclaveAddressSpace, Is.EqualTo("10.0.0.0/23"));
            Assert.That(properties.EnclaveAddressSpaces.ManagedAddressSpace, Is.EqualTo("10.1.0.0/23"));
            // Exercise the positional GA overload to catch discarded compatibility arguments.
            var factoryProperties = ArmEnclaveModelFactory.VirtualEnclaveProperties(
                null, properties.EnclaveVirtualNetwork, properties.EnclaveAddressSpaces,
                new ResourceIdentifier(CommunityId), null, null, null, null, null,
                null, null, null, null, null, null, null, null, null);
            Assert.That(factoryProperties.EnclaveVirtualNetwork, Is.SameAs(properties.EnclaveVirtualNetwork));
            Assert.That(factoryProperties.EnclaveAddressSpaces, Is.SameAs(properties.EnclaveAddressSpaces));
            resource.Update(WaitUntil.Completed, new VirtualEnclavePatch
            {
                Properties = new VirtualEnclavePatchProperties(properties.EnclaveVirtualNetwork)
            });
            using var stream = new MemoryStream();
            transport.Requests[1].Content.WriteTo(stream, CancellationToken.None);
            using var document = JsonDocument.Parse(stream.ToArray());
            var serializedNetwork = document.RootElement.GetProperty("properties").GetProperty("enclaveVirtualNetwork");
            Assert.That(serializedNetwork.GetProperty("networkName").GetString(), Is.EqualTo("network"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task PreviewAddressAvailabilityOmitsLegacyNetworking(bool isAsync)
        {
            var transport = new MockTransport(JsonResponse("""{"value":true}"""));
            var resource = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport })
                .GetVirtualEnclaveCommunityResource(new ResourceIdentifier(CommunityId));
            var content = new CheckAddressSpaceAvailabilityContent(new ResourceIdentifier(CommunityId))
            {
                PrefixLength = 23,
                AddressSpace = "10.0.0.0/23"
            };

            var response = isAsync
                ? await resource.CheckAddressSpaceAvailabilityAsync(content)
                : resource.CheckAddressSpaceAvailability(content);

            Assert.That(response.Value.IsAvailable, Is.True);
            Assert.That(transport.SingleRequest.Uri.ToString(), Does.Contain("api-version=2026-10-01-preview"));
            using var stream = new MemoryStream();
            transport.SingleRequest.Content.WriteTo(stream, CancellationToken.None);
            using var document = JsonDocument.Parse(stream.ToArray());
            var body = document.RootElement;
            Assert.That(body.GetProperty("communityResourceId").GetString(), Is.EqualTo(CommunityId));
            Assert.That(body.GetProperty("prefixLength").GetInt32(), Is.EqualTo(23));
            Assert.That(body.GetProperty("addressSpace").GetString(), Is.EqualTo("10.0.0.0/23"));
            Assert.That(body.TryGetProperty("enclaveVirtualNetwork", out _), Is.False);
        }

        [Test]
        public void PreviewEnclaveCreateAndPatchOmitLegacyNetworking()
        {
            string id = VirtualEnclaveResource.CreateResourceIdentifier(SubscriptionId, "rg", "enclave").ToString();
            string responseJson = "{\"id\":\"" + id + "\",\"name\":\"enclave\",\"type\":\"Microsoft.Mission/virtualEnclaves\",\"location\":\"westus\","
                + "\"properties\":{\"communityResourceId\":\"" + CommunityId + "\","
                + "\"computedAddressSpaces\":[{\"prefixLength\":23,\"addressSpace\":\"10.0.0.0/23\",\"ownership\":\"CustomerManaged\"}]}}";
            var transport = new MockTransport(JsonResponse(responseJson), JsonResponse(responseJson));
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
            var collection = client.GetResourceGroupResource(new ResourceIdentifier("/subscriptions/" + SubscriptionId + "/resourceGroups/rg"))
                .GetVirtualEnclaves();
            var data = new VirtualEnclaveData("westus")
            {
                Properties = new VirtualEnclaveProperties(new ResourceIdentifier(CommunityId))
                {
                    AddressSpaces = { new AddressSpaceEntry { PrefixLength = 23 } }
                }
            };

            var created = collection.CreateOrUpdate(WaitUntil.Completed, "enclave", data).Value;
            Assert.That(created.Data.Properties.ComputedAddressSpaces[0].AddressSpace, Is.EqualTo("10.0.0.0/23"));
            Assert.That(created.Data.Properties.ComputedAddressSpaces[0].Ownership, Is.EqualTo(AddressSpaceOwnership.CustomerManaged));
            created.Update(WaitUntil.Completed, new VirtualEnclavePatch
            {
                Properties = new VirtualEnclavePatchProperties
                {
                    AddressSpaces = { new AddressSpaceEntry { PrefixLength = 23 } }
                }
            });

            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Put));
            Assert.That(transport.Requests[1].Method, Is.EqualTo(RequestMethod.Patch));
            foreach (var request in transport.Requests)
            {
                Assert.That(request.Uri.ToString(), Does.Contain("api-version=2026-10-01-preview"));
                using var stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                using var document = JsonDocument.Parse(stream.ToArray());
                var properties = document.RootElement.GetProperty("properties");
                Assert.That(properties.GetProperty("addressSpaces")[0].GetProperty("prefixLength").GetInt32(), Is.EqualTo(23));
                Assert.That(properties.TryGetProperty("enclaveVirtualNetwork", out _), Is.False);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task SyncPollsLocationAndReturnsEndpoint(bool isAsync)
        {
            const string pollingUrl = "https://management.azure.com/operations/sync?api-version=2026-10-01-preview";
            var transport = new MockTransport(
                new MockResponse(202).WithHeader("Location", pollingUrl).WithHeader("Retry-After", "0"),
                EndpointResponse());
            var resource = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport })
                .GetVirtualEnclaveCommunityEndpointResource(new ResourceIdentifier(EndpointId));

            var operation = isAsync ? await resource.SyncAsync(WaitUntil.Completed) : resource.Sync(WaitUntil.Completed);

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.HasValue, Is.True);
            Assert.That(operation.Value.Id.ToString(), Is.EqualTo(EndpointId));
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Post));
            Assert.That(transport.Requests[0].Uri.ToString(), Does.Contain(EndpointId + "/sync?api-version=2026-10-01-preview"));
            Assert.That(transport.Requests[0].Content, Is.Null);
            Assert.That(transport.Requests[1].Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.Requests[1].Uri.ToString(), Is.EqualTo(pollingUrl));
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public async Task ApprovalCallbackPreservesGaAndLegacyPayloads(bool isAsync, bool includeLegacyResourceId)
        {
            var transport = new MockTransport(JsonResponse("""{"message":"done"}"""));
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(VirtualEnclaveCommunityEndpointResource.ResourceType, "2026-04-01");
            var resource = new ArmClient(new MockCredential(), SubscriptionId, options)
                .GetVirtualEnclaveCommunityEndpointResource(new ResourceIdentifier(EndpointId));
            var content = includeLegacyResourceId
                ? new ApprovalCallbackContent(new ResourceIdentifier(EndpointId), VirtualEnclaveApprovalCallbackResourceAction.Create, ApprovalCallbackRequestApprovalStatus.Approved)
                : new ApprovalCallbackContent(VirtualEnclaveApprovalCallbackResourceAction.Create, ApprovalCallbackRequestApprovalStatus.Approved);
            content.ApprovalCallbackPayload = "payload";

            var operation = isAsync
                ? await resource.HandleApprovalCreationAsync(WaitUntil.Completed, content)
                : resource.HandleApprovalCreation(WaitUntil.Completed, content);

            Assert.That(operation.Value.Message, Is.EqualTo("done"));
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Post));
            using var stream = new MemoryStream();
            transport.SingleRequest.Content.WriteTo(stream, CancellationToken.None);
            using var document = JsonDocument.Parse(stream.ToArray());
            var body = document.RootElement;
            Assert.That(body.GetProperty("resourceRequestAction").GetString(), Is.EqualTo("Create"));
            Assert.That(body.GetProperty("approvalStatus").GetString(), Is.EqualTo("Approved"));
            Assert.That(body.GetProperty("approvalCallbackPayload").GetString(), Is.EqualTo("payload"));
            Assert.That(body.TryGetProperty("resourceId", out var resourceId), Is.EqualTo(includeLegacyResourceId));
            if (includeLegacyResourceId)
            {
                Assert.That(resourceId.GetString(), Is.EqualTo(EndpointId));
            }
        }

        [Test]
        public void CommunityGranularApprovalsSurviveGetAndPatch()
        {
            string responseJson = "{\"id\":\"" + CommunityId + "\",\"name\":\"community\",\"type\":\"Microsoft.Mission/communities\","
                + "\"location\":\"westus\",\"properties\":{\"approvalSettings\":{\"communityEndpointUpdate\":{\"minimumApproversRequired\":2}}}}";
            var transport = new MockTransport(JsonResponse(responseJson), JsonResponse(responseJson));
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(VirtualEnclaveCommunityResource.ResourceType, "2026-04-01");
            var resource = new ArmClient(new MockCredential(), SubscriptionId, options)
                .GetVirtualEnclaveCommunityResource(new ResourceIdentifier(CommunityId));

            var properties = resource.Get().Value.Data.Properties;
            Assert.That(properties.GranularApprovalSettings, Is.Not.Null);
            Assert.That(properties.GranularApprovalSettings.CommunityEndpointUpdate.MinimumApproversRequired, Is.EqualTo(2));
            var patch = new VirtualEnclaveCommunityPatch
            {
                Properties = new VirtualEnclaveCommunityPatchProperties
                {
                    GranularApprovalSettings = new ApprovalSettingsPatchProperties
                    {
                        CommunityEndpointUpdate = new ApprovalSettingConfiguration { MinimumApproversRequired = 3 }
                    }
                }
            };
            resource.Update(WaitUntil.Completed, patch);

            using var stream = new MemoryStream();
            transport.Requests[1].Content.WriteTo(stream, CancellationToken.None);
            using var document = JsonDocument.Parse(stream.ToArray());
            var serializedApprovals = document.RootElement.GetProperty("properties").GetProperty("approvalSettings");
            Assert.That(serializedApprovals.GetProperty("communityEndpointUpdate").GetProperty("minimumApproversRequired").GetInt32(), Is.EqualTo(3));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void SyncForwardsCancellationToken(bool isAsync)
        {
            using var cancellation = new CancellationTokenSource();
            bool observedCancellation = false;
            var transport = MockTransport.FromMessageCallback(message =>
            {
                cancellation.Cancel();
                observedCancellation = message.CancellationToken.IsCancellationRequested;
                message.CancellationToken.ThrowIfCancellationRequested();
                return EndpointResponse();
            });
            var resource = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport })
                .GetVirtualEnclaveCommunityEndpointResource(new ResourceIdentifier(EndpointId));

            if (isAsync)
            {
                Assert.CatchAsync<OperationCanceledException>(async () => await resource.SyncAsync(WaitUntil.Started, cancellation.Token));
            }
            else
            {
                Assert.Catch<OperationCanceledException>(() => resource.Sync(WaitUntil.Started, cancellation.Token));
            }

            Assert.That(observedCancellation, Is.True);
            Assert.That(transport.Requests, Has.Count.EqualTo(1));
        }

        private static MockResponse EndpointResponse() => JsonResponse(
            "{\"id\":\"" + EndpointId + "\",\"name\":\"endpoint\",\"type\":\"Microsoft.Mission/communities/communityEndpoints\","
            + "\"properties\":{\"provisioningState\":\"Succeeded\",\"ruleCollection\":[]}}");

        private static MockResponse JsonResponse(string json)
        {
            var response = new MockResponse(200);
            response.SetContent(json);
            return response;
        }
    }
}

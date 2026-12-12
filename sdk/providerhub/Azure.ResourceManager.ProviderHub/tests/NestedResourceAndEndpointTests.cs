// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.ResourceManager.ProviderHub.Tests
{
    public class NestedResourceAndEndpointTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000000";
        private const string ProviderNamespace = "Microsoft.Contoso";
        private const string ResourceTypeName = "employees";

        private static ArmClient CreateClient(MockTransport transport) =>
            new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });

        [Test]
        public async Task ResourceTypeRegistration_GetNestedResourceTypeSkus_RoutesToExpectedPaths()
        {
            string requestedPath = null;
            var transport = new MockTransport(request =>
            {
                requestedPath = request.Uri.Path;
                var response = new MockResponse(200);
                response.SetContent($"{{\"id\":\"{request.Uri.Path}\",\"name\":\"default\",\"type\":\"Microsoft.ProviderHub/providerRegistrations/resourcetypeRegistrations/skus\"}}");
                return response;
            });

            ArmClient client = CreateClient(transport);
            ResourceIdentifier resourceTypeId = ResourceTypeRegistrationResource.CreateResourceIdentifier(
                SubscriptionId,
                ProviderNamespace,
                ResourceTypeName);
            ResourceTypeRegistrationResource resourceType = client.GetResourceTypeRegistrationResource(resourceTypeId);

            Response<NestedResourceTypeFirstSkuResource> firstSku = await resourceType.GetNestedResourceTypeFirstSkuAsync("nested1", "default");
            Assert.That(requestedPath, Is.EqualTo(
                $"/subscriptions/{SubscriptionId}/providers/Microsoft.ProviderHub/providerRegistrations/{ProviderNamespace}/resourcetypeRegistrations/{ResourceTypeName}/resourcetypeRegistrations/nested1/skus/default"));
            Assert.That(firstSku.Value.Data.Name, Is.EqualTo("default"));

            Response<NestedResourceTypeSecondSkuResource> secondSku = await resourceType.GetNestedResourceTypeSecondSkuAsync("nested1", "nested2", "default");
            Assert.That(requestedPath, Is.EqualTo(
                $"/subscriptions/{SubscriptionId}/providers/Microsoft.ProviderHub/providerRegistrations/{ProviderNamespace}/resourcetypeRegistrations/{ResourceTypeName}/resourcetypeRegistrations/nested1/resourcetypeRegistrations/nested2/skus/default"));
            Assert.That(secondSku.Value.Data.Name, Is.EqualTo("default"));

            Response<NestedResourceTypeThirdSkuResource> thirdSku = await resourceType.GetNestedResourceTypeThirdSkuAsync("nested1", "nested2", "nested3", "default");
            Assert.That(requestedPath, Is.EqualTo(
                $"/subscriptions/{SubscriptionId}/providers/Microsoft.ProviderHub/providerRegistrations/{ProviderNamespace}/resourcetypeRegistrations/{ResourceTypeName}/resourcetypeRegistrations/nested1/resourcetypeRegistrations/nested2/resourcetypeRegistrations/nested3/skus/default"));
            Assert.That(thirdSku.Value.Data.Name, Is.EqualTo("default"));
        }

        [Test]
        public void ResourceTypeRegistration_GetNestedResourceTypeSkus_ValidatesArguments()
        {
            ArmClient client = CreateClient(new MockTransport());
            ResourceTypeRegistrationResource resourceType = client.GetResourceTypeRegistrationResource(
                ResourceTypeRegistrationResource.CreateResourceIdentifier(SubscriptionId, ProviderNamespace, ResourceTypeName));

            Assert.Throws<ArgumentNullException>(() => resourceType.GetNestedResourceTypeFirstSkus(null));
            Assert.Throws<ArgumentException>(() => resourceType.GetNestedResourceTypeFirstSkus(string.Empty));
            Assert.Throws<ArgumentNullException>(() => resourceType.GetNestedResourceTypeSecondSkus("nested1", null));
            Assert.Throws<ArgumentException>(() => resourceType.GetNestedResourceTypeSecondSkus("nested1", string.Empty));
            Assert.Throws<ArgumentNullException>(() => resourceType.GetNestedResourceTypeThirdSkus("nested1", "nested2", null));
            Assert.Throws<ArgumentException>(() => resourceType.GetNestedResourceTypeThirdSkus("nested1", "nested2", string.Empty));
        }

        [Test]
        public void DistinctResourceTypesAndIdentifiers_ArePreservedAcrossAllDepths()
        {
            ArmClient client = CreateClient(new MockTransport());

            ResourceIdentifier topLevelRtId = ResourceTypeRegistrationResource.CreateResourceIdentifier(
                SubscriptionId, ProviderNamespace, ResourceTypeName);
            ResourceIdentifier nestedFirstRtId = NestedResourceTypeFirstRegistrationResource.CreateResourceIdentifier(
                SubscriptionId, ProviderNamespace, ResourceTypeName, "nested1");

            Assert.That(topLevelRtId.ResourceType, Is.EqualTo(ResourceTypeRegistrationResource.ResourceType));
            Assert.That(nestedFirstRtId.ResourceType, Is.EqualTo(NestedResourceTypeFirstRegistrationResource.ResourceType));
            Assert.That(topLevelRtId.ResourceType, Is.Not.EqualTo(nestedFirstRtId.ResourceType));

            ResourceIdentifier ep0Id = EndpointRegistrationResource.CreateResourceIdentifier(
                SubscriptionId, ProviderNamespace, ResourceTypeName, "ep0");
            ResourceIdentifier ep1Id = NestedResourceTypeFirstEndpointRegistrationResource.CreateResourceIdentifier(
                SubscriptionId, ProviderNamespace, ResourceTypeName, "nested1", "ep1");
            ResourceIdentifier ep2Id = NestedResourceTypeSecondEndpointRegistrationResource.CreateResourceIdentifier(
                SubscriptionId, ProviderNamespace, ResourceTypeName, "nested1", "nested2", "ep2");
            ResourceIdentifier ep3Id = NestedResourceTypeThirdEndpointRegistrationResource.CreateResourceIdentifier(
                SubscriptionId, ProviderNamespace, ResourceTypeName, "nested1", "nested2", "nested3", "ep3");

            Assert.That(client.GetEndpointRegistrationResource(ep0Id).Id, Is.EqualTo(ep0Id));
            Assert.That(client.GetNestedResourceTypeFirstEndpointRegistrationResource(ep1Id).Id, Is.EqualTo(ep1Id));
            Assert.That(client.GetNestedResourceTypeSecondEndpointRegistrationResource(ep2Id).Id, Is.EqualTo(ep2Id));
            Assert.That(client.GetNestedResourceTypeThirdEndpointRegistrationResource(ep3Id).Id, Is.EqualTo(ep3Id));
        }
    }
}

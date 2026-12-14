// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.ContainerRegistry.Tests
{
    public class ApiVersionOverrideTests
    {
        [Test]
        public async Task SubscriptionListRegistriesUsesRegistryApiVersion(
            [Values] bool async, [Values] bool hasOverride)
        {
            const string subscriptionId = "00000000-0000-0000-0000-000000000001";
            const string overrideVersion = "2025-11-01";
            var transport = new MockTransport(new MockResponse(200).SetContent("{\"value\":[]}"));
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(SubscriptionResource.ResourceType, "subscription-version");
            if (hasOverride)
            {
                options.SetApiVersion(ContainerRegistryResource.ResourceType, overrideVersion);
            }

            var client = new ArmClient(new MockCredential(), subscriptionId, options);
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(subscriptionId));

            if (async)
            {
                await using var enumerator = subscription.GetContainerRegistriesAsync().GetAsyncEnumerator();
                Assert.That(await enumerator.MoveNextAsync(), Is.False);
            }
            else
            {
                using var enumerator = subscription.GetContainerRegistries().GetEnumerator();
                Assert.That(enumerator.MoveNext(), Is.False);
            }

            Assert.That(transport.Requests, Has.Count.EqualTo(1));
            var request = transport.Requests[0];
            Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo($"/subscriptions/{subscriptionId}/providers/Microsoft.ContainerRegistry/registries"));
            Assert.That(request.Uri.ToUri().Query, Is.EqualTo("?api-version=" + (hasOverride ? overrideVersion : "2026-11-01")));
        }
    }
}

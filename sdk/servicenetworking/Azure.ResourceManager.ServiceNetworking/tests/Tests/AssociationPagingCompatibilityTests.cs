// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618 // Exercise the shipped legacy association collection.

using System.Threading.Tasks;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.ResourceManager.ServiceNetworking.Tests
{
    public class AssociationPagingCompatibilityTests
    {
        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task LegacyAssociationPagesExposeAndResumeNextLink(bool isAsync, bool relativeLink)
        {
            const string subscriptionId = "00000000-0000-0000-0000-000000000001";
            const string path = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg/providers/Microsoft.ServiceNetworking/trafficControllers/tc/associations";
            string nextLink = (relativeLink ? path : "https://management.azure.com" + path) + "?skiptoken=second";
            var transport = new MockTransport(
                new MockResponse(200).SetContent($"{{\"value\":[],\"nextLink\":\"{nextLink}\"}}"),
                new MockResponse(200).SetContent("{\"value\":[]}"));
            var client = new ArmClient(new MockCredential(), subscriptionId, new ArmClientOptions { Transport = transport });
            var resourceId = TrafficControllerResource.CreateResourceIdentifier(subscriptionId, "rg", "tc");
            var associations = client.GetTrafficControllerResource(resourceId).GetAssociations();

            if (isAsync)
            {
                await using var first = associations.GetAllAsync().AsPages().GetAsyncEnumerator();
                Assert.That(await first.MoveNextAsync(), Is.True);
                Assert.That(first.Current.ContinuationToken, Is.EqualTo(nextLink));
                await using var resumed = associations.GetAllAsync().AsPages(first.Current.ContinuationToken).GetAsyncEnumerator();
                Assert.That(await resumed.MoveNextAsync(), Is.True);
                Assert.That(resumed.Current.ContinuationToken, Is.Null);
            }
            else
            {
                using var first = associations.GetAll().AsPages().GetEnumerator();
                Assert.That(first.MoveNext(), Is.True);
                Assert.That(first.Current.ContinuationToken, Is.EqualTo(nextLink));
                using var resumed = associations.GetAll().AsPages(first.Current.ContinuationToken).GetEnumerator();
                Assert.That(resumed.MoveNext(), Is.True);
                Assert.That(resumed.Current.ContinuationToken, Is.Null);
            }

            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsolutePath, Is.EqualTo(path));
            Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("skiptoken=second"));
        }
    }
}

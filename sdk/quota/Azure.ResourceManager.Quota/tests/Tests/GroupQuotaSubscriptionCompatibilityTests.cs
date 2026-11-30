// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading;
using System.Threading.Tasks;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.ResourceManager.Quota.Tests.Tests
{
    public class GroupQuotaSubscriptionCompatibilityTests
    {
        [Test]
        public async Task GeneratedAccessorsForwardToSubscriptionCollection()
        {
            var parent = new MockGroupQuotaEntityResource();
            using var cancellation = new CancellationTokenSource();

            Assert.AreSame(parent.Collection.Resource, parent.GetGroupQuotaSubscription("sync", cancellation.Token).Value);
            Assert.AreEqual("sync", parent.Collection.SubscriptionId);
            Assert.AreEqual(cancellation.Token, parent.Collection.CancellationToken);

            Assert.AreSame(parent.Collection.Resource, (await parent.GetGroupQuotaSubscriptionAsync("async", cancellation.Token)).Value);
            Assert.AreEqual("async", parent.Collection.SubscriptionId);
            Assert.AreEqual(cancellation.Token, parent.Collection.CancellationToken);
        }

        private class MockGroupQuotaEntityResource : GroupQuotaEntityResource
        {
            public MockGroupQuotaSubscriptionCollection Collection { get; } = new MockGroupQuotaSubscriptionCollection();

            public override GroupQuotaSubscriptionCollection GetGroupQuotaSubscriptions() => Collection;
        }

        private class MockGroupQuotaSubscriptionCollection : GroupQuotaSubscriptionCollection
        {
            public GroupQuotaSubscriptionResource Resource { get; } = new MockGroupQuotaSubscriptionResource();
            public string SubscriptionId { get; private set; }
            public CancellationToken CancellationToken { get; private set; }

            public override Response<GroupQuotaSubscriptionResource> Get(string subscriptionId, CancellationToken cancellationToken = default)
            {
                SubscriptionId = subscriptionId;
                CancellationToken = cancellationToken;
                return Response.FromValue(Resource, new MockResponse(200));
            }

            public override Task<Response<GroupQuotaSubscriptionResource>> GetAsync(string subscriptionId, CancellationToken cancellationToken = default)
                => Task.FromResult(Get(subscriptionId, cancellationToken));
        }

        private class MockGroupQuotaSubscriptionResource : GroupQuotaSubscriptionResource { }
    }
}

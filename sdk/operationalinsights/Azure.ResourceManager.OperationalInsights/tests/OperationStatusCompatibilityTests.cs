// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.OperationalInsights.Mocking;
using Azure.ResourceManager.OperationalInsights.Models;
using Azure.ResourceManager.Resources;
using Moq;
using NUnit.Framework;

namespace Azure.ResourceManager.OperationalInsights.Tests
{
    public class OperationStatusCompatibilityTests
    {
        private const string SubscriptionId = "11111111-1111-1111-1111-111111111111";

        [TestCase(false, "test-operation", "test-operation")]
        [TestCase(true, "test-operation", "test-operation")]
        [TestCase(false, "test/operation", "test%2Foperation")]
        [TestCase(true, "test/operation", "test%2Foperation")]
        public async Task UsesOriginalSubscriptionLocationRoute(bool isAsync, string operationId, string encodedOperationId)
        {
            var transport = new MockTransport(new MockResponse(200).SetContent("{\"status\":\"Succeeded\"}"));
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            Response<OperationalInsightsOperationStatus> response = isAsync
                ? await subscription.GetAsync(AzureLocation.EastUS, operationId, CancellationToken.None)
                : subscription.Get(AzureLocation.EastUS, operationId, CancellationToken.None);

            Assert.That(response.Value.Status, Is.EqualTo("Succeeded"));
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.SingleRequest.Uri.ToString(), Is.EqualTo($"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.OperationalInsights/locations/eastus/operationStatuses/{encodedOperationId}?api-version=2026-03-01"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RejectsNullStatusBody(bool isAsync)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport(new MockResponse(200).SetContent("null")) });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            if (isAsync)
                Assert.ThrowsAsync<RequestFailedException>(async () => await subscription.GetAsync(AzureLocation.EastUS, "operation"));
            else
                Assert.Throws<RequestFailedException>(() => subscription.Get(AzureLocation.EastUS, "operation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PropagatesServiceErrors(bool isAsync)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport(new MockResponse(404)) });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            if (isAsync)
                Assert.ThrowsAsync<RequestFailedException>(async () => await subscription.GetAsync(AzureLocation.EastUS, "operation"));
            else
                Assert.Throws<RequestFailedException>(() => subscription.Get(AzureLocation.EastUS, "operation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ExtensionForwardsToMockableOverride(bool isAsync)
        {
            using var source = new CancellationTokenSource();
            var mockable = new Mock<MockableOperationalInsightsSubscriptionResource>();
            var subscription = new Mock<SubscriptionResource>();
            subscription.Setup(resource => resource.GetCachedClient(It.IsAny<Func<ArmClient, MockableOperationalInsightsSubscriptionResource>>())).Returns(mockable.Object);
            if (isAsync)
            {
                mockable.Setup(resource => resource.GetAsync(AzureLocation.EastUS, "operation", source.Token)).ReturnsAsync((Response<OperationalInsightsOperationStatus>)null);
                await subscription.Object.GetAsync(AzureLocation.EastUS, "operation", source.Token);
                mockable.Verify(resource => resource.GetAsync(AzureLocation.EastUS, "operation", source.Token), Times.Once);
            }
            else
            {
                subscription.Object.Get(AzureLocation.EastUS, "operation", source.Token);
                mockable.Verify(resource => resource.Get(AzureLocation.EastUS, "operation", source.Token), Times.Once);
            }
        }

        [Test]
        public void RetainsVirtualMockingMembersAndValidation()
        {
            Assert.That(typeof(MockableOperationalInsightsSubscriptionResource).GetMethod(nameof(MockableOperationalInsightsSubscriptionResource.Get), new[] { typeof(AzureLocation), typeof(string), typeof(CancellationToken) }).IsVirtual, Is.True);
            Assert.That(typeof(MockableOperationalInsightsSubscriptionResource).GetMethod(nameof(MockableOperationalInsightsSubscriptionResource.GetAsync), new[] { typeof(AzureLocation), typeof(string), typeof(CancellationToken) }).IsVirtual, Is.True);
            Assert.Throws<ArgumentNullException>(() => ((SubscriptionResource)null).Get(AzureLocation.EastUS, "operation"));
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport() });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            Assert.Throws<ArgumentNullException>(() => subscription.Get(AzureLocation.EastUS, null));
            Assert.Throws<ArgumentException>(() => subscription.Get(AzureLocation.EastUS, string.Empty));
            Assert.ThrowsAsync<ArgumentNullException>(async () => await subscription.GetAsync(AzureLocation.EastUS, null));
            Assert.ThrowsAsync<ArgumentException>(async () => await subscription.GetAsync(AzureLocation.EastUS, string.Empty));
        }
    }
}

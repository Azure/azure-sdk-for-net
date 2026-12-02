// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.RedisEnterprise.Mocking;
using Azure.ResourceManager.RedisEnterprise.Models;
using Azure.ResourceManager.Resources;
using Moq;
using NUnit.Framework;

namespace Azure.ResourceManager.RedisEnterprise.Tests
{
    public class OperationsStatusCompatibilityTests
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
            Response<RedisEnterpriseOperationStatus> response = isAsync
                ? await subscription.GetRedisEnterpriseOperationsStatusAsync(AzureLocation.EastUS, operationId, CancellationToken.None)
                : subscription.GetRedisEnterpriseOperationsStatus(AzureLocation.EastUS, operationId, CancellationToken.None);

            Assert.That(response.Value.Status, Is.EqualTo("Succeeded"));
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.SingleRequest.Uri.ToString(), Is.EqualTo($"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.Cache/locations/eastus/operationsStatus/{encodedOperationId}?api-version=2026-10-01-preview"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RejectsNullStatusBody(bool isAsync)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport(new MockResponse(200).SetContent("null")) });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            if (isAsync)
                Assert.ThrowsAsync<RequestFailedException>(async () => await subscription.GetRedisEnterpriseOperationsStatusAsync(AzureLocation.EastUS, "operation"));
            else
                Assert.Throws<RequestFailedException>(() => subscription.GetRedisEnterpriseOperationsStatus(AzureLocation.EastUS, "operation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PropagatesServiceErrors(bool isAsync)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport(new MockResponse(404)) });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            if (isAsync)
                Assert.ThrowsAsync<RequestFailedException>(async () => await subscription.GetRedisEnterpriseOperationsStatusAsync(AzureLocation.EastUS, "operation"));
            else
                Assert.Throws<RequestFailedException>(() => subscription.GetRedisEnterpriseOperationsStatus(AzureLocation.EastUS, "operation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ExtensionForwardsToMockableOverride(bool isAsync)
        {
            using var source = new CancellationTokenSource();
            var mockable = new Mock<MockableRedisEnterpriseSubscriptionResource>();
            var subscription = new Mock<SubscriptionResource>();
            subscription.Setup(resource => resource.GetCachedClient(It.IsAny<Func<ArmClient, MockableRedisEnterpriseSubscriptionResource>>())).Returns(mockable.Object);
            if (isAsync)
            {
                mockable.Setup(resource => resource.GetRedisEnterpriseOperationsStatusAsync(AzureLocation.EastUS, "operation", source.Token)).ReturnsAsync((Response<RedisEnterpriseOperationStatus>)null);
                await subscription.Object.GetRedisEnterpriseOperationsStatusAsync(AzureLocation.EastUS, "operation", source.Token);
                mockable.Verify(resource => resource.GetRedisEnterpriseOperationsStatusAsync(AzureLocation.EastUS, "operation", source.Token), Times.Once);
            }
            else
            {
                subscription.Object.GetRedisEnterpriseOperationsStatus(AzureLocation.EastUS, "operation", source.Token);
                mockable.Verify(resource => resource.GetRedisEnterpriseOperationsStatus(AzureLocation.EastUS, "operation", source.Token), Times.Once);
            }
        }

        [Test]
        public void RetainsVirtualMockingMembersAndValidation()
        {
            Assert.That(typeof(MockableRedisEnterpriseSubscriptionResource).GetMethod(nameof(MockableRedisEnterpriseSubscriptionResource.GetRedisEnterpriseOperationsStatus)).IsVirtual, Is.True);
            Assert.That(typeof(MockableRedisEnterpriseSubscriptionResource).GetMethod(nameof(MockableRedisEnterpriseSubscriptionResource.GetRedisEnterpriseOperationsStatusAsync)).IsVirtual, Is.True);
            Assert.Throws<ArgumentNullException>(() => ((SubscriptionResource)null).GetRedisEnterpriseOperationsStatus(AzureLocation.EastUS, "operation"));
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport() });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            Assert.Throws<ArgumentNullException>(() => subscription.GetRedisEnterpriseOperationsStatus(AzureLocation.EastUS, null));
            Assert.Throws<ArgumentException>(() => subscription.GetRedisEnterpriseOperationsStatus(AzureLocation.EastUS, string.Empty));
            Assert.ThrowsAsync<ArgumentNullException>(async () => await subscription.GetRedisEnterpriseOperationsStatusAsync(AzureLocation.EastUS, null));
            Assert.ThrowsAsync<ArgumentException>(async () => await subscription.GetRedisEnterpriseOperationsStatusAsync(AzureLocation.EastUS, string.Empty));
        }
    }
}

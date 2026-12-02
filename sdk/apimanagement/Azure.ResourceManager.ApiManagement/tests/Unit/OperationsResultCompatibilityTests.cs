// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.ApiManagement.Mocking;
using Azure.ResourceManager.Resources;
using Moq;
using NUnit.Framework;

namespace Azure.ResourceManager.ApiManagement.Tests.Unit
{
    public class OperationsResultCompatibilityTests
    {
        private const string SubscriptionId = "11111111-1111-1111-1111-111111111111";

        [TestCase(false, "test-operation", "test-operation")]
        [TestCase(true, "test-operation", "test-operation")]
        [TestCase(false, "test/operation", "test%2Foperation")]
        [TestCase(true, "test/operation", "test%2Foperation")]
        public async Task UsesOriginalSubscriptionLocationRoute(bool isAsync, string operationId, string encodedOperationId)
        {
            var transport = new MockTransport(new MockResponse(200));
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            Response response = isAsync
                ? await subscription.GetOperationsResultAsync(AzureLocation.EastUS, operationId, CancellationToken.None)
                : subscription.GetOperationsResult(AzureLocation.EastUS, operationId, CancellationToken.None);

            Assert.That(response.Status, Is.EqualTo(200));
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.SingleRequest.Uri.ToString(), Is.EqualTo($"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.ApiManagement/locations/eastus/operationResults/{encodedOperationId}?api-version=2025-09-01-preview"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PropagatesServiceErrors(bool isAsync)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport(new MockResponse(404)) });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            if (isAsync)
                Assert.ThrowsAsync<RequestFailedException>(async () => await subscription.GetOperationsResultAsync(AzureLocation.EastUS, "operation"));
            else
                Assert.Throws<RequestFailedException>(() => subscription.GetOperationsResult(AzureLocation.EastUS, "operation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ExtensionForwardsToMockableOverride(bool isAsync)
        {
            using var source = new CancellationTokenSource();
            var mockable = new Mock<MockableApiManagementSubscriptionResource>();
            var subscription = new Mock<SubscriptionResource>();
            subscription.Setup(resource => resource.GetCachedClient(It.IsAny<Func<ArmClient, MockableApiManagementSubscriptionResource>>())).Returns(mockable.Object);
            if (isAsync)
            {
                mockable.Setup(resource => resource.GetOperationsResultAsync(AzureLocation.EastUS, "operation", source.Token)).ReturnsAsync((Response)null);
                await subscription.Object.GetOperationsResultAsync(AzureLocation.EastUS, "operation", source.Token);
                mockable.Verify(resource => resource.GetOperationsResultAsync(AzureLocation.EastUS, "operation", source.Token), Times.Once);
            }
            else
            {
                subscription.Object.GetOperationsResult(AzureLocation.EastUS, "operation", source.Token);
                mockable.Verify(resource => resource.GetOperationsResult(AzureLocation.EastUS, "operation", source.Token), Times.Once);
            }
        }

        [Test]
        public void RetainsVirtualMockingMembersAndValidation()
        {
            Assert.That(typeof(MockableApiManagementSubscriptionResource).GetMethod(nameof(MockableApiManagementSubscriptionResource.GetOperationsResult)).IsVirtual, Is.True);
            Assert.That(typeof(MockableApiManagementSubscriptionResource).GetMethod(nameof(MockableApiManagementSubscriptionResource.GetOperationsResultAsync)).IsVirtual, Is.True);
            Assert.Throws<ArgumentNullException>(() => ((SubscriptionResource)null).GetOperationsResult(AzureLocation.EastUS, "operation"));
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport() });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            Assert.Throws<ArgumentNullException>(() => subscription.GetOperationsResult(AzureLocation.EastUS, null));
            Assert.Throws<ArgumentException>(() => subscription.GetOperationsResult(AzureLocation.EastUS, string.Empty));
            Assert.ThrowsAsync<ArgumentNullException>(async () => await subscription.GetOperationsResultAsync(AzureLocation.EastUS, null));
            Assert.ThrowsAsync<ArgumentException>(async () => await subscription.GetOperationsResultAsync(AzureLocation.EastUS, string.Empty));
        }
    }
}

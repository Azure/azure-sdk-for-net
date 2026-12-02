// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.DevCenter.Mocking;
using Azure.ResourceManager.DevCenter.Models;
using Azure.ResourceManager.Resources;
using Moq;
using NUnit.Framework;

namespace Azure.ResourceManager.DevCenter.Tests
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
            var transport = new MockTransport(new MockResponse(200).SetContent($"{{\"status\":\"Succeeded\",\"properties\":{{\"result\":\"ok\"}},\"resourceId\":\"/subscriptions/{SubscriptionId}/resourceGroups/rg/providers/Microsoft.DevCenter/projects/project\"}}"));
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            Response<DevCenterOperationStatus> response = isAsync
                ? await subscription.GetDevCenterOperationStatusAsync(AzureLocation.EastUS, operationId, CancellationToken.None)
                : subscription.GetDevCenterOperationStatus(AzureLocation.EastUS, operationId, CancellationToken.None);

            Assert.That(response.Value.Status, Is.EqualTo("Succeeded"));
            Assert.That(response.Value.Properties.ToString(), Does.Contain("\"result\":\"ok\""));
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.SingleRequest.Uri.ToString(), Is.EqualTo($"https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.DevCenter/locations/eastus/operationStatuses/{encodedOperationId}?api-version=2026-01-01-preview"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RejectsNullStatusBody(bool isAsync)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport(new MockResponse(200).SetContent("null")) });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            if (isAsync)
                Assert.ThrowsAsync<RequestFailedException>(async () => await subscription.GetDevCenterOperationStatusAsync(AzureLocation.EastUS, "operation"));
            else
                Assert.Throws<RequestFailedException>(() => subscription.GetDevCenterOperationStatus(AzureLocation.EastUS, "operation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PropagatesServiceErrors(bool isAsync)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport(new MockResponse(404)) });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            if (isAsync)
                Assert.ThrowsAsync<RequestFailedException>(async () => await subscription.GetDevCenterOperationStatusAsync(AzureLocation.EastUS, "operation"));
            else
                Assert.Throws<RequestFailedException>(() => subscription.GetDevCenterOperationStatus(AzureLocation.EastUS, "operation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ExtensionForwardsToMockableOverride(bool isAsync)
        {
            using var source = new CancellationTokenSource();
            var mockable = new Mock<MockableDevCenterSubscriptionResource>();
            var subscription = new Mock<SubscriptionResource>();
            subscription.Setup(resource => resource.GetCachedClient(It.IsAny<Func<ArmClient, MockableDevCenterSubscriptionResource>>())).Returns(mockable.Object);
            if (isAsync)
            {
                mockable.Setup(resource => resource.GetDevCenterOperationStatusAsync(AzureLocation.EastUS, "operation", source.Token)).ReturnsAsync((Response<DevCenterOperationStatus>)null);
                await subscription.Object.GetDevCenterOperationStatusAsync(AzureLocation.EastUS, "operation", source.Token);
                mockable.Verify(resource => resource.GetDevCenterOperationStatusAsync(AzureLocation.EastUS, "operation", source.Token), Times.Once);
            }
            else
            {
                subscription.Object.GetDevCenterOperationStatus(AzureLocation.EastUS, "operation", source.Token);
                mockable.Verify(resource => resource.GetDevCenterOperationStatus(AzureLocation.EastUS, "operation", source.Token), Times.Once);
            }
        }

        [Test]
        public void RetainsVirtualMockingMembersAndValidation()
        {
            Assert.That(typeof(MockableDevCenterSubscriptionResource).GetMethod(nameof(MockableDevCenterSubscriptionResource.GetDevCenterOperationStatus)).IsVirtual, Is.True);
            Assert.That(typeof(MockableDevCenterSubscriptionResource).GetMethod(nameof(MockableDevCenterSubscriptionResource.GetDevCenterOperationStatusAsync)).IsVirtual, Is.True);
            Assert.Throws<ArgumentNullException>(() => ((SubscriptionResource)null).GetDevCenterOperationStatus(AzureLocation.EastUS, "operation"));
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = new MockTransport() });
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            Assert.Throws<ArgumentNullException>(() => subscription.GetDevCenterOperationStatus(AzureLocation.EastUS, null));
            Assert.Throws<ArgumentException>(() => subscription.GetDevCenterOperationStatus(AzureLocation.EastUS, string.Empty));
            Assert.ThrowsAsync<ArgumentNullException>(async () => await subscription.GetDevCenterOperationStatusAsync(AzureLocation.EastUS, null));
            Assert.ThrowsAsync<ArgumentException>(async () => await subscription.GetDevCenterOperationStatusAsync(AzureLocation.EastUS, string.Empty));
        }
    }
}

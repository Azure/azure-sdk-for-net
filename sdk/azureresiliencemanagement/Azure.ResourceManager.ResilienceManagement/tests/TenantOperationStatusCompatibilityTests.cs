// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.ResilienceManagement.Mocking;
using Azure.ResourceManager.Resources;
using Moq;
using NUnit.Framework;

namespace Azure.ResourceManager.ResilienceManagement.Tests
{
    public class TenantOperationStatusCompatibilityTests
    {
        [TestCase(false, "test-operation", "test-operation")]
        [TestCase(true, "test-operation", "test-operation")]
        [TestCase(false, "test/operation", "test%2Foperation")]
        [TestCase(true, "test/operation", "test%2Foperation")]
        public async Task UsesOriginalTenantLocationRoute(bool isAsync, string operationId, string encodedOperationId)
        {
            var transport = new MockTransport(new MockResponse(200).SetContent("{\"status\":\"Succeeded\"}"));
            var client = new ArmClient(new MockCredential(), defaultSubscriptionId: null, new ArmClientOptions { Transport = transport });
            var tenant = new MockableResilienceManagementTenantResource(client, ResourceIdentifier.Root);
            Response<OperationStatusResult> response = isAsync
                ? await tenant.GetAsync("eastus", operationId, CancellationToken.None)
                : tenant.Get("eastus", operationId, CancellationToken.None);

            Assert.That(response.Value.Status, Is.EqualTo("Succeeded"));
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.SingleRequest.Uri.ToString(), Is.EqualTo($"https://management.azure.com/providers/Microsoft.AzureResilienceManagement/locations/eastus/operationStatuses/{encodedOperationId}?api-version=2026-10-01"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RejectsNullStatusBody(bool isAsync)
        {
            var client = new ArmClient(new MockCredential(), defaultSubscriptionId: null, new ArmClientOptions { Transport = new MockTransport(new MockResponse(200).SetContent("null")) });
            var tenant = new MockableResilienceManagementTenantResource(client, ResourceIdentifier.Root);
            if (isAsync)
                Assert.ThrowsAsync<RequestFailedException>(async () => await tenant.GetAsync("eastus", "operation"));
            else
                Assert.Throws<RequestFailedException>(() => tenant.Get("eastus", "operation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PropagatesServiceErrors(bool isAsync)
        {
            var client = new ArmClient(new MockCredential(), defaultSubscriptionId: null, new ArmClientOptions { Transport = new MockTransport(new MockResponse(404)) });
            var tenant = new MockableResilienceManagementTenantResource(client, ResourceIdentifier.Root);
            if (isAsync)
                Assert.ThrowsAsync<RequestFailedException>(async () => await tenant.GetAsync("eastus", "operation"));
            else
                Assert.Throws<RequestFailedException>(() => tenant.Get("eastus", "operation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ExtensionForwardsToMockableOverride(bool isAsync)
        {
            using var source = new CancellationTokenSource();
            var mockable = new Mock<MockableResilienceManagementTenantResource>();
            var tenant = new Mock<TenantResource>();
            tenant.Setup(resource => resource.GetCachedClient(It.IsAny<Func<ArmClient, MockableResilienceManagementTenantResource>>())).Returns(mockable.Object);
            if (isAsync)
            {
                mockable.Setup(resource => resource.GetAsync("eastus", "operation", source.Token)).ReturnsAsync((Response<OperationStatusResult>)null);
                await tenant.Object.GetAsync("eastus", "operation", source.Token);
                mockable.Verify(resource => resource.GetAsync("eastus", "operation", source.Token), Times.Once);
            }
            else
            {
                tenant.Object.Get("eastus", "operation", source.Token);
                mockable.Verify(resource => resource.Get("eastus", "operation", source.Token), Times.Once);
            }
        }

        [Test]
        public void RetainsMockingContractAndValidation()
        {
            var type = typeof(MockableResilienceManagementTenantResource);
            Assert.That(type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, Type.EmptyTypes, null).IsFamily, Is.True);
            Assert.That(type.GetMethod(nameof(MockableResilienceManagementTenantResource.Get)).IsVirtual, Is.True);
            Assert.That(type.GetMethod(nameof(MockableResilienceManagementTenantResource.GetAsync)).IsVirtual, Is.True);
            Assert.Throws<ArgumentNullException>(() => ((TenantResource)null).Get("eastus", "operation"));
            var client = new ArmClient(new MockCredential(), defaultSubscriptionId: null, new ArmClientOptions { Transport = new MockTransport() });
            var tenant = new MockableResilienceManagementTenantResource(client, ResourceIdentifier.Root);
            Assert.Throws<ArgumentNullException>(() => tenant.Get(null, "operation"));
            Assert.Throws<ArgumentException>(() => tenant.Get(string.Empty, "operation"));
            Assert.Throws<ArgumentNullException>(() => tenant.Get("eastus", null));
            Assert.Throws<ArgumentException>(() => tenant.Get("eastus", string.Empty));
            Assert.ThrowsAsync<ArgumentNullException>(async () => await tenant.GetAsync("eastus", null));
            Assert.ThrowsAsync<ArgumentException>(async () => await tenant.GetAsync("eastus", string.Empty));
        }
    }
}

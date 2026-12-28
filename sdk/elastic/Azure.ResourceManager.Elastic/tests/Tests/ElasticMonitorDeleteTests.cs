// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager;
using NUnit.Framework;

namespace Azure.ResourceManager.Elastic.Tests
{
    public class ElasticMonitorDeleteTests
    {
        private static readonly ResourceIdentifier MonitorId = ElasticMonitorResource.CreateResourceIdentifier(
            "00000000-0000-0000-0000-000000000000",
            "test-rg",
            "test-monitor");

        private static ElasticMonitorResource CreateMonitorResource(MockTransport transport)
        {
            var options = new ArmClientOptions
            {
                Transport = transport
            };
            var armClient = new ArmClient(new MockCredential(), MonitorId.SubscriptionId, options);
            return armClient.GetElasticMonitorResource(MonitorId);
        }

        [Test]
        public async Task DeleteAsync_WithIsSoftDeleteTrue_SendsSoftDeleteQueryParameter()
        {
            var transport = new MockTransport(new MockResponse(204));
            var monitor = CreateMonitorResource(transport);

            await monitor.DeleteAsync(WaitUntil.Completed, isSoftDelete: true);

            Assert.AreEqual(1, transport.Requests.Count);
            var request = transport.Requests[0];
            Assert.AreEqual(RequestMethod.Delete, request.Method);
            StringAssert.Contains("api-version=2026-03-15-preview", request.Uri.Query);
            StringAssert.Contains("softDelete=true", request.Uri.Query);
        }

        [Test]
        public void Delete_WithIsSoftDeleteFalse_SendsSoftDeleteFalseQueryParameter()
        {
            var transport = new MockTransport(new MockResponse(204));
            var monitor = CreateMonitorResource(transport);

            monitor.Delete(WaitUntil.Completed, isSoftDelete: false);

            Assert.AreEqual(1, transport.Requests.Count);
            var request = transport.Requests[0];
            Assert.AreEqual(RequestMethod.Delete, request.Method);
            StringAssert.Contains("api-version=2026-03-15-preview", request.Uri.Query);
            StringAssert.Contains("softDelete=false", request.Uri.Query);
        }

        [Test]
        public async Task DeleteAsync_WithoutIsSoftDelete_OmitsSoftDeleteQueryParameter()
        {
            var transport = new MockTransport(new MockResponse(204));
            var monitor = CreateMonitorResource(transport);

            await monitor.DeleteAsync(WaitUntil.Completed);

            Assert.AreEqual(1, transport.Requests.Count);
            var request = transport.Requests[0];
            Assert.AreEqual(RequestMethod.Delete, request.Method);
            StringAssert.Contains("api-version=2026-03-15-preview", request.Uri.Query);
            StringAssert.DoesNotContain("softDelete", request.Uri.Query);
        }

        [Test]
        public async Task Delete_BackCompatOverloads_ForwardWithNoSoftDeleteQueryParameter()
        {
            var transport = new MockTransport(
                new MockResponse(204),
                new MockResponse(204),
                new MockResponse(204));
            var monitor = CreateMonitorResource(transport);

            await monitor.DeleteAsync(WaitUntil.Completed, CancellationToken.None);
            await monitor.DeleteAsync(WaitUntil.Completed, cancellationToken: CancellationToken.None);
            monitor.Delete(WaitUntil.Completed, CancellationToken.None);

            Assert.AreEqual(3, transport.Requests.Count);
            foreach (var request in transport.Requests)
            {
                Assert.AreEqual(RequestMethod.Delete, request.Method);
                StringAssert.Contains("api-version=2026-03-15-preview", request.Uri.Query);
                StringAssert.DoesNotContain("softDelete", request.Uri.Query);
            }
        }
    }
}

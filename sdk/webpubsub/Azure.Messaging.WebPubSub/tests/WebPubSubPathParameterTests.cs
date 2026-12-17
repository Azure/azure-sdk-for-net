// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading.Tasks;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Messaging.WebPubSub.Tests
{
    public class WebPubSubPathParameterTests
    {
        [TestCase(".")]
        [TestCase("..")]
        public void RejectsDotSegments(string value)
        {
            var transport = new MockTransport(_ => throw new AssertionException("A request was sent."));
            var options = new WebPubSubServiceClientOptions { Transport = transport };
            var client = new WebPubSubServiceClient(new Uri("https://example.test"), "hub", new AzureKeyCredential("test-key"), options);

            Assert.Throws<ArgumentException>(() => client.SendToUser(value, "message"));
            Assert.Throws<ArgumentException>(() => client.CloseUserConnections(value));
            Assert.Throws<ArgumentException>(() => client.AddUserToGroup(value, "group"));
            Assert.Throws<ArgumentException>(() => client.RemoveUserFromGroup(value, "group"));
            Assert.Throws<ArgumentException>(() => client.AddUserToGroup("user", value));
            Assert.Throws<ArgumentException>(() => client.CloseConnection(value));
            Assert.Throws<ArgumentException>(() => client.SendToGroup(value, "message"));

            Assert.Throws<ArgumentException>(() => new WebPubSubServiceClient(new Uri("https://example.test"), value, new AzureKeyCredential("test-key"), options));
        }

        [TestCase(".")]
        [TestCase("..")]
        public void RejectsDotSegmentsAsyncBeforeProxyRewrite(string value)
        {
            var transport = new MockTransport(_ => throw new AssertionException("A request was sent."));
            var options = new WebPubSubServiceClientOptions
            {
                Transport = transport,
                ReverseProxyEndpoint = new Uri("https://proxy.test")
            };
            var client = new WebPubSubServiceClient(new Uri("https://example.test"), "hub", new MockCredential(), options);

            Assert.ThrowsAsync<ArgumentException>(async () => await client.SendToUserAsync(value, "message"));
            Assert.ThrowsAsync<ArgumentException>(async () => await client.CloseUserConnectionsAsync(value));
            Assert.ThrowsAsync<ArgumentException>(async () => await client.AddUserToGroupAsync(value, "group"));
        }

        [TestCase("alice.smith")]
        [TestCase("a..b")]
        [TestCase("...")]
        [TestCase("%2e%2e")]
        public async Task PreservesOrdinaryIds(string value)
        {
            var transport = new MockTransport(new MockResponse(202));
            var options = new WebPubSubServiceClientOptions { Transport = transport };
            var client = new WebPubSubServiceClient(new Uri("https://example.test"), "hub", new AzureKeyCredential("test-key"), options);

            await client.SendToUserAsync(value, "message");

            Assert.AreEqual("/api/hubs/hub/users/" + Uri.EscapeDataString(value) + "/:send", transport.SingleRequest.Uri.ToUri().AbsolutePath);
        }
    }
}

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

            Assert.AreEqual("userId", Assert.Throws<ArgumentException>(() => client.SendToUser(value, "message")).ParamName);
            Assert.AreEqual("userId", Assert.Throws<ArgumentException>(() => client.CloseUserConnections(value)).ParamName);
            Assert.AreEqual("group", Assert.Throws<ArgumentException>(() => client.AddUserToGroup(value, "user")).ParamName);
            Assert.AreEqual("userId", Assert.Throws<ArgumentException>(() => client.AddUserToGroup("group", value)).ParamName);
            Assert.AreEqual("group", Assert.Throws<ArgumentException>(() => client.RemoveUserFromGroup(value, "user")).ParamName);
            Assert.AreEqual("connectionId", Assert.Throws<ArgumentException>(() => client.CloseConnection(value)).ParamName);
            Assert.AreEqual("group", Assert.Throws<ArgumentException>(() => client.SendToGroup(value, "message")).ParamName);
            Assert.AreEqual("connectionId", Assert.Throws<ArgumentException>(() => client.AddConnectionToGroup("group", value)).ParamName);
            Assert.AreEqual("group", Assert.Throws<ArgumentException>(() => client.AddConnectionToGroup(value, "connection")).ParamName);
            Assert.AreEqual("connectionId", Assert.Throws<ArgumentException>(() =>
                client.GrantPermission(WebPubSubPermission.SendToGroup, value, "group")).ParamName);

            var error = Assert.Throws<ArgumentException>(() =>
                new WebPubSubServiceClient(new Uri("https://example.test"), value, new AzureKeyCredential("test-key"), options));
            Assert.AreEqual("hub", error.ParamName);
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

            Assert.AreEqual("userId", Assert.ThrowsAsync<ArgumentException>(() => client.SendToUserAsync(value, "message")).ParamName);
            Assert.AreEqual("userId", Assert.ThrowsAsync<ArgumentException>(() => client.CloseUserConnectionsAsync(value)).ParamName);
            Assert.AreEqual("group", Assert.ThrowsAsync<ArgumentException>(() => client.AddUserToGroupAsync(value, "user")).ParamName);
            Assert.AreEqual("userId", Assert.ThrowsAsync<ArgumentException>(() => client.AddUserToGroupAsync("group", value)).ParamName);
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

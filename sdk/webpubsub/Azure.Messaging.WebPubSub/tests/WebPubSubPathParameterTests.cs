// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Linq;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Messaging.WebPubSub.Tests
{
    public class WebPubSubPathParameterTests
    {
        private sealed class NoRequestTransport : MockTransport
        {
            public override Request CreateRequest() => throw new AssertionException("A request was created.");
        }

        [TestCase(null, typeof(ArgumentNullException))]
        [TestCase("", typeof(ArgumentException))]
        public void RejectsMissingHub(string hub, Type exceptionType)
        {
            var error = (ArgumentException)Assert.Throws(exceptionType, () =>
                new WebPubSubServiceClient(new Uri("https://example.test"), hub, new AzureKeyCredential("test-key")));
            Assert.AreEqual("hub", error.ParamName);
        }

        [TestCase(null, typeof(ArgumentNullException))]
        [TestCase("", typeof(ArgumentException))]
        public void RejectsMissingPathParametersBeforeCreatingRequest(string value, Type exceptionType)
        {
            var options = new WebPubSubServiceClientOptions { Transport = new NoRequestTransport() };
            var client = new WebPubSubServiceClient(new Uri("https://example.test"), "hub", new AzureKeyCredential("test-key"), options);

            void Check(string name, TestDelegate sync, AsyncTestDelegate asyncCall)
            {
                Assert.AreEqual(name, ((ArgumentException)Assert.Throws(exceptionType, sync)).ParamName);
                Assert.AreEqual(name, ((ArgumentException)Assert.ThrowsAsync(exceptionType, asyncCall)).ParamName);
            }

            Check("group", () => client.AddUserToGroup(value, "user"), () => client.AddUserToGroupAsync(value, "user"));
            Check("userId", () => client.AddUserToGroup("group", value), () => client.AddUserToGroupAsync("group", value));
            Check("group", () => client.RemoveUserFromGroup(value, "user"), () => client.RemoveUserFromGroupAsync(value, "user"));
            Check("userId", () => client.RemoveUserFromGroup("group", value), () => client.RemoveUserFromGroupAsync("group", value));
            Check("group", () => client.SendToGroup(value, "message"), () => client.SendToGroupAsync(value, "message"));
            Check("userId", () => client.SendToUser(value, "message"), () => client.SendToUserAsync(value, "message"));
            Check("group",
                () => client.SendToGroup(value, RequestContent.Create("message"), ContentType.TextPlain, null, (RequestContext)null),
                () => client.SendToGroupAsync(value, RequestContent.Create("message"), ContentType.TextPlain, null, (RequestContext)null));
            Check("userId",
                () => client.SendToUser(value, RequestContent.Create("message"), ContentType.TextPlain, (RequestContext)null),
                () => client.SendToUserAsync(value, RequestContent.Create("message"), ContentType.TextPlain, (RequestContext)null));
        }

        [TestCase("")]
        [TestCase(".")]
        [TestCase("..")]
        public void RejectsInvalidGroupBeforeReturningPageable(string group)
        {
            var options = new WebPubSubServiceClientOptions { Transport = new NoRequestTransport() };
            var client = new WebPubSubServiceClient(new Uri("https://example.test"), "hub", new AzureKeyCredential("test-key"), options);

            Assert.AreEqual("group", Assert.Throws<ArgumentException>(() => client.ListConnectionsInGroup(group)).ParamName);
            Assert.AreEqual("group", Assert.Throws<ArgumentException>(() => client.ListConnectionsInGroupAsync(group)).ParamName);
        }

        [TestCase(".")]
        [TestCase("..")]
        public void RejectsDotSegments(string value)
        {
            var options = new WebPubSubServiceClientOptions { Transport = new NoRequestTransport() };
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
            var options = new WebPubSubServiceClientOptions
            {
                Transport = new NoRequestTransport(),
                ReverseProxyEndpoint = new Uri("https://proxy.test")
            };
            var client = new WebPubSubServiceClient(new Uri("https://example.test"), "hub", new MockCredential(), options);

            Assert.AreEqual("userId", Assert.ThrowsAsync<ArgumentException>(() => client.SendToUserAsync(value, "message")).ParamName);
            Assert.AreEqual("userId", Assert.ThrowsAsync<ArgumentException>(() => client.CloseUserConnectionsAsync(value)).ParamName);
            Assert.AreEqual("group", Assert.ThrowsAsync<ArgumentException>(() => client.AddUserToGroupAsync(value, "user")).ParamName);
            Assert.AreEqual("userId", Assert.ThrowsAsync<ArgumentException>(() => client.AddUserToGroupAsync("group", value)).ParamName);
        }

        [Test]
        public void AllowsDotValuesOutsidePathParameters()
        {
            var transport = new MockTransport(new MockResponse(200));
            var options = new WebPubSubServiceClientOptions { Transport = transport };
            var client = new WebPubSubServiceClient(new Uri("https://example.test"), "hub", new AzureKeyCredential("test-key"), options);

            client.GrantPermission(WebPubSubPermission.SendToGroup, "connection", "..");

            StringAssert.Contains("targetName=..", transport.SingleRequest.Uri.ToUri().Query);
        }

        [Test]
        public void ListConnectionsUsesTheServiceContinuationLink()
        {
            var transport = new MockTransport(
                new MockResponse(200).SetContent("{\"value\":[],\"nextLink\":\"https://example.test/pages/2?cursor=..\"}"),
                new MockResponse(200).SetContent("{\"value\":[]}"));
            var options = new WebPubSubServiceClientOptions { Transport = transport };
            var client = new WebPubSubServiceClient(new Uri("https://example.test/tenant/"), "hub", new AzureKeyCredential("test-key"), options);

            var pages = client.ListConnectionsInGroup("chat.v2").AsPages();
            Assert.IsEmpty(transport.Requests);
            Assert.AreEqual(2, pages.Count());
            Assert.AreEqual("/pages/2?cursor=..", transport.Requests[1].Uri.ToUri().PathAndQuery);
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

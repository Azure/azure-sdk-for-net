// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

using System;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Azure.WebJobs.Host.Executors;
using Microsoft.Azure.WebPubSub.Common;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;

namespace Microsoft.Azure.WebJobs.Extensions.WebPubSubForSocketIO.Tests
{
    public class SocketIOTriggerDispatcherTests
    {
        private static (string ConnectionId, string AccessKey, string Signature) TestKey = ("0f9c97a2f0bf4706afe87a14e0797b11", "7aab239577fd4f24bc919802fb629f5f", "sha256=7767effcb3946f3e1de039df4b986ef02c110b1469d02c0a06f41b3b727ab561");
        private const string TestHub = "testhub";
        private const string TestOrigin = "localhost";
        private const string TestNamespace = "/";
        private const string TestSocketId = "socketId";
        private const WebPubSubEventType TestType = WebPubSubEventType.System;
        private const string TestEvent = Constants.Events.ConnectedEvent;
        private static string TestConnectionString = $"Endpoint=http://{TestOrigin};Port=8080;AccessKey={TestKey.AccessKey};Version=1.0;";

        private static readonly WebPubSubValidationOptions TestValidationOption = new(new Config.SocketIOConnectionInfo(TestConnectionString));
        private static readonly string[] ValidSignature = new string[] { TestKey.Signature };

        [TestCase]
        public async Task TestProcessRequest_ValidRequest()
        {
            var dispatcher = SetupDispatcher(connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, TestType, TestEvent, TestKey.ConnectionId, ValidSignature, origin: new string[] { TestOrigin });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestCase("hub1", TestNamespace, TestType, TestEvent)]
        [TestCase(TestHub, "/ns1", TestType, TestEvent)]
        [TestCase(TestHub, TestNamespace, WebPubSubEventType.User, TestEvent)]
        [TestCase(TestHub, TestNamespace, TestType, "event2")]
        public async Task TestProcessRequest_RouteNotFound(string hub , string ns, WebPubSubEventType type, string ev)
        {
            var dispatcher = SetupDispatcher(connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(hub, ns, TestSocketId, type, ev, TestKey.ConnectionId, ValidSignature, origin: new string[] { TestOrigin });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [TestCase]
        public async Task TestProcessRequest_RouteNotFound_WrongNamespace()
        {
            var dispatcher = SetupDispatcher(connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, "/ns2", TestSocketId, TestType, TestEvent, TestKey.ConnectionId, ValidSignature, origin: new string[] { TestOrigin });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [TestCase("/Private", HttpStatusCode.OK)]
        [TestCase("/private", HttpStatusCode.NotFound)]
        public async Task TestProcessRequest_NamespaceIsCaseSensitive(string ns, HttpStatusCode expected)
        {
            var executor = new Mock<ITriggeredFunctionExecutor>();
            var dispatcher = SetupDispatcher(@namespace: "/Private", type: WebPubSubEventType.User, eventName: "editguard", connectionString: TestConnectionString, executor: executor);
            using var request = TestHelpers.CreateHttpRequestMessage(TestHub, ns, TestSocketId, WebPubSubEventType.User, "editguard", TestKey.ConnectionId, ValidSignature,
                origin: new[] { TestOrigin }, payload: Encoding.UTF8.GetBytes($"42{ns},[\"editguard\"]"));

            using var response = await dispatcher.ExecuteAsync(request);

            Assert.AreEqual(expected, response.StatusCode);
            executor.Verify(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()),
                expected == HttpStatusCode.OK ? Times.Once() : Times.Never());
        }

        [Test]
        public async Task TestProcessRequest_CaseDistinctNamespaces()
        {
            var upper = new Mock<ITriggeredFunctionExecutor>();
            var dispatcher = SetupDispatcher(@namespace: "/Private", connectionString: TestConnectionString, executor: upper);
            var lower = new Mock<ITriggeredFunctionExecutor>();
            lower.Setup(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new FunctionResult(true));
            var key = new SocketIOTriggerKey(TestHub, "/private", TestType, TestEvent);
            var listener = new WebPubSubForSocketIOListener(lower.Object, key, dispatcher, TestValidationOption);
            dispatcher.AddListener(key, listener);
            using var request = TestHelpers.CreateHttpRequestMessage(TestHub, "/private", TestSocketId, TestType, TestEvent, TestKey.ConnectionId, ValidSignature, origin: new[] { TestOrigin });

            using var response = await dispatcher.ExecuteAsync(request);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            lower.Verify(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()), Times.Once());
            upper.Verify(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()), Times.Never());
            Assert.Throws<ArgumentException>(() => dispatcher.AddListener(key, listener));
        }

        [TestCase]
        public async Task TestProcessRequest_SignatureInvalid()
        {
            var dispatcher = SetupDispatcher(connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, TestType, TestEvent, TestKey.ConnectionId, new string[] { "abc" }, origin: new string[] { TestOrigin });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [TestCase("a.b")]
        [TestCase("a/b")]
        [TestCase("a,b")]
        [TestCase("a b")]
        [TestCase("caf\u00e9")]
        public async Task TestProcessRequest_InvalidConnectionIdWithMatchingSignatureUnauthorized(string connectionId)
        {
            var executor = new Mock<ITriggeredFunctionExecutor>();
            var dispatcher = SetupDispatcher(connectionString: TestConnectionString, executor: executor);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, TestType, TestEvent, connectionId,
                new[] { ComputeSignature(TestKey.AccessKey, connectionId) }, origin: new[] { TestOrigin });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
            executor.Verify(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()), Times.Never());
        }

        [TestCase]
        public async Task TestProcessRequest_DuplicateConnectionIdHeaderBadRequest()
        {
            var dispatcher = SetupDispatcher(connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, TestType, TestEvent, TestKey.ConnectionId, ValidSignature, origin: new[] { TestOrigin });
            request.Headers.Add(Constants.Headers.CloudEvents.ConnectionId, "other");
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestCase(null, false)]
        [TestCase("", false)]
        [TestCase("a.b", false)]
        [TestCase("a,b", false)]
        [TestCase("_aZ-09", true)]
        public void TestIsValidSignature_ValidatesConnectionIdWhenValidationSkipped(string connectionId, bool valid)
        {
            var context = new WebPubSubConnectionContext(TestType, TestEvent, TestHub, connectionId);
            Assert.AreEqual(valid, context.IsValidSignature(null));
        }

        [TestCase]
        public async Task TestProcessRequest_ConnectionIdNullBadRequest()
        {
            var dispatcher = SetupDispatcher(connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, TestType, TestEvent, null, ValidSignature, origin: new string[] { TestOrigin });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestCase]
        public async Task TestProcessRequest_SocketIdNullBadRequest()
        {
            var dispatcher = SetupDispatcher(connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, null, TestType, TestEvent, TestKey.ConnectionId, ValidSignature, origin: new string[] { TestOrigin });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestCase]
        public async Task TestProcessRequest_DeleteMethodBadRequest()
        {
            var dispatcher = SetupDispatcher(connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, TestType, TestEvent, TestKey.ConnectionId, ValidSignature, httpMethod: "Delete", origin: new string[] { TestOrigin });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestCase]
        public async Task TestProcessRequest_NonPlainTextBadRequest()
        {
            var dispatcher = SetupDispatcher(type: WebPubSubEventType.User, eventName: "ev1", connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, WebPubSubEventType.User, "ev1", TestKey.ConnectionId, ValidSignature, Constants.ContentTypes.JsonContentType, origin: new string[] { TestOrigin }, payload: new byte[] {1});
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestCase("OPTIONS", "abc.com", new string[] { "abc.com" })]
        [TestCase("GET", "abc.com", new string[] { "abc.com" })]
        [TestCase("GET", "abc.com", new string[] { "ddd.com", "abc.com" })]
        public async Task TestProcessRequest_AbuseProtectionValidOK(string method, string allowHost, string[] requestHost)
        {
            ;
            var dispatcher = SetupDispatcher(connectionString: $"Endpoint=http://{allowHost};Port=8080;AccessKey=7aab239577fd4f24bc919802fb629f5f;Version=1.0;");
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, TestType, TestEvent, TestKey.ConnectionId, new string[] { TestKey.Signature }, httpMethod: method, origin: requestHost);
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestCase("OPTIONS", "abc.com")]
        [TestCase("GET", "abc.com")]
        public async Task TestProcessRequest_AbuseProtectionInvalidBadRequest(string method, string allowedHost)
        {
            var testhost = "def.com";
            var dispatcher = SetupDispatcher(connectionString: $"Endpoint=http://{allowedHost};Port=8080;AccessKey=7aab239577fd4f24bc919802fb629f5f;Version=1.0;");
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, TestType, TestEvent, TestKey.ConnectionId, new string[] { TestKey.Signature }, httpMethod: method, origin: new string[] { testhost });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestCase("sha256=something,sha256=7767effcb3946f3e1de039df4b986ef02c110b1469d02c0a06f41b3b727ab561")]
        [TestCase("sha256=something, sha256=7767effcb3946f3e1de039df4b986ef02c110b1469d02c0a06f41b3b727ab561")]
        [TestCase("sha256=7767effcb3946f3e1de039df4b986ef02c110b1469d02c0a06f41b3b727ab561, sha256=something")]
        [TestCase("sha256=7767effcb3946f3e1de039df4b986ef02c110b1469d02c0a06f41b3b727ab561,sha256=something")]
        public async Task TestProcessRequest_MultiSignaturesSuccess(string signatures)
        {
            var dispatcher = SetupDispatcher(connectionString: $"Endpoint=http://{TestOrigin};Port=8080;AccessKey=7aab239577fd4f24bc919802fb629f5f;Version=1.0;");
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, TestType, TestEvent, TestKey.ConnectionId, new string[] { signatures }, httpMethod: "GET", origin: new string[] { TestOrigin });
            var response = await dispatcher.ExecuteAsync(request);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestCase("application/xml", HttpStatusCode.BadRequest)]
        public async Task TestProcessRequest_MessageMediaTypes(string mediaType, HttpStatusCode expectedCode)
        {
            var dispatcher = SetupDispatcher(TestHub, TestNamespace, WebPubSubEventType.User, Constants.Events.MessageEvent, connectionString: TestConnectionString);
            var request = TestHelpers.CreateHttpRequestMessage(TestHub, TestNamespace, TestSocketId, WebPubSubEventType.User, Constants.Events.MessageEvent, TestKey.ConnectionId, ValidSignature, contentType: mediaType, payload: Encoding.UTF8.GetBytes("Hello"));
            var response = await dispatcher.ExecuteAsync(request).ConfigureAwait(false);
            Assert.AreEqual(expectedCode, response.StatusCode);
        }

        private static string ComputeSignature(string accessKey, string connectionId)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(accessKey));
            return "sha256=" + BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(connectionId))).Replace("-", "");
        }

        private static WebPubSubForSocketIOTriggerDispatcher SetupDispatcher(string hub = TestHub, string @namespace = "/", WebPubSubEventType type = TestType, string eventName = TestEvent, string connectionString = null, Mock<ITriggeredFunctionExecutor> executor = null)
        {
            var funcKey = new SocketIOTriggerKey(hub, @namespace, type, eventName);
            var wpsOptions = new SocketIOFunctionsOptions
            {
                ConnectionString = connectionString,
                DefaultConnectionInfo = new Config.SocketIOConnectionInfo(connectionString),
            };
            var dispatcher = new WebPubSubForSocketIOTriggerDispatcher(NullLogger.Instance, wpsOptions);
            executor ??= new Mock<ITriggeredFunctionExecutor>();
            executor.Setup(f => f.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(new FunctionResult(true)));
            var listener = new WebPubSubForSocketIOListener(executor.Object, funcKey, dispatcher, new WebPubSubValidationOptions(new Config.SocketIOConnectionInfo(connectionString)));

            dispatcher.AddListener(funcKey, listener);

            return dispatcher;
        }
    }
}

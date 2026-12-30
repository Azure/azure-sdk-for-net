// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.Azure.SignalR;
using Microsoft.Azure.SignalR.Serverless.Protocols;
using Microsoft.Azure.WebJobs.Extensions.SignalRService;
using Microsoft.Azure.WebJobs.Host.Executors;
using Microsoft.Extensions.Options;
using Moq;
using SignalRServiceExtension.Tests.Utils;
using Xunit;
using Constants = Microsoft.Azure.WebJobs.Extensions.SignalRService.Constants;
using ExecutionContext = Microsoft.Azure.WebJobs.Extensions.SignalRService.ExecutionContext;

namespace SignalRServiceExtension.Tests
{
    public class SignalRTriggerDispatcherTests
    {
        public static IEnumerable<object[]> AttributeData()
        {
            yield return new object[] { "connections", "connected", false };
            yield return new object[] { "connections", "disconnected", false };
            yield return new object[] { "connections", Guid.NewGuid().ToString(), true };
            yield return new object[] { "messages", Guid.NewGuid().ToString(), false };
            yield return new object[] { Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), true };
        }

        [Theory]
        [MemberData(nameof(AttributeData))]
        public async Task DispatcherMappingTest(string category, string @event, bool throwException)
        {
            var resolve = new TestRequestResolver();
            var dispatcher = new SignalRTriggerDispatcher(resolve);
            var key = (hub: Guid.NewGuid().ToString(), category, @event);
            var tcs = new TaskCompletionSource<ITriggeredFunctionExecutor>(TaskCreationOptions.RunContinuationsAsynchronously);
            var executorMoc = new Mock<ITriggeredFunctionExecutor>();
            executorMoc.Setup(f => f.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(new FunctionResult(true)));
            var executor = executorMoc.Object;
            if (throwException)
            {
                Assert.ThrowsAny<Exception>(() => dispatcher.Map(key, new ExecutionContext { Executor = executor, SignatureValidationOptions = null }));
                return;
            }

            dispatcher.Map(key, new ExecutionContext { Executor = executor, SignatureValidationOptions = null });
            var request = TestHelpers.CreateHttpRequestMessage(key.hub, key.category, key.@event, Guid.NewGuid().ToString());
            await dispatcher.ExecuteAsync(request);
            executorMoc.Verify(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()), Times.Once);

            // We can handle different word cases
            request = TestHelpers.CreateHttpRequestMessage(key.hub.ToUpper(), key.category.ToUpper(), key.@event.ToUpper(), Guid.NewGuid().ToString());
            await dispatcher.ExecuteAsync(request);
            executorMoc.Verify(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        }

        [Theory]
        [MemberData(nameof(AttributeData))]
        public async Task ResolverInfluenceTests(string category, string @event, bool throwException)
        {
            if (throwException)
            {
                return;
            }
            var resolver = new TestRequestResolver();
            var dispatcher = new SignalRTriggerDispatcher(resolver);
            var key = (hub: Guid.NewGuid().ToString(), category, @event);
            var tcs = new TaskCompletionSource<ITriggeredFunctionExecutor>(TaskCreationOptions.RunContinuationsAsynchronously);
            var executorMoc = new Mock<ITriggeredFunctionExecutor>();
            executorMoc.Setup(f => f.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(new FunctionResult(true)));
            var executor = executorMoc.Object;
            dispatcher.Map(key, new ExecutionContext { Executor = executor, SignatureValidationOptions = null });

            // Test content type
            resolver.ValidateContentTypeResult = false;
            var request = TestHelpers.CreateHttpRequestMessage(key.hub, key.category, key.@event, Guid.NewGuid().ToString());
            var res = await dispatcher.ExecuteAsync(request);
            Assert.Equal(HttpStatusCode.UnsupportedMediaType, res.StatusCode);
            resolver.ValidateContentTypeResult = true;

            // Test signature
            resolver.ValidateSignatureResult = false;
            request = TestHelpers.CreateHttpRequestMessage(key.hub, key.category, key.@event, Guid.NewGuid().ToString());
            res = await dispatcher.ExecuteAsync(request);
            Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
            resolver.ValidateSignatureResult = true;

            // Test GetInvocationContext
            resolver.GetInvocationContextResult = false;
            request = TestHelpers.CreateHttpRequestMessage(key.hub, key.category, key.@event, Guid.NewGuid().ToString());
            res = await dispatcher.ExecuteAsync(request);
            Assert.Equal(HttpStatusCode.InternalServerError, res.StatusCode);
            resolver.GetInvocationContextResult = true;
        }

        [Theory]
        [InlineData("Internal binding configuration.")]
        [InlineData("Internal binding configuration.\rSensitive details.")]
        [InlineData("Internal binding configuration.\nSensitive details.")]
        [InlineData("Internal binding configuration.\r\nSensitive details.")]
        public async Task DispatcherExecutionFailureReturnsGenericInternalServerError(string exceptionMessage)
        {
            var dispatcher = new SignalRTriggerDispatcher(new TestRequestResolver());
            var key = (hub: Guid.NewGuid().ToString(), category: "connections", @event: "connected");
            var executorMock = new Mock<ITriggeredFunctionExecutor>();
            executorMock.Setup(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException(exceptionMessage));
            dispatcher.Map(key, new ExecutionContext { Executor = executorMock.Object, SignatureValidationOptions = null });

            using var request = TestHelpers.CreateHttpRequestMessage(key.hub, key.category, key.@event, Guid.NewGuid().ToString());
            using var response = await dispatcher.ExecuteAsync(request);

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal("Internal Server Error", response.ReasonPhrase);
        }

        [Theory]
        [InlineData("claims=v01")]
        [InlineData("claims=v01; a=b;c=d")]
        [InlineData("claims=v02; claims=v01; claims=v01")]
        public async Task EncodedClaimsAreDecodedBeforeInvokingFunction(string encoding)
        {
            var dispatcher = new SignalRTriggerDispatcher(new SignalRRequestResolver());
            var executor = new Mock<ITriggeredFunctionExecutor>();
            InvocationContext invocationContext = null;
            executor.Setup(value => value.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .Callback<TriggeredFunctionData, CancellationToken>((data, _) => invocationContext = Assert.IsType<SignalRTriggerEvent>(data.TriggerValue).Context)
                .ReturnsAsync(new FunctionResult(true));
            dispatcher.Map(("hub", "connections", "connected"), new ExecutionContext
            {
                Executor = executor.Object,
                SignatureValidationOptions = Mock.Of<IOptionsMonitor<SignatureValidationOptions>>(options => options.CurrentValue.RequireSignatureValidation == false)
            });
            using var request = TestHelpers.CreateHttpRequestMessage("hub", "connections", "connected", "connection");
            request.Headers.Add("X-ASRS-Header-Encoding", encoding);
            request.Headers.Add(Constants.AsrsUserClaims, "label: red%2C%20role%3A%20admin, empty: , name: %E4%B8%AD%F0%9F%99%82%2B%252C");

            using var response = await dispatcher.ExecuteAsync(request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(invocationContext);
            Assert.Equal(3, invocationContext.Claims.Count);
            Assert.Equal("red, role: admin", invocationContext.Claims["label"]);
            Assert.Equal("中🙂+%2C", invocationContext.Claims["name"]);
            Assert.Equal("", invocationContext.Claims["empty"]);
        }

        [Fact]
        public async Task EncodingMarkerWithoutClaimsStillInvokesFunction()
        {
            var dispatcher = new SignalRTriggerDispatcher(new SignalRRequestResolver());
            var executor = new Mock<ITriggeredFunctionExecutor>();
            InvocationContext invocationContext = null;
            executor.Setup(value => value.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .Callback<TriggeredFunctionData, CancellationToken>((data, _) => invocationContext = Assert.IsType<SignalRTriggerEvent>(data.TriggerValue).Context)
                .ReturnsAsync(new FunctionResult(true));
            dispatcher.Map(("hub", "connections", "connected"), new ExecutionContext
            {
                Executor = executor.Object,
                SignatureValidationOptions = Mock.Of<IOptionsMonitor<SignatureValidationOptions>>(options => options.CurrentValue.RequireSignatureValidation == false)
            });
            using var request = TestHelpers.CreateHttpRequestMessage("hub", "connections", "connected", "connection");
            request.Headers.Add("X-ASRS-Header-Encoding", "claims=v01");

            using var response = await dispatcher.ExecuteAsync(request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(invocationContext);
            Assert.Null(invocationContext.Claims);
        }

        [Fact]
        public async Task InvalidEncodedClaimsDoNotInvokeFunction()
        {
            var dispatcher = new SignalRTriggerDispatcher(new SignalRRequestResolver());
            var executor = new Mock<ITriggeredFunctionExecutor>();
            dispatcher.Map(("hub", "connections", "connected"), new ExecutionContext
            {
                Executor = executor.Object,
                SignatureValidationOptions = Mock.Of<IOptionsMonitor<SignatureValidationOptions>>(options => options.CurrentValue.RequireSignatureValidation == false)
            });
            using var request = TestHelpers.CreateHttpRequestMessage("hub", "connections", "connected", "connection");
            request.Headers.Add("X-ASRS-Header-Encoding", "claims=v01");
            request.Headers.Add(Constants.AsrsUserClaims, "role: reader, missing-separator");

            using var response = await dispatcher.ExecuteAsync(request);

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            executor.Verify(value => value.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Theory]
        [InlineData("connections", "connected", null)]
        [InlineData("connections", "connected", "")]
        [InlineData("connections", "connected", "a.b")]
        [InlineData("connections", "connected", "valid-id")]
        [InlineData("connections", "disconnected", null)]
        [InlineData("connections", "disconnected", "")]
        [InlineData("connections", "disconnected", "a.b")]
        [InlineData("connections", "disconnected", "valid-id")]
        [InlineData("messages", "sendMessage", null)]
        [InlineData("messages", "sendMessage", "")]
        [InlineData("messages", "sendMessage", "a.b")]
        [InlineData("messages", "sendMessage", "valid-id")]
        public async Task UnauthorizedRequestIsRejectedBeforeParsingContextOrPayload(string category, string @event, string connectionId)
        {
            var dispatcher = new SignalRTriggerDispatcher(new SignalRRequestResolver());
            var executor = new Mock<ITriggeredFunctionExecutor>();
            var options = new SignatureValidationOptions { RequireSignatureValidation = true };
            options.AccessKeys.Add("test-access-key");

            dispatcher.Map(("hub", category, @event), new ExecutionContext
            {
                Executor = executor.Object,
                SignatureValidationOptions = Mock.Of<IOptionsMonitor<SignatureValidationOptions>>(o => o.CurrentValue == options)
            });

            using var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost")
            {
                Content = new ByteArrayContent(Encoding.UTF8.GetBytes("invalid-payload"))
            };
            request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(Constants.JsonContentType);
            request.Headers.Add(Constants.AsrsHubNameHeader, "hub");
            request.Headers.Add(Constants.AsrsCategory, category);
            request.Headers.Add(Constants.AsrsEvent, @event);
            request.Headers.Add("X-ASRS-Header-Encoding", "claims=v01");
            request.Headers.Add(Constants.AsrsUserClaims, "missing-separator");
            if (connectionId != null)
            {
                request.Headers.TryAddWithoutValidation(Constants.AsrsConnectionIdHeader, connectionId);
            }

            using var response = await dispatcher.ExecuteAsync(request);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            executor.Verify(value => value.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Theory]
        [InlineData("connections", "connected", "{\"type\":10}")]
        [InlineData("connections", "disconnected", "{\"type\":11,\"error\":\"closed\"}")]
        [InlineData("messages", "sendMessage", "{\"type\":1,\"target\":\"sendMessage\",\"arguments\":[\"hello\"]}")]
        public async Task AuthorizedRequestInvokesFunction(string category, string @event, string jsonPayload)
        {
            const string accessKey = "test-access-key";
            const string connectionId = "Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj_02";
            string signature;
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(accessKey)))
            {
                signature = "sha256=" + BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(connectionId))).Replace("-", "");
            }

            var dispatcher = new SignalRTriggerDispatcher(new SignalRRequestResolver());
            var executor = new Mock<ITriggeredFunctionExecutor>();
            executor.Setup(value => value.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new FunctionResult(true));

            var options = new SignatureValidationOptions { RequireSignatureValidation = true };
            options.AccessKeys.Add(accessKey);

            dispatcher.Map(("hub", category, @event), new ExecutionContext
            {
                Executor = executor.Object,
                SignatureValidationOptions = Mock.Of<IOptionsMonitor<SignatureValidationOptions>>(o => o.CurrentValue == options)
            });

            using var request = TestHelpers.CreateHttpRequestMessage(
                "hub",
                category,
                @event,
                connectionId,
                content: Encoding.UTF8.GetBytes(jsonPayload),
                signatures: new[] { signature });

            using var response = await dispatcher.ExecuteAsync(request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            executor.Verify(value => value.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        private class TestRequestResolver : IRequestResolver
        {
            public bool ValidateContentTypeResult { get; set; } = true;

            public bool ValidateSignatureResult { get; set; } = true;

            public bool GetInvocationContextResult { get; set; } = true;

            public bool ValidateContentType(HttpRequestMessage request) => ValidateContentTypeResult;

            public bool ValidateSignature(HttpRequestMessage request, IOptionsMonitor<SignatureValidationOptions> signatureValidationOptions) => ValidateSignatureResult;

            public bool TryGetInvocationContext(HttpRequestMessage request, out InvocationContext context)
            {
                context = new InvocationContext();
                return GetInvocationContextResult;
            }

            public Task<(T Message, IHubProtocol Protocol)> GetMessageAsync<T>(HttpRequestMessage request) where T : ServerlessMessage, new()
            {
                return Task.FromResult<(T, IHubProtocol)>((new T(), new JsonHubProtocol()));
            }
        }
    }
}

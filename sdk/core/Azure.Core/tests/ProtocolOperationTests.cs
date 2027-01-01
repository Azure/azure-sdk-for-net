// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using Moq;
using NUnit.Framework;

namespace Azure.Core.Tests
{
    public class ProtocolOperationTests
    {
        [TestCase(false, 0)]
        [TestCase(false, 1)]
        [TestCase(false, 2)]
        [TestCase(true, 2)]
        public async Task CompletedFailedConvertedRawWaitReturnsFinalResponse(bool isAsync, int waitMode)
        {
            using var initialResponse = new MockResponse(202);
            initialResponse.AddHeader("Operation-Location", "https://test/operations/123");
            using var finalResponse = new MockResponse(200);
            finalResponse.SetContent("{\"status\":\"Failed\",\"error\":{\"code\":\"failed\",\"message\":\"Operation failed.\"}}");
            using var request = new MockRequest { Method = RequestMethod.Post };
            request.Uri.Reset(new Uri("https://test/resource"));
            var diagnostics = new ClientDiagnostics(ClientOptions.Default);
            var underlying = new ProtocolOperation<int>(diagnostics, new HttpPipeline(new MockTransport(finalResponse)),
                request, initialResponse, OperationFinalStateVia.OperationLocation, "TestOperation", _ => 42);
            Assert.Throws<RequestFailedException>(() => underlying.UpdateStatus());
            Assert.IsTrue(underlying.HasCompleted);
            var operation = ProtocolOperationHelpers.Convert<int, string>(underlying,
                _ => throw new FormatException("Raw waits must not convert a failed result."), diagnostics, "ConvertedOperation");
            var strategy = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.Zero);

            var response = isAsync
                ? await operation.WaitForCompletionResponseAsync(strategy)
                : waitMode switch
                {
                    0 => operation.WaitForCompletionResponse(),
                    1 => operation.WaitForCompletionResponse(TimeSpan.Zero),
                    _ => operation.WaitForCompletionResponse(strategy)
                };

            Assert.AreSame(finalResponse, response);
            Assert.IsFalse(finalResponse.IsDisposed);
            Assert.IsTrue(finalResponse.ContentStream.CanRead);
        }

        [Test]
        public async Task ConvertedResponseOnlyCustomDelayWaitDoesNotConvertValue([Values(false, true)] bool isAsync)
        {
            using var rawResponse = new MockResponse(200);
            using var cancellationSource = new CancellationTokenSource();
            var strategy = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.Zero);
            var underlying = new Mock<Operation<int>>();
            underlying.Setup(value => value.WaitForCompletionResponse(strategy, cancellationSource.Token)).Returns(rawResponse);
            underlying.Setup(value => value.WaitForCompletionResponseAsync(strategy, cancellationSource.Token))
                .Returns(new ValueTask<Response>(rawResponse));
            var operation = ProtocolOperationHelpers.Convert<int, string>(underlying.Object,
                _ => throw new FormatException("Raw waits must not convert the result."),
                new ClientDiagnostics(ClientOptions.Default), "ConvertedOperation");

            var response = isAsync
                ? await operation.WaitForCompletionResponseAsync(strategy, cancellationSource.Token)
                : operation.WaitForCompletionResponse(strategy, cancellationSource.Token);

            Assert.AreSame(rawResponse, response);
            Assert.IsFalse(rawResponse.IsDisposed);
        }

        [Test]
        public async Task ConvertedCustomDelayWaitPreservesConversionAndRetry([Values(false, true)] bool isAsync)
        {
            using var rawResponse = new MockResponse(200);
            using var cancellationSource = new CancellationTokenSource();
            var strategy = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.Zero);
            var underlying = new Mock<Operation<int>>();
            underlying.Setup(value => value.WaitForCompletion(strategy, cancellationSource.Token))
                .Returns(Response.FromValue(42, rawResponse));
            underlying.Setup(value => value.WaitForCompletionAsync(strategy, cancellationSource.Token))
                .Returns(new ValueTask<Response<int>>(Response.FromValue(42, rawResponse)));
            int conversions = 0;
            var operation = ProtocolOperationHelpers.Convert<int, string>(underlying.Object, response =>
            {
                Assert.AreSame(rawResponse, response);
                if (++conversions == 1)
                {
                    throw new FormatException("Conversion failed.");
                }
                return "converted";
            }, new ClientDiagnostics(ClientOptions.Default), "ConvertedOperation");

            if (isAsync)
            {
                Assert.ThrowsAsync<FormatException>(async () => await operation.WaitForCompletionAsync(strategy, cancellationSource.Token));
            }
            else
            {
                Assert.Throws<FormatException>(() => operation.WaitForCompletion(strategy, cancellationSource.Token));
            }
            Assert.IsFalse(rawResponse.IsDisposed);

            var result = isAsync
                ? await operation.WaitForCompletionAsync(strategy, cancellationSource.Token)
                : operation.WaitForCompletion(strategy, cancellationSource.Token);

            Assert.AreEqual("converted", result.Value);
            Assert.AreEqual("converted", operation.Value);
            Assert.AreEqual(2, conversions);
            Assert.AreSame(rawResponse, result.GetRawResponse());
            Assert.IsFalse(rawResponse.IsDisposed);
            if (isAsync)
            {
                underlying.Verify(value => value.WaitForCompletionAsync(strategy, cancellationSource.Token), Times.Exactly(2));
            }
            else
            {
                underlying.Verify(value => value.WaitForCompletion(strategy, cancellationSource.Token), Times.Exactly(2));
            }
        }

        [Test]
        public void GetRehydrationToken()
        {
            const string OperationId = "oper-ati-oni-d00";
            const string RequestUri = "https://www.example.com/request";
            const string LocationUri = $"https://www.example.com/{OperationId}";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport();
            var pipeline = new HttpPipeline(transport);

            request.Uri.Reset(new Uri(RequestUri));
            response.AddHeader("Location", LocationUri);

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();

            Assert.True(token.HasValue);
            Assert.AreEqual(OperationId, token.Value.Id);
            Assert.AreEqual(NextLinkOperationImplementation.RehydrationTokenVersion, token.Value.Version);
            Assert.AreEqual("Location", token.Value.HeaderSource);
            Assert.AreEqual(LocationUri, token.Value.NextRequestUri);
            Assert.AreEqual(RequestUri, token.Value.InitialUri);
            Assert.AreEqual(RequestMethod.Post, token.Value.RequestMethod);
            Assert.AreEqual(LocationUri, token.Value.LastKnownLocation);
            Assert.AreEqual("Location", token.Value.FinalStateVia);
        }

        [Test]
        public void GetRehydrationTokenWithCompletedOperation()
        {
            const string RequestUri = "https://www.example.com/request";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport();
            var pipeline = new HttpPipeline(transport);

            request.Uri.Reset(new Uri(RequestUri));

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();

            Assert.True(token.HasValue);
            Assert.AreEqual("NOT_SET", token.Value.Id);
            Assert.AreEqual(NextLinkOperationImplementation.RehydrationTokenVersion, token.Value.Version);
            Assert.AreEqual("None", token.Value.HeaderSource);
            Assert.AreEqual(RequestUri, token.Value.NextRequestUri);
            Assert.AreEqual(RequestUri, token.Value.InitialUri);
            Assert.AreEqual(RequestMethod.Post, token.Value.RequestMethod);
            Assert.Null(token.Value.LastKnownLocation);
            Assert.AreEqual("Location", token.Value.FinalStateVia);
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public async Task RehydrationOperationCanPoll(bool isAsync)
        {
            const string RequestUri = "https://www.example.com/request";
            const string LocationUri = "https://www.example.com/oper-ati-oni-d00";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport(response);
            var pipeline = new HttpPipeline(transport);

            request.Uri.Reset(new Uri(RequestUri));
            response.AddHeader("Location", LocationUri);

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();
            _ = isAsync
                ? await Operation.RehydrateAsync(pipeline, token.Value)
                : Operation.Rehydrate(pipeline, token.Value);
            var rehydrationUpdateRequest = transport.SingleRequest;

            Assert.AreEqual(LocationUri, rehydrationUpdateRequest.Uri.ToString());
            Assert.AreEqual(RequestMethod.Get, rehydrationUpdateRequest.Method);
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public async Task RehydrationOperationWithCompletedOperationCanPoll(bool isAsync)
        {
            const string RequestUri = "https://www.example.com/request";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport(response);
            var pipeline = new HttpPipeline(transport);

            request.Uri.Reset(new Uri(RequestUri));

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();
            _ = isAsync
                ? await Operation.RehydrateAsync(pipeline, token.Value)
                : Operation.Rehydrate(pipeline, token.Value);
            var rehydrationUpdateRequest = transport.SingleRequest;

            Assert.AreEqual(RequestUri, rehydrationUpdateRequest.Uri.ToString());
            Assert.AreEqual(RequestMethod.Get, rehydrationUpdateRequest.Method);
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public async Task RehydrationOperationOfTCanPoll(bool isAsync)
        {
            const string RequestUri = "https://www.example.com/request";
            const string LocationUri = "https://www.example.com/oper-ati-oni-d00";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport(response);
            var pipeline = new HttpPipeline(transport);
            using var responseContentStream = new MemoryStream(Encoding.UTF8.GetBytes("""
                {
                    "IntValue": 1,
                    "StringValue": "one"
                }
                """));

            request.Uri.Reset(new Uri(RequestUri));
            response.AddHeader("Location", LocationUri);
            response.ContentStream = responseContentStream;

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();
            var rehydrationOperation = isAsync
                ? await Operation.RehydrateAsync<MockJsonModel>(pipeline, token.Value)
                : Operation.Rehydrate<MockJsonModel>(pipeline, token.Value);
            var rehydrationUpdateRequest = transport.SingleRequest;

            Assert.AreEqual(LocationUri, rehydrationUpdateRequest.Uri.ToString());
            Assert.AreEqual(RequestMethod.Get, rehydrationUpdateRequest.Method);

            Assert.True(rehydrationOperation.HasValue);
            Assert.AreEqual(rehydrationOperation.Value.IntValue, 1);
            Assert.AreEqual(rehydrationOperation.Value.StringValue, "one");
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public async Task RehydrationOperationOfTWithCompletedOperationCanPoll(bool isAsync)
        {
            const string RequestUri = "https://www.example.com/request";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport(response);
            var pipeline = new HttpPipeline(transport);
            using var responseContentStream = new MemoryStream(Encoding.UTF8.GetBytes("""
                {
                    "IntValue": 1,
                    "StringValue": "one"
                }
                """));

            request.Uri.Reset(new Uri(RequestUri));
            response.ContentStream = responseContentStream;

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();
            var rehydrationOperation = isAsync
                ? await Operation.RehydrateAsync<MockJsonModel>(pipeline, token.Value)
                : Operation.Rehydrate<MockJsonModel>(pipeline, token.Value);
            var rehydrationUpdateRequest = transport.SingleRequest;

            Assert.AreEqual(RequestUri, rehydrationUpdateRequest.Uri.ToString());
            Assert.AreEqual(RequestMethod.Get, rehydrationUpdateRequest.Method);

            Assert.True(rehydrationOperation.HasValue);
            Assert.AreEqual(rehydrationOperation.Value.IntValue, 1);
            Assert.AreEqual(rehydrationOperation.Value.StringValue, "one");
        }
    }
}

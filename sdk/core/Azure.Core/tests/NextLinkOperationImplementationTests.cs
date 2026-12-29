// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Core.Tests
{
    public class NextLinkOperationImplementationTests
    {
        [Test]
        public void ConstructRehydrationToken()
        {
            var requetMethod = RequestMethod.Get;
            var startRequestUri = new Uri("https://test");
            var nextRequestUri = "nextRequestUri";
            var headerSource = "None";
            string lastKnownLocation = null;
            var finalStateVia = OperationFinalStateVia.OperationLocation.ToString();
            var token = NextLinkOperationImplementation.GetRehydrationToken(requetMethod, startRequestUri, nextRequestUri, headerSource, lastKnownLocation, finalStateVia);
            Assert.AreEqual(requetMethod, token.RequestMethod);
            Assert.AreEqual(startRequestUri, token.InitialUri);
            Assert.AreEqual(nextRequestUri, token.NextRequestUri);
            Assert.AreEqual(headerSource, token.HeaderSource);
            Assert.AreEqual(lastKnownLocation, token.LastKnownLocation);
            Assert.AreEqual(finalStateVia, token.FinalStateVia);
        }

        [Test]
        public void CreateWithValidNextRequestUri()
        {
            var operationId = Guid.NewGuid().ToString();
            var pipeline = CreateMockHttpPipelineWithHeaders(HttpStatusCode.Accepted, operationId, out var mockResponse);
            var requetMethod = RequestMethod.Get;
            var startRequestUri = new Uri("https://test");
            var finalStateVia = OperationFinalStateVia.OperationLocation;
            var operation = (NextLinkOperationImplementation)NextLinkOperationImplementation.Create(pipeline, requetMethod, startRequestUri, mockResponse, finalStateVia);
            Assert.NotNull(operation);
            Assert.AreEqual(operationId, operation.OperationId);
        }

        [Test]
        public void CreateWithIncompleteNextRequestUri()
        {
            var pipeline = CreateMockHttpPipeline(HttpStatusCode.Accepted);
            var resourceId = Guid.NewGuid().ToString();
            var operationId = Guid.NewGuid().ToString();
            var requestMethod = RequestMethod.Put;
            var lastKnowLocation = $"/operations/{operationId}?api-version=xxx";
            var rehydrationToken = new RehydrationToken(null, null, "None", $"/resource/{resourceId}?api-version=xxx", "https://test", requestMethod, lastKnowLocation, OperationFinalStateVia.AzureAsyncOperation.ToString());
            var operation = (NextLinkOperationImplementation)NextLinkOperationImplementation.Create(pipeline, rehydrationToken);
            Assert.NotNull(operation);
            Assert.AreEqual(NextLinkOperationImplementation.NotSet, operation.OperationId);
            Assert.AreEqual(requestMethod, operation.RequestMethod);
        }

        [Test]
        public void ConstructNextLinkOperation()
        {
            var operationId = Guid.NewGuid().ToString();
            var requestMethod = RequestMethod.Delete;
            var rehydrationToken = new RehydrationToken(null, null, "None", $"https://test.com/operations/{operationId}?api-version=2019-12-01", "https://test", requestMethod, null, OperationFinalStateVia.AzureAsyncOperation.ToString());
            var operation = (NextLinkOperationImplementation)NextLinkOperationImplementation.Create(HttpPipelineBuilder.Build(new MockClientOptions()), rehydrationToken);
            Assert.NotNull(operation);
            Assert.AreEqual(NextLinkOperationImplementation.NotSet, operation.OperationId);
            Assert.AreEqual(requestMethod, operation.RequestMethod);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task FinalGetForDeleteLRO(bool isAsync)
        {
            var operationId = Guid.NewGuid().ToString();
            var requestMethod = RequestMethod.Delete;
            var rehydrationToken = new RehydrationToken(null, null, "None", $"https://test.com/operations/{operationId}?api-version=2019-12-01", "https://test", requestMethod, null, OperationFinalStateVia.AzureAsyncOperation.ToString());
            using var response = new StreamDisposingResponse(404);
            response.SetContent("{}");
            var pipeline = new HttpPipeline(new MockTransport(response), default);
            var operation = (NextLinkOperationImplementation)NextLinkOperationImplementation.Create(pipeline, rehydrationToken);
            Assert.NotNull(operation);

            var result = await operation.UpdateStateAsync(isAsync, default);
            Assert.AreEqual(204, result.RawResponse.Status);
            Assert.IsTrue(response.IsDisposed);
            Assert.IsFalse(response.ContentStream.CanRead);
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public async Task PollingTransfersResponseOwnership(bool isAsync, bool finalGet)
        {
            var initialResponse = new MockResponse(200).SetContent("{\"properties\":{\"provisioningState\":\"Updating\"}}");
            if (finalGet)
            {
                initialResponse = new MockResponse(202).AddHeader("Operation-Location", "https://test/operations/1");
            }

            using var pendingResponse = new StreamDisposingResponse(200);
            pendingResponse.SetContent(finalGet ? "{\"status\":\"Running\"}" : "{\"properties\":{\"provisioningState\":\"Updating\"}}");
            using var completedResponse = new StreamDisposingResponse(200);
            completedResponse.SetContent(finalGet ? "{\"status\":\"Succeeded\"}" : "{\"properties\":{\"provisioningState\":\"Succeeded\"}}");
            using var finalResponse = new StreamDisposingResponse(200);
            finalResponse.SetContent("{\"name\":\"resource\"}");
            var transport = new MockTransport(pendingResponse, completedResponse, finalResponse);
            var pipeline = new HttpPipeline(transport, default);
            var operation = NextLinkOperationImplementation.Create(
                pipeline, RequestMethod.Patch, new Uri("https://test/resource"), initialResponse, OperationFinalStateVia.OriginalUri);

            var pending = await operation.UpdateStateAsync(isAsync, default);

            Assert.IsFalse(pending.HasCompleted);
            Assert.AreSame(pendingResponse, pending.RawResponse);
            Assert.IsFalse(pendingResponse.IsDisposed);
            Assert.IsTrue(pendingResponse.ContentStream.CanRead);

            var completed = await operation.UpdateStateAsync(isAsync, default);
            var expectedResponse = finalGet ? finalResponse : completedResponse;

            Assert.IsTrue(completed.HasSucceeded);
            Assert.AreSame(expectedResponse, completed.RawResponse);
            Assert.IsFalse(expectedResponse.IsDisposed);
            Assert.IsTrue(expectedResponse.ContentStream.CanRead);
            Assert.AreEqual(finalGet, completedResponse.IsDisposed);
            Assert.AreEqual(finalGet ? 3 : 2, transport.Requests.Count);
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public async Task WaitForCompletionDisposesOnlyInternallyConsumedResponses(bool isAsync, bool usePublicPoller)
        {
            using var initialResponse = new StreamDisposingResponse(200);
            initialResponse.SetContent("{\"properties\":{\"provisioningState\":\"Updating\"}}");
            using var exposedResponse = new StreamDisposingResponse(200);
            exposedResponse.SetContent("{\"properties\":{\"provisioningState\":\"Updating\"}}");
            using var firstPendingResponse = new StreamDisposingResponse(200);
            firstPendingResponse.SetContent("{\"properties\":{\"provisioningState\":\"Updating\"}}");
            using var lastPendingResponse = new StreamDisposingResponse(200);
            lastPendingResponse.SetContent("{\"properties\":{\"provisioningState\":\"Updating\"}}");
            using var completedResponse = new StreamDisposingResponse(200);
            completedResponse.SetContent("{\"properties\":{\"provisioningState\":\"Succeeded\"}}");
            var pipeline = new HttpPipeline(new MockTransport(exposedResponse, firstPendingResponse, lastPendingResponse, completedResponse), default);
            using var request = new MockRequest { Method = RequestMethod.Patch };
            request.Uri.Reset(new Uri("https://test/resource"));
            var operation = new ProtocolOperation<int>(
                new ClientDiagnostics(new MockClientOptions()), pipeline, request, initialResponse, OperationFinalStateVia.OriginalUri, "TestOperation", _ => 42);

            var exposed = isAsync ? await operation.UpdateStatusAsync() : operation.UpdateStatus();
            Response response;
            if (usePublicPoller)
            {
                var poller = new OperationPoller();
                response = isAsync
                    ? await poller.WaitForCompletionResponseAsync(operation, TimeSpan.Zero, default)
                    : poller.WaitForCompletionResponse(operation, TimeSpan.Zero, default);
            }
            else
            {
                var result = isAsync
                    ? await operation.WaitForCompletionAsync(TimeSpan.Zero)
                    : operation.WaitForCompletion(TimeSpan.Zero, default);
                response = result.GetRawResponse();
            }

            Assert.AreEqual(42, operation.Value);
            Assert.AreSame(completedResponse, response);
            Assert.AreEqual(1, firstPendingResponse.DisposeCount);
            Assert.AreEqual(1, lastPendingResponse.DisposeCount);
            Assert.AreSame(exposedResponse, exposed);
            Assert.IsFalse(exposedResponse.IsDisposed);
            Assert.IsTrue(exposedResponse.ContentStream.CanRead);
            Assert.IsFalse(initialResponse.IsDisposed);
            Assert.IsFalse(completedResponse.IsDisposed);
            Assert.IsTrue(completedResponse.ContentStream.CanRead);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MalformedPollingResponseIsDisposed(bool isAsync)
        {
            var initialResponse = new MockResponse(200).SetContent("{\"properties\":{\"provisioningState\":\"Updating\"}}");
            using var response = new StreamDisposingResponse(200);
            response.SetContent("{");
            var pipeline = new HttpPipeline(new MockTransport(response), default);
            var operation = NextLinkOperationImplementation.Create(
                pipeline, RequestMethod.Patch, new Uri("https://test/resource"), initialResponse, OperationFinalStateVia.OriginalUri);

            if (isAsync)
            {
                Assert.CatchAsync<JsonException>(async () => await operation.UpdateStateAsync(true, default));
            }
            else
            {
                Assert.Catch<JsonException>(() => operation.UpdateStateAsync(false, default).GetAwaiter().GetResult());
            }

            Assert.AreEqual(1, response.DisposeCount);
            Assert.IsFalse(response.ContentStream.CanRead);
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public void MalformedFinalResultIsDisposed(bool isAsync, bool useProtocolOperation)
        {
            var initialResponse = new MockResponse(202).AddHeader("Operation-Location", "https://test/operations/1");
            using var completedResponse = new StreamDisposingResponse(200);
            completedResponse.SetContent("{\"status\":\"Succeeded\"}");
            using var finalResponse = new StreamDisposingResponse(200);
            finalResponse.SetContent("{");
            var pipeline = new HttpPipeline(new MockTransport(completedResponse, finalResponse), default);
            using var request = new MockRequest { Method = RequestMethod.Patch };
            request.Uri.Reset(new Uri("https://test/resource"));
            IOperation<RehydrationToken> operation = useProtocolOperation
                ? new ProtocolOperation<RehydrationToken>(new ClientDiagnostics(new MockClientOptions()), pipeline, request, initialResponse,
                    OperationFinalStateVia.OriginalUri, "TestOperation", response => ModelReaderWriter.Read<RehydrationToken>(response.Content, ModelReaderWriterOptions.Json, AzureCoreContext.Default))
                : NextLinkOperationImplementation.Create(new GenericOperationSource<RehydrationToken>(), pipeline, RequestMethod.Patch,
                    request.Uri.ToUri(), initialResponse, OperationFinalStateVia.OriginalUri);

            if (isAsync)
            {
                Assert.CatchAsync<JsonException>(async () => await operation.UpdateStateAsync(true, default));
            }
            else
            {
                Assert.Catch<JsonException>(() => operation.UpdateStateAsync(false, default).GetAwaiter().GetResult());
            }

            Assert.AreEqual(1, completedResponse.DisposeCount);
            Assert.AreEqual(1, finalResponse.DisposeCount);
            Assert.IsFalse(finalResponse.ContentStream.CanRead);
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public void CanceledWaitDisposesInternallyConsumedResponse(bool isAsync, bool usePublicPoller)
        {
            using var cancellationSource = new CancellationTokenSource();
            var initialResponse = new MockResponse(200).SetContent("{\"properties\":{\"provisioningState\":\"Updating\"}}");
            using var response = new StreamDisposingResponse(200);
            response.SetContent("{\"properties\":{\"provisioningState\":\"Updating\"}}");
            var transport = new MockTransport(_ =>
            {
                cancellationSource.Cancel();
                return response;
            });
            using var request = new MockRequest { Method = RequestMethod.Patch };
            request.Uri.Reset(new Uri("https://test/resource"));
            var operation = new ProtocolOperation<int>(
                new ClientDiagnostics(new MockClientOptions()), new HttpPipeline(transport, default), request, initialResponse,
                OperationFinalStateVia.OriginalUri, "TestOperation", _ => 42);
            var poller = new OperationPoller();

            if (isAsync)
            {
                Assert.CatchAsync<OperationCanceledException>(async () =>
                {
                    if (usePublicPoller)
                    {
                        await poller.WaitForCompletionResponseAsync(operation, TimeSpan.Zero, cancellationSource.Token);
                    }
                    else
                    {
                        await operation.WaitForCompletionAsync(TimeSpan.Zero, cancellationSource.Token);
                    }
                });
            }
            else
            {
                Assert.Catch<OperationCanceledException>(() =>
                {
                    if (usePublicPoller)
                    {
                        poller.WaitForCompletionResponse(operation, TimeSpan.Zero, cancellationSource.Token);
                    }
                    else
                    {
                        operation.WaitForCompletion(TimeSpan.Zero, cancellationSource.Token);
                    }
                });
            }

            Assert.AreEqual(1, response.DisposeCount);
            Assert.IsFalse(response.ContentStream.CanRead);
        }

        [Test]
        public void ThrowWithDefaultRehydrationToken()
        {
            Assert.Throws<ArgumentException>(() => NextLinkOperationImplementation.Create(HttpPipelineBuilder.Build(new MockClientOptions()), default));
        }

        [Test]
        public void ThrowOnInvalidUri()
        {
            Assert.Throws<ArgumentException>(() => NextLinkOperationImplementation.Create(HttpPipelineBuilder.Build(new MockClientOptions()), default));
        }

        [Test]
        public void ThrowOnNextLinkOperationImplementationCreateWithNullHttpPipeline()
        {
            Assert.Throws<ArgumentNullException>(() => NextLinkOperationImplementation.Create(null, new RehydrationToken(null, null, "None", "nextRequestUri", "https://test", RequestMethod.Delete, null, OperationFinalStateVia.AzureAsyncOperation.ToString())));
        }

        private static HttpPipeline CreateMockHttpPipeline(HttpStatusCode statusCode)
        {
            var mockResponse = new MockResponse((int)statusCode);
            var transport = new MockTransport(mockResponse, mockResponse);
            var pipeline = new HttpPipeline(transport, default);
            return pipeline;
        }

        private static HttpPipeline CreateMockHttpPipelineWithHeaders(HttpStatusCode statusCode, string operationId, out MockResponse mockResponse)
        {
            mockResponse = new MockResponse((int)statusCode);
            mockResponse.AddHeader("location", $"https://test.com/operations/{operationId}");
            var transport = new MockTransport(mockResponse, mockResponse);
            var pipeline = new HttpPipeline(transport, default);
            return pipeline;
        }

        private class MockClientOptions : ClientOptions
        {
        }

        private sealed class StreamDisposingResponse : MockResponse
        {
            public int DisposeCount { get; private set; }

            public StreamDisposingResponse(int status) : base(status)
            {
            }

            public override void Dispose()
            {
                DisposeCount++;
                ContentStream?.Dispose();
                base.Dispose();
            }
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.AI.DocumentIntelligence.Tests
{
    public class OperationWithIdDelegationTests
    {
        [Test]
        public async Task ConvertedNestedWaitDisposesIntermediateResponses(
            [Values(false, true)] bool isAsync,
            [Values(false, true)] bool responseOnly,
            [Values(0, 1, 2)] int waitMode)
        {
            using var initialResponse = new StreamDisposingResponse(202);
            initialResponse.AddHeader("Operation-Location", "https://test/documentintelligence/operations/operation-id");
            using var firstResponse = new StreamDisposingResponse(200);
            firstResponse.SetContent("{\"status\":\"Running\"}");
            using var secondResponse = new StreamDisposingResponse(200);
            secondResponse.SetContent("{\"status\":\"Running\"}");
            using var finalResponse = new StreamDisposingResponse(200);
            finalResponse.SetContent("{\"status\":\"Succeeded\",\"value\":42}");
            using var request = new MockRequest { Method = RequestMethod.Post };
            request.Uri.Reset(new Uri("https://test/documentintelligence/analyze"));
            var diagnostics = new ClientDiagnostics(ClientOptions.Default);
            var protocol = new ProtocolOperation<BinaryData>(diagnostics,
                new HttpPipeline(new MockTransport(firstResponse, secondResponse, finalResponse)), request, initialResponse,
                OperationFinalStateVia.OperationLocation, "Analyze", response => response.Content);
            int conversions = 0;
            var operation = ProtocolOperationHelpers.Convert<BinaryData, int>(new OperationWithId(protocol),
                response => { conversions++; return 42; }, diagnostics, "Analyze");
            var strategy = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.Zero);
            Response response;
            if (responseOnly)
            {
                response = (isAsync, waitMode) switch
                {
                    (true, 0) => await operation.WaitForCompletionResponseAsync(),
                    (true, 1) => await operation.WaitForCompletionResponseAsync(TimeSpan.Zero),
                    (true, _) => await operation.WaitForCompletionResponseAsync(strategy),
                    (false, 0) => operation.WaitForCompletionResponse(),
                    (false, 1) => operation.WaitForCompletionResponse(TimeSpan.Zero),
                    _ => operation.WaitForCompletionResponse(strategy)
                };
                Assert.AreEqual(isAsync && waitMode != 2 ? 1 : 0, conversions);
            }
            else
            {
                var result = (isAsync, waitMode) switch
                {
                    (true, 0) => await operation.WaitForCompletionAsync(),
                    (true, 1) => await operation.WaitForCompletionAsync(TimeSpan.Zero, default),
                    (true, _) => await operation.WaitForCompletionAsync(strategy, default),
                    (false, 0) => operation.WaitForCompletion(),
                    (false, 1) => operation.WaitForCompletion(TimeSpan.Zero, default),
                    _ => operation.WaitForCompletion(strategy, default)
                };
                Assert.AreEqual(42, result.Value);
                response = result.GetRawResponse();
            }

            Assert.AreEqual("operation-id", operation.Id);
            Assert.AreEqual(42, operation.Value);
            Assert.AreEqual(42, operation.Value);
            Assert.AreEqual(1, conversions);
            Assert.AreEqual(1, firstResponse.DisposeCount);
            Assert.AreEqual(1, secondResponse.DisposeCount);
            Assert.AreSame(finalResponse, response);
            Assert.IsFalse(initialResponse.IsDisposed);
            Assert.IsFalse(finalResponse.IsDisposed);
            Assert.IsTrue(finalResponse.ContentStream.CanRead);
        }

        private sealed class StreamDisposingResponse : MockResponse
        {
            public int DisposeCount { get; private set; }

            public StreamDisposingResponse(int status) : base(status) { }

            public override void Dispose()
            {
                DisposeCount++;
                ContentStream?.Dispose();
                base.Dispose();
            }
        }
    }
}

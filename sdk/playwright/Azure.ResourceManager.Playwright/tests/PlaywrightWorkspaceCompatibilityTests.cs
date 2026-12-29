// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Playwright.Models;
using Moq;
using Moq.Protected;
using NUnit.Framework;

namespace Azure.ResourceManager.Playwright.Tests
{
    public class PlaywrightWorkspaceCompatibilityTests
    {
        [TestCase(false, "2025-09-01")]
        [TestCase(true, "2025-09-01")]
        [TestCase(false, "2026-12-01-preview")]
        [TestCase(true, "2026-12-01-preview")]
        public async Task LegacyUpdateWaitsForCompletionAndReturnsResponse(bool isAsync, string apiVersion)
        {
            var patch = new PlaywrightWorkspacePatch();
            using var cancellationSource = new CancellationTokenSource();
            var workspace = Mock.Of<PlaywrightWorkspaceResource>();
            var rawResponse = Mock.Of<Response>();
            var operation = new Mock<ArmOperation<PlaywrightWorkspaceResource>>();
            operation.SetupGet(value => value.Value).Returns(workspace);
            operation.Setup(value => value.GetRawResponse()).Returns(rawResponse);
            var resource = new Mock<PlaywrightWorkspaceResource> { CallBase = true };
            var options = new ArmClientOptions();
            options.SetApiVersion(PlaywrightWorkspaceResource.ResourceType, apiVersion);
            resource.Protected().Setup<ArmClient>("Client").Returns(new ArmClient(new MockCredential(), defaultSubscriptionId: null, options));
            resource.Setup(value => value.Update(WaitUntil.Completed, patch, cancellationSource.Token)).Returns(operation.Object);
            resource.Setup(value => value.UpdateAsync(WaitUntil.Completed, patch, cancellationSource.Token)).ReturnsAsync(operation.Object);

            Response<PlaywrightWorkspaceResource> response = isAsync
                ? await resource.Object.UpdateAsync(patch, cancellationSource.Token)
                : resource.Object.Update(patch, cancellationSource.Token);

            Assert.AreSame(workspace, response.Value);
            Assert.AreSame(rawResponse, response.GetRawResponse());
            if (isAsync)
            {
                resource.Verify(value => value.UpdateAsync(WaitUntil.Completed, patch, cancellationSource.Token), Times.Once);
            }
            else
            {
                resource.Verify(value => value.Update(WaitUntil.Completed, patch, cancellationSource.Token), Times.Once);
            }
        }

        [TestCase(false, "Failed")]
        [TestCase(true, "Failed")]
        [TestCase(false, "Canceled")]
        [TestCase(true, "Canceled")]
        [TestCase(false, "Updating")]
        [TestCase(true, "Updating")]
        public async Task LegacyUpdateUsesLongRunningOperationStateForOlderApiVersion(bool isAsync, string provisioningState)
        {
            var id = PlaywrightWorkspaceResource.CreateResourceIdentifier("00000000-0000-0000-0000-000000000000", "test", "workspace");
            var rawResponse = new MockResponse(200).SetContent(
                $"{{\"id\":\"{id}\",\"name\":\"workspace\",\"type\":\"Microsoft.LoadTestService/playwrightWorkspaces\",\"location\":\"eastus\",\"properties\":{{\"provisioningState\":\"{provisioningState}\"}}}}");
            rawResponse.AddHeader("Retry-After", "0");
            using var completedResponse = new StreamDisposingResponse(200);
            completedResponse.SetContent(
                $"{{\"id\":\"{id}\",\"name\":\"workspace\",\"type\":\"Microsoft.LoadTestService/playwrightWorkspaces\",\"location\":\"eastus\",\"properties\":{{\"provisioningState\":\"Succeeded\"}}}}");
            var transport = new MockTransport(rawResponse, completedResponse);
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(PlaywrightWorkspaceResource.ResourceType, "2025-09-01");
            var client = new ArmClient(new MockCredential(), id.SubscriptionId, options);
            var resource = client.GetPlaywrightWorkspaceResource(id);
            var patch = new PlaywrightWorkspacePatch();

            if (provisioningState == "Updating")
            {
                Response<PlaywrightWorkspaceResource> response = isAsync
                    ? await resource.UpdateAsync(patch)
                    : resource.Update(patch);

                Assert.AreEqual(id, response.Value.Id);
                Assert.AreEqual(PlaywrightProvisioningState.Succeeded, response.Value.Data.Properties.ProvisioningState);
                Assert.AreSame(completedResponse, response.GetRawResponse());
                Assert.IsFalse(completedResponse.IsDisposed);
                Assert.IsTrue(completedResponse.ContentStream.CanRead);
                Assert.AreEqual(2, transport.Requests.Count);
                Assert.AreEqual(RequestMethod.Get, transport.Requests[1].Method);
            }
            else
            {
                if (isAsync)
                {
                    Assert.ThrowsAsync<RequestFailedException>(async () => await resource.UpdateAsync(patch));
                }
                else
                {
                    Assert.Throws<RequestFailedException>(() => resource.Update(patch));
                }

                Assert.AreEqual(1, transport.Requests.Count);
            }

            Assert.AreEqual(RequestMethod.Patch, transport.Requests[0].Method);
            StringAssert.Contains("api-version=2025-09-01", transport.Requests[0].Uri.ToString());
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task LegacyUpdateDisposesIntermediatePollingResponses(bool isAsync)
        {
            var id = PlaywrightWorkspaceResource.CreateResourceIdentifier("00000000-0000-0000-0000-000000000000", "test", "workspace");
            string content = $"{{\"id\":\"{id}\",\"name\":\"workspace\",\"type\":\"Microsoft.LoadTestService/playwrightWorkspaces\",\"location\":\"eastus\",\"properties\":{{\"provisioningState\":\"Updating\"}}}}";
            var initialResponse = new MockResponse(200).SetContent(content).AddHeader("Retry-After", "0");
            using var firstPendingResponse = new StreamDisposingResponse(200);
            firstPendingResponse.SetContent(content).AddHeader("Retry-After", "0");
            using var lastPendingResponse = new StreamDisposingResponse(200);
            lastPendingResponse.SetContent(content).AddHeader("Retry-After", "0");
            using var completedResponse = new StreamDisposingResponse(200);
            completedResponse.SetContent(content.Replace("Updating", "Succeeded"));
            var transport = new MockTransport(initialResponse, firstPendingResponse, lastPendingResponse, completedResponse);
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(PlaywrightWorkspaceResource.ResourceType, "2025-09-01");
            var resource = new ArmClient(new MockCredential(), id.SubscriptionId, options).GetPlaywrightWorkspaceResource(id);

            var patch = new PlaywrightWorkspacePatch();
            var response = isAsync ? await resource.UpdateAsync(patch) : resource.Update(patch);

            Assert.AreEqual(PlaywrightProvisioningState.Succeeded, response.Value.Data.Properties.ProvisioningState);
            Assert.AreEqual(1, firstPendingResponse.DisposeCount);
            Assert.AreEqual(1, lastPendingResponse.DisposeCount);
            Assert.AreSame(completedResponse, response.GetRawResponse());
            Assert.IsFalse(completedResponse.IsDisposed);
            Assert.IsTrue(completedResponse.ContentStream.CanRead);
            Assert.AreEqual(4, transport.Requests.Count);
        }

        [Test]
        public async Task ImmediateConversionFailurePreservesInitialResponse(
            [Values(false, true)] bool isAsync,
            [Values(false, true)] bool cancelConversion)
        {
            using var initialResponse = new StreamDisposingResponse(200);
            initialResponse.SetContent("{\"properties\":{\"provisioningState\":\"Succeeded\"}}");
            using var cancellationSource = new CancellationTokenSource();
            if (cancelConversion)
            {
                cancellationSource.Cancel();
            }
            var source = new RetryingOperationSource();
            var transport = new MockTransport();
            using var request = new MockRequest { Method = RequestMethod.Patch };
            request.Uri.Reset(new Uri("https://test/resource"));
            var operation = new PlaywrightArmOperation<int>(
                source, new ClientDiagnostics(new ArmClientOptions()), new HttpPipeline(transport, default),
                request, initialResponse, OperationFinalStateVia.OriginalUri);
            var exposedResponse = operation.GetRawResponse();
            Exception exception = isAsync
                ? Assert.CatchAsync<Exception>(async () => await operation.UpdateStatusAsync(cancellationSource.Token))
                : Assert.Catch<Exception>(() => operation.UpdateStatus(cancellationSource.Token));

            Assert.IsInstanceOf(cancelConversion ? typeof(OperationCanceledException) : typeof(JsonException), exception);
            Assert.AreSame(initialResponse, operation.GetRawResponse());
            Assert.AreSame(initialResponse, exposedResponse);
            Assert.AreEqual(0, initialResponse.DisposeCount);
            Assert.IsTrue(exposedResponse.ContentStream.CanRead);
            Assert.IsFalse(operation.HasCompleted);

            source.FailConversion = false;
            var response = isAsync ? await operation.UpdateStatusAsync() : operation.UpdateStatus();
            Assert.AreSame(initialResponse, response);
            Assert.AreEqual(42, operation.Value);
            Assert.IsTrue(operation.GetRawResponse().ContentStream.CanRead);
            Assert.IsEmpty(transport.Requests);
        }

        [Test]
        public async Task ProtocolCustomDelayDisposesPendingResponses(
            [Values(false, true)] bool isAsync,
            [Values(false, true)] bool responseOnly,
            [Values(false, true)] bool convert)
        {
            const string pendingContent = "{\"properties\":{\"provisioningState\":\"Updating\"}}";
            using var initialResponse = new StreamDisposingResponse(200);
            initialResponse.SetContent(pendingContent);
            using var firstPendingResponse = new StreamDisposingResponse(200);
            firstPendingResponse.SetContent(pendingContent);
            using var lastPendingResponse = new StreamDisposingResponse(200);
            lastPendingResponse.SetContent(pendingContent);
            using var finalResponse = new StreamDisposingResponse(200);
            finalResponse.SetContent("{\"properties\":{\"provisioningState\":\"Succeeded\"}}");
            var pipeline = new HttpPipeline(new MockTransport(firstPendingResponse, lastPendingResponse, finalResponse), default);
            using var request = new MockRequest { Method = RequestMethod.Patch };
            request.Uri.Reset(new Uri("https://test/resource"));
            var diagnostics = new ClientDiagnostics(new ArmClientOptions());
            var protocolOperation = new ProtocolOperation<int>(diagnostics, pipeline, request,
                initialResponse, OperationFinalStateVia.OriginalUri, "TestOperation", _ => 42);
            int conversions = 0;
            Operation<int> operation = convert
                ? ProtocolOperationHelpers.Convert<int, int>(protocolOperation, _ => { conversions++; return 84; }, diagnostics, "ConvertedOperation")
                : protocolOperation;
            var strategy = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.Zero);
            Response response;
            if (responseOnly)
            {
                response = isAsync
                    ? await operation.WaitForCompletionResponseAsync(strategy)
                    : operation.WaitForCompletionResponse(strategy);
            }
            else
            {
                var result = isAsync
                    ? await operation.WaitForCompletionAsync(strategy, default)
                    : operation.WaitForCompletion(strategy, default);
                response = result.GetRawResponse();
            }

            Assert.AreEqual(convert ? 84 : 42, operation.Value);
            Assert.AreEqual(convert ? 84 : 42, operation.Value);
            Assert.AreEqual(convert ? 1 : 0, conversions);
            Assert.AreEqual(1, firstPendingResponse.DisposeCount);
            Assert.AreEqual(1, lastPendingResponse.DisposeCount);
            Assert.IsFalse(initialResponse.IsDisposed);
            Assert.AreSame(finalResponse, response);
            Assert.IsTrue(response.ContentStream.CanRead);
            Assert.IsFalse(finalResponse.IsDisposed);
        }

        private sealed class RetryingOperationSource : IOperationSource<int>
        {
            public bool FailConversion { get; set; } = true;

            public int CreateResult(Response response, CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (FailConversion)
                {
                    throw new JsonException("Result conversion failed.");
                }
                return 42;
            }

            public ValueTask<int> CreateResultAsync(Response response, CancellationToken cancellationToken)
                => new(CreateResult(response, cancellationToken));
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

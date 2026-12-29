// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;

namespace Azure.AI.DocumentIntelligence
{
    internal class OperationWithId : Operation<BinaryData>
    {
        private const string OperationIdNotFoundErrorMessage = "The operation ID was not present in the service response.";

        // Location header pattern:
        // https://<endpoint>/documentintelligence/<api>/<operationId>?api-version=<version>
        private static readonly Regex s_locationHeaderRegex = new(@"[^:]+://[^/]+/documentintelligence/.+/([^?/]+)", RegexOptions.Compiled);

        private readonly Operation<BinaryData> _internalOperation;

        private readonly string _operationId;

        internal OperationWithId(Operation<BinaryData> internalOperation)
        {
            _internalOperation = internalOperation;
            _operationId = GetOperationId();
        }

        public override BinaryData Value => _internalOperation.Value;

        public override bool HasValue => _internalOperation.HasValue;

        public override string Id => _operationId ?? throw new InvalidOperationException(OperationIdNotFoundErrorMessage);

        public override bool HasCompleted => _internalOperation.HasCompleted;

        public override Response GetRawResponse()
        {
            return _internalOperation.GetRawResponse();
        }

        public override Response UpdateStatus(CancellationToken cancellationToken = default)
        {
            return _internalOperation.UpdateStatus(cancellationToken);
        }

        public override async ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default)
        {
            return await _internalOperation.UpdateStatusAsync(cancellationToken).ConfigureAwait(false);
        }

        // The inherited wait loops expose public UpdateStatus responses, orphaning detached pending responses.
        public override Response<BinaryData> WaitForCompletion(CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletion(cancellationToken);

        // Preserve protocol polling ownership through interval-based synchronous waits on this ID-only decorator.
        public override Response<BinaryData> WaitForCompletion(TimeSpan pollingInterval, CancellationToken cancellationToken) =>
            _internalOperation.WaitForCompletion(pollingInterval, cancellationToken);

        // Custom-delay waits must reach the protocol operation rather than the inherited public poller.
        public override Response<BinaryData> WaitForCompletion(DelayStrategy delayStrategy, CancellationToken cancellationToken) =>
            _internalOperation.WaitForCompletion(delayStrategy, cancellationToken);

        // Delegate default asynchronous waits so pending responses remain owned by protocol polling.
        public override ValueTask<Response<BinaryData>> WaitForCompletionAsync(CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionAsync(cancellationToken);

        // Interval-based asynchronous waits also need ownership-preserving delegation without changing Value or Id.
        public override ValueTask<Response<BinaryData>> WaitForCompletionAsync(TimeSpan pollingInterval, CancellationToken cancellationToken) =>
            _internalOperation.WaitForCompletionAsync(pollingInterval, cancellationToken);

        // The inherited asynchronous custom-delay loop otherwise loses detached intermediate responses.
        public override ValueTask<Response<BinaryData>> WaitForCompletionAsync(DelayStrategy delayStrategy, CancellationToken cancellationToken) =>
            _internalOperation.WaitForCompletionAsync(delayStrategy, cancellationToken);

        // Raw waits must not orphan intermediate responses through public UpdateStatus calls either.
        public override Response WaitForCompletionResponse(CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponse(cancellationToken);

        // Preserve the protocol operation's ownership for interval-based raw synchronous waits.
        public override Response WaitForCompletionResponse(TimeSpan pollingInterval, CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponse(pollingInterval, cancellationToken);

        // Route custom-delay raw waits through the wrapped operation's ownership-aware poller.
        public override Response WaitForCompletionResponse(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponse(delayStrategy, cancellationToken);

        // Raw asynchronous delegation preserves response ownership without forcing result conversion.
        public override ValueTask<Response> WaitForCompletionResponseAsync(CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponseAsync(cancellationToken);

        // Interval-based raw asynchronous waits need the same protocol ownership as generic waits.
        public override ValueTask<Response> WaitForCompletionResponseAsync(TimeSpan pollingInterval, CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponseAsync(pollingInterval, cancellationToken);

        // The inherited custom-delay raw asynchronous loop also treats pending responses as caller-owned.
        public override ValueTask<Response> WaitForCompletionResponseAsync(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponseAsync(delayStrategy, cancellationToken);

        private string GetOperationId()
        {
            var response = GetRawResponse();

            // The "operation-location" header may or may not be present depending on the type of
            // request that was sent to the service. It depends on whether it was a GET or a POST
            // request, as well as whether this is an analysis or a training operation. In case the
            // header is missing, the operation ID must be extracted from the response body. We're
            // contemplating both scenarios in the code below.

            if (response.Headers.TryGetValue("operation-location", out string operationLocation))
            {
                var match = s_locationHeaderRegex.Match(operationLocation);

                if (match.Success && match.Groups[1].Success)
                {
                    return match.Groups[1].Value;
                }
            }
            else if (response.Content is not null)
            {
                try
                {
                    using var document = JsonDocument.Parse(response.Content);

                    if (document.RootElement.TryGetProperty("operationId", out JsonElement operationIdProperty))
                    {
                        return operationIdProperty.GetString();
                    }
                }
                catch (JsonException)
                {
                    // Ignore the exception. Failing to extract the ID should not prevent users from
                    // using most of this class' functionality.
                }
            }

            return null;
        }
    }
}

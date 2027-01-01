// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;

namespace Azure.AI.ContentUnderstanding
{
    /// <summary>
    /// Internal wrapper for <see cref="Operation{BinaryData}"/> that extracts and exposes the operation ID
    /// from the Operation-Location header.
    /// </summary>
    /// <remarks>
    /// The operation ID is needed for GetResultFile and DeleteResult APIs. By wrapping the protocol
    /// operation at this level, the Id property is preserved through
    /// <see cref="Azure.Core.ProtocolOperationHelpers.Convert"/> which delegates Id to the inner operation.
    /// </remarks>
    internal class OperationWithId : Operation<BinaryData>
    {
        // CUSTOM CODE NOTE: This class extends Operation<BinaryData> so that it can be returned by the protocol methods
        // for Analyze and AnalyzeBinary. This allows the operation ID to be extracted from the Operation-Location header
        // and exposed via the Id property, which is needed for GetResultFile and DeleteResult APIs.
        private const string OperationIdNotFoundErrorMessage = "The operation ID was not present in the service response.";
        private readonly Operation<BinaryData> _internalOperation;
        private readonly string? _operationId;

        internal OperationWithId(Operation<BinaryData> internalOperation)
        {
            _internalOperation = internalOperation;
            // SDK-EXT: Extract Operation-Location header from the response to be exposed by the public Operation<T>.Id property.
            _operationId = GetOperationId();
        }

        /// <inheritdoc/>
        public override BinaryData Value => _internalOperation.Value;

        /// <inheritdoc/>
        public override bool HasValue => _internalOperation.HasValue;

        /// <summary>
        /// Gets the operation ID from the Operation-Location header of the operation response.
        /// This operation ID can be used with GetResultFile and DeleteResult methods.
        /// </summary>
        // SDK-EXT: Return the Operation-Location ID extracted from Analyze* protocol method calls.
        public override string Id => _operationId ?? throw new InvalidOperationException(OperationIdNotFoundErrorMessage);

        /// <inheritdoc/>
        public override bool HasCompleted => _internalOperation.HasCompleted;

        /// <inheritdoc/>
        public override Response GetRawResponse()
        {
            return _internalOperation.GetRawResponse();
        }

        /// <inheritdoc/>
        public override Response UpdateStatus(CancellationToken cancellationToken = default)
        {
            return _internalOperation.UpdateStatus(cancellationToken);
        }

        /// <inheritdoc/>
        public override async ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default)
        {
            return await _internalOperation.UpdateStatusAsync(cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public override Azure.Core.RehydrationToken? GetRehydrationToken()
        {
            return _internalOperation.GetRehydrationToken();
        }

        /// <inheritdoc/>
        public override ValueTask<Response<BinaryData>> WaitForCompletionAsync(CancellationToken cancellationToken = default)
        {
            return _internalOperation.WaitForCompletionAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public override ValueTask<Response<BinaryData>> WaitForCompletionAsync(TimeSpan pollingInterval, CancellationToken cancellationToken)
        {
            return _internalOperation.WaitForCompletionAsync(pollingInterval, cancellationToken);
        }

        // The base sync loop uses public UpdateStatus, losing the protocol operation's ownership of pending responses.
        public override Response<BinaryData> WaitForCompletion(CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletion(cancellationToken);

        // Interval-based sync waits must preserve internal polling ownership through this ID-only decorator too.
        public override Response<BinaryData> WaitForCompletion(TimeSpan pollingInterval, CancellationToken cancellationToken) =>
            _internalOperation.WaitForCompletion(pollingInterval, cancellationToken);

        // Custom-delay waits otherwise fall back to the public poller and orphan detached pending responses.
        public override Response<BinaryData> WaitForCompletion(DelayStrategy delayStrategy, CancellationToken cancellationToken) =>
            _internalOperation.WaitForCompletion(delayStrategy, cancellationToken);

        // Async custom-delay waits need the same ownership-preserving delegation without changing Value or Id.
        public override ValueTask<Response<BinaryData>> WaitForCompletionAsync(DelayStrategy delayStrategy, CancellationToken cancellationToken) =>
            _internalOperation.WaitForCompletionAsync(delayStrategy, cancellationToken);

        // Raw sync waits must also avoid the ownership-losing inherited public UpdateStatus loop.
        public override Response WaitForCompletionResponse(CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponse(cancellationToken);

        // Preserve protocol ownership for interval-based raw sync waits.
        public override Response WaitForCompletionResponse(TimeSpan pollingInterval, CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponse(pollingInterval, cancellationToken);

        // Delegate custom-delay raw waits rather than consuming caller-owned public polling results.
        public override Response WaitForCompletionResponse(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponse(delayStrategy, cancellationToken);

        // Keep the raw async overloads delegated through all wrapper layers, without adding result conversion.
        public override ValueTask<Response> WaitForCompletionResponseAsync(CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponseAsync(cancellationToken);

        // Interval-based raw async waits must retain the wrapped operation's wait behavior as well.
        public override ValueTask<Response> WaitForCompletionResponseAsync(TimeSpan pollingInterval, CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponseAsync(pollingInterval, cancellationToken);

        // The inherited custom-delay raw async loop also loses internal polling ownership.
        public override ValueTask<Response> WaitForCompletionResponseAsync(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
            _internalOperation.WaitForCompletionResponseAsync(delayStrategy, cancellationToken);

        private string? GetOperationId()
        {
            var response = GetRawResponse();

            // The "Operation-Location" header contains the URL with the operation ID as the last path segment.
            // Extract the operation ID by parsing the URI and getting the last segment.
            if (response != null && response.Headers.TryGetValue("Operation-Location", out string? operationLocation))
            {
                if (Uri.TryCreate(operationLocation, UriKind.Absolute, out var uri))
                {
                    var segments = uri.Segments;
                    if (segments.Length > 0)
                    {
                        return segments[segments.Length - 1].TrimEnd('/');
                    }
                }
            }

            return null;
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.Pipeline;

namespace Azure.Core
{
    internal class ProtocolOperation<T> : Operation<T>, IOperation<T> where T : notnull
    {
        private readonly Func<Response, T> _resultSelector;
        private readonly OperationInternal<T> _operation;
        private readonly IOperation _nextLinkOperation;

        internal ProtocolOperation(ClientDiagnostics clientDiagnostics, HttpPipeline pipeline, Request request, Response response, OperationFinalStateVia finalStateVia, string scopeName, Func<Response, T> resultSelector)
        {
            _resultSelector = resultSelector;
            _nextLinkOperation = NextLinkOperationImplementation.Create(pipeline, request.Method, request.Uri.ToUri(), response, finalStateVia);
            _operation = new OperationInternal<T>(this, clientDiagnostics, response, scopeName);
        }

#pragma warning disable CA1822
        // This scenario is currently unsupported.
        // See: https://github.com/Azure/autorest.csharp/issues/2158.
        /// <inheritdoc />
        public override string Id => throw new NotSupportedException();
#pragma warning restore CA1822

        /// <inheritdoc />
        public override RehydrationToken? GetRehydrationToken() => ((IOperation<T>)this).GetRehydrationToken();

        RehydrationToken IOperation<T>.GetRehydrationToken() => _nextLinkOperation.GetRehydrationToken();

        /// <inheritdoc />
        public override T Value => _operation.Value;

        /// <inheritdoc />
        public override bool HasCompleted => _operation.HasCompleted;

        /// <inheritdoc />
        public override bool HasValue => _operation.HasValue;

        /// <inheritdoc />
        public override Response GetRawResponse() => _operation.RawResponse;

        /// <inheritdoc />
        public override Response UpdateStatus(CancellationToken cancellationToken = default) => _operation.UpdateStatus(cancellationToken);

        /// <inheritdoc />
        public override ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default) => _operation.UpdateStatusAsync(cancellationToken);

        /// <inheritdoc />
        public override ValueTask<Response<T>> WaitForCompletionAsync(CancellationToken cancellationToken = default) => _operation.WaitForCompletionAsync(cancellationToken);

        /// <inheritdoc />
        public override ValueTask<Response<T>> WaitForCompletionAsync(TimeSpan pollingInterval, CancellationToken cancellationToken = default) => _operation.WaitForCompletionAsync(pollingInterval, cancellationToken);

        // Use the owning internal wait for sync calls too; the public poller cannot track raw-response exposure.
        public override Response<T> WaitForCompletion(CancellationToken cancellationToken = default) => _operation.WaitForCompletion(cancellationToken);

        // Interval-based sync waits need the same response-ownership tracking as the default wait.
        public override Response<T> WaitForCompletion(TimeSpan pollingInterval, CancellationToken cancellationToken) => _operation.WaitForCompletion(pollingInterval, cancellationToken);

        async ValueTask<OperationState<T>> IOperation<T>.UpdateStateAsync(bool async, CancellationToken cancellationToken)
        {
            var state = await _nextLinkOperation.UpdateStateAsync(async, cancellationToken).ConfigureAwait(false);
            if (state.HasSucceeded)
            {
                try
                {
                    return OperationState<T>.Success(state.RawResponse, _resultSelector(state.RawResponse));
                }
                catch
                {
                    // Immediate completion reuses the caller-visible initial response rather than fetching an owned result.
                    if (_nextLinkOperation is NextLinkOperationImplementation)
                    {
                        state.RawResponse.Dispose();
                    }
                    throw;
                }
            }

            if (state.HasCompleted)
            {
                return OperationState<T>.Failure(state.RawResponse, state.OperationFailedException);
            }

            return OperationState<T>.Pending(state.RawResponse);
        }
    }
}

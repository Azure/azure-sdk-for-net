// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.Pipeline;

namespace Azure.Core
{
    /// <summary>
    /// Implementation of LRO polling logic.
    /// </summary>
    internal sealed class OperationPoller
    {
        // Factory implementations are internal to Azure.Core, but this shared poller also compiles into consumer assemblies.
        // Cache their exact runtime types so only known non-retaining strategies allow disposal after delay calculation.
        private static readonly Type s_fixedDelayStrategyType = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.Zero).GetType();
        private static readonly Type s_exponentialDelayStrategyType = DelayStrategy.CreateExponentialDelayStrategy().GetType();
        private readonly DelayStrategy _delayStrategy;

        public OperationPoller(DelayStrategy? strategy = null)
        {
            _delayStrategy = strategy ?? new FixedDelayWithNoJitterStrategy();
        }

        public ValueTask<Response> WaitForCompletionResponseAsync(Operation operation, TimeSpan? delayHint, CancellationToken cancellationToken)
            => WaitForCompletionAsync(true, operation, delayHint, cancellationToken);

        public Response WaitForCompletionResponse(Operation operation, TimeSpan? delayHint, CancellationToken cancellationToken)
            => WaitForCompletionAsync(false, operation, delayHint, cancellationToken).EnsureCompleted();

        public ValueTask<Response> WaitForCompletionResponseAsync(OperationInternalBase operation, TimeSpan? delayHint, CancellationToken cancellationToken)
            => WaitForCompletionAsync(true, operation, delayHint, cancellationToken);

        public Response WaitForCompletionResponse(OperationInternalBase operation, TimeSpan? delayHint, CancellationToken cancellationToken)
            => WaitForCompletionAsync(false, operation, delayHint, cancellationToken).EnsureCompleted();

        public async ValueTask<Response<T>> WaitForCompletionAsync<T>(Operation<T> operation, TimeSpan? delayHint, CancellationToken cancellationToken) where T : notnull
        {
            Response response = await WaitForCompletionAsync(true, operation, delayHint, cancellationToken).ConfigureAwait(false);
            return Response.FromValue(operation.Value, response);
        }

        public Response<T> WaitForCompletion<T>(Operation<T> operation, TimeSpan? delayHint, CancellationToken cancellationToken) where T : notnull
        {
            Response response = WaitForCompletionAsync(false, operation, delayHint, cancellationToken).EnsureCompleted();
            return Response.FromValue(operation.Value, response);
        }

        public async ValueTask<Response<T>> WaitForCompletionAsync<T>(OperationInternal<T> operation, TimeSpan? delayHint, CancellationToken cancellationToken) where T : notnull
        {
            Response response = await WaitForCompletionAsync(true, operation, delayHint, cancellationToken).ConfigureAwait(false);
            return Response.FromValue(operation.Value, response);
        }

        public Response<T> WaitForCompletion<T>(OperationInternal<T> operation, TimeSpan? delayHint, CancellationToken cancellationToken) where T : notnull
        {
            Response response = WaitForCompletionAsync(false, operation, delayHint, cancellationToken).EnsureCompleted();
            return Response.FromValue(operation.Value, response);
        }

        private async ValueTask<Response> WaitForCompletionAsync(bool async, Operation operation, TimeSpan? delayHint, CancellationToken cancellationToken)
        {
            // SDK-owned operations preserve internal polling ownership even when reached through a public wait overload.
            if (operation is IOperationInternal owningOperation)
            {
                return await WaitForCompletionAsync(async, owningOperation.OperationInternal, delayHint, cancellationToken).ConfigureAwait(false);
            }

            int retryNumber = 0;
            while (true)
            {
                // An arbitrary Operation exposes UpdateStatus responses and provides no ownership-transfer contract.
                Response response = async ? await operation.UpdateStatusAsync(cancellationToken).ConfigureAwait(false) : operation.UpdateStatus(cancellationToken);
                if (operation.HasCompleted)
                {
                    return operation.GetRawResponse();
                }

                var strategy = delayHint.HasValue ? new FixedDelayWithNoJitterStrategy(delayHint.Value) : _delayStrategy;
                await Delay(async, strategy.GetNextDelay(response, ++retryNumber), cancellationToken).ConfigureAwait(false);
            }
        }

        private async ValueTask<Response> WaitForCompletionAsync(bool async, OperationInternalBase operation, TimeSpan? delayHint, CancellationToken cancellationToken)
        {
            var strategy = delayHint.HasValue ? new FixedDelayWithNoJitterStrategy(delayHint.Value) : _delayStrategy;
            var strategyType = strategy.GetType();
            // Public callbacks can retain responses for comparison with later polls; those responses become caller-owned.
            bool preserveResponse = strategyType != s_fixedDelayStrategyType
                && strategyType != s_exponentialDelayStrategyType
                && strategyType != typeof(FixedDelayWithNoJitterStrategy)
                && strategyType != typeof(SequentialDelayStrategy);
            int retryNumber = 0;
            while (true)
            {
                TimeSpan delay;
                using (var responseLease = new OperationInternalBase.ResponseLease())
                {
                    Response response = await operation.UpdateStatusAsync(async, responseLease, cancellationToken).ConfigureAwait(false);
                    if (operation.HasCompleted)
                    {
                        return operation.RawResponse;
                    }

                    // A concurrent completion can skip delay calculation; do not abandon an unobserved response in that case.
                    if (preserveResponse)
                    {
                        responseLease.PreserveResponse();
                    }
                    delay = strategy.GetNextDelay(response, ++retryNumber);
                }
                await Delay(async, delay, cancellationToken).ConfigureAwait(false);
            }
        }

        private static async ValueTask Delay(bool async, TimeSpan delay, CancellationToken cancellationToken)
        {
            if (async)
            {
                await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
            }
            else if (cancellationToken.CanBeCanceled)
            {
                if (cancellationToken.WaitHandle.WaitOne(delay))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                }
            }
            else
            {
                Thread.Sleep(delay);
            }
        }
    }
}

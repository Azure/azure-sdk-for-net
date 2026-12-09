// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Security.ConfidentialLedger.Models;

namespace Azure.Security.ConfidentialLedger
{
    /// <summary>
    /// Tracks a ledger entry posted with
    /// <see cref="ConfidentialLedgerClient.PostLedgerEntry(WaitUntil, LedgerEntry, string, string, CancellationToken)"/>
    /// until it is committed. When the operation completes successfully, <see cref="Value"/> is the
    /// <see cref="LedgerWriteResult"/> of the posted ledger entry.
    /// </summary>
    public class PostLedgerEntryOperation : Operation<LedgerWriteResult>
    {
        private readonly LedgerEntryPollingOperation _operation;
        private readonly string _requestedCollectionId;

        internal PostLedgerEntryOperation(LedgerEntryPollingOperation operation, string requestedCollectionId)
        {
            _operation = operation;
            _requestedCollectionId = requestedCollectionId;
        }

        /// <summary> A constructor for mocking. </summary>
        protected PostLedgerEntryOperation()
        { }

        /// <inheritdoc />
        public override string Id => _operation.Id;

        /// <inheritdoc />
        public override bool HasCompleted => _operation.HasCompleted;

        /// <inheritdoc />
        public override bool HasValue => _operation.CompletedState.HasValue;

        /// <inheritdoc />
        public override LedgerWriteResult Value
        {
            get
            {
                if (!_operation.CompletedState.HasValue)
                {
                    throw new InvalidOperationException(_operation.HasCompleted
                        ? $"The ledger write operation '{Id}' did not complete successfully."
                        : $"The ledger write operation '{Id}' has not completed. Call WaitForCompletion or UpdateStatus until HasCompleted is true.");
                }

                string collectionId = _operation.CollectionId ?? _requestedCollectionId;
                LedgerWriteResult initialResult = _operation.InitialResult;
                if (initialResult != null)
                {
                    return initialResult.With(Id, collectionId);
                }

                return ConfidentialLedgerModelFactory.LedgerWriteResult(transactionId: Id, collectionId: collectionId);
            }
        }

        /// <inheritdoc />
        public override Response GetRawResponse() => _operation.GetRawResponse();

        /// <inheritdoc />
        public override Response UpdateStatus(CancellationToken cancellationToken = default) =>
            _operation.UpdateStatus(cancellationToken);

        /// <inheritdoc />
        public override ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default) =>
            _operation.UpdateStatusAsync(cancellationToken);

        /// <inheritdoc />
        public override Response<LedgerWriteResult> WaitForCompletion(CancellationToken cancellationToken = default)
        {
            Response response = _operation.WaitForCompletionResponse(cancellationToken);
            return Response.FromValue(Value, response);
        }

        /// <inheritdoc />
        public override async ValueTask<Response<LedgerWriteResult>> WaitForCompletionAsync(CancellationToken cancellationToken = default)
        {
            Response response = await _operation.WaitForCompletionResponseAsync(cancellationToken).ConfigureAwait(false);
            return Response.FromValue(Value, response);
        }
    }
}

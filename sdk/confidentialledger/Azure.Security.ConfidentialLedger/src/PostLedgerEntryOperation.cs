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

        /// <summary>
        /// Resumes tracking a previously started ledger write from its saved <see cref="Operation.Id"/>.
        /// </summary>
        /// <remarks>
        /// A Confidential Ledger transaction id (<c>{view}.{seqno}</c>, for example <c>2.15</c>) is polled through
        /// <c>GET /app/transactions/{transactionId}/status</c>. Any other value is treated as a Ledger Gateway
        /// operation id returned on a <c>202 Accepted</c> response, and is polled through
        /// <c>GET /app/operations/{operationId}</c>. This constructor performs no network I/O.
        /// </remarks>
        /// <param name="client"> The client used to poll the operation. </param>
        /// <param name="id"> The transaction id or Ledger Gateway operation id of the write to resume. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="client"/> or <paramref name="id"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="id"/> is an empty string. </exception>
        public PostLedgerEntryOperation(ConfidentialLedgerClient client, string id)
        {
            Argument.AssertNotNull(client, nameof(client));
            Argument.AssertNotNullOrEmpty(id, nameof(id));

            LedgerEntryPollingOperation.PollingMode mode = IsTransactionId(id)
                ? LedgerEntryPollingOperation.PollingMode.Direct
                : LedgerEntryPollingOperation.PollingMode.LedgerGateway;
            _operation = new LedgerEntryPollingOperation(client, id, mode);
        }

        /// <summary> A constructor for mocking. </summary>
        protected PostLedgerEntryOperation()
        { }

        private static bool IsTransactionId(string id)
        {
            int separator = id.IndexOf('.');
            return separator > 0
                && separator < id.Length - 1
                && IsDigits(id, 0, separator)
                && IsDigits(id, separator + 1, id.Length);
        }

        private static bool IsDigits(string value, int start, int end)
        {
            for (int i = start; i < end; i++)
            {
                if (value[i] < '0' || value[i] > '9')
                {
                    return false;
                }
            }
            return true;
        }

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
            _operation is null ? GetRawResponse() : _operation.UpdateStatus(cancellationToken);

        /// <inheritdoc />
        public override ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default) =>
            _operation is null ? new ValueTask<Response>(GetRawResponse()) : _operation.UpdateStatusAsync(cancellationToken);

        /// <inheritdoc />
        public override Response<LedgerWriteResult> WaitForCompletion(CancellationToken cancellationToken = default)
        {
            if (_operation is null)
            {
                return base.WaitForCompletion(cancellationToken);
            }

            Response response = _operation.WaitForCompletionResponse(cancellationToken);
            return Response.FromValue(Value, response);
        }

        /// <inheritdoc />
        public override async ValueTask<Response<LedgerWriteResult>> WaitForCompletionAsync(CancellationToken cancellationToken = default)
        {
            if (_operation is null)
            {
                return await base.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false);
            }

            Response response = await _operation.WaitForCompletionResponseAsync(cancellationToken).ConfigureAwait(false);
            return Response.FromValue(Value, response);
        }
    }
}

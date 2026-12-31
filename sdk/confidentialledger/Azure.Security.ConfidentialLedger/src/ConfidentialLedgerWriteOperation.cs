// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Security.ConfidentialLedger.Models;
using Azure.Security.Ledger;

namespace Azure.Security.ConfidentialLedger
{
    /// <summary> Tracks an accepted write on its original ledger until commitment. Polling never resubmits it. </summary>
    public class ConfidentialLedgerWriteOperation : Operation<ConfidentialLedgerWriteResult>
    {
        private readonly LedgerPoller<ConfidentialLedgerWriteResult> _poller;

        /// <summary> Initializes an operation for mocking. </summary>
        protected ConfidentialLedgerWriteOperation() { }

        /// <summary> Resumes an accepted write locally from a saved operation ID. </summary>
        /// <param name="client"> A set that still lists the original ledger. </param>
        /// <param name="id"> The qualified <see cref="Id"/>, not a bare transaction ID. </param>
        public ConfidentialLedgerWriteOperation(ConfidentialLedgerSetClient client, string id)
            : this(client?.Set ?? throw new ArgumentNullException(nameof(client)),
                ConfidentialLedgerEntryReference.Parse(id ?? throw new ArgumentNullException(nameof(id))))
        { }

        private ConfidentialLedgerWriteOperation(LedgerSet<ConfidentialLedgerClient> set, ConfidentialLedgerEntryReference reference)
            : this(set, set.Resume(reference.LedgerName, reference.TransactionId, reference.CollectionId)) { }

        internal ConfidentialLedgerWriteOperation(LedgerSet<ConfidentialLedgerClient> set, LedgerWrite write, CancellationToken cancellationToken = default)
        {
            if (write.Response != null && write.SubmissionError == null)
            {
                try
                {
                    if (write.Response.Status != 200 || write.TransactionId == null)
                    {
                        throw new InvalidDataException("The ledger did not return a valid transaction ID and write response.");
                    }
                    using var body = LedgerRequest.ReadJson(write.Response);
                    var result = LedgerWriteResult.DeserializeLedgerWriteResult(body.RootElement, ModelSerializationExtensions.WireOptions);
                    string expectedCollection = write.CollectionId ?? "subledger:0";
                    if (result?.CollectionId != expectedCollection)
                    {
                        write.ConflictingIds = result?.CollectionId != null;
                        throw new InvalidDataException("The ledger returned an invalid or conflicting collection.");
                    }
                    write.CollectionId = result.CollectionId;
                }
                catch (Exception error)
                {
                    // A fully buffered but malformed body may contain conflicting collection IDs.
                    if (error is JsonException)
                    {
                        write.ConflictingIds = true;
                    }
                    throw write.Failure(error, cancellationToken);
                }
            }
            write.FinishSubmission(cancellationToken);

            var reference = new ConfidentialLedgerEntryReference(write.Ledger.Name, write.TransactionId, write.CollectionId);
            Reference = reference;
            UncertainAttempts = write.UncertainAttempts;
            Id = reference.ToString();
            ConfidentialLedgerClient child = set.Get(reference.LedgerName).Client;
            _poller = new LedgerPoller<ConfidentialLedgerWriteResult>(write,
                () => child.CreateGetTransactionStatusRequest(reference.TransactionId, null),
                response => ReadStatus(write, response, reference), set.Diagnostics, nameof(ConfidentialLedgerWriteOperation));
        }

        private ConfidentialLedgerWriteResult ReadStatus(LedgerWrite write, Response response, ConfidentialLedgerEntryReference reference)
        {
            if (response.Status == 404 && write.ErrorCode == "InvalidTransactionId")
            {
                write.Outcome = LedgerWrite.State.Invalidated;
                throw write.Failure(null, default);
            }
            if (response.Status == 404 && write.ConsecutiveNotFound <= 3)
            {
                return null;
            }
            if (response.Status == 406)
            {
                return null;
            }
            if (response.Status != 200)
            {
                throw write.Failure(null, default);
            }
            using var body = LedgerRequest.ReadJson(response);
            var status = TransactionStatus.DeserializeTransactionStatus(body.RootElement, ModelSerializationExtensions.WireOptions);
            if (status == null || status.TransactionId != reference.TransactionId)
            {
                throw new InvalidDataException("The status response does not identify the accepted transaction.");
            }
            string state = status.State.ToString();
            if (string.Equals(state, TransactionState.Pending.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            if (!string.Equals(state, TransactionState.Committed.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("The ledger returned an unknown transaction state.");
            }
            return new ConfidentialLedgerWriteResult(reference, write.UncertainAttempts);
        }

        /// <summary> Gets the ledger-qualified ID for resumption. Store any uncertain attempts separately. </summary>
        public override string Id { get; }

        /// <summary> Gets the reference as soon as the write is accepted, before confirmation. </summary>
        public virtual ConfidentialLedgerEntryReference Reference { get; }

        /// <summary> Gets the ledger name for each earlier submission that may also have executed. </summary>
        public virtual IReadOnlyList<string> UncertainAttempts { get; }

        /// <inheritdoc/>
        public override bool HasCompleted => _poller.HasCompleted;

        /// <inheritdoc/>
        public override bool HasValue => _poller.HasValue;

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException"> The write has not yet completed. </exception>
        /// <exception cref="ConfidentialLedgerWriteException"> The accepted transaction was invalidated. </exception>
        public override ConfidentialLedgerWriteResult Value => _poller.Value;

        /// <inheritdoc/>
        public override Response GetRawResponse() => _poller.RawResponse;

        /// <inheritdoc/>
        public override Response UpdateStatus(CancellationToken cancellationToken = default) =>
            _poller.UpdateAsync(false, cancellationToken).EnsureCompleted();

        /// <inheritdoc/>
        public override ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default) =>
            _poller.UpdateAsync(true, cancellationToken);

        internal ValueTask<Response<ConfidentialLedgerWriteResult>> WaitAsync(bool async, LedgerBudget budget) =>
            _poller.WaitAsync(async, budget.Caller, budget: budget);

        /// <inheritdoc/>
        public override Response<ConfidentialLedgerWriteResult> WaitForCompletion(CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(false, cancellationToken).EnsureCompleted();

        /// <inheritdoc/>
        public override ValueTask<Response<ConfidentialLedgerWriteResult>> WaitForCompletionAsync(CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(true, cancellationToken);

        /// <inheritdoc/>
        public override Response<ConfidentialLedgerWriteResult> WaitForCompletion(TimeSpan pollingInterval, CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(false, cancellationToken, pollingInterval).EnsureCompleted();

        /// <inheritdoc/>
        public override ValueTask<Response<ConfidentialLedgerWriteResult>> WaitForCompletionAsync(TimeSpan pollingInterval, CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(true, cancellationToken, pollingInterval);

        /// <inheritdoc/>
        public override Response<ConfidentialLedgerWriteResult> WaitForCompletion(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(false, cancellationToken, strategy: delayStrategy).EnsureCompleted();

        /// <inheritdoc/>
        public override ValueTask<Response<ConfidentialLedgerWriteResult>> WaitForCompletionAsync(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(true, cancellationToken, strategy: delayStrategy);

        /// <inheritdoc/>
        public override Response WaitForCompletionResponse(CancellationToken cancellationToken = default) =>
            WaitForCompletion(cancellationToken).GetRawResponse();

        /// <inheritdoc/>
        public override Response WaitForCompletionResponse(TimeSpan pollingInterval, CancellationToken cancellationToken = default) =>
            WaitForCompletion(pollingInterval, cancellationToken).GetRawResponse();

        /// <inheritdoc/>
        public override Response WaitForCompletionResponse(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
            WaitForCompletion(delayStrategy, cancellationToken).GetRawResponse();

        /// <inheritdoc/>
        public override async ValueTask<Response> WaitForCompletionResponseAsync(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
            (await WaitForCompletionAsync(delayStrategy, cancellationToken).ConfigureAwait(false)).GetRawResponse();
    }
}

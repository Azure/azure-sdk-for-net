// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Security.Ledger;

namespace Azure.Security.CodeTransparency
{
    /// <summary> Tracks an accepted registration on its original ledger until a receipt is available. Polling never resubmits it. </summary>
    public class CodeTransparencyRegistrationOperation : Operation<CodeTransparencyRegistrationResult>
    {
        private readonly LedgerPoller<CodeTransparencyRegistrationResult> _poller;

        /// <summary> Initializes an operation for mocking. </summary>
        protected CodeTransparencyRegistrationOperation() { }

        /// <summary> Resumes an accepted registration locally from a saved operation ID. </summary>
        /// <param name="client"> A set that still lists the original ledger. </param>
        /// <param name="id"> The qualified <see cref="Id"/>, not a bare entry ID. </param>
        public CodeTransparencyRegistrationOperation(CodeTransparencySetClient client, string id)
            : this(client?.Set ?? throw new ArgumentNullException(nameof(client)),
                CodeTransparencyEntryReference.Parse(id ?? throw new ArgumentNullException(nameof(id))))
        { }

        private CodeTransparencyRegistrationOperation(LedgerSet<CodeTransparencyClient> set, CodeTransparencyEntryReference reference)
            : this(set, set.Resume(reference.LedgerName, reference.EntryId)) { }

        internal CodeTransparencyRegistrationOperation(LedgerSet<CodeTransparencyClient> set, LedgerWrite write, CancellationToken cancellationToken = default)
        {
            CodeTransparencyRegistrationResult initial = null;
            if (write.Response != null)
            {
                try
                {
                    if (write.Response.Status != 303 && write.Response.Status != 201)
                    {
                        throw new InvalidDataException("Unsupported registration response. The statement may already be registered.");
                    }
                    if (write.Response.Headers.Contains(LedgerRequest.IdHeader) && write.TransactionId == null)
                    {
                        throw new InvalidDataException("The registration returned a malformed transaction ID.");
                    }
                    if (write.Response.Status == 303 || write.Response.Headers.Contains("Location"))
                    {
                        ValidateLocation(write);
                    }
                    if (write.Response.Status == 201 && write.SubmissionError == null)
                    {
                        initial = ReadReceipt(write, write.Response);
                    }
                }
                catch (Exception error)
                {
                    throw write.Failure(write.SubmissionError ?? error, cancellationToken);
                }
                write.FinishSubmission(cancellationToken);
            }

            var reference = new CodeTransparencyEntryReference(write.Ledger.Name, write.TransactionId);
            Reference = reference;
            UncertainAttempts = write.UncertainAttempts;
            Id = reference.ToString();
            CodeTransparencyClient child = set.Get(reference.LedgerName).Client;
            _poller = new LedgerPoller<CodeTransparencyRegistrationResult>(write,
                () => child.CreateGetEntryRequest(reference.EntryId, null),
                response => ReadReceipt(write, response), set.Diagnostics, nameof(CodeTransparencyRegistrationOperation), initial);
        }

        private static void ValidateLocation(LedgerWrite write)
        {
            Uri location = LedgerEndpoint.ResolveLocation(write.Ledger.Endpoint, new Uri(write.Ledger.Endpoint, "/entries"), write.Response);
            const string prefix = "/entries/";
            if (!location.AbsolutePath.StartsWith(prefix, StringComparison.Ordinal) ||
                location.Query.Length != 0 && location.Query != "?api-version=2026-03-26")
            {
                throw new InvalidDataException("Invalid registration location.");
            }
            string entryId = location.AbsolutePath.Substring(prefix.Length);
            if (!LedgerEndpoint.IsTransactionId(entryId) || write.Response.Status == 303 && write.TransactionId == null)
            {
                throw new InvalidDataException("The registration response is missing a valid entry ID.");
            }
            CheckId(write, entryId);
        }

        private static void CheckId(LedgerWrite write, string entryId)
        {
            if (write.TransactionId != null && write.TransactionId != entryId)
            {
                // A mismatched GET cannot erase a locator already established by the POST.
                write.ConflictingIds = write.Request.Accepted;
                throw new InvalidDataException("Conflicting registration identifiers.");
            }
            write.TransactionId = entryId;
        }

        private static CodeTransparencyRegistrationResult ReadReceipt(LedgerWrite write, Response response)
        {
            if (response.Status == 302)
            {
                return null;
            }
            if (response.Status == 404 && write.ErrorCode == "TransactionInvalid" &&
                response.Headers.ContentType?.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) != true)
            {
                write.Outcome = LedgerWrite.State.Invalidated;
            }
            if (response.Status != 200 && !(response.Status == 201 && write.Request.Accepted))
            {
                throw write.Failure(null, default);
            }
            BinaryData receipt = response.Content;
            string id = CcfReceipt.GetRegistrationTransactionId(receipt.ToArray());
            if (!LedgerEndpoint.IsTransactionId(id))
            {
                throw new InvalidDataException("The registration receipt does not identify an entry.");
            }
            CheckId(write, id);
            return new CodeTransparencyRegistrationResult(
                new CodeTransparencyEntryReference(write.Ledger.Name, id), receipt, write.UncertainAttempts);
        }

        /// <summary> Gets the ledger-qualified ID for resumption. Store any uncertain attempts separately. </summary>
        public override string Id { get; }

        /// <summary> Gets the reference as soon as the registration is accepted, before receipt retrieval. </summary>
        public virtual CodeTransparencyEntryReference Reference { get; }

        /// <summary> Gets the ledger name for each earlier submission that may also have executed. </summary>
        public virtual IReadOnlyList<string> UncertainAttempts { get; }

        /// <inheritdoc/>
        public override bool HasCompleted => _poller.HasCompleted;

        /// <inheritdoc/>
        public override bool HasValue => _poller.HasValue;

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException"> The registration has not yet completed. </exception>
        /// <exception cref="CodeTransparencyRegistrationException"> The accepted transaction was invalidated. </exception>
        public override CodeTransparencyRegistrationResult Value => _poller.Value;

        /// <inheritdoc/>
        public override Response GetRawResponse() => _poller.RawResponse;

        /// <inheritdoc/>
        public override Response UpdateStatus(CancellationToken cancellationToken = default) =>
            _poller.UpdateAsync(false, cancellationToken).EnsureCompleted();

        /// <inheritdoc/>
        public override ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default) =>
            _poller.UpdateAsync(true, cancellationToken);

        internal ValueTask<Response<CodeTransparencyRegistrationResult>> WaitAsync(bool async, LedgerBudget budget) =>
            _poller.WaitAsync(async, budget.Caller, budget: budget);

        /// <inheritdoc/>
        public override Response<CodeTransparencyRegistrationResult> WaitForCompletion(CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(false, cancellationToken).EnsureCompleted();

        /// <inheritdoc/>
        public override ValueTask<Response<CodeTransparencyRegistrationResult>> WaitForCompletionAsync(CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(true, cancellationToken);

        /// <inheritdoc/>
        public override Response<CodeTransparencyRegistrationResult> WaitForCompletion(TimeSpan pollingInterval, CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(false, cancellationToken, pollingInterval).EnsureCompleted();

        /// <inheritdoc/>
        public override ValueTask<Response<CodeTransparencyRegistrationResult>> WaitForCompletionAsync(TimeSpan pollingInterval, CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(true, cancellationToken, pollingInterval);

        /// <inheritdoc/>
        public override Response<CodeTransparencyRegistrationResult> WaitForCompletion(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
            _poller.WaitAsync(false, cancellationToken, strategy: delayStrategy).EnsureCompleted();

        /// <inheritdoc/>
        public override ValueTask<Response<CodeTransparencyRegistrationResult>> WaitForCompletionAsync(DelayStrategy delayStrategy, CancellationToken cancellationToken = default) =>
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

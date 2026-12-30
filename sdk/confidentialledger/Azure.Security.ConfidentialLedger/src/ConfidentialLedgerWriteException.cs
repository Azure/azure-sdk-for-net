// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using Azure.Core;
using Azure.Security.Ledger;

namespace Azure.Security.ConfidentialLedger
{
    /// <summary> Describes a failed set write, including any information needed for reconciliation. </summary>
    public sealed class ConfidentialLedgerWriteException : RequestFailedException
    {
        /// <summary> Creates a write failure for testing application recovery. </summary>
        /// <param name="failure"> Supplies the status, message, error code, inner exception and service response. </param>
        /// <param name="outcome"> The last submission's outcome. </param>
        /// <param name="phase"> The failure phase. See <see cref="Phase"/>. </param>
        /// <param name="reference"> The recovered reference, if available. Supplies the ledger name and transaction ID. </param>
        /// <param name="ledgerName"> The selected ledger if no reference was recovered. </param>
        /// <param name="transactionId"> The observed transaction ID if no reference was recovered. </param>
        /// <param name="uncertainAttempts"> One ledger name per potentially executed submission, in order. </param>
        public ConfidentialLedgerWriteException(RequestFailedException failure, ConfidentialLedgerWriteOutcome outcome, string phase,
            ConfidentialLedgerEntryReference reference = null, string ledgerName = null, string transactionId = null,
            IEnumerable<string> uncertainAttempts = null)
            : base(failure?.Status ?? throw new ArgumentNullException(nameof(failure)), failure.Message, failure.ErrorCode, failure.InnerException)
        {
            Argument.AssertNotNullOrEmpty(phase, nameof(phase));
            if (reference != null && (ledgerName != null || transactionId != null))
            {
                throw new ArgumentException("Specify a reference or separate identifiers, not both.", nameof(reference));
            }
            LedgerName = reference?.LedgerName ?? ledgerName;
            Phase = phase;
            Outcome = outcome;
            ServiceResponse = failure.GetRawResponse();
            TransactionId = reference?.TransactionId ?? transactionId;
            Reference = reference;
            UncertainAttempts = uncertainAttempts?.ToList().AsReadOnly() ?? (IReadOnlyList<string>)Array.Empty<string>();
        }

        internal ConfidentialLedgerWriteException(LedgerWrite write, Exception cause)
            : base(write.Status, write.Message, write.ErrorCode, cause)
        {
            LedgerName = write.Ledger?.Name;
            Phase = write.Request.Phase;
            Outcome = (ConfidentialLedgerWriteOutcome)write.Outcome;
            ServiceResponse = write.ServiceResponse;
            TransactionId = write.TransactionId;
            if (TransactionId != null && !write.ConflictingIds)
            {
                Reference = new ConfidentialLedgerEntryReference(LedgerName, TransactionId, write.CollectionId);
            }
            UncertainAttempts = write.UncertainAttempts;
        }

        /// <summary> Gets the ledger name, if a destination was selected. </summary>
        public string LedgerName { get; }

        /// <summary> Gets the failure phase: <c>Select</c> (writer selection), <c>Identity</c> (ledger identity lookup),
        /// <c>Authenticate</c> (request authorization), <c>Submit</c> (append) or <c>Poll</c> (commitment check). </summary>
        public string Phase { get; }

        /// <summary> Gets the last submission's outcome. </summary>
        public ConfidentialLedgerWriteOutcome Outcome { get; }

        /// <summary> Gets the original transaction ID when available. </summary>
        public string TransactionId { get; }

        /// <summary> Gets the entry reference if an unambiguous locator was recovered. </summary>
        public ConfidentialLedgerEntryReference Reference { get; }

        /// <summary> Gets one ledger name per potentially executed submission, including the last one if uncertain. </summary>
        public IReadOnlyList<string> UncertainAttempts { get; }

        /// <summary> Gets the service response, if available. </summary>
        public Response ServiceResponse { get; }
    }
}

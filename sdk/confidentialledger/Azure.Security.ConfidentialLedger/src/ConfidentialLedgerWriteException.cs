// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure.Security.Ledger;

namespace Azure.Security.ConfidentialLedger
{
    /// <summary> Describes a failed set write, including any information needed for reconciliation. </summary>
    public sealed class ConfidentialLedgerWriteException : RequestFailedException
    {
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

        /// <summary> Gets the phase in which the failure occurred. </summary>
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

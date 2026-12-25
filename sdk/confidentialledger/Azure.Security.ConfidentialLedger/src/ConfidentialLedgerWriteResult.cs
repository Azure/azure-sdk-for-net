// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using Azure.Security.ConfidentialLedger.Models;

namespace Azure.Security.ConfidentialLedger
{
    /// <summary> A committed ledger write and its origin. </summary>
    public sealed class ConfidentialLedgerWriteResult
    {
        internal ConfidentialLedgerWriteResult(ConfidentialLedgerEntryReference reference, IReadOnlyList<string> uncertainAttempts)
        {
            Reference = reference;
            WriteResult = ConfidentialLedgerModelFactory.LedgerWriteResult(reference.TransactionId, reference.CollectionId);
            UncertainAttempts = uncertainAttempts;
        }

        /// <summary> Gets the reference to the committed entry. </summary>
        public ConfidentialLedgerEntryReference Reference { get; }

        /// <summary> Gets the native ledger write result. </summary>
        public LedgerWriteResult WriteResult { get; }

        /// <summary> Gets the ledger name for each earlier submission that may also have executed, in attempt order. </summary>
        public IReadOnlyList<string> UncertainAttempts { get; }
    }
}

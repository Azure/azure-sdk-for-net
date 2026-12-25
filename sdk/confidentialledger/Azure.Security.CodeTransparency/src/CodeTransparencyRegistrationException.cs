// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure.Security.Ledger;

namespace Azure.Security.CodeTransparency
{
    /// <summary> Describes a failed set registration, including any information needed for reconciliation. </summary>
    public sealed class CodeTransparencyRegistrationException : RequestFailedException
    {
        internal CodeTransparencyRegistrationException(LedgerWrite write, Exception cause)
            : base(write.Status, write.Message, write.ErrorCode, cause)
        {
            LedgerName = write.Ledger?.Name;
            Phase = write.Request.Phase;
            Outcome = (CodeTransparencyRegistrationOutcome)write.Outcome;
            ServiceResponse = write.ServiceResponse;
            EntryId = write.TransactionId;
            if (EntryId != null && !write.ConflictingIds)
            {
                Reference = new CodeTransparencyEntryReference(LedgerName, EntryId);
            }
            UncertainAttempts = write.UncertainAttempts;
        }

        /// <summary> Gets the ledger name, if a destination was selected. </summary>
        public string LedgerName { get; }

        /// <summary> Gets the phase in which the failure occurred. </summary>
        public string Phase { get; }

        /// <summary> Gets the last submission's outcome. </summary>
        public CodeTransparencyRegistrationOutcome Outcome { get; }

        /// <summary> Gets the original entry ID when available. </summary>
        public string EntryId { get; }

        /// <summary> Gets the entry reference if an unambiguous locator was recovered. </summary>
        public CodeTransparencyEntryReference Reference { get; }

        /// <summary> Gets one ledger name per potentially executed submission, including the last one if uncertain. </summary>
        public IReadOnlyList<string> UncertainAttempts { get; }

        /// <summary> Gets the service response, if available. </summary>
        public Response ServiceResponse { get; }
    }
}

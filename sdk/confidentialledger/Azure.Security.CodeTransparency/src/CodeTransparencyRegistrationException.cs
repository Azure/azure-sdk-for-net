// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using Azure.Security.Ledger;

namespace Azure.Security.CodeTransparency
{
    /// <summary> Describes a failed set registration, including any information needed for reconciliation. </summary>
    public sealed class CodeTransparencyRegistrationException : RequestFailedException
    {
        /// <summary> Creates a registration failure for testing application recovery. </summary>
        /// <param name="failure"> Supplies the status, message, error code, inner exception and service response. </param>
        /// <param name="outcome"> The last submission's outcome. </param>
        /// <param name="phase"> The phase in which the registration failed. </param>
        /// <param name="reference"> The recovered reference, if available. Supplies the ledger name and entry ID. </param>
        /// <param name="ledgerName"> The selected ledger if no reference was recovered. </param>
        /// <param name="entryId"> The observed entry ID if no reference was recovered. </param>
        /// <param name="uncertainAttempts"> One ledger name per potentially executed submission, in order. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="failure"/> is null. </exception>
        /// <exception cref="ArgumentException"> The outcome or phase is undefined, or both a reference and separate identifiers were supplied. </exception>
        public CodeTransparencyRegistrationException(RequestFailedException failure, CodeTransparencyRegistrationOutcome outcome, CodeTransparencyRegistrationPhase phase,
            CodeTransparencyEntryReference reference = null, string ledgerName = null, string entryId = null,
            IEnumerable<string> uncertainAttempts = null)
            : base(failure?.Status ?? throw new ArgumentNullException(nameof(failure)), failure.Message, failure.ErrorCode, failure.InnerException)
        {
            Azure.Core.Argument.AssertEnumDefined(typeof(CodeTransparencyRegistrationOutcome), outcome, nameof(outcome));
            Azure.Core.Argument.AssertEnumDefined(typeof(CodeTransparencyRegistrationPhase), phase, nameof(phase));
            if (reference != null && (ledgerName != null || entryId != null))
            {
                throw new ArgumentException("Specify a reference or separate identifiers, not both.", nameof(reference));
            }
            LedgerName = reference?.LedgerName ?? ledgerName;
            Phase = phase;
            Outcome = outcome;
            ServiceResponse = failure.GetRawResponse();
            EntryId = reference?.EntryId ?? entryId;
            Reference = reference;
            UncertainAttempts = uncertainAttempts?.ToList().AsReadOnly() ?? (IReadOnlyList<string>)Array.Empty<string>();
        }

        internal CodeTransparencyRegistrationException(LedgerWrite write, Exception cause)
            : base(write.Status, write.Message, write.ErrorCode, cause)
        {
            LedgerName = write.Ledger?.Name;
            Phase = (CodeTransparencyRegistrationPhase)write.Request.Phase;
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

        /// <summary> Gets the phase in which the registration failed. </summary>
        public CodeTransparencyRegistrationPhase Phase { get; }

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

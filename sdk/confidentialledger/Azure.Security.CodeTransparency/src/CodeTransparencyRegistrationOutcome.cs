// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Security.Ledger;

namespace Azure.Security.CodeTransparency
{
    /// <summary> Outcome of the last submission. Earlier uncertain attempts must be reconciled separately. </summary>
    public enum CodeTransparencyRegistrationOutcome
    {
        /// <summary> This attempt failed before submission for execution. A node may have received and redirected the request. </summary>
        NotSubmitted = LedgerWrite.State.NotSubmitted,
        /// <summary> The service rejected the request. </summary>
        Rejected = LedgerWrite.State.Rejected,
        /// <summary> The registration may have executed. </summary>
        Uncertain = LedgerWrite.State.Uncertain,
        /// <summary> Acceptance was observed but the receipt was not obtained. Do not resubmit. </summary>
        Accepted = LedgerWrite.State.Accepted,
        /// <summary> The accepted transaction cannot commit. </summary>
        Invalidated = LedgerWrite.State.Invalidated
    }
}

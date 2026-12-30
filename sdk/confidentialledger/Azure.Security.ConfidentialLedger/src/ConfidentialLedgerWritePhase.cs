// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Security.Ledger;

namespace Azure.Security.ConfidentialLedger
{
    /// <summary> The phase of a ledger set write in which a failure occurred. </summary>
    public enum ConfidentialLedgerWritePhase
    {
        /// <summary> Selecting a ledger for the write. </summary>
        Select = LedgerWrite.Phase.Select,
        /// <summary> Looking up the ledger identity. </summary>
        Identity = LedgerWrite.Phase.Identity,
        /// <summary> Authorizing the request. </summary>
        Authenticate = LedgerWrite.Phase.Authenticate,
        /// <summary> Submitting the ledger entry. </summary>
        Submit = LedgerWrite.Phase.Submit,
        /// <summary> Checking whether the accepted transaction committed. </summary>
        Poll = LedgerWrite.Phase.Poll
    }
}

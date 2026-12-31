// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Security.Ledger;

namespace Azure.Security.CodeTransparency
{
    /// <summary> The phase of a ledger set registration in which a failure occurred. </summary>
    public enum CodeTransparencyRegistrationPhase
    {
        /// <summary> Selecting a ledger for the registration. </summary>
        Select = LedgerWrite.Phase.Select,
        /// <summary> Looking up the ledger identity. </summary>
        Identity = LedgerWrite.Phase.Identity,
        /// <summary> Authorizing the request. </summary>
        Authenticate = LedgerWrite.Phase.Authenticate,
        /// <summary> Submitting the signed statement. </summary>
        Submit = LedgerWrite.Phase.Submit,
        /// <summary> Retrieving the receipt for the accepted registration. </summary>
        Poll = LedgerWrite.Phase.Poll
    }
}

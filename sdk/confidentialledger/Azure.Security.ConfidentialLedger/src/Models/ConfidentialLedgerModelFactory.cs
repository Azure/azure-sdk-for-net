// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using Azure.Security.ConfidentialLedger.Certificate;

namespace Azure.Security.ConfidentialLedger.Models
{
    public static partial class ConfidentialLedgerModelFactory
    {
        /// <summary> Creates a committed set write result for mocking. </summary>
        /// <param name="reference"> The reference to the entry. </param>
        /// <param name="uncertainAttempts"> Ledger names for earlier uncertain submissions. </param>
        public static ConfidentialLedgerWriteResult ConfidentialLedgerWriteResult(ConfidentialLedgerEntryReference reference, IEnumerable<string> uncertainAttempts = null) =>
            new(reference ?? throw new ArgumentNullException(nameof(reference)), uncertainAttempts?.ToList().AsReadOnly() ?? (IReadOnlyList<string>)Array.Empty<string>());

        /// <summary> Initializes a new instance of <see cref="Certificate.LedgerIdentityInformation"/>. </summary>
        /// <param name="ledgerId"> Id for the ledger. </param>
        /// <param name="ledgerTlsCertificate"> PEM-encoded certificate used for TLS by the Confidential Ledger. </param>
        /// <returns> A new <see cref="Certificate.LedgerIdentityInformation"/> instance for mocking. </returns>
        public static LedgerIdentityInformation LedgerIdentityInformation(string ledgerId = default, string ledgerTlsCertificate = default) =>
            new LedgerIdentityInformation(ledgerId, ledgerTlsCertificate, new Dictionary<string, System.BinaryData>());
    }
}

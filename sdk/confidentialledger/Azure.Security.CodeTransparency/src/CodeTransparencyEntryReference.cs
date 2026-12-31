// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Azure.Security.Ledger;

namespace Azure.Security.CodeTransparency
{
    /// <summary> Identifies a registration on its original ledger. A locator is not a receipt or proof of registration. </summary>
    public sealed class CodeTransparencyEntryReference
    {
        /// <summary> Creates a reference when the original ledger is known. </summary>
        /// <param name="ledgerName"> The ledger name, not a URL or node name. </param>
        /// <param name="entryId"> The native entry ID. </param>
        public CodeTransparencyEntryReference(string ledgerName, string entryId)
        {
            Argument.AssertNotNull(ledgerName, nameof(ledgerName));
            Argument.AssertNotNull(entryId, nameof(entryId));
            if (!LedgerEndpoint.IsName(ledgerName))
            {
                throw new ArgumentException("Invalid ledger name.", nameof(ledgerName));
            }
            if (!LedgerEndpoint.IsTransactionId(entryId))
            {
                throw new ArgumentException("Invalid registration entry ID.", nameof(entryId));
            }
            LedgerName = ledgerName.ToLowerInvariant();
            EntryId = entryId;
        }

        /// <summary> Gets the name of the original ledger. </summary>
        public string LedgerName { get; }

        /// <summary> Gets the native entry ID, unique only within its ledger. </summary>
        public string EntryId { get; }

        /// <summary> Returns a versioned locator suitable for storage. </summary>
        public override string ToString() => LedgerEndpoint.EncodeReference("MST", LedgerName, EntryId);

        /// <summary> Reads a saved reference locally. Membership is checked when the reference is used. </summary>
        /// <param name="value"> The value returned by <see cref="ToString"/>. </param>
        /// <exception cref="FormatException"> The value is not a supported Code Transparency reference. </exception>
        public static CodeTransparencyEntryReference Parse(string value)
        {
            var reference = LedgerEndpoint.ParseReference(value, "MST");
            return new CodeTransparencyEntryReference(reference.Ledger, reference.Id);
        }
    }
}

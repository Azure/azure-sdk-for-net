// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Azure.Security.Ledger;

namespace Azure.Security.ConfidentialLedger
{
    /// <summary> Identifies an entry on its original ledger. A locator is not proof of commitment or integrity. </summary>
    public sealed class ConfidentialLedgerEntryReference
    {
        /// <summary> Creates a reference when the original ledger is known. </summary>
        /// <param name="ledgerName"> The ledger name, not a URL or node name. </param>
        /// <param name="transactionId"> The native transaction ID. </param>
        /// <param name="collectionId"> The collection ID, or null when using the service default. </param>
        public ConfidentialLedgerEntryReference(string ledgerName, string transactionId, string collectionId = null)
        {
            Argument.AssertNotNull(ledgerName, nameof(ledgerName));
            Argument.AssertNotNull(transactionId, nameof(transactionId));
            if (!LedgerEndpoint.IsName(ledgerName))
            {
                throw new ArgumentException("Invalid ledger name.", nameof(ledgerName));
            }
            if (!LedgerEndpoint.IsTransactionId(transactionId))
            {
                throw new ArgumentException("Invalid ledger transaction ID.", nameof(transactionId));
            }
            LedgerName = ledgerName.ToLowerInvariant();
            TransactionId = transactionId;
            CollectionId = collectionId;
        }

        /// <summary> Gets the name of the original ledger. </summary>
        public string LedgerName { get; }

        /// <summary> Gets the native transaction ID, unique only within its ledger. </summary>
        public string TransactionId { get; }

        /// <summary> Gets the collection ID, or null for an implicit default when no collection was returned. </summary>
        public string CollectionId { get; }

        /// <summary> Returns a versioned locator suitable for storage. Do not log it. </summary>
        public override string ToString() => LedgerEndpoint.EncodeReference("ACL", LedgerName, TransactionId, CollectionId);

        /// <summary> Reads a saved reference locally. Membership is checked when the reference is used. </summary>
        /// <param name="value"> The value returned by <see cref="ToString"/>. </param>
        /// <exception cref="FormatException"> The value is not a supported Confidential Ledger reference. </exception>
        public static ConfidentialLedgerEntryReference Parse(string value)
        {
            var reference = LedgerEndpoint.ParseReference(value, "ACL");
            return new ConfidentialLedgerEntryReference(reference.Ledger, reference.Id, reference.Collection);
        }
    }
}

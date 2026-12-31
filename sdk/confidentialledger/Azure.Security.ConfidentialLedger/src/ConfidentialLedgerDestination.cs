// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Security.Ledger;

namespace Azure.Security.ConfidentialLedger
{
    /// <summary> A ledger and its eligibility for automatic writes. This does not grant or revoke access. </summary>
    public sealed class ConfidentialLedgerDestination
    {
        private ConfidentialLedgerDestination(Uri endpoint, bool isWriter)
        {
            LedgerName = LedgerEndpoint.GetName(endpoint);
            Endpoint = endpoint;
            IsWriter = isWriter;
        }

        /// <summary> Gets the canonical base endpoint, not a primary node. </summary>
        public Uri Endpoint { get; }

        /// <summary> Gets the ledger name derived from the endpoint. </summary>
        public string LedgerName { get; }

        /// <summary> Gets whether the ledger participates in automatic write selection. </summary>
        public bool IsWriter { get; }

        /// <summary> Includes a ledger in automatic write selection. </summary>
        /// <param name="endpoint"> The HTTPS base endpoint of an Azure public cloud ledger. </param>
        public static ConfidentialLedgerDestination ReadWrite(Uri endpoint) => new(endpoint, true);

        /// <summary> Excludes a ledger from automatic selection. Explicit writes can still target it. </summary>
        /// <param name="endpoint"> The HTTPS base endpoint of an Azure public cloud ledger. </param>
        public static ConfidentialLedgerDestination Read(Uri endpoint) => new(endpoint, false);
    }
}

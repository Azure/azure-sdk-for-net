// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Security.Ledger;

namespace Azure.Security.CodeTransparency
{
    /// <summary> A ledger and its eligibility for automatic registrations. This does not grant or revoke access. </summary>
    public sealed class CodeTransparencyDestination
    {
        private CodeTransparencyDestination(Uri endpoint, bool isWriter)
        {
            LedgerName = LedgerEndpoint.GetName(endpoint);
            Endpoint = endpoint;
            IsWriter = isWriter;
        }

        /// <summary> Gets the canonical base endpoint, not a primary node. </summary>
        public Uri Endpoint { get; }

        /// <summary> Gets the ledger name derived from the endpoint. </summary>
        public string LedgerName { get; }

        /// <summary> Gets whether the ledger participates in automatic registration selection. </summary>
        public bool IsWriter { get; }

        /// <summary> Includes a ledger in automatic registration selection. </summary>
        /// <param name="endpoint"> The HTTPS base endpoint of an Azure public cloud ledger. </param>
        public static CodeTransparencyDestination ReadWrite(Uri endpoint) => new(endpoint, true);

        /// <summary> Excludes a ledger from automatic selection. Explicit registrations can still target it. </summary>
        /// <param name="endpoint"> The HTTPS base endpoint of an Azure public cloud ledger. </param>
        public static CodeTransparencyDestination Read(Uri endpoint) => new(endpoint, false);
    }
}

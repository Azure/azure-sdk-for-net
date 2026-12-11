// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Security.ConfidentialLedger.Models
{
    public readonly partial struct LedgerEndpointMode
    {
        /// <summary> Read-write mode. </summary>
        [CodeGenMember("Readwrite")]
        public static LedgerEndpointMode ReadWrite { get; } = new LedgerEndpointMode(ReadwriteValue);

        /// <summary> Read-only mode. </summary>
        [CodeGenMember("Readonly")]
        public static LedgerEndpointMode ReadOnly { get; } = new LedgerEndpointMode(ReadonlyValue);
    }
}

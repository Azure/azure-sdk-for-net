// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;

namespace Azure.Security.CodeTransparency
{
    /// <summary> A completed registration and its receipt. Receiving a receipt does not verify it. </summary>
    public sealed class CodeTransparencyRegistrationResult
    {
        internal CodeTransparencyRegistrationResult(CodeTransparencyEntryReference reference, BinaryData receipt, IReadOnlyList<string> uncertainAttempts)
        {
            Reference = reference;
            Receipt = receipt;
            UncertainAttempts = uncertainAttempts;
        }

        /// <summary> Gets the reference to the registered entry. </summary>
        public CodeTransparencyEntryReference Reference { get; }

        /// <summary> Gets the raw receipt to verify against the signed statement and the expected issuer's trusted keys. </summary>
        public BinaryData Receipt { get; }

        /// <summary> Gets the ledger name for each earlier submission that may also have executed, in attempt order. </summary>
        public IReadOnlyList<string> UncertainAttempts { get; }
    }
}

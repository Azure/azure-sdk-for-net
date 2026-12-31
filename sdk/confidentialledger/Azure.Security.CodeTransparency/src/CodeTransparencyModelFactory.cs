// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;

namespace Azure.Security.CodeTransparency
{
    /// <summary> Model factory for models. </summary>
    public static partial class CodeTransparencyModelFactory
    {
        /// <summary> Creates a completed registration result for mocking. </summary>
        /// <param name="reference"> The reference to the entry. </param>
        /// <param name="receipt"> The registration receipt. </param>
        /// <param name="uncertainAttempts"> Ledger names for earlier uncertain submissions. </param>
        public static CodeTransparencyRegistrationResult CodeTransparencyRegistrationResult(CodeTransparencyEntryReference reference, BinaryData receipt, IEnumerable<string> uncertainAttempts = null) =>
            new(reference ?? throw new ArgumentNullException(nameof(reference)), receipt ?? throw new ArgumentNullException(nameof(receipt)),
                uncertainAttempts?.ToList().AsReadOnly() ?? (IReadOnlyList<string>)Array.Empty<string>());

        /// <summary> Initializes a new instance of <see cref="Azure.Security.CodeTransparency.ServiceIdentityResult"/> for mocking. </summary>
        /// <param name="ledgerTlsCertificate"> String representing the service certificate. </param>
        /// <returns> A new <see cref="Azure.Security.CodeTransparency.ServiceIdentityResult"/> instance for mocking. </returns>
        public static ServiceIdentityResult ServiceIdentityResult(string ledgerTlsCertificate)
            => new ServiceIdentityResult(ledgerTlsCertificate);
    }
}

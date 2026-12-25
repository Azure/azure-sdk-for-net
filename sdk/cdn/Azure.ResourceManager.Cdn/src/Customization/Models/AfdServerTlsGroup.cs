// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ComponentModel;

namespace Azure.ResourceManager.Cdn.Models
{
    public readonly partial struct AfdServerTlsGroup
    {
        // Preserve the spelling shipped in Azure.ResourceManager.Cdn 1.6.0.
        /// <inheritdoc cref="Secp256r1MlKem768"/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static AfdServerTlsGroup SecP256r1MLKEM768 => Secp256r1MlKem768;

        // Preserve the spelling shipped in Azure.ResourceManager.Cdn 1.6.0.
        /// <inheritdoc cref="Secp384r1MlKem1024"/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static AfdServerTlsGroup SecP384r1MLKEM1024 => Secp384r1MlKem1024;

        // Preserve the spelling shipped in Azure.ResourceManager.Cdn 1.6.0.
        /// <inheritdoc cref="X25519MlKem768"/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static AfdServerTlsGroup X25519MLKEM768 => X25519MlKem768;
    }
}

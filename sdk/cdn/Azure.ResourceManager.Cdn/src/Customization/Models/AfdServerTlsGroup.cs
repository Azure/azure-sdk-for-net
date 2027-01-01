// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Cdn.Models
{
    public readonly partial struct AfdServerTlsGroup
    {
        // Preserve the 1.6.0 spelling; exposing both spellings breaks case-insensitive lookup.
        /// <summary> Hybrid post-quantum group combining secp256r1 with ML-KEM-768. </summary>
        [CodeGenMember("Secp256r1MlKem768")]
        public static AfdServerTlsGroup SecP256r1MLKEM768 { get; } = new AfdServerTlsGroup(Secp256r1MlKem768Value);

        // Preserve the 1.6.0 spelling; exposing both spellings breaks case-insensitive lookup.
        /// <summary> Hybrid post-quantum group combining secp384r1 with ML-KEM-1024. </summary>
        [CodeGenMember("Secp384r1MlKem1024")]
        public static AfdServerTlsGroup SecP384r1MLKEM1024 { get; } = new AfdServerTlsGroup(Secp384r1MlKem1024Value);

        // Preserve the 1.6.0 spelling; exposing both spellings breaks case-insensitive lookup.
        /// <summary> Hybrid post-quantum group combining X25519 with ML-KEM-768. </summary>
        [CodeGenMember("X25519MlKem768")]
        public static AfdServerTlsGroup X25519MLKEM768 { get; } = new AfdServerTlsGroup(X25519MlKem768Value);
    }
}

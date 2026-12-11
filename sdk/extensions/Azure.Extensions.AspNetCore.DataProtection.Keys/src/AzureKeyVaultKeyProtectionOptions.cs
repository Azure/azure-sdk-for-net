// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Extensions.AspNetCore.DataProtection.Keys
{
    /// <summary>
    /// Options for how <c>ProtectKeysWithAzureKeyVault</c> encrypts Data Protection keys at rest.
    /// Configure them with <c>services.Configure&lt;AzureKeyVaultKeyProtectionOptions&gt;(...)</c>.
    /// </summary>
    /// <remarks>
    /// These options affect only keys written from now on. Keys already in the repository are read in
    /// whichever format they were written in.
    /// </remarks>
    public class AzureKeyVaultKeyProtectionOptions
    {
        /// <summary>
        /// Gets or sets whether new keys are written in the authenticated format: AES-256-CBC with an
        /// HMAC-SHA256 over the encrypted key material and the fields used to unwrap it, and a configurable key wrap
        /// algorithm. The MAC does not cover the rest of the Data Protection key entry, such as its id or dates.
        /// The default is <c>false</c>, which writes the original AES-128-CBC format with RSA-OAEP.
        /// </summary>
        /// <remarks>
        /// Versions of this package before 1.7.0-beta.1 cannot read the authenticated format. Enable it only once
        /// every application that shares the key repository runs version 1.7.0-beta.1 or later.
        /// </remarks>
        public bool UseAuthenticatedEncryption { get; set; }

        /// <summary>
        /// Gets or sets the name of the algorithm used to wrap each key's data encryption key with the Key Vault key.
        /// The default is <c>"RSA-OAEP"</c>. Any other value requires <see cref="UseAuthenticatedEncryption"/>,
        /// because the original format has no field to record it.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Supported values are <c>"RSA-OAEP"</c>, <c>"RSA-OAEP-256"</c>, <c>"A128KW"</c>, <c>"A192KW"</c> and
        /// <c>"A256KW"</c>, as given by <see cref="Azure.Security.KeyVault.Keys.Cryptography.KeyWrapAlgorithm"/>, for
        /// example <c>KeyWrapAlgorithm.RsaOaep256.ToString()</c>. The value is a string so that it can be bound from
        /// configuration. It is matched ignoring case, and <c>null</c> means the default. An empty or blank value,
        /// or any other unsupported value, causes an <see cref="System.InvalidOperationException"/> when the key
        /// encryptor is created.
        /// </para>
        /// <para>
        /// The algorithm must suit the key: <c>"RSA-OAEP"</c> and <c>"RSA-OAEP-256"</c> need an RSA key, and
        /// <c>"A128KW"</c>, <c>"A192KW"</c> and <c>"A256KW"</c> need a symmetric key of at least that size, such as
        /// an <c>oct-HSM</c> key in Managed HSM, or a key stored as a Key Vault secret and resolved locally by its
        /// secret identifier. A mismatch is reported when wrapping is attempted, which is when the next key is created,
        /// either by Key Vault or by the local cryptography provider.
        /// </para>
        /// </remarks>
        public string KeyWrapAlgorithm { get; set; } = "RSA-OAEP";
    }
}

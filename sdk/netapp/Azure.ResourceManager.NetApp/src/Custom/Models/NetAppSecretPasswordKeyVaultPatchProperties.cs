// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve the 1.21.0 GA null-accepting constructor signature that the TypeSpec generator now guards with Argument.AssertNotNull,
    // and guard KeyVaultUri serialization so null values do not throw NullReferenceException.
    [CodeGenSuppress("NetAppSecretPasswordKeyVaultPatchProperties", typeof(Uri), typeof(string))]
    [CodeGenSerialization(nameof(KeyVaultUri), SerializationValueHook = nameof(SerializeKeyVaultUriValue))]
    public partial class NetAppSecretPasswordKeyVaultPatchProperties
    {
        // Preserve 1.21.0 GA null-accepting initialization behavior.
        /// <summary> Initializes a new instance of <see cref="NetAppSecretPasswordKeyVaultPatchProperties"/>. </summary>
        /// <param name="keyVaultUri"> The Uri of KeyVault. </param>
        /// <param name="secretName"> The name of KeyVault password secret. </param>
        public NetAppSecretPasswordKeyVaultPatchProperties(Uri keyVaultUri, string secretName)
        {
            KeyVaultUri = keyVaultUri;
            SecretName = secretName;
        }

        // Write JSON null when KeyVaultUri is null instead of dereferencing KeyVaultUri.AbsoluteUri.
        private void SerializeKeyVaultUriValue(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (KeyVaultUri is null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(KeyVaultUri.AbsoluteUri);
            }
        }
    }
}

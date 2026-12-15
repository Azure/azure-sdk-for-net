// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve the 1.21.0 GA null-accepting constructor signature that the TypeSpec generator now guards with Argument.AssertNotNull.
    [CodeGenSuppress("NetAppSecretPasswordKeyVaultPatchProperties", typeof(Uri), typeof(string))]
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
    }
}

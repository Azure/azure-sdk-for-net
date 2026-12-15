// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    [CodeGenSuppress("NetAppSecretPasswordKeyVaultPatchProperties", typeof(Uri), typeof(string))]
    public partial class NetAppSecretPasswordKeyVaultPatchProperties
    {
        /// <summary> Initializes a new instance of <see cref="NetAppSecretPasswordKeyVaultPatchProperties"/>. </summary>
        /// <param name="keyVaultUri"> The Uri of KeyVault. </param>
        /// <param name="secretName"> The name of KeyVault password secret. </param>
        /// <remarks> Preserves the null-accepting constructor behavior shipped in version 1.21.0. </remarks>
        public NetAppSecretPasswordKeyVaultPatchProperties(Uri keyVaultUri, string secretName)
        {
            KeyVaultUri = keyVaultUri;
            SecretName = secretName;
        }
    }
}

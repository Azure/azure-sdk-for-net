// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
    [CodeGenSuppress("ElasticEncryption", typeof(NetAppKeySource?), typeof(ElasticKeyVaultProperties), typeof(ElasticEncryptionIdentity))]
    public partial class ElasticEncryption
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticEncryption"/>. </summary>
        /// <param name="keySource"> The encryption keySource (provider). Possible values (case-insensitive):  Microsoft.NetApp, Microsoft.KeyVault. </param>
        /// <param name="keyVaultProperties"> Properties provided by KeVault. Applicable if keySource is 'Microsoft.KeyVault'. </param>
        /// <param name="identity"> Identity used to authenticate to KeyVault. Applicable if keySource is 'Microsoft.KeyVault'. </param>
        public ElasticEncryption(
            NetAppKeySource? keySource = default,
            ElasticKeyVaultProperties keyVaultProperties = null,
            ElasticEncryptionIdentity identity = null)
        {
            KeySource = keySource;
            KeyVaultProperties = keyVaultProperties;
            Identity = identity;
        }
    }
}

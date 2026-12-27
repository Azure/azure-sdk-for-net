// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional-default constructor allowing null keyVaultPrivateEndpointResourceId and parameterless construction.
    [CodeGenSuppress("ElasticEncryptionConfiguration", typeof(ElasticPoolEncryptionKeySource), typeof(ResourceIdentifier))]
    public partial class ElasticEncryptionConfiguration
    {
        // Preserve 1.21.0 GA optional parameter defaults and null-accepting initialization.
        /// <summary> Initializes a new instance of <see cref="ElasticEncryptionConfiguration"/>. </summary>
        /// <param name="elasticPoolEncryptionKeySource"> The encryption keySource (provider). Possible values (case-insensitive):  NetApp, KeyVault. </param>
        /// <param name="keyVaultPrivateEndpointResourceId"> The resource ID of private endpoint for KeyVault. It must reside in the same VNET as the volume. Only applicable if encryptionKeySource = 'KeyVault'. </param>
        public ElasticEncryptionConfiguration(
            ElasticPoolEncryptionKeySource elasticPoolEncryptionKeySource = default,
            ResourceIdentifier keyVaultPrivateEndpointResourceId = null)
        {
            ElasticPoolEncryptionKeySource = elasticPoolEncryptionKeySource;
            KeyVaultPrivateEndpointResourceId = keyVaultPrivateEndpointResourceId;
        }
    }
}

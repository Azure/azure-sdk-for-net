// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional-default constructor and mutable Status setter.
    [CodeGenSuppress("ElasticKeyVaultProperties", typeof(Uri), typeof(string), typeof(ResourceIdentifier), typeof(ElasticKeyVaultStatus?))]
    public partial class ElasticKeyVaultProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticKeyVaultProperties"/>. </summary>
        /// <param name="keyVaultUri"> The Uri of KeyVault. </param>
        /// <param name="keyName"> The name of KeyVault key. </param>
        /// <param name="keyVaultResourceId"> The resource ID of KeyVault. </param>
        /// <param name="status"> Status of the KeyVault connection. </param>
        public ElasticKeyVaultProperties(Uri keyVaultUri = null, string keyName = null, ResourceIdentifier keyVaultResourceId = null, ElasticKeyVaultStatus? status = default)
        {
            KeyVaultUri = keyVaultUri;
            KeyName = keyName;
            KeyVaultResourceId = keyVaultResourceId;
            Status = status;
        }

        // Preserve 1.21.0 GA mutable setter on read-only-in-spec Status property.
        /// <summary> Status of the KeyVault connection. </summary>
        public ElasticKeyVaultStatus? Status { get; set; }
    }
}

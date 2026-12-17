// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // NetAppElasticCapacityPoolUpdateProperties is generated from the instantiated
    // Azure.ResourceManager.Foundations.ResourceUpdateModel used by the PATCH operation,
    // not from an addressable service model in the NetApp TypeSpec files. Because there is
    // no TypeSpec declaration to target with @@clientName, use CodeGenType to keep the
    // shorter v1.15-compatible SDK name.
    [CodeGenType("NetAppElasticCapacityPoolUpdateProperties")]
    [CodeGenSuppress("NetAppElasticCapacityPoolPatchProperties", typeof(long?), typeof(ElasticEncryptionConfiguration), typeof(ResourceIdentifier))]
    public partial class NetAppElasticCapacityPoolPatchProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="NetAppElasticCapacityPoolPatchProperties"/>. </summary>
        /// <param name="size"> Provisioned size of the pool (in bytes). Allowed values are 512GiB (549755813888 bytes) or in 1TiB chunks (value in multiple of 1099511627776 bytes). </param>
        /// <param name="encryption"> Encryption settings for the pool. </param>
        /// <param name="activeDirectoryConfigResourceId"> The Azure Resource URI for an Active Directory configuration. This is used by all the SMB volumes within the pool. </param>
        public NetAppElasticCapacityPoolPatchProperties(
            long? size = default,
            ElasticEncryptionConfiguration encryption = null,
            ResourceIdentifier activeDirectoryConfigResourceId = null)
        {
            Size = size;
            Encryption = encryption;
            ActiveDirectoryConfigResourceId = activeDirectoryConfigResourceId;
        }
    }
}

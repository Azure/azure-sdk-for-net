// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults and null-safe Tags initialization (generated ctor overwrites Tags with null).
    [CodeGenSuppress("NetAppElasticAccountPatch", typeof(ManagedServiceIdentity), typeof(IDictionary<string, string>), typeof(ElasticEncryption))]
    public partial class NetAppElasticAccountPatch
    {
        // Preserve 1.21.0 GA optional parameter defaults, keep Tags initialized as ChangeTrackingDictionary when null,
        // and avoid allocating an empty Properties wrapper when elasticAccountUpdateEncryption is null.
        /// <summary> Initializes a new instance of <see cref="NetAppElasticAccountPatch"/>. </summary>
        /// <param name="identity"> The managed service identities assigned to this resource. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="elasticAccountUpdateEncryption"> Encryption settings. </param>
        public NetAppElasticAccountPatch(
            ManagedServiceIdentity identity = null,
            IDictionary<string, string> tags = null,
            ElasticEncryption elasticAccountUpdateEncryption = null)
        {
            Identity = identity;
            Tags = tags ?? new ChangeTrackingDictionary<string, string>();
            if (elasticAccountUpdateEncryption is not null)
            {
                ElasticAccountUpdateEncryption = elasticAccountUpdateEncryption;
            }
        }

        // Preserve the 1.21.0 GA property name when the flattened member gains the NetApp prefix.
        /// <summary> Encryption settings. </summary>
        [CodeGenMember("NetAppElasticAccountUpdateEncryption")]
        public ElasticEncryption ElasticAccountUpdateEncryption
        {
            get
            {
                return Properties is null ? default : Properties.Encryption;
            }
            set
            {
                if (Properties is null)
                {
                    Properties = new NetAppElasticAccountUpdateProperties();
                }
                Properties.Encryption = value;
            }
        }
    }
}

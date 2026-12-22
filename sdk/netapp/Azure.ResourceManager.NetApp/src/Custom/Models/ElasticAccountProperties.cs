// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional-default constructor and mutable ProvisioningState setter.
    [CodeGenSuppress("ElasticAccountProperties", typeof(NetAppProvisioningState?), typeof(ElasticEncryption))]
    public partial class ElasticAccountProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticAccountProperties"/>. </summary>
        /// <param name="provisioningState"> Azure lifecycle management. </param>
        /// <param name="encryption"> Encryption settings. </param>
        public ElasticAccountProperties(NetAppProvisioningState? provisioningState = default, ElasticEncryption encryption = null)
        {
            ProvisioningState = provisioningState;
            Encryption = encryption;
        }

        // Preserve 1.21.0 GA mutable setter on read-only-in-spec ProvisioningState property.
        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ProvisioningState { get; set; }
    }
}

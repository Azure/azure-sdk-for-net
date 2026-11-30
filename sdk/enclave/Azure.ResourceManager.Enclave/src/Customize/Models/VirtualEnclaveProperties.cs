// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Enclave.Models
{
    [CodeGenType("CompatibleVirtualEnclaveProperties")]
    public partial class VirtualEnclaveProperties
    {
        // Keep the GA constructor while allowing newer APIs to use address-space
        // entries without providing or serializing legacy networking.
        /// <summary> Initializes enclave properties using the GA networking contract. </summary>
        /// <param name="enclaveVirtualNetwork"> Virtual network configuration. </param>
        /// <param name="communityResourceId"> Community resource identifier. </param>
        public VirtualEnclaveProperties(EnclaveVirtualNetwork enclaveVirtualNetwork, ResourceIdentifier communityResourceId)
            : this(communityResourceId)
        {
            Argument.AssertNotNull(enclaveVirtualNetwork, nameof(enclaveVirtualNetwork));
            EnclaveVirtualNetwork = enclaveVirtualNetwork;
        }
    }
}

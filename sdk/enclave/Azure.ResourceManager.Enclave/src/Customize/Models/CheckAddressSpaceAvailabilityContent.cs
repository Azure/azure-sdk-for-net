// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Enclave.Models
{
    [CodeGenType("CompatibleCheckAddressSpaceAvailabilityRequest")]
    public partial class CheckAddressSpaceAvailabilityContent
    {
        // Legacy networking is optional for newer APIs, but the GA constructor
        // must retain its signature and required-argument validation.
        /// <summary> Initializes a request using the GA networking contract. </summary>
        /// <param name="communityResourceId"> Resource Id of the Community. </param>
        /// <param name="enclaveVirtualNetwork"> Information about the enclave virtual network. </param>
        public CheckAddressSpaceAvailabilityContent(ResourceIdentifier communityResourceId, EnclaveVirtualNetwork enclaveVirtualNetwork)
            : this(communityResourceId)
        {
            Argument.AssertNotNull(enclaveVirtualNetwork, nameof(enclaveVirtualNetwork));
            EnclaveVirtualNetwork = enclaveVirtualNetwork;
        }
    }
}

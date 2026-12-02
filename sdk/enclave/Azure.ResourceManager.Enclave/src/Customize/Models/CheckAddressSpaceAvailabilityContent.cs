// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Enclave.Models
{
    [CodeGenSerialization(nameof(EnclaveVirtualNetwork), "enclaveVirtualNetwork")]
    public partial class CheckAddressSpaceAvailabilityContent
    {
        // Preserved for backward compatibility with 1.0.0 (2026-04-01) after enclaveVirtualNetwork
        // was removed in 2026-10-01-preview.
        /// <summary>
        /// Initializes a request using the GA networking contract.
        /// This constructor is preserved for backward compatibility; enclaveVirtualNetwork was removed in api-version 2026-10-01-preview.
        /// </summary>
        /// <param name="communityResourceId"> Resource Id of the Community. </param>
        /// <param name="enclaveVirtualNetwork"> Information about the enclave virtual network. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public CheckAddressSpaceAvailabilityContent(ResourceIdentifier communityResourceId, EnclaveVirtualNetwork enclaveVirtualNetwork)
            : this(communityResourceId)
        {
            Argument.AssertNotNull(enclaveVirtualNetwork, nameof(enclaveVirtualNetwork));
            EnclaveVirtualNetwork = enclaveVirtualNetwork;
        }

        // Preserved for backward compatibility with 1.0.0 (2026-04-01) after enclaveVirtualNetwork
        // was removed in 2026-10-01-preview. The internal setter ensures generated serialization
        // writes the property on the wire when populated via the GA constructor.
        /// <summary>
        /// Information about the enclave virtual network.
        /// This property was removed in api-version 2026-10-01-preview.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public EnclaveVirtualNetwork EnclaveVirtualNetwork { get; internal set; }
    }
}

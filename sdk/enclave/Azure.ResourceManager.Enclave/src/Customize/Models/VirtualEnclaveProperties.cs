// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Enclave.Models
{
    [CodeGenSerialization(nameof(EnclaveVirtualNetwork), "enclaveVirtualNetwork")]
    [CodeGenSerialization(nameof(EnclaveAddressSpaces), "enclaveAddressSpaces")]
    public partial class VirtualEnclaveProperties
    {
        // Preserved for backward compatibility with 1.0.0 (2026-04-01) after enclaveVirtualNetwork
        // was removed in 2026-10-01-preview.
        /// <summary>
        /// Initializes enclave properties using the GA networking contract.
        /// This constructor is preserved for backward compatibility; enclaveVirtualNetwork was removed in api-version 2026-10-01-preview.
        /// </summary>
        /// <param name="enclaveVirtualNetwork"> Virtual network configuration. </param>
        /// <param name="communityResourceId"> Community resource identifier. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public VirtualEnclaveProperties(EnclaveVirtualNetwork enclaveVirtualNetwork, ResourceIdentifier communityResourceId)
            : this(communityResourceId)
        {
            Argument.AssertNotNull(enclaveVirtualNetwork, nameof(enclaveVirtualNetwork));
            EnclaveVirtualNetwork = enclaveVirtualNetwork;
        }

        // Preserved for backward compatibility with 1.0.0 (2026-04-01) after enclaveVirtualNetwork
        // was removed in 2026-10-01-preview.
        /// <summary>
        /// Virtual Network.
        /// This property was removed in api-version 2026-10-01-preview.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public EnclaveVirtualNetwork EnclaveVirtualNetwork { get; set; }

        // Preserved for backward compatibility with 1.0.0 (2026-04-01) after enclaveAddressSpaces
        // was removed in 2026-10-01-preview.
        /// <summary>
        /// Enclave Address Spaces.
        /// This property was removed in api-version 2026-10-01-preview.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public EnclaveAddressSpaces EnclaveAddressSpaces { get; }
    }
}

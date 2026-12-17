// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Azure.ResourceManager.Enclave.Models
{
    public static partial class ArmEnclaveModelFactory
    {
        // Preserved for backward compatibility with 1.0.0 (2026-04-01) after EnclaveVirtualNetworkModel
        // was removed in 2026-10-01-preview.
        /// <summary>
        /// Initializes a new instance of <see cref="Models.EnclaveVirtualNetwork"/>.
        /// This model was removed in api-version 2026-10-01-preview.
        /// </summary>
        /// <param name="networkName"> Network Name. </param>
        /// <param name="networkSize"> Network Size. </param>
        /// <param name="customCidrRange"> Custom CIDR Range. </param>
        /// <param name="subnetConfigurations"> Subnet Configurations. </param>
        /// <param name="allowSubnetCommunication"> Allow Subnet Communication. </param>
        /// <returns> A new <see cref="Models.EnclaveVirtualNetwork"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static EnclaveVirtualNetwork EnclaveVirtualNetwork(string networkName = default, string networkSize = default, string customCidrRange = default, IEnumerable<VirtualEnclaveSubnetConfiguration> subnetConfigurations = default, bool? allowSubnetCommunication = default)
        {
            subnetConfigurations ??= new ChangeTrackingList<VirtualEnclaveSubnetConfiguration>();

            return new EnclaveVirtualNetwork(
                networkName,
                networkSize,
                customCidrRange,
                subnetConfigurations.ToList(),
                allowSubnetCommunication,
                additionalBinaryDataProperties: null);
        }

        // Preserved for backward compatibility with 1.0.0 (2026-04-01) after EnclaveAddressSpacesModel
        // was removed in 2026-10-01-preview.
        /// <summary>
        /// Initializes a new instance of <see cref="Models.EnclaveAddressSpaces"/>.
        /// This model was removed in api-version 2026-10-01-preview.
        /// </summary>
        /// <param name="enclaveAddressSpace"> Enclave Address Space. </param>
        /// <param name="managedAddressSpace"> Managed Address Space. </param>
        /// <returns> A new <see cref="Models.EnclaveAddressSpaces"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static EnclaveAddressSpaces EnclaveAddressSpaces(string enclaveAddressSpace = default, string managedAddressSpace = default)
        {
            return new EnclaveAddressSpaces(enclaveAddressSpace, managedAddressSpace, additionalBinaryDataProperties: null);
        }
    }
}

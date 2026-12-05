// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Azure.ResourceManager.Enclave.Models
{
    // Preserved for backward compatibility with 1.0.0 (2026-04-01) after EnclaveVirtualNetworkModel
    // was removed in 2026-10-01-preview.
    /// <summary>
    /// Enclave Virtual Network Properties.
    /// This model was removed in api-version 2026-10-01-preview.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class EnclaveVirtualNetwork
    {
        /// <summary> Keeps track of any properties unknown to the library. </summary>
        private protected readonly IDictionary<string, BinaryData> _additionalBinaryDataProperties;

        /// <summary> Initializes a new instance of <see cref="EnclaveVirtualNetwork"/>. </summary>
        public EnclaveVirtualNetwork()
        {
            SubnetConfigurations = new ChangeTrackingList<VirtualEnclaveSubnetConfiguration>();
        }

        /// <summary> Initializes a new instance of <see cref="EnclaveVirtualNetwork"/>. </summary>
        /// <param name="networkName"> Network Name. </param>
        /// <param name="networkSize"> Network Size. </param>
        /// <param name="customCidrRange"> Custom CIDR Range. </param>
        /// <param name="subnetConfigurations"> Subnet Configurations. </param>
        /// <param name="allowSubnetCommunication"> Allow Subnet Communication. </param>
        /// <param name="additionalBinaryDataProperties"> Keeps track of any properties unknown to the library. </param>
        internal EnclaveVirtualNetwork(string networkName, string networkSize, string customCidrRange, IList<VirtualEnclaveSubnetConfiguration> subnetConfigurations, bool? allowSubnetCommunication, IDictionary<string, BinaryData> additionalBinaryDataProperties)
        {
            NetworkName = networkName;
            NetworkSize = networkSize;
            CustomCidrRange = customCidrRange;
            SubnetConfigurations = subnetConfigurations;
            AllowSubnetCommunication = allowSubnetCommunication;
            _additionalBinaryDataProperties = additionalBinaryDataProperties;
        }

        /// <summary> Network Name. </summary>
        public string NetworkName { get; set; }

        /// <summary> Network Size. </summary>
        public string NetworkSize { get; set; }

        /// <summary> Custom CIDR Range. </summary>
        public string CustomCidrRange { get; set; }

        /// <summary> Subnet Configurations. </summary>
        public IList<VirtualEnclaveSubnetConfiguration> SubnetConfigurations { get; }

        /// <summary> Allow Subnet Communication. </summary>
        public bool? AllowSubnetCommunication { get; set; }
    }
}

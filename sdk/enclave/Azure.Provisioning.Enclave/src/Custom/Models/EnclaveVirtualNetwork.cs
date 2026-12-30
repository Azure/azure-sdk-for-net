// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Provisioning;
using Azure.Provisioning.Primitives;

namespace Azure.Provisioning.Enclave
{
    // API versions before 2026-10-01-preview require this nested network model,
    // while newer versions expose the network properties directly on VirtualEnclaveProperties.
    /// <summary> Enclave Virtual Network Properties. </summary>
    public partial class EnclaveVirtualNetwork : ProvisionableConstruct
    {
        private BicepValue<string> _networkName;
        private BicepValue<string> _networkSize;
        private BicepValue<string> _customCidrRange;
        private BicepList<VirtualEnclaveSubnetConfiguration> _subnetConfigurations;
        private BicepValue<bool> _allowSubnetCommunication;

        /// <summary> Creates a new EnclaveVirtualNetwork. </summary>
        public EnclaveVirtualNetwork()
        {
        }

        /// <summary> Gets or sets the NetworkName. </summary>
        public BicepValue<string> NetworkName
        {
            get
            {
                Initialize();
                return _networkName;
            }
            set
            {
                Initialize();
                _networkName.Assign(value);
            }
        }

        /// <summary> Gets or sets the NetworkSize. </summary>
        public BicepValue<string> NetworkSize
        {
            get
            {
                Initialize();
                return _networkSize;
            }
            set
            {
                Initialize();
                _networkSize.Assign(value);
            }
        }

        /// <summary> Gets or sets the CustomCidrRange. </summary>
        public BicepValue<string> CustomCidrRange
        {
            get
            {
                Initialize();
                return _customCidrRange;
            }
            set
            {
                Initialize();
                _customCidrRange.Assign(value);
            }
        }

        /// <summary> Gets or sets the SubnetConfigurations. </summary>
        public BicepList<VirtualEnclaveSubnetConfiguration> SubnetConfigurations
        {
            get
            {
                Initialize();
                return _subnetConfigurations;
            }
            set
            {
                Initialize();
                _subnetConfigurations.Assign(value);
            }
        }

        /// <summary> Gets or sets the AllowSubnetCommunication. </summary>
        public BicepValue<bool> AllowSubnetCommunication
        {
            get
            {
                Initialize();
                return _allowSubnetCommunication;
            }
            set
            {
                Initialize();
                _allowSubnetCommunication.Assign(value);
            }
        }

        /// <summary> Define all the provisionable properties for EnclaveVirtualNetwork. </summary>
        protected override void DefineProvisionableProperties()
        {
            base.DefineProvisionableProperties();
            _networkName = DefineProperty<string>(nameof(NetworkName), new string[] { "networkName" });
            _networkSize = DefineProperty<string>(nameof(NetworkSize), new string[] { "networkSize" });
            _customCidrRange = DefineProperty<string>(nameof(CustomCidrRange), new string[] { "customCidrRange" });
            _subnetConfigurations = DefineListProperty<VirtualEnclaveSubnetConfiguration>(nameof(SubnetConfigurations), new string[] { "subnetConfigurations" });
            _allowSubnetCommunication = DefineProperty<bool>(nameof(AllowSubnetCommunication), new string[] { "allowSubnetCommunication" });
        }
    }
}

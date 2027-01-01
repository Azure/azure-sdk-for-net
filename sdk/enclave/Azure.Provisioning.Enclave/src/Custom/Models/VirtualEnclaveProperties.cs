// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.Provisioning.Enclave
{
    public partial class VirtualEnclaveProperties
    {
        private EnclaveVirtualNetwork _enclaveVirtualNetwork;

        // API versions before 2026-10-01-preview require this nested property;
        // the current generated model instead exposes the replacement network properties directly.
        /// <summary> Gets or sets the EnclaveVirtualNetwork for API versions before 2026-10-01-preview. </summary>
        public EnclaveVirtualNetwork EnclaveVirtualNetwork
        {
            get
            {
                Initialize();
                return _enclaveVirtualNetwork;
            }
            set
            {
                Initialize();
                AssignOrReplace(ref _enclaveVirtualNetwork, value);
            }
        }

        partial void DefineAdditionalProperties()
        {
            _enclaveVirtualNetwork = DefineModelProperty<EnclaveVirtualNetwork>(nameof(EnclaveVirtualNetwork), new string[] { "enclaveVirtualNetwork" });
        }
    }
}

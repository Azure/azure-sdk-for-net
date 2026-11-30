// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Enclave.Models
{
    [CodeGenType("CompatibleVirtualEnclavePatchProperties")]
    public partial class VirtualEnclavePatchProperties
    {
        // Keep the required GA networking argument while newer API patches
        // can omit the legacy property through the parameterless constructor.
        /// <summary> Initializes a patch using the GA networking contract. </summary>
        /// <param name="enclaveVirtualNetwork"> Virtual network configuration. </param>
        public VirtualEnclavePatchProperties(EnclaveVirtualNetwork enclaveVirtualNetwork)
            : this()
        {
            Argument.AssertNotNull(enclaveVirtualNetwork, nameof(enclaveVirtualNetwork));
            EnclaveVirtualNetwork = enclaveVirtualNetwork;
        }
    }
}

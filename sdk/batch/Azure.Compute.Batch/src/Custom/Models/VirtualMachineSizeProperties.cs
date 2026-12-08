// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Compute.Batch
{
    [CodeGenType("VMSizeProperties")]
    public partial class VirtualMachineSizeProperties
    {
        /// <summary> The number of virtual CPUs available to the virtual machine. </summary>
        [CodeGenMember("VCPUsAvailable")]
        public int? VCpusAvailable { get; set; }

        /// <summary> The number of virtual CPUs per physical core. </summary>
        [CodeGenMember("VCPUsPerCore")]
        public int? VCpusPerCore { get; set; }
    }
}

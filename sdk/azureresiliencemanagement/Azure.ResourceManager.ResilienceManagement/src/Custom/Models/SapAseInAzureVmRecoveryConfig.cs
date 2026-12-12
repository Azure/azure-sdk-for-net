// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65628:
    // Expose this leaf database recovery config publicly and initialize its fixed discriminator value.
    [CodeGenSuppress("SapAseInAzureVmRecoveryConfig", typeof(WorkloadType))]
    public partial class SapAseInAzureVmRecoveryConfig
    {
        /// <summary> Initializes a new instance of <see cref="SapAseInAzureVmRecoveryConfig"/>. </summary>
        public SapAseInAzureVmRecoveryConfig() : base(WorkloadType.SapAseInAzureVm)
        {
        }
    }
}

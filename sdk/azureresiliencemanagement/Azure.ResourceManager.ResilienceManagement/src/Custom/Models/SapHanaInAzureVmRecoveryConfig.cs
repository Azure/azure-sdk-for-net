// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65628:
    // Expose this leaf database recovery config publicly and initialize its fixed discriminator value.
    [CodeGenSuppress("SapHanaInAzureVmRecoveryConfig", typeof(WorkloadType))]
    public partial class SapHanaInAzureVmRecoveryConfig
    {
        /// <summary> Initializes a new instance of <see cref="SapHanaInAzureVmRecoveryConfig"/>. </summary>
        public SapHanaInAzureVmRecoveryConfig() : base(WorkloadType.SapHanaInAzureVm)
        {
        }
    }
}

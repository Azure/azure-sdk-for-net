// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.NetApp.Models
{
    // Expose mutable ProvisioningState setter so NetAppElasticBackupVaultData.ElasticBackupVaultProvisioningState preserves its 1.21.0 GA setter.
    internal partial class ElasticBackupVaultProperties
    {
        // Preserve 1.21.0 GA mutability for flattened ElasticBackupVaultProvisioningState property.
        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ProvisioningState { get; set; }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.NetApp.Models
{
    // Expose mutable ProvisioningState setter so NetAppElasticSnapshotData.ElasticSnapshotProvisioningState preserves its 1.21.0 GA setter.
    internal partial class ElasticSnapshotProperties
    {
        // Preserve 1.21.0 GA mutability for flattened ElasticSnapshotProvisioningState property.
        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ProvisioningState { get; set; }
    }
}

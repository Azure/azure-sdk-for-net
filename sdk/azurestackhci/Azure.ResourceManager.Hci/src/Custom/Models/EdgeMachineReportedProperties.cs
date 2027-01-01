// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ComponentModel;

namespace Azure.ResourceManager.Hci.Models
{
    public partial class EdgeMachineReportedProperties
    {
        /// <summary> Poolable disks count for edge machine. </summary>
        // Preserves GA 1.4.0 flattened property after StorageProfile gained additional properties and stopped flattening.
        [EditorBrowsable(EditorBrowsableState.Never)]
        [WirePath("storageProfile.poolableDisksCount")]
        public long? StoragePoolableDisksCount
        {
            get
            {
                return StorageProfile is null ? default : StorageProfile.PoolableDisksCount;
            }
        }
    }
}

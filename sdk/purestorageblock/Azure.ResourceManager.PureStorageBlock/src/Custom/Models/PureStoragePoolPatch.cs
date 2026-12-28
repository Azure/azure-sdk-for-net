// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    // Preserve the 1.0.1 GA name when the generated flattened property gains the PureStorage prefix.
    public partial class PureStoragePoolPatch
    {
        /// <summary> Total bandwidth provisioned for the pool, in MB/s. </summary>
        public long? StoragePoolUpdateProvisionedBandwidthMbPerSec
        {
            get => PureStoragePoolUpdateProvisionedBandwidthMbPerSec;
            set => PureStoragePoolUpdateProvisionedBandwidthMbPerSec = value;
        }
    }
}

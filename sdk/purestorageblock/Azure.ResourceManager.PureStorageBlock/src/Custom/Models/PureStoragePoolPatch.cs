// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    public partial class PureStoragePoolPatch
    {
        // Preserved for backward compatibility with 1.0.1 after StoragePoolUpdateProperties gained
        // PlatformConsoleSettings and stopped safe-flattening ProvisionedBandwidthMbPerSec.
        /// <summary> Total bandwidth provisioned for the pool, in MB/s. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public long? StoragePoolUpdateProvisionedBandwidthMbPerSec
        {
            get => Properties is null ? default : Properties.ProvisionedBandwidthMbPerSec;
            set
            {
                if (Properties is null)
                {
                    Properties = new StoragePoolUpdateProperties();
                }
                Properties.ProvisionedBandwidthMbPerSec = value;
            }
        }
    }
}

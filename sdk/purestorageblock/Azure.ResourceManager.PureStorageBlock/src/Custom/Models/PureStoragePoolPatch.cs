// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    public partial class PureStoragePoolPatch
    {
        // Preserve the 1.0.1 property after the update wrapper gained PlatformConsoleSettings and
        // stopped safe-flattening bandwidth. Forward to the renamed wrapper so existing callers
        // continue to update the same wire property.
        /// <summary> Total bandwidth provisioned for the pool, in MB/s. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public long? StoragePoolUpdateProvisionedBandwidthMbPerSec
        {
            get => Properties is null ? default : Properties.ProvisionedBandwidthMbPerSec;
            set
            {
                if (Properties is null)
                {
                    Properties = new PureStoragePoolUpdateProperties();
                }
                Properties.ProvisionedBandwidthMbPerSec = value;
            }
        }

        // Main also exposed this prefixed spelling before the update wrapper gained console
        // settings and stopped safe-flattening bandwidth. Keep those source callers working by
        // forwarding both spellings to the same wire property; 1.0.1 used the unprefixed spelling.
        /// <summary> Total bandwidth provisioned for the pool, in MB/s. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public long? PureStoragePoolUpdateProvisionedBandwidthMbPerSec
        {
            get => StoragePoolUpdateProvisionedBandwidthMbPerSec;
            set => StoragePoolUpdateProvisionedBandwidthMbPerSec = value;
        }
    }
}

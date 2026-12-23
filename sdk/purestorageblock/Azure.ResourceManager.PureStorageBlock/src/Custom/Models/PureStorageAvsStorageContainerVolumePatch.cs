// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    // Preserve the 1.0.1 GA name when the generated flattened property gains the PureStorage prefix.
    public partial class PureStorageAvsStorageContainerVolumePatch
    {
        /// <summary> Volume's soft-deletion state. </summary>
        public PureStorageSoftDeletionState AvsStorageContainerVolumeUpdateSoftDeletion
        {
            get => PureStorageAvsStorageContainerVolumeUpdateSoftDeletion;
            set => PureStorageAvsStorageContainerVolumeUpdateSoftDeletion = value;
        }
    }
}

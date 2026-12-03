// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    public static partial class ArmPureStorageBlockModelFactory
    {
        // Align parameter name with the customized PureStorageVolumePatch.ProvisionedSize property
        // (renamed from the safe-flattened VolumeUpdateProvisionedSize via [CodeGenMember]).
        /// <summary> Initializes a new instance of <see cref="Models.PureStorageVolumePatch"/>. </summary>
        /// <param name="provisionedSize"> Currently provisioned size of the volume, in bytes. </param>
        /// <returns> A new <see cref="Models.PureStorageVolumePatch"/> instance for mocking. </returns>
        public static PureStorageVolumePatch PureStorageVolumePatch(long? provisionedSize = default)
        {
            return new PureStorageVolumePatch(provisionedSize is null ? default : new VolumeUpdateProperties(provisionedSize, default), default);
        }
    }
}

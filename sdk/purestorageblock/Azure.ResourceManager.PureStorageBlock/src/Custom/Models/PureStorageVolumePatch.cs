// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    public partial class PureStorageVolumePatch
    {
        // Rename the safe-flattened VolumeUpdateProvisionedSize property to ProvisionedSize to avoid
        // the redundant "VolumeUpdate" prefix on PureStorageVolumePatch.
        /// <summary> Currently provisioned size of the volume, in bytes. </summary>
        [CodeGenMember("VolumeUpdateProvisionedSize")]
        public long? ProvisionedSize
        {
            get => Properties is null ? default : Properties.ProvisionedSize;
            set
            {
                if (Properties is null)
                {
                    Properties = new VolumeUpdateProperties();
                }
                Properties.ProvisionedSize = value;
            }
        }
    }
}

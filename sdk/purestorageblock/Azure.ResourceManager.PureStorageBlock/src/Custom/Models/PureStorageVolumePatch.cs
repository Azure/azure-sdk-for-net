// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    public partial class PureStorageVolumePatch
    {
        // Keep ProvisionedSize after the generator started prefixing synthesized update wrappers
        // with PureStorage. Otherwise regeneration exposes the redundant flattened name and
        // leaves this property disconnected from the generated wire property.
        /// <summary> Currently provisioned size of the volume, in bytes. </summary>
        [CodeGenMember("PureStorageVolumeUpdateProvisionedSize")]
        public long? ProvisionedSize
        {
            get => Properties is null ? default : Properties.ProvisionedSize;
            set
            {
                if (Properties is null)
                {
                    Properties = new PureStorageVolumeUpdateProperties();
                }
                Properties.ProvisionedSize = value;
            }
        }
    }
}

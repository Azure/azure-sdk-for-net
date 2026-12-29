// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    // Rename synthesized VolumeGroupUpdateProperties (from ResourceUpdateModel<VolumeGroup, VolumeGroupProperties>)
    // to align with the PureStorage-prefixed volume group model family, since it cannot be targeted via @@clientName in client.tsp.
    [CodeGenType("VolumeGroupUpdateProperties")]
    public partial class PureStorageVolumeGroupUpdateProperties
    {
    }
}

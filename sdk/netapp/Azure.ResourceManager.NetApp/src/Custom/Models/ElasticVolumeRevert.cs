// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter default omitted by the generated backward-compatibility constructor.
    [CodeGenSuppress("ElasticVolumeRevert", typeof(ResourceIdentifier))]
    public partial class ElasticVolumeRevert
    {
        // Preserve 1.21.0 GA optional parameter default omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticVolumeRevert"/>. </summary>
        /// <param name="snapshotResourceId"> Resource identifier used to identify the Elastic Snapshot. </param>
        public ElasticVolumeRevert(ResourceIdentifier snapshotResourceId = null)
        {
            SnapshotResourceId = snapshotResourceId;
        }
    }
}

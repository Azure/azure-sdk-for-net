// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
    [CodeGenSuppress("ElasticVolumeDataProtectionProperties", typeof(ResourceIdentifier), typeof(ElasticVolumeBackupProperties))]
    public partial class ElasticVolumeDataProtectionProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults and avoid allocating an empty Snapshot wrapper when snapshotPolicyResourceId is null.
        /// <summary> Initializes a new instance of <see cref="ElasticVolumeDataProtectionProperties"/>. </summary>
        /// <param name="snapshotPolicyResourceId"> Snapshot Policy ResourceId. </param>
        /// <param name="backup"> Used to configure backups on an elastic volume. </param>
        public ElasticVolumeDataProtectionProperties(
            ResourceIdentifier snapshotPolicyResourceId = null,
            ElasticVolumeBackupProperties backup = null)
        {
            if (snapshotPolicyResourceId is not null)
            {
                SnapshotPolicyResourceId = snapshotPolicyResourceId;
            }
            Backup = backup;
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.NetApp.Models
{
    public partial class ElasticBackupPolicyProperties
    {
        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ProvisioningState { get; set; }

        /// <summary> The number of volumes currently using this Backup Policy. </summary>
        public int? AssignedVolumesCount { get; set; }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using Azure.Core;

namespace Azure.ResourceManager.NetApp.Models
{
    public partial class ElasticBackupProperties
    {
        /// <summary> The creation date of the backup. </summary>
        public DateTimeOffset? CreatedOn { get; set; }

        /// <summary> The snapshot creation date of the backup. </summary>
        public DateTimeOffset? SnapshotCreationOn { get; set; }

        /// <summary> The completion date of the backup. </summary>
        public DateTimeOffset? CompletionOn { get; set; }

        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ProvisioningState { get; set; }

        /// <summary> Size of backup in bytes. </summary>
        public long? Size { get; set; }

        /// <summary> Type of backup Manual or Scheduled. </summary>
        public ElasticBackupType? BackupType { get; set; }

        /// <summary> Failure reason. </summary>
        public string FailureReason { get; set; }

        /// <summary> ResourceId used to identify the elastic backup policy. </summary>
        public ResourceIdentifier ElasticBackupPolicyResourceId { get; set; }

        /// <summary> Specifies if the backup is for a large volume. </summary>
        public ElasticBackupVolumeSize? VolumeSize { get; set; }
    }
}

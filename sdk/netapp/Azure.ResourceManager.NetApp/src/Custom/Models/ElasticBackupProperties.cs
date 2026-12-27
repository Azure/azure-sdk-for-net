// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA all-optional constructor (allowing null elasticVolumeResourceId and parameterless construction) and mutable property setters.
    [CodeGenSuppress(
        "ElasticBackupProperties",
        typeof(DateTimeOffset?),
        typeof(DateTimeOffset?),
        typeof(DateTimeOffset?),
        typeof(NetAppProvisioningState?),
        typeof(long?),
        typeof(string),
        typeof(ElasticBackupType?),
        typeof(string),
        typeof(ResourceIdentifier),
        typeof(ElasticBackupSnapshotUsage?),
        typeof(ResourceIdentifier),
        typeof(ResourceIdentifier),
        typeof(ElasticBackupVolumeSize?))]
    public partial class ElasticBackupProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults and null-accepting initialization without chaining to the non-null overload.
        /// <summary> Initializes a new instance of <see cref="ElasticBackupProperties"/>. </summary>
        /// <param name="createdOn"> The creation date of the backup. </param>
        /// <param name="snapshotCreationOn"> The snapshot creation date of the backup. </param>
        /// <param name="completionOn"> The completion date of the backup. </param>
        /// <param name="provisioningState"> Azure lifecycle management. </param>
        /// <param name="size"> Size of backup in bytes. </param>
        /// <param name="label"> Label for backup. </param>
        /// <param name="backupType"> Type of backup Manual or Scheduled. </param>
        /// <param name="failureReason"> Failure reason. </param>
        /// <param name="elasticVolumeResourceId"> ResourceId used to identify the Elastic Volume. </param>
        /// <param name="snapshotUsage"> Manual backup an already existing snapshot. This will always be CreateNewSnapshot for scheduled backups and UseExistingSnapshot/CreateNewSnapshot for manual backups. </param>
        /// <param name="elasticSnapshotResourceId"> ResourceId used to identify the elastic snapshot. This is required when an existing snapshot needs to be used for creating a manual backup. </param>
        /// <param name="elasticBackupPolicyResourceId"> ResourceId used to identify the elastic backup policy. </param>
        /// <param name="volumeSize"> Specifies if the backup is for a large volume. </param>
        public ElasticBackupProperties(
            DateTimeOffset? createdOn = default,
            DateTimeOffset? snapshotCreationOn = default,
            DateTimeOffset? completionOn = default,
            NetAppProvisioningState? provisioningState = default,
            long? size = default,
            string label = null,
            ElasticBackupType? backupType = default,
            string failureReason = null,
            ResourceIdentifier elasticVolumeResourceId = null,
            ElasticBackupSnapshotUsage? snapshotUsage = default,
            ResourceIdentifier elasticSnapshotResourceId = null,
            ResourceIdentifier elasticBackupPolicyResourceId = null,
            ElasticBackupVolumeSize? volumeSize = default)
        {
            CreatedOn = createdOn;
            SnapshotCreationOn = snapshotCreationOn;
            CompletionOn = completionOn;
            ProvisioningState = provisioningState;
            Size = size;
            Label = label;
            BackupType = backupType;
            FailureReason = failureReason;
            ElasticVolumeResourceId = elasticVolumeResourceId;
            SnapshotUsage = snapshotUsage;
            ElasticSnapshotResourceId = elasticSnapshotResourceId;
            ElasticBackupPolicyResourceId = elasticBackupPolicyResourceId;
            VolumeSize = volumeSize;
        }

        // Preserve 1.21.0 GA mutable setters on read-only-in-spec properties.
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

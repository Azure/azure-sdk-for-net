// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure.Core;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA constructors and mutable read-only-in-spec property setters on ElasticVolumeProperties.
    public partial class ElasticVolumeProperties
    {
        // Preserve 1.21.0 GA parameterless constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticVolumeProperties"/>. </summary>
        public ElasticVolumeProperties()
        {
            ProtocolTypes = new ChangeTrackingList<ElasticProtocolType>();
            MountTargets = new ChangeTrackingList<ElasticMountTargetProperties>();
        }

        // Preserve 1.21.0 GA all-optional compatibility constructor with null-safe collection initialization.
        /// <summary> Initializes a new instance of <see cref="ElasticVolumeProperties"/>. </summary>
        /// <param name="filePath"> A unique file path for the volume. Used when creating mount targets. This needs to be unique within the elastic capacity pool. </param>
        /// <param name="size"> Maximum size allowed for a volume in bytes. Valid values are in the range 1GiB to 16TiB. Values expressed in bytes as multiples of 1 GiB. </param>
        /// <param name="exportRules"> Export policy rule. </param>
        /// <param name="protocolTypes"> Set of support protocol types for the elastic volume. </param>
        /// <param name="provisioningState"> Azure lifecycle management. </param>
        /// <param name="availabilityStatus"> Current availability status of the resource. </param>
        /// <param name="snapshotResourceId"> Resource identifier used to identify the Elastic Snapshot. </param>
        /// <param name="mountTargets"> List of mount targets that can be used to mount this volume. </param>
        /// <param name="dataProtection"> Data protection configuration option for the volume, including snapshot policies and backup. </param>
        /// <param name="snapshotDirectoryVisibility"> Controls the visibility of the volume's read-only snapshot directory, which provides access to each of the volume's snapshots. </param>
        /// <param name="smbEncryption"> Used to enable or disable encryption for in-flight SMB data volume. This flag can be modified during Elastic volume update operation as well. Only applicable for SMB protocol Elastic volumes. </param>
        /// <param name="backupResourceId"> Resource identifier used to identify the Elastic Backup. </param>
        /// <param name="restorationState"> The current state of the restoration process. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ElasticVolumeProperties(
            string filePath = null,
            long size = 0,
            IEnumerable<ElasticExportPolicyRule> exportRules = null,
            IEnumerable<ElasticProtocolType> protocolTypes = null,
            NetAppProvisioningState? provisioningState = default,
            ElasticResourceAvailabilityStatus? availabilityStatus = default,
            ResourceIdentifier snapshotResourceId = null,
            IEnumerable<ElasticMountTargetProperties> mountTargets = null,
            ElasticVolumeDataProtectionProperties dataProtection = null,
            SnapshotDirectoryVisibility? snapshotDirectoryVisibility = default,
            ElasticSmbEncryption? smbEncryption = default,
            ResourceIdentifier backupResourceId = null,
            ElasticVolumeRestorationState? restorationState = default)
        {
            FilePath = filePath;
            Size = size;
            if (exportRules is not null)
            {
                ExportPolicy = new ElasticExportPolicy(exportRules.ToList(), additionalBinaryDataProperties: null);
            }
            ProtocolTypes = protocolTypes is not null ? (IList<ElasticProtocolType>)protocolTypes.ToList() : new ChangeTrackingList<ElasticProtocolType>();
            ProvisioningState = provisioningState;
            AvailabilityStatus = availabilityStatus;
            SnapshotResourceId = snapshotResourceId;
            MountTargets = mountTargets is not null ? (IReadOnlyList<ElasticMountTargetProperties>)mountTargets.ToList() : new ChangeTrackingList<ElasticMountTargetProperties>();
            DataProtection = dataProtection;
            SnapshotDirectoryVisibility = snapshotDirectoryVisibility;
            if (smbEncryption.HasValue)
            {
                SmbProperties = new ElasticSmbProperties(smbEncryption, additionalBinaryDataProperties: null);
            }
            BackupResourceId = backupResourceId;
            RestorationState = restorationState;
        }

        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ProvisioningState { get; set; }

        /// <summary> Current availability status of the resource. </summary>
        public ElasticResourceAvailabilityStatus? AvailabilityStatus { get; set; }

        /// <summary> The current state of the restoration process. </summary>
        public ElasticVolumeRestorationState? RestorationState { get; set; }
    }
}

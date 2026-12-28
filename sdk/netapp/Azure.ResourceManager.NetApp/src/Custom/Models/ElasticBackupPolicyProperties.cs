// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional-default constructor and mutable property setters.
    [CodeGenSuppress(
        "ElasticBackupPolicyProperties",
        typeof(NetAppProvisioningState?),
        typeof(int?),
        typeof(int?),
        typeof(int?),
        typeof(int?),
        typeof(ElasticBackupPolicyState?))]
    public partial class ElasticBackupPolicyProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticBackupPolicyProperties"/>. </summary>
        /// <param name="provisioningState"> Azure lifecycle management. </param>
        /// <param name="dailyBackupsToKeep"> Daily backups count to keep. </param>
        /// <param name="weeklyBackupsToKeep"> Weekly backups count to keep. </param>
        /// <param name="monthlyBackupsToKeep"> Monthly backups count to keep. </param>
        /// <param name="assignedVolumesCount"> The number of volumes currently using this Backup Policy. </param>
        /// <param name="policyState"> The property to identify whether Backup Policy is enabled or not. </param>
        public ElasticBackupPolicyProperties(
            NetAppProvisioningState? provisioningState = default,
            int? dailyBackupsToKeep = default,
            int? weeklyBackupsToKeep = default,
            int? monthlyBackupsToKeep = default,
            int? assignedVolumesCount = default,
            ElasticBackupPolicyState? policyState = default)
        {
            ProvisioningState = provisioningState;
            DailyBackupsToKeep = dailyBackupsToKeep;
            WeeklyBackupsToKeep = weeklyBackupsToKeep;
            MonthlyBackupsToKeep = monthlyBackupsToKeep;
            AssignedVolumesCount = assignedVolumesCount;
            PolicyState = policyState;
        }

        // Preserve 1.21.0 GA mutable setters on read-only-in-spec properties.
        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ProvisioningState { get; set; }

        /// <summary> The number of volumes currently using this Backup Policy. </summary>
        public int? AssignedVolumesCount { get; set; }
    }
}

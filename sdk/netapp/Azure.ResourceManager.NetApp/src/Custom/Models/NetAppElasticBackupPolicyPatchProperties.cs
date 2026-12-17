// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // NetAppElasticBackupPolicyUpdateProperties is generated from the instantiated
    // Azure.ResourceManager.Foundations.ResourceUpdateModel used by the PATCH operation,
    // not from an addressable service model in the NetApp TypeSpec files. Because there is
    // no TypeSpec declaration to target with @@clientName, use CodeGenType to keep the
    // shorter v1.15-compatible SDK name.
    [CodeGenType("NetAppElasticBackupPolicyUpdateProperties")]
    [CodeGenSuppress("NetAppElasticBackupPolicyPatchProperties", typeof(int?), typeof(int?), typeof(int?), typeof(ElasticBackupPolicyState?))]
    public partial class NetAppElasticBackupPolicyPatchProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="NetAppElasticBackupPolicyPatchProperties"/>. </summary>
        /// <param name="dailyBackupsToKeep"> Daily backups count to keep. </param>
        /// <param name="weeklyBackupsToKeep"> Weekly backups count to keep. </param>
        /// <param name="monthlyBackupsToKeep"> Monthly backups count to keep. </param>
        /// <param name="policyState"> The property to identify whether Backup Policy is enabled or not. </param>
        public NetAppElasticBackupPolicyPatchProperties(
            int? dailyBackupsToKeep = default,
            int? weeklyBackupsToKeep = default,
            int? monthlyBackupsToKeep = default,
            ElasticBackupPolicyState? policyState = default)
        {
            DailyBackupsToKeep = dailyBackupsToKeep;
            WeeklyBackupsToKeep = weeklyBackupsToKeep;
            MonthlyBackupsToKeep = monthlyBackupsToKeep;
            PolicyState = policyState;
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // NetAppElasticSnapshotPolicyUpdateProperties is generated from the instantiated
    // Azure.ResourceManager.Foundations.ResourceUpdateModel used by the PATCH operation,
    // not from an addressable service model in the NetApp TypeSpec files. Because there is
    // no TypeSpec declaration to target with @@clientName, use CodeGenType to keep the
    // shorter v1.15-compatible SDK name.
    [CodeGenType("NetAppElasticSnapshotPolicyUpdateProperties")]
    [CodeGenSuppress(
        "NetAppElasticSnapshotPolicyPatchProperties",
        typeof(ElasticSnapshotPolicyHourlySchedule),
        typeof(ElasticSnapshotPolicyDailySchedule),
        typeof(ElasticSnapshotPolicyWeeklySchedule),
        typeof(ElasticSnapshotPolicyMonthlySchedule),
        typeof(ElasticSnapshotPolicyStatus?))]
    public partial class NetAppElasticSnapshotPolicyPatchProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="NetAppElasticSnapshotPolicyPatchProperties"/>. </summary>
        /// <param name="hourlySchedule"> Schedule for hourly snapshots. </param>
        /// <param name="dailySchedule"> Schedule for daily snapshots. </param>
        /// <param name="weeklySchedule"> Schedule for weekly snapshots. </param>
        /// <param name="monthlySchedule"> Schedule for monthly snapshots. </param>
        /// <param name="policyStatus"> Configures if the snapshot policy is enabled on the volumes connected to the policy. </param>
        public NetAppElasticSnapshotPolicyPatchProperties(
            ElasticSnapshotPolicyHourlySchedule hourlySchedule = null,
            ElasticSnapshotPolicyDailySchedule dailySchedule = null,
            ElasticSnapshotPolicyWeeklySchedule weeklySchedule = null,
            ElasticSnapshotPolicyMonthlySchedule monthlySchedule = null,
            ElasticSnapshotPolicyStatus? policyStatus = default)
        {
            HourlySchedule = hourlySchedule;
            DailySchedule = dailySchedule;
            WeeklySchedule = weeklySchedule;
            MonthlySchedule = monthlySchedule;
            PolicyStatus = policyStatus;
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional-default constructor and mutable ProvisioningState setter.
    [CodeGenSuppress(
        "ElasticSnapshotPolicyProperties",
        typeof(ElasticSnapshotPolicyHourlySchedule),
        typeof(ElasticSnapshotPolicyDailySchedule),
        typeof(ElasticSnapshotPolicyWeeklySchedule),
        typeof(ElasticSnapshotPolicyMonthlySchedule),
        typeof(ElasticSnapshotPolicyStatus?),
        typeof(NetAppProvisioningState?))]
    public partial class ElasticSnapshotPolicyProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticSnapshotPolicyProperties"/>. </summary>
        /// <param name="hourlySchedule"> Schedule for hourly snapshots. </param>
        /// <param name="dailySchedule"> Schedule for daily snapshots. </param>
        /// <param name="weeklySchedule"> Schedule for weekly snapshots. </param>
        /// <param name="monthlySchedule"> Schedule for monthly snapshots. </param>
        /// <param name="policyStatus"> Configures if the snapshot policy is enabled on the volumes connected to the policy. </param>
        /// <param name="provisioningState"> Azure lifecycle management. </param>
        public ElasticSnapshotPolicyProperties(
            ElasticSnapshotPolicyHourlySchedule hourlySchedule = null,
            ElasticSnapshotPolicyDailySchedule dailySchedule = null,
            ElasticSnapshotPolicyWeeklySchedule weeklySchedule = null,
            ElasticSnapshotPolicyMonthlySchedule monthlySchedule = null,
            ElasticSnapshotPolicyStatus? policyStatus = default,
            NetAppProvisioningState? provisioningState = default)
        {
            HourlySchedule = hourlySchedule;
            DailySchedule = dailySchedule;
            WeeklySchedule = weeklySchedule;
            MonthlySchedule = monthlySchedule;
            PolicyStatus = policyStatus;
            ProvisioningState = provisioningState;
        }

        // Preserve 1.21.0 GA mutable setter on read-only-in-spec ProvisioningState property.
        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ProvisioningState { get; set; }
    }
}

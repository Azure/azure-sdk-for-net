// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults and null-safe DaysOfMonth initialization (generated ctor calls daysOfMonth.ToList()).
    [CodeGenSuppress("ElasticSnapshotPolicyMonthlySchedule", typeof(int?), typeof(IEnumerable<int>), typeof(int?), typeof(int?))]
    public partial class ElasticSnapshotPolicyMonthlySchedule
    {
        // Preserve 1.21.0 GA optional parameter defaults and initialize DaysOfMonth with ChangeTrackingList when null.
        /// <summary> Initializes a new instance of <see cref="ElasticSnapshotPolicyMonthlySchedule"/>. </summary>
        /// <param name="snapshotsToKeep"> Monthly snapshot count to keep. </param>
        /// <param name="daysOfMonth"> Indicates which days of the month snapshot should be taken. </param>
        /// <param name="hour"> Indicates which hour in UTC timezone a snapshot should be taken. </param>
        /// <param name="minute"> Indicates which minute snapshot should be taken. </param>
        public ElasticSnapshotPolicyMonthlySchedule(
            int? snapshotsToKeep = default,
            IEnumerable<int> daysOfMonth = null,
            int? hour = default,
            int? minute = default)
        {
            SnapshotsToKeep = snapshotsToKeep;
            DaysOfMonth = daysOfMonth is null ? (IList<int>)new ChangeTrackingList<int>() : new List<int>(daysOfMonth);
            Hour = hour;
            Minute = minute;
        }
    }
}

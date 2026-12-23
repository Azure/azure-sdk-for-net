// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults and null-safe Days initialization (generated ctor calls days.ToList()).
    [CodeGenSuppress("ElasticSnapshotPolicyWeeklySchedule", typeof(int?), typeof(IEnumerable<DayOfWeek>), typeof(int?), typeof(int?))]
    public partial class ElasticSnapshotPolicyWeeklySchedule
    {
        // Preserve 1.21.0 GA optional parameter defaults and initialize Days with ChangeTrackingList when null.
        /// <summary> Initializes a new instance of <see cref="ElasticSnapshotPolicyWeeklySchedule"/>. </summary>
        /// <param name="snapshotsToKeep"> Weekly snapshot count to keep. </param>
        /// <param name="days"> Indicates which weekdays snapshot should be taken. </param>
        /// <param name="hour"> Indicates which hour in UTC timezone a snapshot should be taken. </param>
        /// <param name="minute"> Indicates which minute snapshot should be taken. </param>
        public ElasticSnapshotPolicyWeeklySchedule(
            int? snapshotsToKeep = default,
            IEnumerable<DayOfWeek> days = null,
            int? hour = default,
            int? minute = default)
        {
            SnapshotsToKeep = snapshotsToKeep;
            Days = days is null ? (IList<DayOfWeek>)new ChangeTrackingList<DayOfWeek>() : new List<DayOfWeek>(days);
            Hour = hour;
            Minute = minute;
        }
    }
}

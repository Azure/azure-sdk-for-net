// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
    [CodeGenSuppress("ElasticSnapshotPolicyDailySchedule", typeof(int?), typeof(int?), typeof(int?))]
    public partial class ElasticSnapshotPolicyDailySchedule
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticSnapshotPolicyDailySchedule"/>. </summary>
        /// <param name="snapshotsToKeep"> Daily snapshot count to keep. </param>
        /// <param name="hour"> Indicates which hour in UTC timezone a snapshot should be taken. </param>
        /// <param name="minute"> Indicates which minute snapshot should be taken. </param>
        public ElasticSnapshotPolicyDailySchedule(int? snapshotsToKeep = default, int? hour = default, int? minute = default)
        {
            SnapshotsToKeep = snapshotsToKeep;
            Hour = hour;
            Minute = minute;
        }
    }
}

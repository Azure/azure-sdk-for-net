// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
    [CodeGenSuppress("ElasticSnapshotPolicyHourlySchedule", typeof(int?), typeof(int?))]
    public partial class ElasticSnapshotPolicyHourlySchedule
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticSnapshotPolicyHourlySchedule"/>. </summary>
        /// <param name="snapshotsToKeep"> Hourly snapshot count to keep. </param>
        /// <param name="minute"> Indicates which minute snapshot should be taken. </param>
        public ElasticSnapshotPolicyHourlySchedule(int? snapshotsToKeep = default, int? minute = default)
        {
            SnapshotsToKeep = snapshotsToKeep;
            Minute = minute;
        }
    }
}

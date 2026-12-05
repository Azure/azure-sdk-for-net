// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    public partial class PureStorageVolumeGroupSnapshotPostListResult
    {
        // Expose output-only snapshot list as IReadOnlyList<T> per Azure SDK guidelines;
        // main.tsp omits @visibility(Lifecycle.Read) and client.tsp cannot use unscoped decorators.
        /// <summary> Array of volume group snapshots. </summary>
        public IReadOnlyList<PureStorageVolumeGroupSnapshotData> Value { get; }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    // Internalized because VolumeGroupResource.GetSnapshots[Async] returns a Pageable/AsyncPageable
    // of VolumeGroupSnapshotResource and uses this response envelope only internally for paging.
    internal partial class VolumeGroupSnapshotPostListResult
    {
    }
}

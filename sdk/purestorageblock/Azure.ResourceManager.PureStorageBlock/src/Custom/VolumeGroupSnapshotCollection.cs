// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Threading;

namespace Azure.ResourceManager.PureStorageBlock
{
    public partial class VolumeGroupSnapshotCollection
    {
        // Rename the generated @orderby parameter to camelCase orderBy to follow .NET parameter naming guidelines.
        /// <summary>
        /// List volume group snapshots by volume group.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/PureStorage.Block/storagePools/{storagePoolName}/volumeGroups/{volumeGroupName}/snapshots. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> VolumeGroupSnapshots_ListByVolumeGroup. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-05-01-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="filter"> Filter expression to apply to the query. </param>
        /// <param name="orderBy"> Order by expression to apply to the query. </param>
        /// <param name="maxCount"> Maximum number of results to return. </param>
        /// <param name="skip"> Number of results to skip. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="VolumeGroupSnapshotResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<VolumeGroupSnapshotResource> GetAllAsync(string filter = default, string orderBy = default, int? maxCount = default, int? skip = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new AsyncPageableWrapper<VolumeGroupSnapshotData, VolumeGroupSnapshotResource>(
                new VolumeGroupSnapshotDataAsyncCollectionResultOfT(
                    _volumeGroupSnapshotsRestClient,
                    Guid.Parse(Id.SubscriptionId),
                    Id.ResourceGroupName,
                    Id.Parent.Name,
                    Id.Name,
                    filter,
                    orderBy,
                    maxCount,
                    skip,
                    context,
                    "VolumeGroupSnapshotCollection.GetAll"),
                data => new VolumeGroupSnapshotResource(Client, data));
        }

        // Rename the generated @orderby parameter to camelCase orderBy to follow .NET parameter naming guidelines.
        /// <summary>
        /// List volume group snapshots by volume group.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/PureStorage.Block/storagePools/{storagePoolName}/volumeGroups/{volumeGroupName}/snapshots. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> VolumeGroupSnapshots_ListByVolumeGroup. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-05-01-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="filter"> Filter expression to apply to the query. </param>
        /// <param name="orderBy"> Order by expression to apply to the query. </param>
        /// <param name="maxCount"> Maximum number of results to return. </param>
        /// <param name="skip"> Number of results to skip. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="VolumeGroupSnapshotResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<VolumeGroupSnapshotResource> GetAll(string filter = default, string orderBy = default, int? maxCount = default, int? skip = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new PageableWrapper<VolumeGroupSnapshotData, VolumeGroupSnapshotResource>(
                new VolumeGroupSnapshotDataCollectionResultOfT(
                    _volumeGroupSnapshotsRestClient,
                    Guid.Parse(Id.SubscriptionId),
                    Id.ResourceGroupName,
                    Id.Parent.Name,
                    Id.Name,
                    filter,
                    orderBy,
                    maxCount,
                    skip,
                    context,
                    "VolumeGroupSnapshotCollection.GetAll"),
                data => new VolumeGroupSnapshotResource(Client, data));
        }
    }
}

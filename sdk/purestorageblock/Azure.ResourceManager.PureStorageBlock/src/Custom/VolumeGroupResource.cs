// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Threading;
using Azure.ResourceManager.PureStorageBlock.Models;

namespace Azure.ResourceManager.PureStorageBlock
{
    public partial class VolumeGroupResource
    {
        // Customize GetSnapshotsAsync to expose an offset-based AsyncPageable<VolumeGroupSnapshotResource>
        // instead of the raw single-page VolumeGroupSnapshotPostListResult response envelope.
        /// <summary>
        /// List volume group snapshots using POST body parameters.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/PureStorage.Block/storagePools/{storagePoolName}/volumeGroups/{volumeGroupName}/getSnapshots. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> VolumeGroupSnapshots_ListSnapshots. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-05-01-preview. </description>
        /// </item>
        /// <item>
        /// <term> Resource. </term>
        /// <description> <see cref="VolumeGroupSnapshotResource"/>. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="content"> The content of the action request. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        /// <returns> An async collection of <see cref="VolumeGroupSnapshotResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<VolumeGroupSnapshotResource> GetSnapshotsAsync(PureStorageBlockVolumeGroupSnapshotListContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));

            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new AsyncPageableWrapper<VolumeGroupSnapshotData, VolumeGroupSnapshotResource>(
                new VolumeGroupSnapshotsGetSnapshotsAsyncCollectionResultOfT(
                    _volumeGroupSnapshotsRestClient,
                    Guid.Parse(Id.SubscriptionId),
                    Id.ResourceGroupName,
                    Id.Parent.Name,
                    Id.Name,
                    content,
                    context,
                    "VolumeGroupResource.GetSnapshots"),
                data => new VolumeGroupSnapshotResource(Client, data));
        }

        // Customize GetSnapshots to expose an offset-based Pageable<VolumeGroupSnapshotResource>
        // instead of the raw single-page VolumeGroupSnapshotPostListResult response envelope.
        /// <summary>
        /// List volume group snapshots using POST body parameters.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/PureStorage.Block/storagePools/{storagePoolName}/volumeGroups/{volumeGroupName}/getSnapshots. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> VolumeGroupSnapshots_ListSnapshots. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-05-01-preview. </description>
        /// </item>
        /// <item>
        /// <term> Resource. </term>
        /// <description> <see cref="VolumeGroupSnapshotResource"/>. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="content"> The content of the action request. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        /// <returns> A collection of <see cref="VolumeGroupSnapshotResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<VolumeGroupSnapshotResource> GetSnapshots(PureStorageBlockVolumeGroupSnapshotListContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));

            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new PageableWrapper<VolumeGroupSnapshotData, VolumeGroupSnapshotResource>(
                new VolumeGroupSnapshotsGetSnapshotsCollectionResultOfT(
                    _volumeGroupSnapshotsRestClient,
                    Guid.Parse(Id.SubscriptionId),
                    Id.ResourceGroupName,
                    Id.Parent.Name,
                    Id.Name,
                    content,
                    context,
                    "VolumeGroupResource.GetSnapshots"),
                data => new VolumeGroupSnapshotResource(Client, data));
        }
    }
}

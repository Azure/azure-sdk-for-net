// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Threading;

namespace Azure.ResourceManager.Maintenance.Mocking
{
    public partial class MockableMaintenanceSubscriptionResource
    {
        // The compatibility methods wrap the same list response in the GA resource type.
        /// <summary> Get Configuration records within a subscription. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual AsyncPageable<MaintenanceApplyUpdateResource> GetMaintenanceApplyUpdatesAsync(CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new AsyncPageableWrapper<MaintenanceApplyUpdateData, MaintenanceApplyUpdateResource>(
                new MaintenanceApplyUpdate.GetAllAsyncCollectionResultOfT(MaintenanceApplyUpdateRestClient, Guid.Parse(Id.SubscriptionId), context, "MockableMaintenanceSubscriptionResource.GetMaintenanceApplyUpdates"),
                data => new MaintenanceApplyUpdateResource(Client, data));
        }

        /// <summary> Get Configuration records within a subscription. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual Pageable<MaintenanceApplyUpdateResource> GetMaintenanceApplyUpdates(CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new PageableWrapper<MaintenanceApplyUpdateData, MaintenanceApplyUpdateResource>(
                new MaintenanceApplyUpdate.GetAllCollectionResultOfT(MaintenanceApplyUpdateRestClient, Guid.Parse(Id.SubscriptionId), context, "MockableMaintenanceSubscriptionResource.GetMaintenanceApplyUpdates"),
                data => new MaintenanceApplyUpdateResource(Client, data));
        }
    }
}

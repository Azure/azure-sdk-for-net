// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading;
using Azure.ResourceManager.Compute.WorkloadManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Compute.WorkloadManager
{
    // Remove after https://github.com/Azure/azure-sdk-for-net/issues/63508 is fixed in the pinned generator.
    [CodeGenSuppress("GetAllAsync", typeof(CancellationToken))]
    public partial class WorkloadSpaceCollection
    {
        /// <summary> Lists workload spaces in a resource group. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="WorkloadSpaceResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<WorkloadSpaceResource> GetAllAsync(CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            Guid subscriptionId = Guid.Parse(Id.SubscriptionId);
            string resourceGroupName = Id.ResourceGroupName;
            return CancellationAwarePageableHelpers.CreateAsyncPageable(
                _workloadSpacesRestClient.Pipeline,
                _workloadSpacesRestClient.ClientDiagnostics,
                "WorkloadSpaceCollection.GetAll",
                context,
                nextLink => nextLink != null
                    ? _workloadSpacesRestClient.CreateNextGetByResourceGroupRequest(nextLink, subscriptionId, resourceGroupName, context)
                    : _workloadSpacesRestClient.CreateGetByResourceGroupRequest(subscriptionId, resourceGroupName, context),
                response =>
                {
                    var result = WorkloadSpaceListResult.FromResponse(response);
                    return ((IReadOnlyList<WorkloadSpaceData>)result.Value, result.NextLink);
                },
                data => new WorkloadSpaceResource(Client, data));
        }
    }
}

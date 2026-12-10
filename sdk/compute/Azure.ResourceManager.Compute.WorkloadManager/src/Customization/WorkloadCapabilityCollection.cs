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
    public partial class WorkloadCapabilityCollection
    {
        /// <summary> Lists capabilities for a workload space. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="WorkloadCapabilityResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<WorkloadCapabilityResource> GetAllAsync(CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            Guid subscriptionId = Guid.Parse(Id.SubscriptionId);
            string resourceGroupName = Id.ResourceGroupName;
            string spaceName = Id.Name;
            return CancellationAwarePageableHelpers.CreateAsyncPageable(
                _capabilitiesRestClient.Pipeline,
                _capabilitiesRestClient.ClientDiagnostics,
                "WorkloadCapabilityCollection.GetAll",
                context,
                nextLink => nextLink != null
                    ? _capabilitiesRestClient.CreateNextGetByWorkloadSpaceRequest(nextLink, subscriptionId, resourceGroupName, spaceName, context)
                    : _capabilitiesRestClient.CreateGetByWorkloadSpaceRequest(subscriptionId, resourceGroupName, spaceName, context),
                response =>
                {
                    var result = CapabilityListResult.FromResponse(response);
                    return ((IReadOnlyList<WorkloadCapabilityData>)result.Value, result.NextLink);
                },
                data => new WorkloadCapabilityResource(Client, data));
        }
    }
}

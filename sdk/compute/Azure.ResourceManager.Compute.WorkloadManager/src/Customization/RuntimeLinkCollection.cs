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
    public partial class RuntimeLinkCollection
    {
        /// <summary> Lists runtime links for a workload space. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="RuntimeLinkResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<RuntimeLinkResource> GetAllAsync(CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            Guid subscriptionId = Guid.Parse(Id.SubscriptionId);
            string resourceGroupName = Id.ResourceGroupName;
            string spaceName = Id.Name;
            return CancellationAwarePageableHelpers.CreateAsyncPageable(
                _runtimeLinksRestClient.Pipeline,
                _runtimeLinksRestClient.ClientDiagnostics,
                "RuntimeLinkCollection.GetAll",
                context,
                nextLink => nextLink != null
                    ? _runtimeLinksRestClient.CreateNextGetByWorkloadSpaceRequest(nextLink, subscriptionId, resourceGroupName, spaceName, context)
                    : _runtimeLinksRestClient.CreateGetByWorkloadSpaceRequest(subscriptionId, resourceGroupName, spaceName, context),
                response =>
                {
                    var result = RuntimeLinkListResult.FromResponse(response);
                    return ((IReadOnlyList<RuntimeLinkData>)result.Value, result.NextLink);
                },
                data => new RuntimeLinkResource(Client, data));
        }
    }
}

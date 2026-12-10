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
    public partial class RuntimeBindingCollection
    {
        /// <summary> Lists runtime bindings for a workload space. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="RuntimeBindingResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<RuntimeBindingResource> GetAllAsync(CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            Guid subscriptionId = Guid.Parse(Id.SubscriptionId);
            string resourceGroupName = Id.ResourceGroupName;
            string spaceName = Id.Name;
            return CancellationAwarePageableHelpers.CreateAsyncPageable(
                _runtimeBindingsRestClient.Pipeline,
                _runtimeBindingsRestClient.ClientDiagnostics,
                "RuntimeBindingCollection.GetAll",
                context,
                nextLink => nextLink != null
                    ? _runtimeBindingsRestClient.CreateNextGetByWorkloadSpaceRequest(nextLink, subscriptionId, resourceGroupName, spaceName, context)
                    : _runtimeBindingsRestClient.CreateGetByWorkloadSpaceRequest(subscriptionId, resourceGroupName, spaceName, context),
                response =>
                {
                    var result = RuntimeBindingListResult.FromResponse(response);
                    return ((IReadOnlyList<RuntimeBindingData>)result.Value, result.NextLink);
                },
                data => new RuntimeBindingResource(Client, data));
        }
    }
}

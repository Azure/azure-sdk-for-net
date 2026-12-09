// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading;
using Azure.ResourceManager.Compute.WorkloadManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Compute.WorkloadManager.Mocking
{
    // Remove after https://github.com/Azure/azure-sdk-for-net/issues/62600 and
    // https://github.com/Azure/azure-sdk-for-net/issues/63508 are fixed in the pinned generator.
    [CodeGenSuppress("WorkloadSpacesRestClient")]
    public partial class MockableComputeWorkloadManagerSubscriptionResource
    {
        private WorkloadSpaces WorkloadSpacesRestClient
        {
            get
            {
                if (_workloadSpacesRestClient == null)
                {
                    TryGetApiVersion(WorkloadSpaceResource.ResourceType, out string apiVersion);
                    _workloadSpacesRestClient = new WorkloadSpaces(
                        WorkloadSpacesClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint,
                        apiVersion ?? "2026-11-01-preview");
                }
                return _workloadSpacesRestClient;
            }
        }

        /// <summary> Lists workload spaces in a subscription. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="WorkloadSpaceResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<WorkloadSpaceResource> GetWorkloadSpacesAsync(CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            Guid subscriptionId = Guid.Parse(Id.SubscriptionId);
            return CancellationAwarePageableHelpers.CreateAsyncPageable(
                WorkloadSpacesRestClient.Pipeline,
                WorkloadSpacesRestClient.ClientDiagnostics,
                "MockableComputeWorkloadManagerSubscriptionResource.GetWorkloadSpaces",
                context,
                nextLink => nextLink != null
                    ? WorkloadSpacesRestClient.CreateNextGetBySubscriptionRequest(nextLink, subscriptionId, context)
                    : WorkloadSpacesRestClient.CreateGetBySubscriptionRequest(subscriptionId, context),
                response =>
                {
                    var result = WorkloadSpaceListResult.FromResponse(response);
                    return ((IReadOnlyList<WorkloadSpaceData>)result.Value, result.NextLink);
                },
                data => new WorkloadSpaceResource(Client, data));
        }
    }
}

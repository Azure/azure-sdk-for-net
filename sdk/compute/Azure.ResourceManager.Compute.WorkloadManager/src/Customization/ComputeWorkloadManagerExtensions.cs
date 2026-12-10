// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading;
using Azure.ResourceManager.Resources;

namespace Azure.ResourceManager.Compute.WorkloadManager
{
    // Remove after https://github.com/Azure/azure-sdk-for-net/issues/63508 is fixed in the pinned generator.
    public static partial class ComputeWorkloadManagerExtensions
    {
        /// <summary>
        /// Lists workload spaces in a subscription.
        /// <item>
        /// <term> Mocking. </term>
        /// <description> To mock this method, please mock <see cref="Mocking.MockableComputeWorkloadManagerSubscriptionResource.GetWorkloadSpacesAsync(CancellationToken)"/> instead. </description>
        /// </item>
        /// </summary>
        /// <param name="subscriptionResource"> The <see cref="SubscriptionResource"/> the method will execute against. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="System.ArgumentNullException"> <paramref name="subscriptionResource"/> is null. </exception>
        /// <returns> A collection of <see cref="WorkloadSpaceResource"/> that may take multiple service requests to iterate over. </returns>
        public static AsyncPageable<WorkloadSpaceResource> GetWorkloadSpacesAsync(this SubscriptionResource subscriptionResource, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(subscriptionResource, nameof(subscriptionResource));

            return GetMockableComputeWorkloadManagerSubscriptionResource(subscriptionResource).GetWorkloadSpacesAsync(cancellationToken);
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.ResourceManager.PrivateDns.Models;
using Azure.ResourceManager.Resources;

namespace Azure.ResourceManager.PrivateDns
{
    // Replacing the generated mockable methods also suppresses their extension methods; preserve those entry points.
    public static partial class PrivateDnsExtensions
    {
        /// <summary> Returns the private DNS zone records specified by the referencing target resource IDs. </summary>
        /// <param name="subscriptionResource"> The subscription the method will execute against. </param>
        /// <param name="content"> The request body. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> The private DNS resource references. </returns>
        /// <exception cref="ArgumentNullException"> <paramref name="subscriptionResource"/> or <paramref name="content"/> is null. </exception>
        public static async Task<Response<PrivateDnsResourceReferenceResult>> GetPrivateDnsResourceReferencesByTargetResourcesAsync(this SubscriptionResource subscriptionResource, PrivateDnsResourceReferenceContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(subscriptionResource, nameof(subscriptionResource));

            return await GetMockablePrivateDnsSubscriptionResource(subscriptionResource).GetPrivateDnsResourceReferencesByTargetResourcesAsync(content, cancellationToken).ConfigureAwait(false);
        }

        /// <summary> Returns the private DNS zone records specified by the referencing target resource IDs. </summary>
        /// <param name="subscriptionResource"> The subscription the method will execute against. </param>
        /// <param name="content"> The request body. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> The private DNS resource references. </returns>
        /// <exception cref="ArgumentNullException"> <paramref name="subscriptionResource"/> or <paramref name="content"/> is null. </exception>
        public static Response<PrivateDnsResourceReferenceResult> GetPrivateDnsResourceReferencesByTargetResources(this SubscriptionResource subscriptionResource, PrivateDnsResourceReferenceContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(subscriptionResource, nameof(subscriptionResource));

            return GetMockablePrivateDnsSubscriptionResource(subscriptionResource).GetPrivateDnsResourceReferencesByTargetResources(content, cancellationToken);
        }
    }
}

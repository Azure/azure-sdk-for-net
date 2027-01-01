// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;

namespace Azure.ResourceManager.ProviderHub
{
    // Backward-compat: 1.3.0 exposed nested-SKU collection and get accessors directly on
    // ResourceTypeRegistrationResource because NestedResourceTypeFirstRegistrationResource did
    // not exist as a separate resource. Now that NestedResourceTypeFirstRegistrationResource is
    // modeled as an intermediate child resource, the generator parents the nested-SKU collections
    // under it. These shims preserve the 1.3.0 GA signatures by constructing the intermediate
    // NestedResourceTypeFirstRegistrationResource identifier and delegating.
    public partial class ResourceTypeRegistrationResource
    {
        /// <summary> Gets a collection of NestedResourceTypeFirstSkus in the <see cref="ResourceTypeRegistrationResource"/>. </summary>
        /// <param name="nestedResourceTypeFirst"> The nestedResourceTypeFirst for the resource. </param>
        /// <returns> An object representing collection of NestedResourceTypeFirstSkus and their operations over a NestedResourceTypeFirstSkuResource. </returns>
        /// <exception cref="ArgumentNullException"> <paramref name="nestedResourceTypeFirst"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="nestedResourceTypeFirst"/> is an empty string, and was expected to be non-empty. </exception>
        public virtual NestedResourceTypeFirstSkuCollection GetNestedResourceTypeFirstSkus(string nestedResourceTypeFirst)
        {
            Argument.AssertNotNullOrEmpty(nestedResourceTypeFirst, nameof(nestedResourceTypeFirst));

            ResourceIdentifier nestedResourceId = NestedResourceTypeFirstRegistrationResource.CreateResourceIdentifier(
                Id.SubscriptionId,
                Id.Parent.Name,
                Id.Name,
                nestedResourceTypeFirst);
            return new NestedResourceTypeFirstSkuCollection(Client, nestedResourceId);
        }

        /// <summary> Gets the sku details for the given resource type and sku name. </summary>
        /// <param name="nestedResourceTypeFirst"> The nestedResourceTypeFirst for the resource. </param>
        /// <param name="sku"> The SKU. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="nestedResourceTypeFirst"/> or <paramref name="sku"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="nestedResourceTypeFirst"/> or <paramref name="sku"/> is an empty string, and was expected to be non-empty. </exception>
        [ForwardsClientCalls]
        public virtual async Task<Response<NestedResourceTypeFirstSkuResource>> GetNestedResourceTypeFirstSkuAsync(string nestedResourceTypeFirst, string sku, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(sku, nameof(sku));

            return await GetNestedResourceTypeFirstSkus(nestedResourceTypeFirst).GetAsync(sku, cancellationToken).ConfigureAwait(false);
        }

        /// <summary> Gets the sku details for the given resource type and sku name. </summary>
        /// <param name="nestedResourceTypeFirst"> The nestedResourceTypeFirst for the resource. </param>
        /// <param name="sku"> The SKU. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="nestedResourceTypeFirst"/> or <paramref name="sku"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="nestedResourceTypeFirst"/> or <paramref name="sku"/> is an empty string, and was expected to be non-empty. </exception>
        [ForwardsClientCalls]
        public virtual Response<NestedResourceTypeFirstSkuResource> GetNestedResourceTypeFirstSku(string nestedResourceTypeFirst, string sku, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(sku, nameof(sku));

            return GetNestedResourceTypeFirstSkus(nestedResourceTypeFirst).Get(sku, cancellationToken);
        }

        /// <summary> Gets a collection of NestedResourceTypeSecondSkus in the <see cref="ResourceTypeRegistrationResource"/>. </summary>
        /// <param name="nestedResourceTypeFirst"> The nestedResourceTypeFirst for the resource. </param>
        /// <param name="nestedResourceTypeSecond"> The nestedResourceTypeSecond for the resource. </param>
        /// <returns> An object representing collection of NestedResourceTypeSecondSkus and their operations over a NestedResourceTypeSecondSkuResource. </returns>
        /// <exception cref="ArgumentNullException"> <paramref name="nestedResourceTypeFirst"/> or <paramref name="nestedResourceTypeSecond"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="nestedResourceTypeFirst"/> or <paramref name="nestedResourceTypeSecond"/> is an empty string, and was expected to be non-empty. </exception>
        public virtual NestedResourceTypeSecondSkuCollection GetNestedResourceTypeSecondSkus(string nestedResourceTypeFirst, string nestedResourceTypeSecond)
        {
            Argument.AssertNotNullOrEmpty(nestedResourceTypeFirst, nameof(nestedResourceTypeFirst));
            Argument.AssertNotNullOrEmpty(nestedResourceTypeSecond, nameof(nestedResourceTypeSecond));

            ResourceIdentifier nestedResourceId = NestedResourceTypeFirstRegistrationResource.CreateResourceIdentifier(
                Id.SubscriptionId,
                Id.Parent.Name,
                Id.Name,
                nestedResourceTypeFirst);
            return new NestedResourceTypeSecondSkuCollection(Client, nestedResourceId, nestedResourceTypeSecond);
        }

        /// <summary> Gets the sku details for the given resource type and sku name. </summary>
        /// <param name="nestedResourceTypeFirst"> The nestedResourceTypeFirst for the resource. </param>
        /// <param name="nestedResourceTypeSecond"> The nestedResourceTypeSecond for the resource. </param>
        /// <param name="sku"> The SKU. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, or <paramref name="sku"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, or <paramref name="sku"/> is an empty string, and was expected to be non-empty. </exception>
        [ForwardsClientCalls]
        public virtual async Task<Response<NestedResourceTypeSecondSkuResource>> GetNestedResourceTypeSecondSkuAsync(string nestedResourceTypeFirst, string nestedResourceTypeSecond, string sku, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(sku, nameof(sku));

            return await GetNestedResourceTypeSecondSkus(nestedResourceTypeFirst, nestedResourceTypeSecond).GetAsync(sku, cancellationToken).ConfigureAwait(false);
        }

        /// <summary> Gets the sku details for the given resource type and sku name. </summary>
        /// <param name="nestedResourceTypeFirst"> The nestedResourceTypeFirst for the resource. </param>
        /// <param name="nestedResourceTypeSecond"> The nestedResourceTypeSecond for the resource. </param>
        /// <param name="sku"> The SKU. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, or <paramref name="sku"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, or <paramref name="sku"/> is an empty string, and was expected to be non-empty. </exception>
        [ForwardsClientCalls]
        public virtual Response<NestedResourceTypeSecondSkuResource> GetNestedResourceTypeSecondSku(string nestedResourceTypeFirst, string nestedResourceTypeSecond, string sku, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(sku, nameof(sku));

            return GetNestedResourceTypeSecondSkus(nestedResourceTypeFirst, nestedResourceTypeSecond).Get(sku, cancellationToken);
        }

        /// <summary> Gets a collection of NestedResourceTypeThirdSkus in the <see cref="ResourceTypeRegistrationResource"/>. </summary>
        /// <param name="nestedResourceTypeFirst"> The nestedResourceTypeFirst for the resource. </param>
        /// <param name="nestedResourceTypeSecond"> The nestedResourceTypeSecond for the resource. </param>
        /// <param name="nestedResourceTypeThird"> The nestedResourceTypeThird for the resource. </param>
        /// <returns> An object representing collection of NestedResourceTypeThirdSkus and their operations over a NestedResourceTypeThirdSkuResource. </returns>
        /// <exception cref="ArgumentNullException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, or <paramref name="nestedResourceTypeThird"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, or <paramref name="nestedResourceTypeThird"/> is an empty string, and was expected to be non-empty. </exception>
        public virtual NestedResourceTypeThirdSkuCollection GetNestedResourceTypeThirdSkus(string nestedResourceTypeFirst, string nestedResourceTypeSecond, string nestedResourceTypeThird)
        {
            Argument.AssertNotNullOrEmpty(nestedResourceTypeFirst, nameof(nestedResourceTypeFirst));
            Argument.AssertNotNullOrEmpty(nestedResourceTypeSecond, nameof(nestedResourceTypeSecond));
            Argument.AssertNotNullOrEmpty(nestedResourceTypeThird, nameof(nestedResourceTypeThird));

            ResourceIdentifier nestedResourceId = NestedResourceTypeFirstRegistrationResource.CreateResourceIdentifier(
                Id.SubscriptionId,
                Id.Parent.Name,
                Id.Name,
                nestedResourceTypeFirst);
            return new NestedResourceTypeThirdSkuCollection(Client, nestedResourceId, nestedResourceTypeSecond, nestedResourceTypeThird);
        }

        /// <summary> Gets the sku details for the given resource type and sku name. </summary>
        /// <param name="nestedResourceTypeFirst"> The nestedResourceTypeFirst for the resource. </param>
        /// <param name="nestedResourceTypeSecond"> The nestedResourceTypeSecond for the resource. </param>
        /// <param name="nestedResourceTypeThird"> The nestedResourceTypeThird for the resource. </param>
        /// <param name="sku"> The SKU. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, <paramref name="nestedResourceTypeThird"/>, or <paramref name="sku"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, <paramref name="nestedResourceTypeThird"/>, or <paramref name="sku"/> is an empty string, and was expected to be non-empty. </exception>
        [ForwardsClientCalls]
        public virtual async Task<Response<NestedResourceTypeThirdSkuResource>> GetNestedResourceTypeThirdSkuAsync(string nestedResourceTypeFirst, string nestedResourceTypeSecond, string nestedResourceTypeThird, string sku, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(sku, nameof(sku));

            return await GetNestedResourceTypeThirdSkus(nestedResourceTypeFirst, nestedResourceTypeSecond, nestedResourceTypeThird).GetAsync(sku, cancellationToken).ConfigureAwait(false);
        }

        /// <summary> Gets the sku details for the given resource type and sku name. </summary>
        /// <param name="nestedResourceTypeFirst"> The nestedResourceTypeFirst for the resource. </param>
        /// <param name="nestedResourceTypeSecond"> The nestedResourceTypeSecond for the resource. </param>
        /// <param name="nestedResourceTypeThird"> The nestedResourceTypeThird for the resource. </param>
        /// <param name="sku"> The SKU. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, <paramref name="nestedResourceTypeThird"/>, or <paramref name="sku"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="nestedResourceTypeFirst"/>, <paramref name="nestedResourceTypeSecond"/>, <paramref name="nestedResourceTypeThird"/>, or <paramref name="sku"/> is an empty string, and was expected to be non-empty. </exception>
        [ForwardsClientCalls]
        public virtual Response<NestedResourceTypeThirdSkuResource> GetNestedResourceTypeThirdSku(string nestedResourceTypeFirst, string nestedResourceTypeSecond, string nestedResourceTypeThird, string sku, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(sku, nameof(sku));

            return GetNestedResourceTypeThirdSkus(nestedResourceTypeFirst, nestedResourceTypeSecond, nestedResourceTypeThird).Get(sku, cancellationToken);
        }
    }
}

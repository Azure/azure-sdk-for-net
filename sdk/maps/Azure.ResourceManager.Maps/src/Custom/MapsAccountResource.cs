// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618

using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.ResourceManager.Maps.Models;

namespace Azure.ResourceManager.Maps
{
    public partial class MapsAccountResource
    {
        // Backward compat: GA 1.1.0 exposed UpdateAsync as a non-LRO operation returning Response<MapsAccountResource>.
        // In API version 2026-12-01 Accounts_Update became an LRO returning ArmOperation<MapsAccountResource>.
        // This shim preserves the GA 1.1.0 signature by waiting for completion and returning the resource response.
        /// <summary>
        /// Updates a Maps Account. Only a subset of the parameters may be updated after creation, such as Sku, Tags, Properties.
        /// </summary>
        /// <param name="patch"> The updated parameters for the Maps Account. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="patch"/> is null. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual async Task<Response<MapsAccountResource>> UpdateAsync(MapsAccountPatch patch, CancellationToken cancellationToken = default)
        {
            ArmOperation<MapsAccountResource> operation = await UpdateAsync(WaitUntil.Completed, patch, cancellationToken).ConfigureAwait(false);
            return Response.FromValue(operation.Value, operation.GetRawResponse());
        }

        // Backward compat: GA 1.1.0 exposed Update as a non-LRO operation returning Response<MapsAccountResource>.
        // In API version 2026-12-01 Accounts_Update became an LRO returning ArmOperation<MapsAccountResource>.
        // This shim preserves the GA 1.1.0 signature by waiting for completion and returning the resource response.
        /// <summary>
        /// Updates a Maps Account. Only a subset of the parameters may be updated after creation, such as Sku, Tags, Properties.
        /// </summary>
        /// <param name="patch"> The updated parameters for the Maps Account. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="patch"/> is null. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<MapsAccountResource> Update(MapsAccountPatch patch, CancellationToken cancellationToken = default)
        {
            ArmOperation<MapsAccountResource> operation = Update(WaitUntil.Completed, patch, cancellationToken);
            return Response.FromValue(operation.Value, operation.GetRawResponse());
        }

        // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
        // Preserves the GA 1.1.0 API surface as obsolete so existing callers remain binary- and source-compatible.
        /// <summary> Gets a collection of MapsCreatorResources in the MapsAccount. </summary>
        /// <returns> An object representing collection of MapsCreatorResources and their operations over a MapsCreatorResource. </returns>
        [Obsolete("This method is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual MapsCreatorCollection GetMapsCreators()
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
        // Preserves the GA 1.1.0 API surface as obsolete so existing callers remain binary- and source-compatible.
        /// <summary> Get a Maps Creator resource. </summary>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [Obsolete("This method is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [ForwardsClientCalls]
        public virtual Response<MapsCreatorResource> GetMapsCreator(string creatorName, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
        // Preserves the GA 1.1.0 API surface as obsolete so existing callers remain binary- and source-compatible.
        /// <summary> Get a Maps Creator resource. </summary>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [Obsolete("This method is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [ForwardsClientCalls]
        public virtual Task<Response<MapsCreatorResource>> GetMapsCreatorAsync(string creatorName, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");
    }
}

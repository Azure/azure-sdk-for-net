// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.ResourceManager.Maps
{
    // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
    // Preserves the GA 1.1.0 MapsCreatorCollection type as obsolete so existing callers remain binary- and source-compatible.
    /// <summary>
    /// A class representing a collection of <see cref="MapsCreatorResource"/> and their operations.
    /// </summary>
    [Obsolete("This type is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class MapsCreatorCollection : ArmCollection, IEnumerable<MapsCreatorResource>, IAsyncEnumerable<MapsCreatorResource>
    {
        /// <summary> Initializes a new instance of the <see cref="MapsCreatorCollection"/> class for mocking. </summary>
        protected MapsCreatorCollection()
        {
        }

        /// <summary> Create or update a Maps Creator resource. </summary>
        /// <param name="waitUntil"> <see cref="WaitUntil.Completed"/> if the method should wait to return until the long-running operation has completed on the service; <see cref="WaitUntil.Started"/> if it should return after starting the operation. </param>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="data"> The new or updated parameters for the Creator resource. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual ArmOperation<MapsCreatorResource> CreateOrUpdate(WaitUntil waitUntil, string creatorName, MapsCreatorData data, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Create or update a Maps Creator resource. </summary>
        /// <param name="waitUntil"> <see cref="WaitUntil.Completed"/> if the method should wait to return until the long-running operation has completed on the service; <see cref="WaitUntil.Started"/> if it should return after starting the operation. </param>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="data"> The new or updated parameters for the Creator resource. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<ArmOperation<MapsCreatorResource>> CreateOrUpdateAsync(WaitUntil waitUntil, string creatorName, MapsCreatorData data, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Get a Maps Creator resource. </summary>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<MapsCreatorResource> Get(string creatorName, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Get a Maps Creator resource. </summary>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<Response<MapsCreatorResource>> GetAsync(string creatorName, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Get all Creator instances for an Azure Maps Account. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Pageable<MapsCreatorResource> GetAll(CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Get all Creator instances for an Azure Maps Account. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual AsyncPageable<MapsCreatorResource> GetAllAsync(CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Checks to see if the resource exists in azure. </summary>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<bool> Exists(string creatorName, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Checks to see if the resource exists in azure. </summary>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<Response<bool>> ExistsAsync(string creatorName, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Tries to get details for this resource from the service. </summary>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual NullableResponse<MapsCreatorResource> GetIfExists(string creatorName, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Tries to get details for this resource from the service. </summary>
        /// <param name="creatorName"> The name of the Maps Creator instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<NullableResponse<MapsCreatorResource>> GetIfExistsAsync(string creatorName, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        IEnumerator<MapsCreatorResource> IEnumerable<MapsCreatorResource>.GetEnumerator()
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        IEnumerator IEnumerable.GetEnumerator()
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        IAsyncEnumerator<MapsCreatorResource> IAsyncEnumerable<MapsCreatorResource>.GetAsyncEnumerator(CancellationToken cancellationToken)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");
    }
}

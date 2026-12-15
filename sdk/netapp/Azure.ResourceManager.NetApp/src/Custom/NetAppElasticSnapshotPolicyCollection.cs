// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;

namespace Azure.ResourceManager.NetApp
{
    public partial class NetAppElasticSnapshotPolicyCollection
    {
        // Preserve 1.21.0 GA non-virtual direct GetEnumerator signature alongside generated explicit interface implementation.
        /// <summary> Returns an enumerator that iterates through the collection. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public IEnumerator<NetAppElasticSnapshotPolicyResource> GetEnumerator() => GetAll().GetEnumerator();

        // Preserve 1.21.0 GA non-virtual direct GetAsyncEnumerator signature alongside generated explicit interface implementation.
        /// <summary> Returns an enumerator that iterates asynchronously through the collection. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public IAsyncEnumerator<NetAppElasticSnapshotPolicyResource> GetAsyncEnumerator(CancellationToken cancellationToken = default) => GetAllAsync(cancellationToken).GetAsyncEnumerator(cancellationToken);
    }
}

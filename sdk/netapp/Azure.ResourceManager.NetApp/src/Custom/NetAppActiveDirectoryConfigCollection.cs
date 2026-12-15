// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;

namespace Azure.ResourceManager.NetApp
{
    public partial class NetAppActiveDirectoryConfigCollection
    {
        /// <summary> Returns an enumerator that iterates through the collection. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual IEnumerator<NetAppActiveDirectoryConfigResource> GetEnumerator() => GetAll().GetEnumerator();

        /// <summary> Returns an enumerator that iterates asynchronously through the collection. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual IAsyncEnumerator<NetAppActiveDirectoryConfigResource> GetAsyncEnumerator(CancellationToken cancellationToken = default) => GetAllAsync(cancellationToken).GetAsyncEnumerator(cancellationToken);
    }
}

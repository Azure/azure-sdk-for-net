// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading;
using System.Threading.Tasks;
using Azure.ResourceManager.Resources.Models;

namespace Azure.ResourceManager.Resources
{
    public partial class DataBoundaryResource
    {
        // The published overloads can target a different name at the same scope.
        /// <summary> Gets the data boundary at this scope. </summary>
        /// <param name="name"> The data boundary name. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual Response<DataBoundaryResource> Get(DataBoundaryName name, CancellationToken cancellationToken = default)
            => Client.GetDataBoundaryResource(CreateResourceIdentifier(Id.Parent.ToString(), name)).Get(cancellationToken);

        /// <summary> Gets the data boundary at this scope. </summary>
        /// <param name="name"> The data boundary name. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual Task<Response<DataBoundaryResource>> GetAsync(DataBoundaryName name, CancellationToken cancellationToken = default)
            => Client.GetDataBoundaryResource(CreateResourceIdentifier(Id.Parent.ToString(), name)).GetAsync(cancellationToken);
    }
}

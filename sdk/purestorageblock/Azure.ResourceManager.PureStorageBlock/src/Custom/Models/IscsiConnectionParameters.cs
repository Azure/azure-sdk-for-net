// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    internal partial class IscsiConnectionParameters
    {
        // Expose output-only endpoint list as IReadOnlyList<T> so safe-flattening on
        // PureStorageBlockConnectionParametersResult exposes IscsiEndpoints as IReadOnlyList<T>;
        // main.tsp omits @visibility(Lifecycle.Read) and client.tsp cannot use unscoped decorators.
        /// <summary> List of ISCSI endpoints for connection. </summary>
        public IReadOnlyList<PureStorageIscsiEndpoint> Endpoints { get; }
    }
}

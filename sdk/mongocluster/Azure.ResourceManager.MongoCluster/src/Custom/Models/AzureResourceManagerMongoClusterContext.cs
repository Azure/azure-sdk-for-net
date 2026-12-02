// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ClientModel.Primitives;
using Azure.ResourceManager.MongoCluster.Models;
using Azure.ResourceManager.Resources.Models;

namespace Azure.ResourceManager.MongoCluster
{
    // The pinned generator omits the internal failover wrapper type from the generated context,
    // so it is registered here manually to enable context-based serialization.
    [ModelReaderWriterBuildable(typeof(SubResource))]
    [ModelReaderWriterBuildable(typeof(ServiceManagedFailoverProperties))]
    public partial class AzureResourceManagerMongoClusterContext : ModelReaderWriterContext
    {
    }
}

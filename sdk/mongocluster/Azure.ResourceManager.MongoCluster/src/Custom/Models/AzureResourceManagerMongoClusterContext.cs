// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ClientModel.Primitives;
using Azure.ResourceManager.MongoCluster.Models;
using Azure.ResourceManager.Resources.Models;

namespace Azure.ResourceManager.MongoCluster
{
    [ModelReaderWriterBuildable(typeof(SubResource))]
    // The generator excludes new internal models; opt this wrapper into context-based reads.
    // Tracking: https://github.com/microsoft/typespec/issues/12737
    [ModelReaderWriterBuildable(typeof(ServiceManagedFailoverProperties))]
    public partial class AzureResourceManagerMongoClusterContext : ModelReaderWriterContext
    {
    }
}

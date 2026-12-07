// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ClientModel.Primitives;
using Azure.ResourceManager.MongoCluster.Models;
using Azure.ResourceManager.Resources.Models;

namespace Azure.ResourceManager.MongoCluster
{
    [ModelReaderWriterBuildable(typeof(SubResource))]
    // The base generator excludes new internal models; opt this flattened wrapper into context-based reads.
    // Once https://github.com/Azure/azure-sdk-for-net/issues/65388 is fixed, this custom code can be removed.
    [ModelReaderWriterBuildable(typeof(ServiceManagedFailoverProperties))]
    public partial class AzureResourceManagerMongoClusterContext : ModelReaderWriterContext
    {
    }
}

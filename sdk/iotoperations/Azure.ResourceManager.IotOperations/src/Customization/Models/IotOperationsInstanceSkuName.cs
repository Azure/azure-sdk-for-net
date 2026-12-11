// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.IotOperations.Models
{
    // Rename InstanceSkuName to IotOperationsInstanceSkuName to match the IotOperationsInstance* naming convention
    // in client.tsp while keeping tsp-location.yaml pinned to main until Azure/azure-rest-api-specs#48902 merges.
    [CodeGenType("InstanceSkuName")]
    public readonly partial struct IotOperationsInstanceSkuName
    {
    }
}

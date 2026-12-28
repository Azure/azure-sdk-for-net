// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.DeviceRegistry.Models
{
    // TODO: Remove after preserving AssetEndpointProfileUpdateProperties in azure-rest-api-specs and resolving https://github.com/microsoft/typespec/issues/12856.
    [CodeGenType("DeviceRegistryAssetEndpointProfileUpdateProperties")]
    public partial class AssetEndpointProfileUpdateProperties
    {
    }
}

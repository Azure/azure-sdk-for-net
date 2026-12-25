// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.DeviceRegistry.Models
{
    // NamespaceUpdateProperties is synthesized by the ARM ResourceUpdateModel template in TypeSpec
    // and cannot be targeted directly via @@clientName in client.tsp, so rename it with [CodeGenType]
    // to match DeviceRegistryNamespaceProperties and avoid a generic Namespace* public type name.
    [CodeGenType("NamespaceUpdateProperties")]
    public partial class DeviceRegistryNamespaceUpdateProperties
    {
    }
}

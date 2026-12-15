// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Qualify the synthesized ResourceUpdateModel properties type consistently with the external cluster family.
    [CodeGenType("ExternalClusterUpdateProperties")]
    public partial class NetAppExternalClusterUpdateProperties { }
}

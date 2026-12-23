// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Keep the existing SDK name when the generated update wrapper gains the NetApp prefix.
    [CodeGenType("NetAppActiveDirectoryConfigUpdateProperties")]
    public partial class NetAppActiveDirectoryConfigPatchProperties { }
}

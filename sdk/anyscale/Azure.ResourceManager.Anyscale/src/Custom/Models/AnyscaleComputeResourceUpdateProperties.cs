// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Anyscale.Models
{
    // Rename synthesized ResourceUpdateModel template type to match AnyscaleComputeResource naming.
    [CodeGenType("CloudResourceUpdateProperties")]
    public partial class AnyscaleComputeResourceUpdateProperties
    {
    }
}

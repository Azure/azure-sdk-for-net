// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Anyscale.Models
{
    // Rename synthesized ResourceUpdateModel template type to add the Anyscale service prefix.
    [CodeGenType("ContainerImageUpdateProperties")]
    public partial class AnyscaleContainerImageUpdateProperties
    {
    }
}

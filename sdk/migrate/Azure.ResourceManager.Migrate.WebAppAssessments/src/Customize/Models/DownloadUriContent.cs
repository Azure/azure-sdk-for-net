// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Migrate.WebAppAssessments.Models
{
    // The action's anonymous request model cannot be targeted by a TypeSpec clientName augmentation.
    [CodeGenType("DownloadUrlContent")]
    public partial class DownloadUriContent
    {
    }
}

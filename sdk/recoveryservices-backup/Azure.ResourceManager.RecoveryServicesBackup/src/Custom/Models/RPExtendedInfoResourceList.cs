// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    // Preserve the result type name shipped in 1.6.0 while future clients use a descriptive result name.
    /// <summary> List of the additional details of recovery points. </summary>
    [CodeGenType("RecoveryPointExtendedInfoListResult")]
    public partial class RPExtendedInfoResourceList
    {
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    // Preserve the type name shipped in 1.6.0 while the TypeSpec projection uses .NET Vm casing.
    /// <summary> Specifies how existing Basic VM protection is handled when configuring protection. </summary>
    [CodeGenType("ExistingBasicVmProtection")]
    public readonly partial struct ExistingBasicVMProtection
    {
    }
}

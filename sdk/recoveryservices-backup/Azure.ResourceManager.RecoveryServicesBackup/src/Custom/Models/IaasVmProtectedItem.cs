// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    public partial class IaasVmProtectedItem
    {
        // Preserve the property name shipped in 1.6.0 while the TypeSpec projection uses .NET Vm casing.
        /// <summary> Specifies how existing Basic VM protection is handled when configuring protection. </summary>
        [CodeGenMember("ExistingBasicVmProtection")]
        public ExistingBasicVMProtection? ExistingBasicVMProtection { get; set; }
    }
}

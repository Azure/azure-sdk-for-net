// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    // Preserve the type name shipped in 1.6.0 while the TypeSpec projection uses FileSystem casing.
    /// <summary> Per-volume file-system metadata captured on the VM. </summary>
    [CodeGenType("RecoveryPointFileSystemInfo")]
    public partial class RecoveryPointFilesystemInfo
    {
    }
}

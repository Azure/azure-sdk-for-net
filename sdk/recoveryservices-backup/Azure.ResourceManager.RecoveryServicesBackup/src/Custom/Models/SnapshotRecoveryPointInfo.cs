// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    public partial class SnapshotRecoveryPointInfo
    {
        // Preserve the property name shipped in 1.6.0 while the TypeSpec projection uses FileSystem casing.
        /// <summary> Per-volume file-system metadata captured on the VM. </summary>
        [CodeGenMember("SourceFileSystemInfo")]
        public IList<RecoveryPointFilesystemInfo> SourceFilesystemInfo { get; }
    }
}

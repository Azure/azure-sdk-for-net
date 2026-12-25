// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    public partial class RecoveryPointDiskInfo
    {
        // Preserve the string property shipped in 1.6.0 while future clients expose the documented ARM resource ID semantically.
        /// <summary> ARM ID of the managed disk. </summary>
        [CodeGenMember("ManagedDiskId")]
        public string ManagedDiskId { get; set; }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    public partial class DiskInformation
    {
        // Preserve the property name shipped in 1.6.0 while the TypeSpec projection uses the two-letter GB acronym.
        /// <summary> Size of the disk in GB. </summary>
        [CodeGenMember("DiskSizeInGB")]
        public int? DiskSizeInGb { get; set; }
    }
}

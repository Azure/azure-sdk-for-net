// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    public readonly partial struct BackupDataSourceType
    {
        // Preserve the enum-like member name shipped in 1.6.0 while the TypeSpec projection uses Sql casing.
        /// <summary> A SQL Server instance. </summary>
        [CodeGenMember("SqlInstance")]
        public static BackupDataSourceType SQLInstance { get; } = new BackupDataSourceType("SQLInstance");
    }
}

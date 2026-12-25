// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    public partial class BackupDatabaseInRecoveryPoint
    {
        // Preserve the property name shipped in 1.6.0 while the TypeSpec projection separates DataSource.
        /// <summary> Data source ID for the database. </summary>
        [CodeGenMember("DataSourceId")]
        public string DatasourceId { get; set; }

        // Preserve the property name shipped in 1.6.0 while the TypeSpec projection separates DataSource.
        /// <summary> Data source name for the database. </summary>
        [CodeGenMember("DataSourceName")]
        public string DatasourceName { get; set; }
    }
}

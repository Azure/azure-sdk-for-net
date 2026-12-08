// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ComponentModel;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.CosmosDB.Models
{
    [CodeGenSuppress("CosmosDBAccountBackupPolicy", typeof(string), typeof(BackupPolicyMigrationState))]
    public static partial class ArmCosmosDBModelFactory
    {
        // The generated compatibility overload constructs the abstract base. Preserve the GA
        // fallback implementation, including its default discriminator, instead.
        /// <summary> Creates a backup policy for mocking. </summary>
        /// <param name="backupPolicyType"> Retained for compatibility; the fallback discriminator is used. </param>
        /// <param name="migrationState"> The state of migration between backup policies. </param>
        /// <returns> A backup policy instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static CosmosDBAccountBackupPolicy CosmosDBAccountBackupPolicy(string backupPolicyType, BackupPolicyMigrationState migrationState)
        {
            return new UnknownBackupPolicy(default, migrationState, default, default);
        }
    }
}

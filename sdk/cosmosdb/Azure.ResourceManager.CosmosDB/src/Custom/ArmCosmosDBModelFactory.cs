// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ComponentModel;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.CosmosDB.Models
{
    [CodeGenSuppress("CosmosDBAccountBackupPolicy", typeof(string), typeof(BackupPolicyMigrationState))]
    public static partial class ArmCosmosDBModelFactory
    {
        // The generated compatibility overload constructs the abstract base. Delegate to the
        // generated factory to use a concrete fallback while forwarding the discriminator.
        /// <summary> Creates a backup policy for mocking. </summary>
        /// <param name="backupPolicyType"> The backup policy discriminator, or null to use the fallback discriminator. </param>
        /// <param name="migrationState"> The state of migration between backup policies. </param>
        /// <returns> A backup policy instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static CosmosDBAccountBackupPolicy CosmosDBAccountBackupPolicy(string backupPolicyType, BackupPolicyMigrationState migrationState)
        {
            return CosmosDBAccountBackupPolicy(backupPolicyType, migrationState, default);
        }
    }
}

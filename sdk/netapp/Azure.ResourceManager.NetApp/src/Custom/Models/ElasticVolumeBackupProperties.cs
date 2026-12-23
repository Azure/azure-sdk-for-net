// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
    [CodeGenSuppress("ElasticVolumeBackupProperties", typeof(ResourceIdentifier), typeof(ElasticVolumePolicyEnforcement?), typeof(ResourceIdentifier))]
    public partial class ElasticVolumeBackupProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticVolumeBackupProperties"/>. </summary>
        /// <param name="elasticBackupPolicyResourceId"> ResourceId used to identify Elastic Backup Policy. </param>
        /// <param name="policyEnforcement"> The property to decide policy is enforced or not on the volume. </param>
        /// <param name="elasticBackupVaultResourceId"> ResourceId used to identify Elastic Backup Vault. </param>
        public ElasticVolumeBackupProperties(
            ResourceIdentifier elasticBackupPolicyResourceId = null,
            ElasticVolumePolicyEnforcement? policyEnforcement = default,
            ResourceIdentifier elasticBackupVaultResourceId = null)
        {
            ElasticBackupPolicyResourceId = elasticBackupPolicyResourceId;
            PolicyEnforcement = policyEnforcement;
            ElasticBackupVaultResourceId = elasticBackupVaultResourceId;
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.RecoveryServicesBackup.Models
{
    public partial class RecoveryPointExtendedInfoContent
    {
        // Preserve the property name shipped in 1.6.0 while the TypeSpec projection removes the generated model-name prefix.
        /// <summary> ARM IDs of recovery points whose additional details are fetched. </summary>
        [CodeGenMember("RecoveryPointIds")]
        public IList<string> GetRPExtendedInfoContentRecoveryPointIds => Properties is null ? default : Properties.RecoveryPointIds;
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults and null-safe Tags initialization (generated ctor overwrites Tags with null).
    [CodeGenSuppress("NetAppElasticBackupPolicyPatch", typeof(IDictionary<string, string>), typeof(NetAppElasticBackupPolicyPatchProperties))]
    public partial class NetAppElasticBackupPolicyPatch
    {
        // Preserve 1.21.0 GA optional parameter defaults and keep Tags initialized as ChangeTrackingDictionary when null.
        /// <summary> Initializes a new instance of <see cref="NetAppElasticBackupPolicyPatch"/>. </summary>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="properties"> The resource-specific properties for this resource. </param>
        public NetAppElasticBackupPolicyPatch(
            IDictionary<string, string> tags = null,
            NetAppElasticBackupPolicyPatchProperties properties = null)
        {
            Tags = tags ?? new ChangeTrackingDictionary<string, string>();
            Properties = properties;
        }
    }
}

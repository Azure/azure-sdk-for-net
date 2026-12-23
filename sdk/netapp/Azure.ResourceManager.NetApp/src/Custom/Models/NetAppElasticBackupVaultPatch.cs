// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter default and null-safe Tags initialization (generated ctor overwrites Tags with null).
    [CodeGenSuppress("NetAppElasticBackupVaultPatch", typeof(IDictionary<string, string>))]
    public partial class NetAppElasticBackupVaultPatch
    {
        // Preserve 1.21.0 GA optional parameter default and keep Tags initialized as ChangeTrackingDictionary when null.
        /// <summary> Initializes a new instance of <see cref="NetAppElasticBackupVaultPatch"/>. </summary>
        /// <param name="tags"> Resource tags. </param>
        public NetAppElasticBackupVaultPatch(IDictionary<string, string> tags = null)
        {
            Tags = tags ?? new ChangeTrackingDictionary<string, string>();
        }
    }
}

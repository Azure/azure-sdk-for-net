// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults and null-safe Tags initialization (generated ctor overwrites Tags with null).
    [CodeGenSuppress("NetAppElasticSnapshotPolicyPatch", typeof(IDictionary<string, string>), typeof(NetAppElasticSnapshotPolicyPatchProperties))]
    public partial class NetAppElasticSnapshotPolicyPatch
    {
        // Preserve 1.21.0 GA optional parameter defaults and keep Tags initialized as ChangeTrackingDictionary when null.
        /// <summary> Initializes a new instance of <see cref="NetAppElasticSnapshotPolicyPatch"/>. </summary>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="properties"> The resource-specific properties for this resource. </param>
        public NetAppElasticSnapshotPolicyPatch(
            IDictionary<string, string> tags = null,
            NetAppElasticSnapshotPolicyPatchProperties properties = null)
        {
            Tags = tags ?? new ChangeTrackingDictionary<string, string>();
            Properties = properties;
        }
    }
}

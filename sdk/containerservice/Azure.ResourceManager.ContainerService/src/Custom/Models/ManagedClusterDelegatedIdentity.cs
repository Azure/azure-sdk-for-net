// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ContainerService.Models
{
    [CodeGenSuppress("ManagedClusterDelegatedIdentity", typeof(ResourceIdentifier), typeof(string))]
    public partial class ManagedClusterDelegatedIdentity
    {
        /// <summary> Initializes a new instance of <see cref="ManagedClusterDelegatedIdentity"/>. </summary>
        /// <param name="resourceId"> The ARM resource id of the delegated resource - internal use only. </param>
        /// <param name="referralResource"> The delegation id of the referral delegation (optional) - internal use only. </param>
        public ManagedClusterDelegatedIdentity(ResourceIdentifier resourceId, string referralResource) : this()
        {
            ResourceId = resourceId;
            ReferralResource = referralResource;
        }
    }
}

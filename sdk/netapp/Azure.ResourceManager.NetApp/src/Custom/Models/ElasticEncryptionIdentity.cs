// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional-default constructor and mutable PrincipalId setter.
    [CodeGenSuppress("ElasticEncryptionIdentity", typeof(string), typeof(ResourceIdentifier), typeof(string))]
    public partial class ElasticEncryptionIdentity
    {
        // Preserve 1.21.0 GA optional parameter defaults omitted by the generated backward-compatibility constructor.
        /// <summary> Initializes a new instance of <see cref="ElasticEncryptionIdentity"/>. </summary>
        /// <param name="principalId"> The principal ID (object ID) of the identity used to authenticate with key vault. Read-only. </param>
        /// <param name="userAssignedIdentity"> The ARM resource identifier of the user assigned identity used to authenticate with key vault. Applicable if identity.type has 'UserAssigned'. It should match key of identity.userAssignedIdentities. </param>
        /// <param name="federatedClientId"> ClientId of the multi-tenant Entra ID Application. Used to access cross-tenant keyvaults. </param>
        public ElasticEncryptionIdentity(string principalId = null, ResourceIdentifier userAssignedIdentity = null, string federatedClientId = null)
        {
            PrincipalId = principalId;
            UserAssignedIdentity = userAssignedIdentity;
            FederatedClientId = federatedClientId;
        }

        // Preserve 1.21.0 GA mutable setter on read-only-in-spec PrincipalId property.
        /// <summary> The principal ID (object ID) of the identity used to authenticate with key vault. Read-only. </summary>
        public string PrincipalId { get; set; }
    }
}

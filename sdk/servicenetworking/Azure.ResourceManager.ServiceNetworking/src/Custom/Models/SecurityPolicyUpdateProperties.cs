// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ServiceNetworking.Models
{
    // TODO: Remove after preserving SecurityPolicyUpdateProperties in azure-rest-api-specs and resolving https://github.com/microsoft/typespec/issues/12856.
    [CodeGenType("ApplicationGatewayForContainersSecurityPolicyUpdateProperties")]
    public partial class SecurityPolicyUpdateProperties
    {
    }
}

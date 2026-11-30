// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Enclave.Models
{
    // The pre-GA ApprovalSettings property shares its wire name with GranularApprovalSettings.
    // Exclude it from all-version generation so it cannot consume GA approval responses.
    [CodeGenSuppress("ApprovalSettings")]
    public partial class VirtualEnclaveCommunityProperties
    {
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Compute.WorkloadManager.Models
{
    // Rename the synthesized ResourceUpdateModel properties type to include the Workload prefix,
    // consistent with all other WorkloadCapability* types in this library.
    [CodeGenType("CapabilityUpdateProperties")]
    public partial class WorkloadCapabilityUpdateProperties
    {
    }
}

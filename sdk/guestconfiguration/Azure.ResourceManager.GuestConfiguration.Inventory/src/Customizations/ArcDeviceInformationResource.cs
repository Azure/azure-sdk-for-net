// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.GuestConfiguration.Inventory
{
    // Require the modeled parent in all builds pending https://github.com/Azure/azure-sdk-for-net/issues/65867.
    [CodeGenSuppress("ValidateResourceId", typeof(ResourceIdentifier))]
    public partial class ArcDeviceInformationResource
    {
        // Replace the generated DEBUG-only terminal-type check.
        internal static void ValidateResourceId(ResourceIdentifier id) =>
            InventoryResourceIdentifier.ValidateResource(id, ResourceType, "Microsoft.HybridCompute/machines");
    }
}

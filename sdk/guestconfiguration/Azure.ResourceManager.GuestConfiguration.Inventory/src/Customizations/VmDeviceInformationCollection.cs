// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.GuestConfiguration.Inventory
{
    // Validate collection scopes in all builds pending https://github.com/Azure/azure-sdk-for-net/issues/65867.
    [CodeGenSuppress("ValidateResourceId", typeof(ResourceIdentifier))]
    public partial class VmDeviceInformationCollection
    {
        // Do not compile away scope validation in Release builds.
        internal static void ValidateResourceId(ResourceIdentifier id) =>
            InventoryResourceIdentifier.ValidateScope(id, "Microsoft.Compute/virtualMachines");
    }
}

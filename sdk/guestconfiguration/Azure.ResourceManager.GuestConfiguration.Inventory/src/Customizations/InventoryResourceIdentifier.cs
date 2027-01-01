// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;

namespace Azure.ResourceManager.GuestConfiguration.Inventory
{
    // Generated validators omit parent checks and are DEBUG-only: https://github.com/Azure/azure-sdk-for-net/issues/65867.
    internal static class InventoryResourceIdentifier
    {
        // Keep resource and parent validation active before a request can select the wrong VM or Arc machine.
        internal static void ValidateResource(ResourceIdentifier id, ResourceType resourceType, ResourceType parentType)
        {
            ValidateScope(id, resourceType);
            if (id.Parent.ResourceType != parentType)
            {
                throw new ArgumentException($"Invalid parent resource type {id.Parent.ResourceType} expected {parentType}", nameof(id));
            }
        }

        // Collection scopes must be checked in Release builds as well as Debug builds.
        internal static void ValidateScope(ResourceIdentifier id, ResourceType resourceType)
        {
            Argument.AssertNotNull(id, nameof(id));
            if (id.ResourceType != resourceType)
            {
                throw new ArgumentException($"Invalid resource type {id.ResourceType} expected {resourceType}", nameof(id));
            }
        }
    }
}

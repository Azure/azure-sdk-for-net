// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.Models;

namespace Azure.ResourceManager.Compute.BulkActions
{
    internal static class BulkCreateIdentitySerialization
    {
        private static readonly ManagedServiceIdentityType CombinedWithoutSpace = new("SystemAssigned,UserAssigned");

        internal static void Write(Utf8JsonWriter writer, ManagedServiceIdentity identity, ModelReaderWriterOptions options)
        {
            if (options.Format != "W")
            {
                ((IJsonModel<ManagedServiceIdentity>)identity).Write(writer, ModelSerializationExtensions.JsonV3Options);
                return;
            }

            // BulkActions accepts the v3 spelling but only enables both identities with the spaced value.
            if (identity.ManagedServiceIdentityType == CombinedWithoutSpace)
            {
                var normalized = new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssignedUserAssigned);
                foreach (var assignment in identity.UserAssignedIdentities)
                {
                    normalized.UserAssignedIdentities.Add(assignment);
                }
                identity = normalized;
            }

            ((IJsonModel<ManagedServiceIdentity>)identity).Write(writer, options);
        }
    }
}

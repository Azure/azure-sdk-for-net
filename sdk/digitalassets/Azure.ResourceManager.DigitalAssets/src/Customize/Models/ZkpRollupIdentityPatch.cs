// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.DigitalAssets.Models
{
    [CodeGenSerialization(nameof(UserAssignedIdentities), DeserializationValueHook = nameof(DeserializeUserAssignedIdentities))]
    public partial class ZkpRollupIdentityPatch
    {
        // Identity attachment keys are ARM resource IDs. Keep this partial-update model
        // rather than ManagedServiceIdentity so callers can omit type when changing attachments.
        /// <summary> The identities assigned to this resource by the user. Null values remove existing attachments. </summary>
        [CodeGenMember("UserAssignedIdentities")]
        public IDictionary<ResourceIdentifier, UserAssignedIdentity> UserAssignedIdentities { get; }

        private static void DeserializeUserAssignedIdentities(JsonProperty property, ref IDictionary<ResourceIdentifier, UserAssignedIdentity> userAssignedIdentities)
        {
            if (property.Value.ValueKind == JsonValueKind.Null)
            {
                return;
            }

            var dictionary = new Dictionary<ResourceIdentifier, UserAssignedIdentity>();
            foreach (JsonProperty identity in property.Value.EnumerateObject())
            {
                dictionary.Add(new ResourceIdentifier(identity.Name), identity.Value.ValueKind == JsonValueKind.Null
                    ? null
                    : ModelReaderWriter.Read<UserAssignedIdentity>(
                        BinaryData.FromString(identity.Value.GetRawText()), ModelSerializationExtensions.WireOptions,
                        AzureResourceManagerDigitalAssetsContext.Default));
            }
            userAssignedIdentities = dictionary;
        }
    }
}

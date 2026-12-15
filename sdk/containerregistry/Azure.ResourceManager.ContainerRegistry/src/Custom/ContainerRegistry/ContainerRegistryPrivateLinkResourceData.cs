// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;

// NOTE: The following customization is intentionally retained for backward compatibility.
namespace Azure.ResourceManager.ContainerRegistry
{
    public partial class ContainerRegistryPrivateLinkResourceData
    {
        // Return an empty list when Properties is null (e.g., default model factory calls or payloads
        // omitting "properties") to match GA 1.4.0. Remove this shim once
        // https://github.com/Azure/azure-sdk-for-net/issues/64741 is fixed in the generator.
        /// <summary> The private link resource required member names. </summary>
        [WirePath("properties.requiredMembers")]
        public IReadOnlyList<string> RequiredMembers
        {
            get
            {
                return Properties?.RequiredMembers ?? Array.Empty<string>();
            }
        }

        // Preserve the GA 1.4.0 IReadOnlyList<string> property type and return an empty list
        // when Properties is null (e.g., default model factory calls or payloads omitting "properties").
        /// <summary> The private link resource private link DNS zone name. </summary>
        [WirePath("properties.requiredZoneNames")]
        public IReadOnlyList<string> RequiredZoneNames
        {
            get
            {
                return (IReadOnlyList<string>)Properties?.RequiredZoneNames ?? Array.Empty<string>();
            }
        }
    }
}

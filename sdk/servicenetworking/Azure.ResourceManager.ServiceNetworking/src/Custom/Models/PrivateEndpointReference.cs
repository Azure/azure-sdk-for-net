// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ServiceNetworking.Models
{
    internal partial class PrivateEndpointReference
    {
        /// <summary> Resource ID of the private endpoint. </summary>
        // The 1.2.0 GA SDK exposed the flattened PrivateEndpointId property and its model-factory
        // parameter as string. Keep this internal wire member as string while TypeSpec uses the
        // semantic ResourceIdentifier type for provisioning and future SDK surfaces.
        [CodeGenMember("Id")]
        public string Id { get; }
    }
}

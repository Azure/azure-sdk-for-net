// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ContainerRegistry.Models
{
    [CodeGenSerialization(nameof(AvailableLoginServerName), "availableLoginServerName")]
    public partial class ContainerRegistryNameAvailableResult
    {
        // Preserve the GA 1.4.0 response field; a private setter lets generated deserialization populate it.
        /// <summary> Gets the complete login server name with domain name label hash, when returned by the service. </summary>
        [WirePath("availableLoginServerName")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public string AvailableLoginServerName { get; private set; }
    }
}

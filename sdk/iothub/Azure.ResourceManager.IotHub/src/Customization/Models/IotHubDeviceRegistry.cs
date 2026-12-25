// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.IotHub.Models
{
    public partial class IotHubDeviceRegistry
    {
        /// <summary> The UUID of the associated Azure Device Registry namespace. </summary>
        // Version 1.2.0 exposed this value as string; retain that type while future clients use Guid.
        [CodeGenMember("NamespaceUuid")]
        public string NamespaceUuid { get; }
    }
}

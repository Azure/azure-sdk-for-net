// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.AppService.Models
{
    [CodeGenSuppress("ProvisioningState")]
    internal partial class SiteExtensionInfoProperties
    {
        // TypeSpec added @visibility(Lifecycle.Read) to SiteExtensionInfoProperties.provisioningState,
        // which removes the setter from generated code. Restore the setter so SiteExtensionInfoData.ProvisioningState
        // preserves its GA 1.5.0 public setter.
        /// <summary> Provisioning state. </summary>
        [WirePath("provisioningState")]
        public string ProvisioningState { get; set; }
    }
}

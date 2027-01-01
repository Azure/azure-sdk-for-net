// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.ResourceManager.AppService.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.AppService
{
    [CodeGenSuppress("ProvisioningState")]
    public partial class SiteExtensionInfoData
    {
        /// <summary>
        /// Provisioning state.
        /// <para>
        /// This property is read-only according to the service specification; the setter is a no-op retained for backward API compatibility.
        /// </para>
        /// </summary>
        [WirePath("properties.provisioningState")]
        public string ProvisioningState
        {
            get => Properties is null ? default : Properties.ProvisioningState;
            set { }
        }
    }
}

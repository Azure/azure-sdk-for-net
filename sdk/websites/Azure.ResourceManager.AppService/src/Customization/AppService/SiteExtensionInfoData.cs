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
        // TypeSpec added @visibility(Lifecycle.Read) to SiteExtensionInfoProperties.provisioningState,
        // which removes the setter from generated code. GA 1.5.0 exposed a public setter on
        // SiteExtensionInfoData.ProvisioningState, so restore the setter for backward compatibility.
        /// <summary> Provisioning state. </summary>
        [WirePath("properties.provisioningState")]
        public string ProvisioningState
        {
            get
            {
                return Properties is null ? default : Properties.ProvisioningState;
            }
            set
            {
                if (Properties is null)
                {
                    Properties = new SiteExtensionInfoProperties();
                }
                Properties.ProvisioningState = value;
            }
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.IotHub.Models
{
    public partial class IotHubProperties
    {
        /// <summary> The IoT hub Gateway version. </summary>
        // Version 1.2.0 shipped this flattened property name; retain it while the TypeSpec name is corrected for future clients.
        [CodeGenMember("GatewayVersion")]
        public IotHubGatewayVersion? IotHubDetailsGatewayVersion
        {
            get
            {
                return IotHubDetails is null ? default : IotHubDetails.GatewayVersion;
            }
        }
    }
}

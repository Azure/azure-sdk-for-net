// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Provisioning;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Provisioning.IotHub
{
    public partial class IotHubProperties
    {
        /// <summary> Gets the GatewayVersion. </summary>
        // The provisioning emitter prefixes flattened members with their internal model name; expose the TypeSpec client name instead.
        [CodeGenMember("IotHubDetailsGatewayVersion")]
        public BicepValue<IotHubGatewayVersion> GatewayVersion
        {
            get
            {
                return IotHubDetails is null ? default : IotHubDetails.GatewayVersion;
            }
        }
    }
}

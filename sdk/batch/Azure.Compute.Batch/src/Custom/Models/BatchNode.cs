// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Net;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Compute.Batch
{
    public partial class BatchNode
    {
        /// <summary> The public IPv4 address (load balancer front-end VIP) used to reach this Compute Node from outside the virtual network. </summary>
        [CodeGenMember("PublicIPAddress")]
        public IPAddress PublicIPAddress { get; }

        /// <summary> The public IPv6 address (load balancer front-end VIP) used to reach this Compute Node from outside the virtual network. </summary>
        [CodeGenMember("PublicIPv6Address")]
        public IPAddress PublicIPv6Address { get; }
    }
}

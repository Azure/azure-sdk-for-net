// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using System.Net;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA public constructor and mutable property setters on output model ElasticMountTargetProperties.
    public partial class ElasticMountTargetProperties
    {
        // Preserve 1.21.0 GA public constructor with optional defaults.
        /// <summary> Initializes a new instance of <see cref="ElasticMountTargetProperties"/>. </summary>
        /// <param name="ipAddress"> The mount target's IPv4 address, used to mount the volume. </param>
        /// <param name="smbServerFqdn"> The SMB server's Fully Qualified Domain Name, FQDN. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ElasticMountTargetProperties(IPAddress ipAddress = null, string smbServerFqdn = null)
        {
            IpAddress = ipAddress;
            SmbServerFqdn = smbServerFqdn;
        }

        /// <summary> The mount target's IPv4 address, used to mount the volume. </summary>
        public IPAddress IpAddress { get; set; }

        /// <summary> The SMB server's Fully Qualified Domain Name, FQDN. </summary>
        public string SmbServerFqdn { get; set; }
    }
}

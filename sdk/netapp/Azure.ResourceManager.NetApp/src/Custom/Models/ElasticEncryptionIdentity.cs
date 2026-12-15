// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.NetApp.Models
{
    public partial class ElasticEncryptionIdentity
    {
        /// <summary> The principal ID (object ID) of the identity used to authenticate with key vault. Read-only. </summary>
        public string PrincipalId { get; set; }
    }
}

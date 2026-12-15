// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.NetApp.Models
{
    public partial class ElasticKeyVaultProperties
    {
        /// <summary> Status of the KeyVault connection. </summary>
        public ElasticKeyVaultStatus? Status { get; set; }
    }
}

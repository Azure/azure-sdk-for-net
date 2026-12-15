// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.ResourceManager.NetApp.Models;

namespace Azure.ResourceManager.NetApp
{
    public partial class NetAppElasticBackupVaultData
    {
        // Preserve the 1.21.0 GA mutable setter on ElasticBackupVaultProvisioningState (generated property is read-only).
        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ElasticBackupVaultProvisioningState
        {
            get => Properties is null ? default : Properties.ProvisioningState;
            set
            {
                if (Properties is null)
                {
                    Properties = new ElasticBackupVaultProperties();
                }
                Properties.ProvisioningState = value;
            }
        }
    }
}

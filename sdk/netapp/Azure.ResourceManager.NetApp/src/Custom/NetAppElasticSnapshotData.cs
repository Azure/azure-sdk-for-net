// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.ResourceManager.NetApp.Models;

namespace Azure.ResourceManager.NetApp
{
    public partial class NetAppElasticSnapshotData
    {
        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ElasticSnapshotProvisioningState
        {
            get => Properties is null ? default : Properties.ProvisioningState;
            set
            {
                if (Properties is null)
                {
                    Properties = new ElasticSnapshotProperties();
                }
                Properties.ProvisioningState = value;
            }
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.ResourceManager.CloudHealth.Models;

namespace Azure.ResourceManager.CloudHealth
{
    public partial class HealthModelData
    {
        // The GA model flattened this property before the service added other HealthModel properties.
        /// <summary> Gets the status of the last operation. </summary>
        public HealthModelProvisioningState? HealthModelProvisioningState => Properties?.ProvisioningState;
    }
}

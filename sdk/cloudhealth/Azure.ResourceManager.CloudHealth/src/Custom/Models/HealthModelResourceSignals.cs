// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.ResourceManager.CloudHealth.Models
{
    public partial class HealthModelResourceSignals
    {
        // Preserve the GA property while keeping the platform container available for additional signals.
        /// <summary> Gets or sets the Azure Resource Health signal configuration. </summary>
        public ResourceHealthSignal ResourceHealth
        {
            get => PlatformSignals?.AzureResourceHealth;
            set
            {
                if (PlatformSignals != null)
                {
                    PlatformSignals.AzureResourceHealth = value;
                }
                else if (value != null)
                {
                    PlatformSignals = new PlatformSignals { AzureResourceHealth = value };
                }
            }
        }
    }
}

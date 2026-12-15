// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.ResourceManager.CloudHealth.Models
{
    public partial class HealthModelDiscoveryRuleProperties
    {
        // Preserve the flat GA policy without discarding the nested platform or Resource Health containers.
        /// <summary> Gets or sets whether to automatically add Azure Resource Health signals to discovered entities. </summary>
        public ResourceHealthAvailabilityStateSignalBehavior? AddResourceHealthSignal
        {
            get => PlatformSignals?.AzureResourceHealth?.Enabled;
            set
            {
                if (PlatformSignals?.AzureResourceHealth is ResourceHealthSignal signal)
                {
                    signal.Enabled = value;
                }
                else if (value.HasValue)
                {
                    PlatformSignals ??= new PlatformSignals();
                    PlatformSignals.AzureResourceHealth = new ResourceHealthSignal { Enabled = value };
                }
            }
        }
    }
}

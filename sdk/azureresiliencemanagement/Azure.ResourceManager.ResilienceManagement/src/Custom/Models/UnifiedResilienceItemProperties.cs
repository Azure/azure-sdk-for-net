// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    public partial class UnifiedResilienceItemProperties
    {
        // Preserve the flattened property shipped in 1.0.0 now that the posture also includes regional resiliency.
        /// <summary> Zonal resiliency posture computed for the service group. </summary>
        public UnifiedResilienceItemZonalResiliencyPosture ZonalResiliency => ResiliencyPosture?.ZonalResiliency;
    }
}

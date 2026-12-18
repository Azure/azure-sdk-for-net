// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    public partial class ResilienceManagementGoalsInfo
    {
        // Keep the wire wrappers internal while preserving the shipped flattened API.
        [CodeGenMember("ZonalResiliency")]
        internal UnifiedResilienceItemGoalRequirement ZonalResiliency { get; }

        [CodeGenMember("RegionalResiliency")]
        internal UnifiedResilienceItemGoalRequirement RegionalResiliency { get; }

        // Both wire objects use the same requirement type, but their values are independent.
        /// <summary> Whether zonal resiliency is required for the service group. </summary>
        public bool? IsZonalResiliencyRequired => ZonalResiliency?.IsZonalResiliencyRequired;

        /// <summary> Whether regional resiliency is required for the service group. </summary>
        public bool? IsRegionalResiliencyRequired => RegionalResiliency?.IsZonalResiliencyRequired;
    }
}

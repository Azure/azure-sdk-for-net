// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    public partial class ResilienceManagementGoalsInfo
    {
        // Preserve the flattened getter shipped in 1.0.0 while exposing the generated goal requirement models.
        /// <summary> Whether zonal resiliency is required for the service group. </summary>
        public bool? IsZonalResiliencyRequired => ZonalResiliency?.IsZonalResiliencyRequired;
    }
}

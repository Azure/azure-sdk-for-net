// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;

namespace Azure.ResourceManager.Hci.Models
{
    public partial class ConfidentialVmProfile
    {
        /// <summary> Provides detailed status entries for IGVM-related components, including deployment status, compatibility checks, and error diagnostics. </summary>
        // Expose output-only diagnostic status entries as read-only to match Azure SDK output-model conventions.
        [WirePath("statusDetails")]
        public IReadOnlyList<IgvmStatusDetail> StatusDetails { get; }
    }
}

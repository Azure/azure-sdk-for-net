// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ComponentModel;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    // Preserve GA 1.0.1 string properties after configuration and targetLevelConfiguration changed to string | Record<unknown> in 2026-05-01-preview.
    public partial class EdgeSolutionVersionProperties
    {
        /// <summary> Resolved configuration values. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version. Please use ConfigurationData instead.", false)]
        public string Configuration => BinaryDataStringShim.ToString(ConfigurationData);

        /// <summary> Configuration on the line level across all solution template versions. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version. Please use TargetLevelConfigurationData instead.", false)]
        public string TargetLevelConfiguration => BinaryDataStringShim.ToString(TargetLevelConfigurationData);
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Compute.Batch
{
    [CodeGenSerialization(nameof(UsageStatistics), "usageStats")]
    public partial class BatchPoolStatistics
    {
        /// <summary> Pool usage statistics. Available with service version 2025-06-01 only. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public BatchPoolUsageStatistics UsageStatistics { get; internal set; }
    }
}

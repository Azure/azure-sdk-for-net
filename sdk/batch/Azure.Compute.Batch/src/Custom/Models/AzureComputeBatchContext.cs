// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;

namespace Azure.Compute.Batch
{
    [ModelReaderWriterBuildable(typeof(BatchPoolUsageMetrics))]
    [ModelReaderWriterBuildable(typeof(BatchPoolUsageStatistics))]
    [ModelReaderWriterBuildable(typeof(BatchPoolListUsageMetricsResult))]
    public partial class AzureComputeBatchContext
    {
    }
}

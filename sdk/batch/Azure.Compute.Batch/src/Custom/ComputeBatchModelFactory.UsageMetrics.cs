// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;

namespace Azure.Compute.Batch
{
    public static partial class ComputeBatchModelFactory
    {
        /// <summary> Usage metrics for a Pool across an aggregation interval. </summary>
        /// <param name="poolId"> The ID of the Pool whose metrics are aggregated in this entry. </param>
        /// <param name="startTime"> The start time of the aggregation interval covered by this entry. </param>
        /// <param name="endTime"> The end time of the aggregation interval covered by this entry. </param>
        /// <param name="vmSize"> The size of virtual machines in the Pool. All VMs in a Pool are the same size. For information about available sizes of virtual machines in Pools, see Choose a VM size for Compute Nodes in an Azure Batch Pool (https://learn.microsoft.com/azure/batch/batch-pool-vm-sizes). </param>
        /// <param name="totalCoreHours"> The total core hours used in the Pool during this aggregation interval. </param>
        /// <returns> A new <see cref="Batch.BatchPoolUsageMetrics"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static BatchPoolUsageMetrics BatchPoolUsageMetrics(string poolId = default, DateTimeOffset startTime = default, DateTimeOffset endTime = default, string vmSize = default, float totalCoreHours = default)
        {
            return new BatchPoolUsageMetrics(
                poolId,
                startTime,
                endTime,
                vmSize,
                totalCoreHours,
                additionalBinaryDataProperties: null);
        }

        /// <summary> Contains utilization and resource usage statistics for the lifetime of a Pool. </summary>
        /// <param name="uri"> The URL for the statistics. </param>
        /// <param name="startTime"> The start time of the time range covered by the statistics. </param>
        /// <param name="lastUpdateTime"> The time at which the statistics were last updated. All statistics are limited to the range between startTime and lastUpdateTime. </param>
        /// <param name="usageStatistics"> Statistics related to Pool usage, such as the amount of core-time used. </param>
        /// <param name="resourceStatistics"> Statistics related to resource consumption by Compute Nodes in the Pool. </param>
        /// <returns> A new <see cref="Batch.BatchPoolStatistics"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static BatchPoolStatistics BatchPoolStatistics(Uri uri = default, DateTimeOffset startTime = default, DateTimeOffset lastUpdateTime = default, BatchPoolUsageStatistics usageStatistics = default, BatchPoolResourceStatistics resourceStatistics = default)
        {
            return new BatchPoolStatistics(
                uri,
                startTime,
                lastUpdateTime,
                resourceStatistics,
                usageStatistics,
                additionalBinaryDataProperties: null);
        }

        /// <summary> Statistics related to Pool usage information. </summary>
        /// <param name="startTime"> The start time of the time range covered by the statistics. </param>
        /// <param name="lastUpdateTime"> The time at which the statistics were last updated. All statistics are limited to the range between startTime and lastUpdateTime. </param>
        /// <param name="dedicatedCoreTime"> The aggregated wall-clock time of the dedicated Compute Node cores being part of the Pool. The time duration is specified in ISO 8601 format. </param>
        /// <returns> A new <see cref="Batch.BatchPoolUsageStatistics"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static BatchPoolUsageStatistics BatchPoolUsageStatistics(DateTimeOffset startTime = default, DateTimeOffset lastUpdateTime = default, TimeSpan dedicatedCoreTime = default)
        {
            return new BatchPoolUsageStatistics(startTime, lastUpdateTime, dedicatedCoreTime, additionalBinaryDataProperties: null);
        }
    }
}

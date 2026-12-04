// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;

namespace Azure.Compute.Batch
{
    /// <summary> The result of a listing the usage metrics for an Account. </summary>
    internal partial class BatchPoolListUsageMetricsResult
    {
        /// <summary> Keeps track of any properties unknown to the library. </summary>
        private protected readonly IDictionary<string, BinaryData> _additionalBinaryDataProperties;

        /// <summary> Initializes a new instance of <see cref="BatchPoolListUsageMetricsResult"/>. </summary>
        internal BatchPoolListUsageMetricsResult()
        {
            Value = new ChangeTrackingList<BatchPoolUsageMetrics>();
        }

        /// <summary> Initializes a new instance of <see cref="BatchPoolListUsageMetricsResult"/>. </summary>
        /// <param name="value"> The Pool usage metrics data. </param>
        /// <param name="odataNextLink"> The URL to get the next set of results. </param>
        /// <param name="additionalBinaryDataProperties"> Keeps track of any properties unknown to the library. </param>
        internal BatchPoolListUsageMetricsResult(IList<BatchPoolUsageMetrics> value, Uri odataNextLink, IDictionary<string, BinaryData> additionalBinaryDataProperties)
        {
            Value = value;
            OdataNextLink = odataNextLink;
            _additionalBinaryDataProperties = additionalBinaryDataProperties;
        }

        /// <summary> The Pool usage metrics data. </summary>
        public IList<BatchPoolUsageMetrics> Value { get; }

        /// <summary> The URL to get the next set of results. </summary>
        public Uri OdataNextLink { get; }
    }
}

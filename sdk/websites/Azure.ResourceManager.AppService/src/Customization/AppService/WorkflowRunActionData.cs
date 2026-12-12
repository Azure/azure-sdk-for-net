// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.AppService.Models;

// NOTE: The following customization is intentionally retained for backward compatibility.
namespace Azure.ResourceManager.AppService
{
    public partial class WorkflowRunActionData
    {
        // GA shipped IReadOnlyList<WebAppRetryHistory> while the generated backing property is IList<WebAppRetryHistory>.
        // Delegate to Properties.RetryHistory so deserialization and ModelFactory instances expose the populated list.
        /// <summary> Gets the retry histories. </summary>
        [WirePath("properties.retryHistory")]
        public IReadOnlyList<WebAppRetryHistory> RetryHistory =>
            Properties?.RetryHistory is null
                ? new ChangeTrackingList<WebAppRetryHistory>()
                : Properties.RetryHistory as IReadOnlyList<WebAppRetryHistory> ?? new List<WebAppRetryHistory>(Properties.RetryHistory);
    }
}

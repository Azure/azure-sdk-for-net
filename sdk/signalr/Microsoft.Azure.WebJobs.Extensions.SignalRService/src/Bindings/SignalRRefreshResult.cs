// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Newtonsoft.Json;

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService
{
    /// <summary>A result from the SignalR authentication refresh input binding.</summary>
    public sealed class SignalRRefreshResult
    {
        internal SignalRRefreshResult(int statusCode, SignalRConnectionInfo connectionInfo)
        {
            StatusCode = statusCode;
            ConnectionInfo = connectionInfo;
        }

        /// <summary>Gets the suggested HTTP status code for the refresh outcome.</summary>
        [JsonProperty("statusCode")]
        public int StatusCode { get; }

        /// <summary>Gets the refreshed connection information when refresh succeeds; otherwise, null.</summary>
        [JsonProperty("connectionInfo")]
        public SignalRConnectionInfo ConnectionInfo { get; }
    }
}

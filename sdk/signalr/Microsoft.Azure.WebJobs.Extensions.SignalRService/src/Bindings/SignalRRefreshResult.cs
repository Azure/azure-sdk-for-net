// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService
{
    /// <summary>A result from the SignalR authentication refresh input binding.</summary>
    public sealed class SignalRRefreshResult
    {
        internal SignalRRefreshResult(SignalRRefreshStatus status, SignalRConnectionInfo connectionInfo)
        {
            Status = status;
            ConnectionInfo = connectionInfo;
        }

        /// <summary>Gets the refresh outcome.</summary>
        public SignalRRefreshStatus Status { get; }

        /// <summary>Gets the refreshed connection information when <see cref="Status"/> is <see cref="SignalRRefreshStatus.Succeeded"/>.</summary>
        public SignalRConnectionInfo ConnectionInfo { get; }
    }

    /// <summary>Outcomes reported by the SignalR authentication refresh input binding.</summary>
    public enum SignalRRefreshStatus
    {
        /// <summary>The refresh succeeded.</summary>
        Succeeded,

        /// <summary>The connection token was missing or blank.</summary>
        MissingConnectionToken,

        /// <summary>The ID token or its required claims were missing or invalid.</summary>
        Unauthorized,

        /// <summary>The refreshed identity does not match the existing connection user.</summary>
        Forbidden,

        /// <summary>The target connection was not found, was disconnected, or does not support refresh.</summary>
        ConnectionNotFound,
    }
}

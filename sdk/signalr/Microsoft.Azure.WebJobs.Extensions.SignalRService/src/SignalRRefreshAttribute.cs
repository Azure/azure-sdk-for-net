// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Microsoft.Azure.WebJobs.Description;

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService
{
    /// <summary>
    /// Attribute used to refresh the authentication of a live SignalR client connection without reconnecting.
    /// </summary>
    /// <remarks>
    /// Refresh requires a non-blank <see cref="NegotiationBaseAttribute.UserId"/> derived from the
    /// authenticated identity and matching the user ID established at negotiation.
    /// Anonymous connections cannot be refreshed.
    /// </remarks>
    [AttributeUsage(AttributeTargets.ReturnValue | AttributeTargets.Parameter)]
    [Binding]
    public class SignalRRefreshAttribute : NegotiationBaseAttribute
    {
        /// <summary>
        /// Gets or sets the connection token of the live client connection to refresh.
        /// When omitted, the binding reads the X-SignalR-Connection-Token request header if an HTTP request is available.
        /// Set this property when refreshing from a non-HTTP-triggered function.
        /// </summary>
        [AutoResolve]
        public string ConnectionToken { get; set; }
    }
}

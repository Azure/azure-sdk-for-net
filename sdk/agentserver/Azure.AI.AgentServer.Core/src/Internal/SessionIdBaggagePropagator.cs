// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Azure.AI.AgentServer.Core.Internal;

/// <summary>
/// Middleware that promotes a valid <c>x-agent-session-id</c> request header into the
/// current <see cref="Activity"/> session baggage and stamps <c>microsoft.session.id</c>
/// onto the already-started request span.
/// </summary>
internal sealed class SessionIdBaggagePropagator : IMiddleware
{
    /// <inheritdoc />
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (Activity.Current is { } activity)
        {
            if (context.Request.Headers.TryGetValue(PlatformHeaders.SessionId, out var headerValues)
                && PlatformSessionTelemetry.Validate(headerValues) is { } headerSessionId)
            {
                activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, headerSessionId);
            }

            var effectiveSessionId = activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey);
            if (!string.IsNullOrWhiteSpace(effectiveSessionId))
            {
                activity.SetTag(PlatformSessionTelemetry.TagName, effectiveSessionId);
            }
        }

        await next(context);
    }
}

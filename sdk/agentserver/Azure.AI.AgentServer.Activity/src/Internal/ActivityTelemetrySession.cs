// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using Azure.AI.AgentServer.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using OpenTelemetry.Context.Propagation;

namespace Azure.AI.AgentServer.Activity.Internal;

/// <summary>
/// Resolves the telemetry session ID for Activity protocol requests using the platform
/// precedence: valid single <c>x-agent-session-id</c> header → valid incoming
/// <c>azure.ai.agentserver.session_id</c> baggage (from <see cref="System.Diagnostics.Activity.Current"/>,
/// or from the raw <c>baggage</c> header when the Activity has none) → resolved operational fallback.
/// </summary>
internal static class ActivityTelemetrySession
{
    private const string BaggageKey = "azure.ai.agentserver.session_id";
    private const int MaxLength = 256;

    private static readonly BaggagePropagator s_baggagePropagator = new();

    /// <summary>
    /// Resolves the telemetry session ID for an inbound Activity request without altering
    /// the operational session ID used for response headers or handler context.
    /// </summary>
    public static string Resolve(IHeaderDictionary headers, string fallback)
    {
        ArgumentNullException.ThrowIfNull(headers);

        if (headers.TryGetValue(PlatformHeaders.SessionId, out var headerValues)
            && Validate(headerValues) is { } fromHeader)
        {
            return fromHeader;
        }

        var activityBaggage = System.Diagnostics.Activity.Current?.GetBaggageItem(BaggageKey);
        if (activityBaggage is not null)
        {
            if (Validate(activityBaggage) is { } fromActivity)
            {
                return fromActivity;
            }

            // If the current Activity already carries a non-empty (invalid) value, do not
            // re-parse the raw header; only fall through when the Activity has no entry or empty.
            if (activityBaggage.Length > 0)
            {
                return fallback;
            }
        }

        if (headers.TryGetValue("baggage", out var rawBaggage) && rawBaggage.Count > 0)
        {
            var extracted = s_baggagePropagator.Extract(default, headers, ExtractHeaderValues);
            if (Validate(extracted.Baggage.GetBaggage(BaggageKey)) is { } fromRawBaggage)
            {
                return fromRawBaggage;
            }
        }

        return fallback;
    }

    internal static string? Validate(StringValues values)
        => values.Count == 1 ? Validate(values[0]) : null;

    internal static string? Validate(string? value)
    {
        if (string.IsNullOrEmpty(value) || value.Length > MaxLength)
        {
            return null;
        }

        for (int i = 0; i < value.Length; i++)
        {
            if (!IsAllowedChar(value[i]))
            {
                return null;
            }
        }

        return value;
    }

    private static bool IsAllowedChar(char c)
        => (c >= 'A' && c <= 'Z')
            || (c >= 'a' && c <= 'z')
            || (c >= '0' && c <= '9')
            || c == '_'
            || c == '.'
            || c == ':'
            || c == '-';

    private static IEnumerable<string> ExtractHeaderValues(IHeaderDictionary headers, string key)
    {
        if (!headers.TryGetValue(key, out var values) || values.Count == 0)
        {
            return Array.Empty<string>();
        }

        if (values.Count == 1)
        {
            return values[0] is { } single ? new[] { single } : Array.Empty<string>();
        }

        var list = new List<string>(values.Count);
        for (int i = 0; i < values.Count; i++)
        {
            if (values[i] is { } item)
            {
                list.Add(item);
            }
        }

        return list;
    }
}

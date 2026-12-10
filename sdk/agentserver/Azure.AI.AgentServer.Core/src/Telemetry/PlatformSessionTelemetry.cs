// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Azure.AI.AgentServer.Core.Tasks;
using Azure.AI.AgentServer.Core.Tasks.Serialization;
using Microsoft.Extensions.Primitives;

namespace Azure.AI.AgentServer.Core.Internal;

/// <summary>
/// Helpers for validating, selecting, persisting, and scoping the platform session ID
/// used for AgentServer telemetry. Telemetry-only: never alters handler-visible session
/// IDs, response headers, task IDs, or storage ownership.
/// </summary>
internal static class PlatformSessionTelemetry
{
    /// <summary>The W3C Baggage key carrying the platform session ID.</summary>
    public const string BaggageKey = "azure.ai.agentserver.session_id";

    /// <summary>The span attribute name carrying the platform session ID.</summary>
    public const string TagName = "microsoft.session.id";

    /// <summary>Maximum allowed length of a validated session ID.</summary>
    public const int MaxLength = 256;

    private static readonly AsyncLocal<string?> s_override = new();

    /// <summary>
    /// Gets the active task-scoped telemetry session override, or <see langword="null"/>
    /// when no override scope is active.
    /// </summary>
    public static string? Override => s_override.Value;

    /// <summary>
    /// Gets the current ambient telemetry session ID: the active override if present,
    /// otherwise the validated session baggage item from <see cref="Activity.Current"/>.
    /// </summary>
    public static string? Ambient =>
        s_override.Value ?? Validate(Activity.Current?.GetBaggageItem(BaggageKey));

    /// <summary>
    /// Validates a single raw session ID value without trimming: 1 to 256 characters
    /// drawn strictly from <c>[A-Za-z0-9_.:-]</c>.
    /// </summary>
    public static string? Validate(string? value)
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

    /// <summary>
    /// Validates an HTTP header's values. Returns the validated value only when the header
    /// has exactly one value; repeated headers are treated as invalid.
    /// </summary>
    public static string? Validate(StringValues values)
        => values.Count == 1 ? Validate(values[0]) : null;

    /// <summary>
    /// Reads and validates the persisted <c>telemetry_session_id</c> slot from a task payload.
    /// Accepts only JSON string values on a <see cref="JsonObject"/>; all other shapes return
    /// <see langword="null"/> without throwing.
    /// </summary>
    public static string? ReadSlot(JsonNode? payload)
    {
        if (payload is not JsonObject obj
            || !obj.TryGetPropertyValue(TaskWireKeys.PayloadTelemetrySessionId, out JsonNode? node)
            || node is not JsonValue scalar
            || scalar.GetValueKind() != JsonValueKind.String)
        {
            return null;
        }

        return scalar.TryGetValue(out string? value) ? Validate(value) : null;
    }

    /// <summary>
    /// Selects the telemetry session ID for a task execution based on <paramref name="mode"/>:
    /// recovered runs prefer the persisted slot, while fresh and resumed runs prefer ambient.
    /// </summary>
    public static string? Select(string? slot, string? ambient, EntryMode mode)
        => mode == EntryMode.Recovered
            ? slot ?? ambient
            : ambient ?? slot;

    /// <summary>
    /// Enters an <see cref="AsyncLocal{T}"/> telemetry session override scope when
    /// <paramref name="selected"/> is a valid session ID that differs from <see cref="Ambient"/>.
    /// Returns a no-op disposable when <paramref name="selected"/> is invalid, null, or already
    /// matches <see cref="Ambient"/>.
    /// </summary>
    public static IDisposable EnterScope(string? selected)
    {
        var validated = Validate(selected);
        if (validated is null || string.Equals(validated, Ambient, StringComparison.Ordinal))
        {
            return NoOpScope.Instance;
        }

        var previous = s_override.Value;
        s_override.Value = validated;
        return new OverrideScope(previous);
    }

    private static bool IsAllowedChar(char c)
        => (c >= 'A' && c <= 'Z')
            || (c >= 'a' && c <= 'z')
            || (c >= '0' && c <= '9')
            || c == '_'
            || c == '.'
            || c == ':'
            || c == '-';

    private sealed class OverrideScope : IDisposable
    {
        private readonly string? _previous;
        private int _disposed;

        public OverrideScope(string? previous)
        {
            _previous = previous;
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                s_override.Value = _previous;
            }
        }
    }

    private sealed class NoOpScope : IDisposable
    {
        public static readonly NoOpScope Instance = new();

        public void Dispose()
        {
        }
    }
}

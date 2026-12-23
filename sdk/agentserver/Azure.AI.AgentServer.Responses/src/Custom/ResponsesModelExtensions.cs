// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable enable

using System;
using System.ClientModel.Primitives;
using System.Diagnostics.CodeAnalysis;
using Azure.AI.AgentServer.Responses.Models;
using Azure.AI.Extensions.OpenAI;
using OpenAI.Responses;

#pragma warning disable SCME0001

namespace Azure.AI.AgentServer.Responses;

/// <summary>
/// Read/write accessors for Azure-specific fields that the OpenAI models carry only in their
/// <see cref="JsonPatch"/>, such as <c>created_by</c> on <see cref="ResponseItem"/>.
/// </summary>
/// <remarks>
/// <para>
/// These are implemented over the public <see cref="JsonPatch"/> surface, mirroring how
/// <c>Azure.AI.Extensions.OpenAI</c> implements its own accessors.
/// </para>
/// <para>
/// <c>Azure.AI.Extensions.OpenAI.ResponseItemExtensions</c> already exposes read-only
/// <c>ResponseId</c> and <c>AgentReference</c> on <see cref="ResponseItem"/>. This package is the
/// server side and has to stamp those fields on the items it produces, so it keeps settable
/// versions of them, but only internally: public duplicates would make every use ambiguous
/// (CS9339) in files that import both namespaces. Make them public only once the ambiguity is
/// resolved, for example by moving the setters to Extensions.
/// </para>
/// </remarks>
[Experimental("OPENAI001")]
public static class ResponsesModelExtensions
{
    private static readonly ReadOnlyMemory<byte> ResponseIdPath = "$.response_id"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> AgentReferencePath = "$.agent_reference"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> DeprecatedAgentPath = "$.agent"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> CreatedByPath = "$.created_by"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> AgentSessionIdPath = "$.agent_session_id"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> CompletedAtPath = "$.completed_at"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> ItemIdPath = "$.item_id"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> OutputIndexPath = "$.output_index"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> DeltaPath = "$.delta"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> InputPath = "$.input"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> StatusPath = "$.status"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> ApprovalRequestIdPath = "$.approval_request_id"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> PromptCacheBreakpointPath = "$.prompt_cache_breakpoint"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> NamespacePath = "$.namespace"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> AsyncPath = "$.async"u8.ToArray();
    private static readonly ReadOnlyMemory<byte> CallerPath = "$.caller"u8.ToArray();

    extension(ResponseItem item)
    {
        /// <summary> Gets or sets the ID of the response that the item belongs to. </summary>
        internal string? ResponseId
        {
            get => GetString(ref item.Patch, ResponseIdPath.Span);
            set => SetOrClear(ref item.Patch, ResponseIdPath.Span, value);
        }

        /// <summary> Gets or sets the agent that created the item. </summary>
        internal AgentReference? AgentReference
        {
            get => GetJsonModel<AgentReference>(ref item.Patch, AgentReferencePath.Span);
            set => SetOrClear(ref item.Patch, AgentReferencePath.Span, value);
        }

        /// <summary> Gets or sets the information about the creator of the item. </summary>
        public BinaryData? CreatedBy
        {
            get => GetBinaryData(ref item.Patch, CreatedByPath.Span);
            set => SetOrClear(ref item.Patch, CreatedByPath.Span, value);
        }
    }

    extension(ResponseResult response)
    {
        /// <summary> Gets or sets the agent session that produced the response. </summary>
        public string? AgentSessionId
        {
            get => GetString(ref response.Patch, AgentSessionIdPath.Span);
            set => SetOrClear(ref response.Patch, AgentSessionIdPath.Span, value);
        }

        // Internal: Azure.AI.Extensions.OpenAI exposes the read-only ResponseResult.Agent for the
        // same field. Make public only once the setter moves to Extensions (see class remarks).
        /// <summary> Gets or sets the agent that produced the response. </summary>
        internal AgentReference? AgentReference
        {
            get => GetJsonModel<AgentReference>(ref response.Patch, AgentReferencePath.Span);
            set => SetOrClear(ref response.Patch, AgentReferencePath.Span, value);
        }

        /// <summary> Gets or sets the time at which the response reached a terminal state. </summary>
        public DateTimeOffset? CompletedAt
        {
            get => GetUnixTime(ref response.Patch, CompletedAtPath.Span);
            set => SetOrClearUnixTime(ref response.Patch, CompletedAtPath.Span, value);
        }
    }

    // Internal: Azure.AI.Extensions.OpenAI exposes CreateResponseOptions.SessionId and Agent for
    // the same $.agent_session_id and $.agent_reference fields; public duplicates would give
    // handlers two names for each.
    extension(CreateResponseOptions options)
    {
        /// <summary> Gets or sets the agent session to run the response in. </summary>
        internal string? AgentSessionId
        {
            get => GetString(ref options.Patch, AgentSessionIdPath.Span);
            set => SetOrClear(ref options.Patch, AgentSessionIdPath.Span, value);
        }

        /// <summary> Gets or sets the agent that should serve the response. </summary>
        internal AgentReference? AgentReference
        {
            get => GetJsonModel<AgentReference>(ref options.Patch, AgentReferencePath.Span);
            set => SetOrClear(ref options.Patch, AgentReferencePath.Span, value);
        }

        // Clients may still send the deprecated "agent" property instead of "agent_reference".
        // It used to be modelled as CreateResponse.Agent; it now only exists in the patch, and
        // the handler still needs it as a fallback when deriving conversation chain and task IDs.
        internal AgentReference? DeprecatedAgent
            => GetJsonModel<AgentReference>(ref options.Patch, DeprecatedAgentPath.Span);
    }

    extension(StreamingResponseUpdate update)
    {
        /// <summary>
        /// Gets or sets the <c>item_id</c> of the update. When the runtime type models
        /// <c>ItemId</c>, this reads and assigns that property; otherwise it uses the JSON patch.
        /// </summary>
        /// <exception cref="ArgumentNullException">The value is <see langword="null"/> and the runtime type models <c>ItemId</c>, where the field is required.</exception>
        public string? ItemId
        {
            get => TryGetTypedProperty(update, ItemIdPropertyNames, out var typed) ? (string?)typed : GetString(ref update.Patch, ItemIdPath.Span);
            set
            {
                if (!TrySetTypedProperty(update, ItemIdPropertyNames, value))
                {
                    SetOrClear(ref update.Patch, ItemIdPath.Span, value);
                }
            }
        }

        /// <summary>
        /// Gets or sets the <c>output_index</c> of the update. When the runtime type models
        /// <c>OutputIndex</c>, this reads and assigns that property; otherwise it uses the JSON patch.
        /// </summary>
        /// <exception cref="ArgumentNullException">The value is <see langword="null"/> and the runtime type models <c>OutputIndex</c>, where the field is required.</exception>
        public int? OutputIndex
        {
            get => TryGetTypedProperty(update, OutputIndexPropertyNames, out var typed) ? (int?)typed : GetInt32(ref update.Patch, OutputIndexPath.Span);
            set
            {
                if (TrySetTypedProperty(update, OutputIndexPropertyNames, value))
                {
                    return;
                }

                if (value is null)
                {
                    update.Patch.Remove(OutputIndexPath.Span);
                }
                else
                {
                    update.Patch.Set(OutputIndexPath.Span, value.Value);
                }
            }
        }

        /// <summary>
        /// Gets or sets the <c>delta</c> of the update. When the runtime type models
        /// <c>Delta</c> (or <c>InputDelta</c>), this reads and assigns that property; otherwise it uses the JSON patch.
        /// </summary>
        /// <exception cref="ArgumentNullException">The value is <see langword="null"/> and the runtime type models the delta, where the field is required.</exception>
        public string? Delta
        {
            get => TryGetTypedProperty(update, DeltaPropertyNames, out var typed) ? typed?.ToString() : GetString(ref update.Patch, DeltaPath.Span);
            set
            {
                if (!TrySetTypedProperty(update, DeltaPropertyNames, value))
                {
                    SetOrClear(ref update.Patch, DeltaPath.Span, value);
                }
            }
        }

        /// <summary>
        /// Gets or sets the <c>input</c> of the update. When the runtime type models
        /// <c>Input</c>, this reads and assigns that property; otherwise it uses the JSON patch.
        /// </summary>
        /// <exception cref="ArgumentNullException">The value is <see langword="null"/> and the runtime type models <c>Input</c>, where the field is required.</exception>
        public string? Input
        {
            get => TryGetTypedProperty(update, InputPropertyNames, out var typed) ? (string?)typed : GetString(ref update.Patch, InputPath.Span);
            set
            {
                if (!TrySetTypedProperty(update, InputPropertyNames, value))
                {
                    SetOrClear(ref update.Patch, InputPath.Span, value);
                }
            }
        }
    }

    extension(McpToolCallItem mcpCall)
    {
        /// <summary>
        /// Gets or sets the call status, which OpenAI does not model on this item. Returns
        /// <see langword="null"/> when the status is absent or is a value this version does not recognize.
        /// </summary>
        public Models.McpToolCallStatus? Status
        {
            get
            {
                var raw = GetString(ref mcpCall.Patch, StatusPath.Span);
                return raw is not null && Models.McpToolCallStatusExtensions.TryParse(raw, out var status) ? status : null;
            }

            set => SetOrClear(ref mcpCall.Patch, StatusPath.Span, value is null ? null : Models.McpToolCallStatusExtensions.ToSerialString(value.Value));
        }

        /// <summary>
        /// Gets or sets the approval request that authorised the call, which OpenAI does not
        /// model on this item.
        /// </summary>
        public string? ApprovalRequestId
        {
            get => GetString(ref mcpCall.Patch, ApprovalRequestIdPath.Span);
            set => SetOrClear(ref mcpCall.Patch, ApprovalRequestIdPath.Span, value);
        }
    }

    extension(ResponseContentPart part)
    {
        /// <summary>
        /// Gets or sets the raw JSON of the <c>prompt_cache_breakpoint</c> on an input text, image or
        /// file part (for example <c>{"mode":"explicit"}</c>), which OpenAI does not model.
        /// </summary>
        public BinaryData? PromptCacheBreakpoint
        {
            get => GetBinaryData(ref part.Patch, PromptCacheBreakpointPath.Span);
            set => SetOrClear(ref part.Patch, PromptCacheBreakpointPath.Span, value);
        }
    }

    // OpenAI's CustomToolCallItem deserializes namespace and caller into internal properties, so a
    // deserialized item does not have them in its JsonPatch. The getters below fall back to the
    // item's serialized form for those values.
    extension(CustomToolCallItem customToolCall)
    {
        /// <summary>Gets or sets the namespace of the custom tool being called.</summary>
        public string? Namespace
        {
            get => GetString(ref customToolCall.Patch, NamespacePath.Span)
                ?? GetSerializedProperty(customToolCall, "namespace")?.GetString();
            set => SetOrClear(ref customToolCall.Patch, NamespacePath.Span, value);
        }

        /// <summary>Gets or sets whether the custom tool call runs asynchronously.</summary>
        public bool? Async
        {
            get => TryGetValueJson(ref customToolCall.Patch, AsyncPath.Span, out _)
                ? customToolCall.Patch.GetBoolean(AsyncPath.Span)
                : null;
            set
            {
                if (value is null)
                {
                    customToolCall.Patch.Remove(AsyncPath.Span);
                }
                else
                {
                    customToolCall.Patch.Set(AsyncPath.Span, value.Value);
                }
            }
        }

        /// <summary>Gets or sets the caller of the custom tool call.</summary>
        public ToolCallCaller? Caller
        {
            get => GetJsonModel<ToolCallCaller>(ref customToolCall.Patch, CallerPath.Span)
                ?? ReadSerializedModel<ToolCallCaller>(customToolCall, "caller");
            set => SetOrClear(ref customToolCall.Patch, CallerPath.Span, value);
        }
    }

    // As for CustomToolCallItem, OpenAI's CustomToolCallOutputItem keeps caller in an internal property.
    extension(CustomToolCallOutputItem customToolCallOutput)
    {
        /// <summary>Gets or sets the caller of the custom tool call this output is for.</summary>
        public ToolCallCaller? Caller
        {
            get => GetJsonModel<ToolCallCaller>(ref customToolCallOutput.Patch, CallerPath.Span)
                ?? ReadSerializedModel<ToolCallCaller>(customToolCallOutput, "caller");
            set => SetOrClear(ref customToolCallOutput.Patch, CallerPath.Span, value);
        }
    }

    extension(ReasoningSummaryPart part)
    {
        /// <summary>
        /// Gets the summary text when the part is a <see cref="ReasoningSummaryTextPart"/>,
        /// or <see langword="null"/> otherwise.
        /// </summary>
        public string? Text => (part as ReasoningSummaryTextPart)?.Text;
    }

    // Most OpenAI update types model item_id, output_index, delta or input as typed properties. Writing
    // only the patch would change the wire but leave the typed property stale (and the patch still
    // reflects the original JSON), so read and assign the typed property when the runtime type has one.
    // StreamingResponseCustomToolCallInputDeltaUpdate names its delta InputDelta.
    private static readonly string[] DeltaPropertyNames = ["Delta", "InputDelta"];
    private static readonly string[] ItemIdPropertyNames = ["ItemId"];
    private static readonly string[] OutputIndexPropertyNames = ["OutputIndex"];
    private static readonly string[] InputPropertyNames = ["Input"];

    private static System.Reflection.PropertyInfo? FindTypedProperty(StreamingResponseUpdate update, string[] names)
    {
        foreach (var name in names)
        {
            var property = update.GetType().GetProperty(name, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (property is not null)
            {
                return property;
            }
        }

        return null;
    }

    private static bool TryGetTypedProperty(StreamingResponseUpdate update, string[] names, out object? value)
    {
        var property = FindTypedProperty(update, names);
        if (property?.GetMethod is not { IsPublic: true }
            || (property.PropertyType != typeof(string) && property.PropertyType != typeof(int) && property.PropertyType != typeof(BinaryData)))
        {
            value = null;
            return false;
        }

        value = property.GetValue(update);
        return true;
    }

    private static bool TrySetTypedProperty(StreamingResponseUpdate update, string[] names, object? value)
    {
        var property = FindTypedProperty(update, names);
        if (property?.SetMethod is not { IsPublic: true })
        {
            return false;
        }

        // The typed properties are required wire fields. Clearing one through the patch would leave
        // the typed value and the patch disagreeing (and BinaryData deltas would fail to serialize).
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), $"{update.GetType().Name}.{property.Name} is required and cannot be cleared.");
        }

        object? typedValue = value;
        if (property.PropertyType == typeof(BinaryData) && value is string text)
        {
            typedValue = BinaryData.FromString(text);
        }
        else if (value is not null && !property.PropertyType.IsInstanceOfType(value))
        {
            return false;
        }

        property.SetValue(update, typedValue);
        return true;
    }

    // A JSON null (for example "completed_at": null on an in-progress response) means the value
    // is absent; the typed JsonPatch getters would otherwise throw on it.
    private static bool TryGetValueJson(ref JsonPatch patch, ReadOnlySpan<byte> path, out ReadOnlyMemory<byte> json)
    {
        if (patch.IsRemoved(path) || !patch.TryGetJson(path, out json) || json.IsEmpty)
        {
            json = default;
            return false;
        }

        return !json.Span.Trim(" \t\r\n"u8).SequenceEqual("null"u8);
    }

    private static int? GetInt32(ref JsonPatch patch, ReadOnlySpan<byte> path)
        => TryGetValueJson(ref patch, path, out _)
            ? patch.GetInt32(path)
            : null;

    private static DateTimeOffset? GetUnixTime(ref JsonPatch patch, ReadOnlySpan<byte> path)
    {
        var seconds = GetInt64(ref patch, path);
        return seconds is null ? null : DateTimeOffset.FromUnixTimeSeconds(seconds.Value);
    }

    private static long? GetInt64(ref JsonPatch patch, ReadOnlySpan<byte> path)
        => TryGetValueJson(ref patch, path, out _)
            ? patch.GetInt64(path)
            : null;

    private static void SetOrClearUnixTime(ref JsonPatch patch, ReadOnlySpan<byte> path, DateTimeOffset? value)
    {
        if (value is null)
        {
            patch.Remove(path);
        }
        else
        {
            patch.Set(path, value.Value.ToUnixTimeSeconds());
        }
    }

    private static System.Text.Json.JsonElement? GetSerializedProperty<T>(T model, string name)
        where T : IPersistableModel<T>
    {
        using var document = System.Text.Json.JsonDocument.Parse(ModelReaderWriter.Write(model, ModelReaderWriterOptions.Json, global::OpenAI.OpenAIContext.Default));
        if (!document.RootElement.TryGetProperty(name, out var value) || value.ValueKind == System.Text.Json.JsonValueKind.Null)
        {
            return null;
        }

        return value.Clone();
    }

    private static TModel? ReadSerializedModel<TModel>(ResponseItem item, string name)
        where TModel : class, IJsonModel<TModel>
    {
        var json = GetSerializedProperty(item, name);
        return json is null
            ? null
            : ModelReaderWriter.Read<TModel>(
                BinaryData.FromString(json.Value.GetRawText()),
                ModelReaderWriterOptions.Json,
                AzureAIAgentServerResponsesContext.Default);
    }

    private static string? GetString(ref JsonPatch patch, ReadOnlySpan<byte> path)
        => TryGetValueJson(ref patch, path, out _)
            ? patch.GetString(path)
            : null;

    private static BinaryData? GetBinaryData(ref JsonPatch patch, ReadOnlySpan<byte> path)
        => TryGetValueJson(ref patch, path, out ReadOnlyMemory<byte> json)
            ? BinaryData.FromBytes(json)
            : null;

    private static T? GetJsonModel<T>(ref JsonPatch patch, ReadOnlySpan<byte> path)
        where T : class, IJsonModel<T>
    {
        if (!TryGetValueJson(ref patch, path, out ReadOnlyMemory<byte> json))
        {
            return null;
        }

        return ModelReaderWriter.Read<T>(
            BinaryData.FromBytes(json),
            ModelReaderWriterOptions.Json,
            AzureAIAgentServerResponsesContext.Default);
    }

    private static void SetOrClear(ref JsonPatch patch, ReadOnlySpan<byte> path, string? value)
    {
        if (value is null)
        {
            patch.Remove(path);
        }
        else
        {
            patch.Set(path, value);
        }
    }

    private static void SetOrClear(ref JsonPatch patch, ReadOnlySpan<byte> path, BinaryData? value)
    {
        if (value is null)
        {
            patch.Remove(path);
        }
        else
        {
            patch.Set(path, value.ToMemory().Span);
        }
    }

    private static void SetOrClear<T>(ref JsonPatch patch, ReadOnlySpan<byte> path, T? value)
        where T : class, IJsonModel<T>
    {
        if (value is null)
        {
            patch.Remove(path);
        }
        else
        {
            patch.Set(
                path,
                ModelReaderWriter.Write(value, ModelReaderWriterOptions.Json, AzureAIAgentServerResponsesContext.Default).ToMemory().Span);
        }
    }
}

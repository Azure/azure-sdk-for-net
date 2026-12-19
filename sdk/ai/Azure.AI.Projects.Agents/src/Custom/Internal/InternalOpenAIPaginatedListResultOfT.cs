// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace Azure.AI.Projects.Agents;

internal partial class InternalOpenAIPaginatedListResultOfT<TData> : ReadOnlyCollection<TData>
{
    public string FirstId { get; }
    public string LastId { get; }
    public bool HasMore { get; }

    internal InternalOpenAIPaginatedListResultOfT() : base(new ChangeTrackingList<TData>())
    { }

    internal InternalOpenAIPaginatedListResultOfT(string firstId, string lastId, bool hasMore, IList<TData> data)
        : base(data)
    {
        FirstId = firstId;
        LastId = lastId;
        HasMore = hasMore;
    }

    internal static InternalOpenAIPaginatedListResultOfT<TData> DeserializeInternalOpenAIPaginatedListResultOfT(
        ClientResult protocolResult,
        Func<JsonElement, ModelReaderWriterOptions, TData> dataItemDeserializer,
        ModelReaderWriterOptions options)
    {
        using JsonDocument document = JsonDocument.Parse(protocolResult.GetRawResponse().ContentStream);
        return DeserializeInternalOpenAIPaginatedListResultOfT(document.RootElement, dataItemDeserializer, options);
    }

    internal static InternalOpenAIPaginatedListResultOfT<TData> DeserializeInternalOpenAIPaginatedListResultOfT(
        JsonElement element,
        Func<JsonElement, ModelReaderWriterOptions, TData> dataItemDeserializer,
        ModelReaderWriterOptions options)
        => DeserializePage(element, dataItemDeserializer, options, rawPageValues: null);

    internal static InternalOpenAIPaginatedListResultOfT<TData> DeserializeBufferedPage(
        ClientResult result,
        Func<JsonElement, ModelReaderWriterOptions, TData> dataItemDeserializer)
    {
        using JsonDocument document = JsonDocument.Parse(result.GetRawResponse().Content);
        return DeserializeInternalOpenAIPaginatedListResultOfT(document.RootElement, dataItemDeserializer, ModelReaderWriterOptions.Json);
    }

    internal static InternalOpenAIPaginatedListResultOfT<ClientResult> DeserializeRawPage(ClientResult result)
    {
        PipelineResponse response = result.GetRawResponse();
        if (response.IsError)
        {
            return new(firstId: null, lastId: null, hasMore: false, data: [result]);
        }

        using JsonDocument document = JsonDocument.Parse(response.Content);
        return InternalOpenAIPaginatedListResultOfT<ClientResult>.DeserializePage(
            document.RootElement, dataItemDeserializer: null, ModelReaderWriterOptions.Json, rawPageValues: [result])
            ?? throw new JsonException("A paginated response must be a JSON object.");
    }

    private static InternalOpenAIPaginatedListResultOfT<TData> DeserializePage(
        JsonElement element,
        Func<JsonElement, ModelReaderWriterOptions, TData> dataItemDeserializer,
        ModelReaderWriterOptions options,
        IList<TData> rawPageValues)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        string firstId = null;
        string lastId = null;
        bool hasMore = false;
        IList<TData> data = rawPageValues ?? new List<TData>();

        foreach (JsonProperty topProperty in element.EnumerateObject())
        {
            if (topProperty.NameEquals("first_id"u8))
            {
                firstId = topProperty.Value.GetString();
            }
            else if (topProperty.NameEquals("last_id"u8))
            {
                lastId = topProperty.Value.GetString();
            }
            else if (topProperty.NameEquals("has_more"u8))
            {
                hasMore = topProperty.Value.GetBoolean();
            }
            else if (rawPageValues == null &&
                (topProperty.NameEquals("data"u8) || topProperty.NameEquals("entries"u8)) &&
                topProperty.Value.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement dataElement in topProperty.Value.EnumerateArray())
                {
                    data.Add(dataItemDeserializer.Invoke(dataElement, options));
                }
            }
        }

        return new(firstId, lastId, hasMore, data);
    }
}

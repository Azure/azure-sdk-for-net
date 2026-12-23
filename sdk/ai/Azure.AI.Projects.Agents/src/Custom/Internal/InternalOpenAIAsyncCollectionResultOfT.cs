// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Threading.Tasks;

namespace Azure.AI.Projects.Agents;

internal partial class InternalOpenAIAsyncCollectionResultOfT<TData> : AsyncCollectionResult<TData>
{
    private readonly ClientPipeline _pipeline;
    private readonly Func<InternalOpenAICollectionResultOptions, RequestOptions, PipelineMessage> _messageGenerator;
    private readonly Func<ClientResult, InternalOpenAIPaginatedListResultOfT<TData>> _pageDeserializer;
    private readonly InternalOpenAICollectionResultOptions _resultOptions;
    private readonly RequestOptions _requestOptions;

    public InternalOpenAIAsyncCollectionResultOfT(
        ClientPipeline pipeline,
        Func<InternalOpenAICollectionResultOptions, RequestOptions, PipelineMessage> messageGenerator,
        Func<JsonElement, ModelReaderWriterOptions, TData> dataItemDeserializer,
        InternalOpenAICollectionResultOptions resultOptions,
        RequestOptions requestOptions)
        : this(pipeline, messageGenerator,
            result => InternalOpenAIPaginatedListResultOfT<TData>.DeserializeBufferedPage(result, dataItemDeserializer),
            resultOptions, requestOptions)
    {
    }

    public InternalOpenAIAsyncCollectionResultOfT(
        ClientPipeline pipeline,
        Func<InternalOpenAICollectionResultOptions, RequestOptions, PipelineMessage> messageGenerator,
        Func<ClientResult, InternalOpenAIPaginatedListResultOfT<TData>> pageDeserializer,
        InternalOpenAICollectionResultOptions resultOptions,
        RequestOptions requestOptions)
    {
        Argument.AssertNotNull(pageDeserializer, nameof(pageDeserializer));

        _pipeline = pipeline;
        _messageGenerator = messageGenerator;
        _pageDeserializer = pageDeserializer;
        _resultOptions = resultOptions;
        _requestOptions = requestOptions;
    }

    public override ContinuationToken GetContinuationToken(ClientResult rawPage)
    {
        InternalOpenAIPaginatedListResultOfT<TData> page = _pageDeserializer(rawPage);
        if (page.HasMore)
        {
            _resultOptions.ValidateContinuationCursor(page);
            return ContinuationToken.FromBytes(rawPage.GetRawResponse().Content);
        }
        return null;
    }

    public ReadOnlyCollection<TData> GetDataFromPage(ClientResult rawPage)
    {
        return _pageDeserializer(rawPage);
    }

    protected override async IAsyncEnumerable<TData> GetValuesFromPageAsync(ClientResult rawPage)
    {
        InternalOpenAIPaginatedListResultOfT<TData> page = _pageDeserializer(rawPage);

        foreach (TData dataItem in page)
        {
            yield return dataItem;
            await Task.Yield();
        }
    }

    public override async IAsyncEnumerable<ClientResult> GetRawPagesAsync()
    {
        PipelineMessage message = _messageGenerator.Invoke(_resultOptions, _requestOptions);
        while (true)
        {
            _ = await _pipeline.ProcessMessageAsync(message, _requestOptions).ConfigureAwait(false);
            ClientResult result = ClientResult.FromResponse(message.Response);
            yield return result;

            InternalOpenAIPaginatedListResultOfT<TData> page = _pageDeserializer(result);

            if (!page.HasMore)
            {
                yield break;
            }

            message = _messageGenerator.Invoke(_resultOptions.GetCloneForPage(page), _requestOptions);
        }
    }
}

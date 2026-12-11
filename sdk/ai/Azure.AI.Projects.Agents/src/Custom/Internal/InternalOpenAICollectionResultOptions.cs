// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.Text.Json;

namespace Azure.AI.Projects.Agents;

internal partial class InternalOpenAICollectionResultOptions
{
    public string ParentResourceId { get; set; }
    public int? Limit { get; set; }
    public string Order { get; set; }
    public string AfterId { get; set; }
    public string BeforeId { get; set; }
    // Campaigns and call jobs use an exclusive backward cursor, unlike history windows.
    public bool UseBeforeAsContinuation { get; set; }
    public List<string> Filters { get; } = [];
    public List<string> Includes { get; } = [];
    public Dictionary<string, string> ExtraQueryMap { get; } = [];

    public InternalOpenAICollectionResultOptions(int? limit = null, string order = null, string after = null, string before = null, IEnumerable<string> filters = null, IEnumerable<string> includes = null, IReadOnlyDictionary<string, string> extraQueryMap = null)
    {
        Limit = limit;
        Order = order;
        AfterId = after;
        BeforeId = before;
        Filters ??= [];
        foreach (string maybeFilter in filters ?? [])
        {
            if (!string.IsNullOrEmpty(maybeFilter))
            {
                Filters.Add(maybeFilter);
            }
        }
        Includes ??= [];
        foreach (string maybeInclude in includes ?? [])
        {
            if (!string.IsNullOrEmpty(maybeInclude))
            {
                Includes.Add(maybeInclude);
            }
        }
        ExtraQueryMap ??= [];
        if (extraQueryMap is not null)
        {
            foreach (KeyValuePair<string, string> pair in extraQueryMap)
            {
                ExtraQueryMap.Add(pair.Key, pair.Value);
            }
        }
    }

    public InternalOpenAICollectionResultOptions GetCloneForPage<T>(InternalOpenAIPaginatedListResultOfT<T> page)
    {
        ValidateContinuationCursor(page);
        bool continueBefore = UseBeforeAsContinuation && !string.IsNullOrEmpty(BeforeId);
        InternalOpenAICollectionResultOptions clonedOptions = new()
        {
            ParentResourceId = ParentResourceId,
            Limit = Limit,
            Order = Order,
            AfterId = continueBefore ? null : page.LastId,
            BeforeId = continueBefore ? page.FirstId : BeforeId,
            UseBeforeAsContinuation = UseBeforeAsContinuation,
        };
        clonedOptions.Filters.AddRange(Filters);
        clonedOptions.Includes.AddRange(Includes);
        foreach (KeyValuePair<string, string> pair in ExtraQueryMap)
        {
            clonedOptions.ExtraQueryMap.Add(pair.Key, pair.Value);
        }

        return clonedOptions;
    }

    public void ValidateContinuationCursor<T>(InternalOpenAIPaginatedListResultOfT<T> page)
    {
        if (UseBeforeAsContinuation)
        {
            bool continueBefore = !string.IsNullOrEmpty(BeforeId);
            string cursor = continueBefore ? page.FirstId : page.LastId;
            if (string.IsNullOrEmpty(cursor))
            {
                string propertyName = continueBefore ? "first_id" : "last_id";
                throw new JsonException($"A nonterminal page is missing the '{propertyName}' continuation cursor.");
            }
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel;
using System.Text.Json;

namespace Azure.AI.Projects.Agents;

// The generated cursor alone does not indicate termination; read the paging envelope without deserializing its items.
internal static class VoiceAgentCursorPagination
{
    internal static string GetContinuationCursor(ClientResult page, bool backward)
    {
        using JsonDocument document = JsonDocument.Parse(page.GetRawResponse().Content);
        JsonElement envelope = document.RootElement;
        if (!envelope.TryGetProperty("has_more", out JsonElement more) || !more.GetBoolean())
        {
            return null;
        }
        return envelope.TryGetProperty(backward ? "first_id" : "last_id", out JsonElement cursor)
            ? cursor.GetString()
            : null;
    }
}

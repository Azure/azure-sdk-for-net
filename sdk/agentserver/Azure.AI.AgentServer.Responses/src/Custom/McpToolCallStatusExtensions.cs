// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;

namespace Azure.AI.AgentServer.Responses.Models;

// McpToolCallStatus is experimental, so the generated serializers that use it are too.
[Experimental("OPENAI001")]
internal static partial class McpToolCallStatusExtensions
{
    // The generated ToMcpToolCallStatus throws for values it does not know. Statuses the service
    // adds later must not throw from the McpToolCallItem.Status getter, so it parses with this instead.
    public static bool TryParse(string value, out McpToolCallStatus status)
    {
        foreach (McpToolCallStatus candidate in Enum.GetValues<McpToolCallStatus>())
        {
            if (StringComparer.OrdinalIgnoreCase.Equals(value, candidate.ToSerialString()))
            {
                status = candidate;
                return true;
            }
        }

        status = default;
        return false;
    }
}

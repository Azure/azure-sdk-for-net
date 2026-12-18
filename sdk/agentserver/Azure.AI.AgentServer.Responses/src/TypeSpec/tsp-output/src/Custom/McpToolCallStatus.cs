// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;

namespace Azure.AI.AgentServer.Responses.Models;

/// <summary> The status of an MCP tool call. </summary>
// Customized to add [Experimental]: the only consumer is the experimental McpToolCallItem.Status
// extension property, and OpenAI may model this status itself later.
[Experimental("OPENAI001")]
public enum McpToolCallStatus
{
    /// <summary> InProgress. </summary>
    InProgress,
    /// <summary> Completed. </summary>
    Completed,
    /// <summary> Incomplete. </summary>
    Incomplete,
    /// <summary> Calling. </summary>
    Calling,
    /// <summary> Failed. </summary>
    Failed
}

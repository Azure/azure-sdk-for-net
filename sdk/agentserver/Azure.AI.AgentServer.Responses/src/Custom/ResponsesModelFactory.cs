// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Azure.AI.AgentServer.Responses.Models;

/// <summary>
/// Factory for creating model instances with specific values for testing and mocking.
/// Provides a curated subset of factory methods with cleaner parameter names,
/// delegating to the internal <c>AgentServerResponsesModelFactory</c>.
/// </summary>
/// <remarks>
/// Most model types now have public constructors (via @@usage) and can be
/// constructed directly. This factory is primarily useful for types where
/// all-defaults construction is convenient for tests.
/// </remarks>
[Experimental("OPENAI001")]
public static class ResponsesModelFactory
{
    /// <summary>Creates a <see cref="OpenAI.Responses.ResponseResult"/> instance for mocking.</summary>
    /// <param name="id">The unique response identifier.</param>
    /// <param name="model">The model name (e.g. "gpt-4o").</param>
    /// <param name="status">The response status.</param>
    /// <param name="createdAt">The creation timestamp.</param>
    /// <param name="error">The error, if any.</param>
    /// <param name="output">The output items.</param>
    /// <returns>A new <see cref="OpenAI.Responses.ResponseResult"/> instance.</returns>
    public static OpenAI.Responses.ResponseResult ResponseResult(
        string id = default!,
        string model = default!,
        ResponseStatus? status = default,
        DateTimeOffset createdAt = default,
        OpenAI.Responses.ResponseError error = default!,
        IEnumerable<OutputItem> output = default!)
    {
        return AgentServerResponsesModelFactory.ResponseObject(
            id: id,
            model: model,
            status: status,
            createdAt: createdAt,
            error: error,
            output: output);
    }

    /// <summary>Creates a <see cref="OpenAI.Responses.ResponseError"/> instance for mocking.</summary>
    /// <param name="code">The error code.</param>
    /// <param name="message">The error message.</param>
    /// <returns>A new <see cref="OpenAI.Responses.ResponseError"/> instance.</returns>
    public static OpenAI.Responses.ResponseError ResponseError(
        ResponseErrorCode code = default,
        string message = default!)
    {
        return AgentServerResponsesModelFactory.ResponseErrorInfo(
            code: code,
            message: message);
    }
}

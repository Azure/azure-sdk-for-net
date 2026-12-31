// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.IO;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using OpenAI.Files;

namespace Azure.AI.Extensions.OpenAI;

#pragma warning disable CS0618

internal static partial class PipelinePolicyHelpers
{
    /// <summary>
    /// Adds a policy to <paramref name="options"/> that ensures a query parameter with the provided/key value is present.
    /// </summary>
    /// <param name="options"></param>
    /// <param name="key"></param>
    /// <param name="value"></param>
    public static void AddQueryParameterPolicy(ClientPipelineOptions options, string key, string value)
        => AddQueryParameterPolicy(options, key, () => value);

    /// <summary>
    /// Adds a policy to <paramref name="options"/> that ensures a query parameter with the key is present, delay-invoking the provided value generator.
    /// </summary>
    /// <param name="options"></param>
    /// <param name="key"></param>
    /// <param name="valueGenerator"></param>
    public static void AddQueryParameterPolicy(ClientPipelineOptions options, string key, Func<string> valueGenerator)
    {
        options.AddPolicy(
            new GenericActionPipelinePolicy(
                requestAction: request =>
                {
                    if (request?.Uri is Uri requestUri
                        && requestUri.Query?.ToLowerInvariant()?.Contains($"{key.ToLowerInvariant()}=") != true
                        && requestUri.Query?.ToLowerInvariant()?.Contains($"{key.ToLowerInvariant()}[]=") != true
                        && valueGenerator.Invoke() is string generatedValue
                        && !string.IsNullOrEmpty(generatedValue))
                    {
                        ClientUriBuilder builder = new();
                        builder.Reset(requestUri);
                        builder.AppendQuery(key, generatedValue, escape: true);

                        request.Uri = builder.ToUri();
                    }
                }),
                PipelinePosition.PerCall);
    }

    public static void AddRequestHeaderPolicy(ClientPipelineOptions options, string key, string value, bool replaceExisting = false)
        => AddRequestHeaderPolicy(options, key, () => value);

    public static void AddRequestHeaderPolicy(ClientPipelineOptions options, string key, Func<string> valueGenerator, bool replaceExisting = false)
    {
        options.AddPolicy(
            new GenericActionPipelinePolicy(
                requestAction: request =>
                {
                    if (replaceExisting || !request.Headers.TryGetValue(key, out string _))
                    {
                        request.Headers.Set(key, valueGenerator.Invoke());
                    }
                }),
            PipelinePosition.PerCall);
    }

    internal static partial class OpenAI
    {
        /// <summary>
        /// Adds a policy to <paramref name="options"/> that removes server-generated properties from Responses input items
        /// while preserving metadata required to replay hosted tool calls or encrypted reasoning items.
        /// </summary>
        /// <remarks>
        /// This is a workaround for an issue in the OpenAI library: https://github.com/openai/openai-dotnet/issues/779
        /// </remarks>
        /// <param name="options"></param>
        public static void AddResponseItemInputTransformPolicy(ClientPipelineOptions options)
        {
            options.AddPolicy(new GenericActionPipelinePolicy(
                requestAction: request =>
                {
                    if (request.Method == "POST" && (request.Uri?.AbsoluteUri?.EndsWith("/responses") == true || request.Uri?.AbsoluteUri?.Contains("/responses?") == true))
                    {
                        using MemoryStream stream = new();
                        request.Content.WriteTo(stream);
                        stream.Position = 0;
                        JsonNode node = JsonNode.Parse(stream);
                        if (node.AsObject() is JsonObject responseRequestObject
                            && responseRequestObject.TryGetPropertyValue("input", out JsonNode inputNode) == true
                            && inputNode.AsArray() is JsonArray inputArray)
                        {
                            foreach (JsonNode inputItemNode in inputArray)
                            {
                                // We do not remove ID if the encrypted content is present, because it is used on server side to
                                // decrypt the encrypted content of the reasoning item.
                                if (inputItemNode?.AsObject() is JsonObject inputItemObject && !inputItemObject.ContainsKey("encrypted_content"))
                                {
                                    bool requiresReplayMetadata = inputItemObject["type"] is JsonValue typeNode
                                        && typeNode.TryGetValue(out string itemType)
                                        && itemType is "code_interpreter_call" or "web_search_call";

                                    if (!requiresReplayMetadata)
                                    {
                                        inputItemObject.Remove("id");
                                        inputItemObject.Remove("status");
                                    }

                                    inputItemObject.Remove("response_id");
                                }
                            }

                            request.Content = BinaryContent.Create(BinaryData.FromString(node.ToJsonString()));
                        }
                    }
                }),
                PipelinePosition.PerCall);
        }

        /// <summary>
        /// Adds a policy to <paramref name="options"/> that aggressively transforms divergent error response payloads into something with user-facing information.
        /// Error response to exception message conversion is handled in the external OpenAI library for Responses and other OpenAI-based calls, so this heavier-weight
        /// content reformatting is necessary (in contrast to internal calls, where we can control the deserialization directly).
        /// </summary>
        /// <remarks>
        /// This is a temporary workaround for internal issue 4771165.
        /// </remarks>
        /// <param name="options"></param>
        public static void AddErrorTransformPolicy(ClientPipelineOptions options)
        {
            options.AddPolicy(
                new GenericActionPipelinePolicy(
                    responseAction: response =>
                    {
                        if (response?.IsError == true)
                        {
                            response.BufferContent();
                            try
                            {
                                if (JsonNode.Parse(response.Content) is JsonObject errorResponseJsonObject)
                                {
                                    if (FoundryOpenAIError.TryCreateFromResponse(response) is FoundryOpenAIError apiErrorInstance)
                                    {
                                        response.ContentStream = new MemoryStream(apiErrorInstance.ToOpenAIError().ToArray());
                                    }
                                    else if (errorResponseJsonObject.TryGetPropertyValue("error", out JsonNode errorNode)
                                        && errorNode is JsonObject errorObject
                                        && (errorObject.TryGetPropertyValue("additional_info", out JsonNode _)
                                            || errorObject.TryGetPropertyValue("details", out JsonNode _)))
                                    {
                                        StringBuilder messageRebuilder = new(errorObject.TryGetPropertyValue("message", out JsonNode messageNode) ? messageNode.ToString() : string.Empty);
                                        messageRebuilder.AppendLine().AppendLine();
                                        messageRebuilder.Append(errorObject.ToString());

                                        response.ContentStream = new MemoryStream(BinaryData.FromString($$"""
                                        {
                                          "error": {
                                            "type": "ServiceError",
                                            "code": {{JsonValue.Create(errorObject.TryGetPropertyValue("code", out JsonNode codeNode) ? codeNode.ToString() : string.Empty).ToJsonString()}},
                                            "param": {{JsonValue.Create(errorObject.TryGetPropertyValue("paramNode", out JsonNode paramNode) ? paramNode.ToString() : string.Empty).ToJsonString()}},
                                            "message": {{JsonValue.Create(messageRebuilder.ToString()).ToJsonString()}}
                                          }
                                        }
                                        """).ToArray());
                                    }
                                }
                            }
                            catch (System.Text.Json.JsonException)
                            { }
                        }
                    }),
                    PipelinePosition.PerTry);
        }

        /**
         * Foundry OpenAI /files routes inherit historical compatibility quirks from early Azure OpenAI behavior.
         * This policy updates multipart/form-data handling when necessary to ensure things work smoothly.
         *
         *  Specifically, the non-OpenAI-originating limitations accounted for:
         *
         *  1. When uploading a file for fine-tuning (purpose=fine-tune), the "file" part *must* specify a
         *     Content-Type or else the file will be rejected;
         *  2. When uploading certain file formats (e.g.: .pdf) for use with vector stores, providing a
         *     Content-Type will typically cause future indexing via a vector store to fail with a parsing
         *     error.
         *
         * To address the two in a mutually successful way, a Content-Type will be injected into the request
         * data if and only if a file upload request contains a multipart/form-data segment for "file" without
         * a Content-Type *and* a "purpose" segment is present with the value of fine-tune.
         */
        public static void AddAzureFinetuningParityPolicy(ClientPipelineOptions options)
        {
            options.AddPolicy(
                new GenericActionPipelinePolicy(
                    messageAction: message =>
                    {
                        bool isFileOperation = message?.Request?.Uri?.AbsoluteUri?.Contains("openai/files") == true
                            || message?.Request?.Uri?.AbsoluteUri?.Contains("openai/v1/files") == true;
                        bool isFineTuningOperation = message?.Request?.Uri?.AbsoluteUri?.Contains("openai/fine_tuning") == true
                            || message?.Request?.Uri?.AbsoluteUri?.Contains("openai/v1/fine_tuning") == true;

                        // Skip this policy for everything except file and fine-tuning operations
                        if (!isFileOperation && !isFineTuningOperation)
                        {
                            return;
                        }

                        // When processing the message to send the request (no response yet), perform a fixup to ensure a multipart/form-data Content-Type is
                        // provided for the "file" content part (non-parity limitation) - only for fine-tuning file operations
                        if (isFileOperation && message?.Request?.Method == "POST" && message?.Response is null)
                        {
                            using MemoryStream requestStream = new();
                            message.Request.Content.WriteTo(requestStream);
                            requestStream.Position = 0;
                            using StreamReader reader = new(requestStream);

                            MemoryStream newRequestStream = new();
                            StreamWriter newRequestWriter = new(newRequestStream);
                            bool adjustmentNeeded = true;
                            string previousLine = null;
                            string previousPreviousLine = null;

                            for (
                                string line = reader.ReadLine();
                                line is not null && adjustmentNeeded;
                                line = reader.ReadLine())
                            {
                                if (line == string.Empty
                                    && Regex.Match(
                                        previousLine,
                                        "Content-Disposition: form-data; name=file; filename=([^;]*);.*") is Match fileContentDispositionMatch
                                    && fileContentDispositionMatch.Success)
                                {
                                    // We are explicitly set the line ending as
                                    // WriteLine will add only \n symbol on Unix systems,
                                    // Which will result in error 400 on te service side.
                                    newRequestWriter.Write("Content-Type: application/octet-stream\r\n");
                                }
                                else if (previousLine == string.Empty && previousPreviousLine.EndsWith("name=purpose"))
                                {
                                    adjustmentNeeded = line == "fine-tune";
                                }

                                newRequestWriter.Write($"{line}\r\n");
                                previousPreviousLine = previousLine;
                                previousLine = line;
                            }

                            if (adjustmentNeeded)
                            {
                                newRequestWriter.Flush();
                                newRequestStream.Position = 0;
                                message.Request.Content = BinaryContent.Create(newRequestStream);
                            }
                        }

                        message.ResponseClassifier = PipelineMessageClassifier;

                        // When processing the message for the response, force non-OpenAI "status" values to "processed" and relocate the extended value
                        // to an additional property - only for file operations
                        if (isFileOperation && message?.Response is not null)
                        {
                            message?.Response.BufferContent();

                            // Only parse as JSON if the response Content-Type indicates JSON
                            string contentType = message?.Response?.Headers?.TryGetValue("Content-Type", out string ct) == true ? ct : string.Empty;
                            bool isJsonResponse = contentType.IndexOf("application/json", StringComparison.OrdinalIgnoreCase) >= 0;

                            if (isJsonResponse
                                && JsonNode.Parse(message?.Response?.ContentStream) is JsonObject responseObject
                                && responseObject.TryGetPropertyValue("status", out JsonNode statusNode)
                                && statusNode is JsonValue statusValue
                                && !Enum.TryParse(statusValue.ToString(), out FileStatus _))
                            {
                                responseObject["status"] = "processed";
                                responseObject["_sdk_status"] = statusValue.ToString();
                                message.Response.ContentStream = new MemoryStream(BinaryData.FromString(responseObject.ToJsonString()).ToArray());
                            }
                        }
                    }),
                PipelinePosition.PerCall);
        }

        private static PipelineMessageClassifier s_pipelineMessageClassifier;
        private static PipelineMessageClassifier PipelineMessageClassifier
            => s_pipelineMessageClassifier ??= PipelineMessageClassifier.Create(stackalloc ushort[] { 200, 201 });
    }
}

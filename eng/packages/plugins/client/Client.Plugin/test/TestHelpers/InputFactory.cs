// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;

namespace Client.Plugin.Tests.TestHelpers
{
    /// <summary>
    /// Constructs input test data. A trimmed copy of the Azure generator's test InputFactory.
    /// </summary>
    internal static class InputFactory
    {
        public static InputModelProperty Property(string name, InputType type)
        {
            return new InputModelProperty(
                name: name,
                summary: null,
                doc: $"Description for {name}",
                type: type,
                isRequired: false,
                isReadOnly: false,
                isApiVersion: false,
                defaultValue: null,
                isHttpMetadata: false,
                access: null,
                isDiscriminator: false,
                serializedName: name.ToVariableName(),
                serializationOptions: new(json: new(name.ToVariableName())));
        }

        public static InputMethodParameter MethodParameter(string name, InputType type)
        {
            return new InputMethodParameter(
                name: name,
                summary: null,
                doc: $"{name} description",
                type: type,
                isRequired: false,
                isReadOnly: false,
                isApiVersion: false,
                defaultValue: null,
                scope: InputParameterScope.Method,
                access: null,
                location: InputRequestLocation.Body,
                serializedName: name);
        }

        public static InputModelType Model(string name, string clientNamespace = "Samples.Models")
        {
            return new InputModelType(
                name,
                clientNamespace,
                name,
                "public",
                null,
                null,
                $"{name} description",
                InputModelTypeUsage.Output | InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                [Property("StringProperty", InputPrimitiveType.String)],
                null,
                [],
                null,
                null,
                new Dictionary<string, InputModelType>(),
                null,
                false,
                new(),
                false);
        }

        public static InputServiceMethodResponse ServiceMethodResponse(InputType? type, IReadOnlyList<string>? resultSegments)
        {
            return new InputServiceMethodResponse(type, resultSegments);
        }

        public static InputLongRunningServiceMethod LongRunningServiceMethod(
            string name,
            InputOperation operation,
            IReadOnlyList<InputMethodParameter>? parameters = null,
            InputServiceMethodResponse? response = null,
            InputLongRunningServiceMetadata? longRunningServiceMetadata = null)
        {
            return new InputLongRunningServiceMethod(
                name,
                "public",
                [],
                null,
                null,
                operation,
                parameters ?? [],
                response ?? ServiceMethodResponse(null, null),
                null,
                false,
                true,
                true,
                string.Empty,
                longRunningServiceMetadata ?? LongRunningServiceMetadata(1, OperationResponse(), null));
        }

        public static InputLongRunningServiceMetadata LongRunningServiceMetadata(int finalState, InputOperationResponse finalResponse, string? resultPath)
        {
            return new InputLongRunningServiceMetadata(finalState, finalResponse, resultPath);
        }

        public static InputOperation Operation(
            string name,
            IEnumerable<InputParameter>? parameters = null,
            IEnumerable<InputOperationResponse>? responses = null)
        {
            return new InputOperation(
                name,
                "",
                $"{name} description",
                null,
                "public",
                parameters is null ? [] : [.. parameters],
                responses is null ? [OperationResponse()] : [.. responses],
                "GET",
                string.Empty,
                string.Empty,
                null,
                null,
                true,
                true,
                true,
                name,
                null);
        }

        public static InputOperationResponse OperationResponse(InputType? bodytype = null)
        {
            return new InputOperationResponse([200], bodytype, [], false, ["application/json"], null);
        }

        public static InputClient Client(string name, string clientNamespace = "Samples", IEnumerable<InputServiceMethod>? methods = null)
        {
            var client = new InputClient(
                name,
                clientNamespace,
                $"{clientNamespace}.{name}",
                string.Empty,
                $"{name} description",
                false,
                methods is null ? [] : [.. methods],
                [],
                null,
                [],
                []);
            // Top-level clients are individually initializable.
            typeof(InputClient).GetProperty(nameof(InputClient.InitializedBy))!
                .GetSetMethod(true)!
                .Invoke(client, [InputClientInitializedBy.Individually]);
            return client;
        }
    }
}

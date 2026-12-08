// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Generator.Management.Visitors;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.ClientModel.Snippets;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Snippets
{
    internal static class ResourceMethodSnippets
    {
        public static CatchExpression CreateDiagnosticCatchBlock(VariableExpression scopeVariable)
        {
            // Generate catch block:
            // catch (Exception e)
            // {
            //     scope.Failed(e);
            //     throw;
            // }
            return Catch(
                Declare("e", typeof(Exception), out var exceptionVar),
                [
                    scopeVariable.Invoke("Failed", [exceptionVar]).Terminate(),
                    Throw()
                ]);
        }

        public static List<MethodBodyStatement> CreateDiagnosticScopeStatements(
            TypeProvider enclosingType,
            ValueExpression clientDiagnostics,
            string scopeName,
            out VariableExpression scopeVariable)
        {
            var statements = new List<MethodBodyStatement>();

            // using var scope = _clientDiagnostics.CreateScope("ResourceName.OperationName");
            var scopeDeclaration = UsingDeclare(
                "scope",
                typeof(DiagnosticScope),
                clientDiagnostics.Invoke("CreateScope", [Literal($"{enclosingType.Name}.{scopeName}")]),
                out scopeVariable);
            statements.Add(scopeDeclaration);

            // scope.Start();
            statements.Add(scopeVariable.Invoke("Start").Terminate());

            return statements;
        }

        public static MethodBodyStatement CreateRequestContext(
            ParameterProvider cancellationTokenParam,
            out VariableExpression contextVariable)
        {
            var requestContextParams = new Dictionary<ValueExpression, ValueExpression>
            {
                { Identifier(nameof(RequestContext.CancellationToken)), cancellationTokenParam }
            };

            return Declare("context", typeof(RequestContext), New.Instance(typeof(RequestContext), requestContextParams), out contextVariable);
        }

        public static MethodBodyStatement CreateUriFromMessage(VariableExpression messageVariable, out VariableExpression uriVariable)
        {
            // Uri uri = message.Request.Uri;
            return Declare(
                "uri",
                typeof(RequestUriBuilder),
                messageVariable.Property("Request").Property("Uri"),
                out uriVariable);
        }

        public static MethodBodyStatement CreateHttpMessage(
            ValueExpression restClient,
            string methodName,
            IReadOnlyList<ValueExpression> arguments,
            out VariableExpression messageVariable)
        {
            // HttpMessage message = _restClient.{methodName}(...arguments);
            return Declare(
                "message",
                typeof(HttpMessage),
                restClient.Invoke(methodName, arguments),
                out messageVariable);
        }

        public static IReadOnlyList<MethodBodyStatement> CreateGenericResponsePipelineProcessing(
            VariableExpression messageVariable,
            VariableExpression contextVariable,
            CSharpType responseGenericType,
            bool isAsync,
            out ScopedApi<Response> responseVariable)
        {
            var statements = new List<MethodBodyStatement>();
            var pipelineInvoke = isAsync ? "ProcessMessageAsync" : "ProcessMessage";

            // Response result = this.Pipeline.ProcessMessage(message, context);
            var resultDeclaration = Declare(
                "result",
                typeof(Response),
                new MemberExpression(null, "Pipeline").Invoke(pipelineInvoke, [messageVariable, contextVariable], null, isAsync),
                out var resultVariable);
            statements.Add(resultDeclaration);

            // For enum/extensible enum types: Response<T> response = Response.FromValue(new T(JsonDocument.Parse(result.Content, ModelSerializationExtensions.JsonDocumentOptions).RootElement.GetString()), result);
            // For string types: read JSON directly; MRW's AOT-safe context overload needs a String builder that generated contexts don't provide.
            // For BinaryData responses (e.g. TypeSpec `unknown` body): use result.Content directly, since BinaryData has no FromResponse and does not implement IPersistableModel<BinaryData>.
            // For framework collection types (e.g. IDictionary<string, BinaryData> from TypeSpec `Record<unknown>`): deserialize inline with JsonDocument,
            //   since they are not IPersistableModel<T> and ModelReaderWriter.Read<T> would be both AOT-incompatible (IL2026/IL3050) and incorrect at runtime.
            // For framework/system model types (e.g. OperationStatusResult): use the AOT-safe ModelReaderWriter.Read<T>(content, options, context) overload since they don't have a FromResponse method.
            // For model types: Response<T> response = Response.FromValue(T.FromResponse(result), result);
            ValueExpression deserializedValue;
            if (responseGenericType.IsEnum)
            {
                deserializedValue = New.Instance(responseGenericType, Static(typeof(JsonDocument)).Invoke(nameof(JsonDocument.Parse), [resultVariable.Property("Content"), Static<ModelSerializationExtensionsDefinition>().Property("JsonDocumentOptions")]).Property(nameof(JsonDocument.RootElement)).Invoke(nameof(JsonElement.GetString)));
            }
            else if (responseGenericType.IsFrameworkType && responseGenericType.FrameworkType == typeof(string))
            {
                deserializedValue = Static(typeof(JsonDocument)).Invoke(nameof(JsonDocument.Parse), [resultVariable.Property("Content"), Static(new ModelSerializationExtensionsDefinition().Type).Property("JsonDocumentOptions")]).Property(nameof(JsonDocument.RootElement)).Invoke(nameof(JsonElement.GetString));
            }
            else if (responseGenericType.IsFrameworkType && responseGenericType.FrameworkType == typeof(BinaryData))
            {
                // BinaryData has no static FromResponse and does not implement IPersistableModel<BinaryData>,
                // so the content of the response is already a BinaryData; use it directly.
                deserializedValue = resultVariable.Property(nameof(Response.Content));
            }
            else if (JsonResponseDeserialization.IsInlineJsonDeserializable(responseGenericType))
            {
                statements.AddRange(JsonResponseDeserialization.BuildDeserializeFromContent(
                    responseGenericType,
                    resultVariable.Property(nameof(Response.Content)),
                    "value",
                    out deserializedValue));
            }
            else if (responseGenericType.IsFrameworkType)
            {
                // AOT-safe ModelReaderWriter.Read<T>(content, options, context) overload.
                deserializedValue = Static(typeof(ModelReaderWriter)).Invoke(
                    nameof(ModelReaderWriter.Read),
                    [resultVariable.Property("Content"), ModelSerializationExtensionsSnippets.Wire, ModelReaderWriterContextSnippets.Default],
                    [responseGenericType],
                    false);
            }
            else
            {
                deserializedValue = Static(responseGenericType).Invoke(SerializationVisitor.FromResponseMethodName, [resultVariable]);
            }
            var responseDeclaration = Declare(
                "response",
                new CSharpType(typeof(Response<>), responseGenericType),
                Static(typeof(Response)).Invoke(
                    nameof(Response.FromValue),
                    [deserializedValue, resultVariable]),
                out var responseVar);
            responseVariable = responseVar.As<Response>();
            statements.Add(responseDeclaration);

            return statements;
        }

        public static IReadOnlyList<MethodBodyStatement> CreateNonGenericResponsePipelineProcessing(
            VariableExpression messageVariable,
            VariableExpression contextVariable,
            bool isAsync,
            out ScopedApi<Response> responseVariable)
        {
            var statements = new List<MethodBodyStatement>();
            var pipelineInvoke = isAsync ? "ProcessMessageAsync" : "ProcessMessage";

            // Response response = this.Pipeline.ProcessMessage(message, context);
            var responseDeclaration = Declare(
                "response",
                typeof(Response),
                new MemberExpression(null, "Pipeline").Invoke(pipelineInvoke, [messageVariable, contextVariable], null, isAsync),
                out var responseVar);
            responseVariable = responseVar.As<Response>();
            statements.Add(responseDeclaration);

            return statements;
        }

        public static MethodProvider BuildValidateResourceIdMethod(TypeProvider enclosingType, ValueExpression resourceType)
        {
            var idParameter = new ParameterProvider("id", $"", typeof(ResourceIdentifier));
            var signature = new MethodSignature(
                "ValidateResourceId",
                null,
                MethodSignatureModifiers.Internal | MethodSignatureModifiers.Static,
                null,
                null,
                [idParameter],
                [new AttributeStatement(typeof(ConditionalAttribute), Literal("DEBUG"))]);
            var bodyStatements = new IfStatement(idParameter.As<ResourceIdentifier>().ResourceType().NotEqual(resourceType))
            {
                Throw(New.ArgumentException(idParameter, StringSnippets.Format(Literal("Invalid resource type {0} expected {1}"), idParameter.As<ResourceIdentifier>().ResourceType(), resourceType), wrapInNameOf: true))
            };
            return new MethodProvider(signature, bodyStatements, enclosingType);
        }
    }
}

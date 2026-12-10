// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Generator.Extensions;
using Azure.Generator.Primitives;
using Azure.Generator.Providers;
using Azure.Generator.Utilities;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.ClientModel.Snippets;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Visitors
{
    internal class LroVisitor : ScmLibraryVisitor
    {
        private const string FromLroResponseMethodName = "FromLroResponse";

        protected override ScmMethodProviderCollection? Visit(
            InputServiceMethod serviceMethod,
            ClientProvider client,
            ScmMethodProviderCollection? methods)
        {
            if (serviceMethod is InputLongRunningServiceMethod { Response.Type: InputModelType responseModel } lroServiceMethod)
            {
                AddFromLroResponseMethod(responseModel, lroServiceMethod, client);
            }

            return methods;
        }

        private static void AddFromLroResponseMethod(
            InputModelType responseModel,
            InputLongRunningServiceMethod lroServiceMethod,
            ClientProvider client)
        {
            var model = AzureClientGenerator.Instance.TypeFactory.CreateModel(responseModel);
            if (model == null)
            {
                return;
            }

            var resultSegment = lroServiceMethod.LongRunningServiceMetadata.ResultPath;
            if (string.IsNullOrEmpty(resultSegment))
            {
                return;
            }

            var serializationProvider = model.SerializationProviders[0];

            // With model proxies, the conversion takes the client's options so the proxies configured on the client options
            // apply to the result, as they do for the FromResponse conversion the base generator emits for other operations.
            bool withOptions = ModelProxyHelpers.SupportsModelProxies;

            // Check if FromLroResponse method already exists with matching signature
            var existingMethod = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Name == FromLroResponseMethodName &&
                                     m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Internal) &&
                                     m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Static) &&
                                     m.Signature.ReturnType?.Equals(model.Type) == true &&
                                     m.Signature.Parameters.Count == (withOptions ? 2 : 1) &&
                                     m.Signature.Parameters[0].Type.Equals(typeof(Response)));
            if (existingMethod != null)
            {
                return;
            }

            // Create the FromLroResponse method
            var responseParameter = KnownAzureParameters.Response;
            var optionsParameter = withOptions
                ? new ParameterProvider(
                    "options",
                    $"The options used to read the model, including the registered model proxies.",
                    typeof(ModelReaderWriterOptions))
                : null;
            var methodSignature = new MethodSignature(
                FromLroResponseMethodName,
                $"Converts a response to a {model.Type.Name} using the LRO result path.",
                MethodSignatureModifiers.Internal | MethodSignatureModifiers.Static,
                model.Type,
                null,
                optionsParameter != null ? [responseParameter, optionsParameter] : [responseParameter]);

            // Build method body similar to explicit operator but with result path
            var modelSerializationExtensions = Static(new ModelSerializationExtensionsDefinition().Type);
            var parseDocument = UsingDeclare("document", typeof(JsonDocument),
                Static<JsonDocument>().Invoke(nameof(JsonDocument.Parse),
                    [responseParameter.Property("Content"),
                     modelSerializationExtensions.Property("JsonDocumentOptions")]),
                out var documentVariable);
            var resultElement = documentVariable.Property("RootElement").Invoke("GetProperty", Literal(resultSegment));

            MethodBodyStatement[] statements;
            if (optionsParameter != null)
            {
                // if (options.ShouldReadThroughProxy<T>(Context.Default)) { return ModelReaderWriter.Read<T>(element.GetUtf8Bytes(), options, Context.Default); }
                // return T.DeserializeT(element, options);
                statements =
                [
                    parseDocument,
                    Declare("element", typeof(JsonElement), resultElement, out var elementVariable),
                    new IfStatement(ModelProxyHelpers.ShouldReadThroughProxy(optionsParameter, model.Type))
                    {
                        Return(ModelProxyHelpers.ReadThroughProxy(model.Type, elementVariable, optionsParameter))
                    },
                    Return(Static(model.Type).Invoke($"Deserialize{model.Type.Name}", [elementVariable, optionsParameter]))
                ];
            }
            else
            {
                statements =
                [
                    parseDocument,
                    Return(Static(model.Type).Invoke(
                        $"Deserialize{model.Type.Name}",
                        [
                            resultElement,
                            modelSerializationExtensions.Property("WireOptions")
                        ]))
                ];
            }

            var fromLroResponseMethod = new MethodProvider(methodSignature, statements, serializationProvider);

            // Add the method to the serialization provider
            serializationProvider.Update(methods: [..serializationProvider.Methods, fromLroResponseMethod]);

            // Check if we should remove the explicit operator
            // Only remove it if the model is ONLY used in LRO contexts across all clients
            bool isOnlyUsedInLro = IsModelOnlyUsedInLro(responseModel);
            if (isOnlyUsedInLro)
            {
                var explicitOperator = serializationProvider.Methods
                    .FirstOrDefault(m => m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Explicit) &&
                                         m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Operator));

                if (explicitOperator != null)
                {
                    var updatedMethods = serializationProvider.Methods.Except([explicitOperator]).ToList();
                    serializationProvider.Update(methods: updatedMethods);
                }
            }
        }

        private static bool IsModelOnlyUsedInLro(InputModelType responseModel)
        {
            // Check all clients in the output library to see if any non-LRO method returns this model type
            var outputLibrary = AzureClientGenerator.Instance.OutputLibrary;
            var allClients = outputLibrary.TypeProviders.OfType<ClientProvider>();

            foreach (var client in allClients)
            {
                // Check if any non-LRO method in this client uses the response model
                bool usedInNonLro = client.Methods
                    .OfType<ScmMethodProvider>()
                    .Any(m => m.ServiceMethod != null &&
                              m.ServiceMethod is not InputLongRunningServiceMethod &&
                              m.ServiceMethod.Response?.Type == responseModel);

                if (usedInNonLro)
                {
                    return false; // Model is used in non-LRO context, keep the explicit operator
                }
            }

            return true; // Model is only used in LRO contexts
        }

        protected override ScmMethodProvider? VisitMethod(ScmMethodProvider method)
        {
            if (method.IsLroMethod())
            {
                UpdateMethodSignature(method);
            }

            return method;
        }

        private static void UpdateMethodSignature(ScmMethodProvider method)
        {
            var responseType = method.ServiceMethod!.Response.Type;

            var returnType = (responseType, method.Kind) switch
            {
                (null, _) => typeof(Operation),
                (not null, ScmMethodKind.Protocol) => new CSharpType(typeof(Operation<>), typeof(BinaryData)),
                _ => new CSharpType(typeof(Operation<>), AzureClientGenerator.Instance.TypeFactory.CreateCSharpType(responseType)!),
            };
            var isAsync = method.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Async);

            // Update the method signature
            var parameters = new List<ParameterProvider>(method.Signature.Parameters);
            parameters.Insert(0, new ParameterProvider(
                name: "waitUntil",
                type: typeof(WaitUntil),
                description: FormattableStringFactory.Create(
                    "<see cref=\"WaitUntil.Completed\"/> if the method should wait to return until the long-running operation " +
                    "has completed on the service; <see cref=\"WaitUntil.Started\"/> if it should return after starting the operation. " +
                    "For more information on long-running operations, please see " +
                    "<see href=\"https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/LongRunningOperations.md\"> " +
                    "Azure.Core Long-Running Operation samples</see>.")));

            method.Signature.Update(
                parameters: parameters,
                returnType: isAsync
                    ? new CSharpType(typeof(Task<>), returnType!)
                    : returnType);

            // Needed to update the XML docs
            method.Update(signature: method.Signature);
        }

        protected override MethodBodyStatement? VisitExpressionStatement(
            ExpressionStatement expressionStatement,
            MethodProvider method)
        {
            if (method is ScmMethodProvider scmMethod && scmMethod.IsLroMethod() && scmMethod.Kind != ScmMethodKind.Protocol)
            {
                return UpdateConvenienceMethod(expressionStatement, scmMethod);
            }

            return expressionStatement;
        }

        private static MethodBodyStatement? UpdateConvenienceMethod(
            ExpressionStatement expressionStatement,
            ScmMethodProvider scmMethod)
        {
            var expression = expressionStatement.Expression;
            var serviceMethod = scmMethod.ServiceMethod;
            if (serviceMethod is null || serviceMethod.Response is null)
            {
                return expressionStatement;
            }
            switch (expression)
            {
                case AssignmentExpression { Value: AzureClientResponseProvider } assignmentExpression:
                {
                    var resultVariable = (assignmentExpression.Variable as DeclarationExpression)?.Variable;
                    if (resultVariable is null)
                    {
                        return expressionStatement;
                    }
                    if (serviceMethod.Response.Type != null)
                    {
                        resultVariable.Update(type: new CSharpType(typeof(Operation<>), typeof(BinaryData)));
                    }
                    else
                    {
                        // Return the result of the protocol method directly for convenience methods having no response body
                        return new KeywordExpression("return", assignmentExpression.Value).Terminate();
                    }

                    break;
                }
                // Remove the extra return statement for convenience methods having no response body
                case KeywordExpression { Keyword: "return", Expression: InvokeMethodExpression { MethodName: "FromValue" } } when serviceMethod.Response.Type == null:
                    return null;
                case KeywordExpression { Keyword: "return", Expression: InvokeMethodExpression { MethodName: "FromValue" } invokeMethodExpression }:
                {
                    // The generated FromValue convenience method body is `return Response.FromValue((T)response, response);`,
                    // or `return Response.FromValue(T.FromResponse(response, _modelReaderWriterOptions), response);` when the
                    // client options carry model proxies, so Arguments[0] wraps the protocol result we unwrap. Bail out on
                    // unexpected shapes instead of dereferencing a null result, which previously surfaced as a
                    // NullReferenceException.
                    if (invokeMethodExpression.Arguments.Count == 0 ||
                        !TryGetConvertedProtocolResult(invokeMethodExpression.Arguments[0], out var protocolResult))
                    {
                        return expressionStatement;
                    }

                    var (conversionExpression, response, diagnosticsProperty, scopeName) =
                        BuildConvertCallComponents(serviceMethod, scmMethod);

                    invokeMethodExpression.Update(
                        instanceReference: Static(typeof(ProtocolOperationHelpers)),
                        methodName: "Convert",
                        arguments:
                        [
                            protocolResult,
                            new FuncExpression([response.Declaration], conversionExpression),
                            diagnosticsProperty,
                            Literal(scopeName),
                        ]);
                    break;
                }
                // Wrap typed LRO convenience methods that directly forward to the protocol method.
                case KeywordExpression { Keyword: "return", Expression: InvokeMethodExpression protocolCallExpression }
                    when serviceMethod.Response.Type != null:
                {
                    var (conversionExpression, response, diagnosticsProperty, scopeName) =
                        BuildConvertCallComponents(serviceMethod, scmMethod);

                    return new KeywordExpression("return",
                        Static(typeof(ProtocolOperationHelpers)).Invoke("Convert",
                        [
                            protocolCallExpression,
                            new FuncExpression([response.Declaration], conversionExpression),
                            diagnosticsProperty,
                            Literal(scopeName),
                        ])).Terminate();
                }
            }

            return expressionStatement;
        }

        /// <summary>
        /// Builds the components for a <see cref="ProtocolOperationHelpers.Convert"/> call.
        /// </summary>
        private static (ValueExpression ConversionExpression, VariableExpression Response, PropertyProvider DiagnosticsProperty, string ScopeName)
            BuildConvertCallComponents(InputServiceMethod serviceMethod, ScmMethodProvider scmMethod)
        {
            var response = new VariableExpression(typeof(Response), "response");
            var responseType = AzureClientGenerator.Instance.TypeFactory.CreateCSharpType(serviceMethod.Response.Type!)!;
            var client = (ClientProvider)scmMethod.EnclosingType;
            var diagnosticsProperty = client.GetClientDiagnosticProperty();
            var scopeName = scmMethod.GetScopeName();

            var responseModel = serviceMethod.Response.Type as InputModelType;
            var lroServiceMethod = scmMethod.ServiceMethod as InputLongRunningServiceMethod;
            var resultSegment = lroServiceMethod?.LongRunningServiceMetadata.ResultPath;

            // The client's options carry the model proxies configured on its client options.
            var modelReaderWriterOptions = client.ModelReaderWriterOptionsField;

            ValueExpression conversionExpression;
            if (!string.IsNullOrEmpty(resultSegment) && responseModel != null)
            {
                conversionExpression = modelReaderWriterOptions != null
                    ? Static(responseType).Invoke(FromLroResponseMethodName, [response, modelReaderWriterOptions])
                    : Static(responseType).Invoke(FromLroResponseMethodName, [response]);
            }
            else if (modelReaderWriterOptions != null && ModelProxyHelpers.HasFromResponseWithOptions(responseType))
            {
                conversionExpression = ModelProxyHelpers.FromResponse(responseType, response, modelReaderWriterOptions);
            }
            else
            {
                conversionExpression = new CastExpression(response, responseType);
            }

            return (conversionExpression, response, diagnosticsProperty, scopeName);
        }

        // Unwraps the protocol result from the conversion the base generator emits for the convenience method's value:
        // `(T)result` or, when the client options carry model proxies, `T.FromResponse(result, _modelReaderWriterOptions)`.
        private static bool TryGetConvertedProtocolResult(ValueExpression conversion, [NotNullWhen(true)] out ValueExpression? protocolResult)
        {
            protocolResult = (conversion is ScopedApi scoped ? scoped.Original : conversion) switch
            {
                CastExpression castExpression => castExpression.Inner,
                InvokeMethodExpression { Arguments.Count: 2 } invokeMethodExpression
                    when invokeMethodExpression.MethodName == ModelProxyHelpers.FromResponseMethodName => invokeMethodExpression.Arguments[0],
                _ => null
            };
            return protocolResult != null;
        }

        protected override InvokeMethodExpression? VisitInvokeMethodExpression(InvokeMethodExpression expression, MethodProvider method)
        {
            if (method is ScmMethodProvider scmMethod && scmMethod.IsLroMethod())
            {
                if (scmMethod.Kind == ScmMethodKind.Protocol)
                {
                    return UpdateProcessCall(expression, scmMethod);
                }

                return UpdateProtocolMethodCall(expression, scmMethod);
            }

            return expression;
        }

        private static InvokeMethodExpression UpdateProcessCall(
            InvokeMethodExpression expression,
            ScmMethodProvider scmMethod)
        {
            // Update the process call to call the operation helper method
            if (expression.MethodName?.StartsWith("Process") == true)
            {
                var client = (ClientProvider)scmMethod.EnclosingType;
                var serviceMethod = scmMethod.ServiceMethod as InputLongRunningServiceMethod;
                var finalStateVia = (OperationFinalStateVia) serviceMethod!.LongRunningServiceMetadata.FinalStateVia;
                var finalStateEnumName = Enum.GetName(typeof(OperationFinalStateVia), finalStateVia);

                expression.Update(
                    instanceReference: Static(typeof(ProtocolOperationHelpers)),
                    arguments:
                    [
                        client.GetPipelineProperty(),
                        expression.Arguments[0],
                        client.GetClientDiagnosticProperty(),
                        Literal(scmMethod.GetScopeName()),
                        Static(typeof(OperationFinalStateVia)).Property(finalStateEnumName!),
                        expression.Arguments[1],
                        scmMethod.Signature.Parameters[0]
                    ]);
            }

            return expression;
        }

        private static InvokeMethodExpression UpdateProtocolMethodCall(
            InvokeMethodExpression expression,
            ScmMethodProvider scmMethod)
        {
            if (scmMethod.Signature.Name == expression.MethodName || scmMethod.Signature.Name == expression.MethodSignature?.Name)
            {
                expression.Update(
                    arguments:
                    [
                        scmMethod.Signature.Parameters[0],
                        ..expression.Arguments,
                    ]);
            }

            return expression;
        }
    }
}
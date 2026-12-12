// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Generator.Primitives;
using Azure.Generator.Providers;
using Azure.Generator.Snippets;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Visitors
{
    /// <summary>
    /// Visitor that modifies service methods to group conditional request headers into <see cref="MatchConditions"/>/<see cref="RequestConditions"/> types.
    /// </summary>
    internal class MatchConditionsHeadersVisitor : ScmLibraryVisitor
    {
        private static CSharpType ETagType => new CSharpType(typeof(ETag)).WithNullable(true);
        private const string IfMatch = "If-Match";
        private const string IfNoneMatch = "If-None-Match";
        private const string IfModifiedSince = "If-Modified-Since";
        private const string IfUnmodifiedSince = "If-Unmodified-Since";
        private readonly HashSet<ScmMethodProvider> _visited = [];

        private static readonly HashSet<string> _conditionalHeaders = new(StringComparer.OrdinalIgnoreCase)
        {
            IfMatch,
            IfMatch.ToIdentifierName(),
            IfNoneMatch,
            IfNoneMatch.ToIdentifierName(),
            IfModifiedSince,
            IfModifiedSince.ToIdentifierName(),
            IfUnmodifiedSince,
            IfUnmodifiedSince.ToIdentifierName(),
        };

        private static readonly Dictionary<RequestConditionHeaders, string> _requestConditionsFlagMap = new()
        {
            { RequestConditionHeaders.None, string.Empty },
            { RequestConditionHeaders.IfMatch, IfMatch },
            { RequestConditionHeaders.IfNoneMatch, IfNoneMatch },
            { RequestConditionHeaders.IfModifiedSince, IfModifiedSince },
            { RequestConditionHeaders.IfUnmodifiedSince, IfUnmodifiedSince }
        };

        protected override ScmMethodProvider? VisitCreateRequestMethod(
            InputServiceMethod serviceMethod,
            RestClientProvider enclosingType,
            ScmMethodProvider? createRequestMethodProvider)
        {
            if (createRequestMethodProvider != null && _visited.Add(createRequestMethodProvider))
            {
                UpdateMethod(createRequestMethodProvider);
            }

            return createRequestMethodProvider;
        }

        protected override ScmMethodProviderCollection? Visit(
            InputServiceMethod serviceMethod,
            ClientProvider enclosingType,
            ScmMethodProviderCollection? methodProviderCollection)
        {
            if (methodProviderCollection != null)
            {
                foreach (var method in methodProviderCollection)
                {
                    if (_visited.Add(method))
                    {
                        UpdateMethod(method);
                    }
                }
            }

            return methodProviderCollection;
        }

        protected override ScmMethodProvider? VisitMethod(ScmMethodProvider method)
        {
            if (_visited.Add(method))
            {
                UpdateMethod(method);
            }

            return method;
        }

        /// <summary>
        /// Modifies a method to handle request condition headers.
        /// </summary>
        private void UpdateMethod(ScmMethodProvider method)
        {
            if (method.Kind == ScmMethodKind.CreateRequest)
            {
                UpdateETagHeaders(method);
            }

            if (!TryGetMethodRequestConditionInfo(method, out var headerFlags, out var matchConditionParams))
            {
                return;
            }

            // Update method parameters
            UpdateMethodParameters(method, headerFlags, matchConditionParams);

            // Update method body
            if (method.Kind == ScmMethodKind.CreateRequest)
            {
                UpdateCreateRequestMethodBody(method, headerFlags, matchConditionParams);
            }
            else if (!HasSingleRequestConditionHeader(headerFlags))
            {
                UpdateClientMethodBody(method, headerFlags, matchConditionParams);
            }
        }

        /// <summary>
        /// Updates the statements setting <see cref="ETag"/> header parameters so that they are written using
        /// the ETag header format (e.g. <c>"version"</c>, <c>W/"version"</c>, <c>*</c>) instead of the default string conversion.
        /// </summary>
        private static void UpdateETagHeaders(ScmMethodProvider method)
        {
            var bodyStatements = method.BodyStatements;
            if (bodyStatements == null)
            {
                return;
            }

            // Optional conditional headers are handled separately when they are grouped into the
            // MatchConditions/RequestConditions types, so only required conditional headers are updated here.
            var eTagParameters = method.Signature.Parameters
                .Where(parameter =>
                    parameter.Location == ParameterLocation.Header &&
                    parameter.Type.Equals(typeof(ETag)) &&
                    (!parameter.Type.IsNullable || !_conditionalHeaders.Contains(parameter.WireInfo.SerializedName)))
                .ToDictionary(parameter => parameter.WireInfo.SerializedName, StringComparer.OrdinalIgnoreCase);

            if (eTagParameters.Count == 0)
            {
                return;
            }

            var originalStatements = bodyStatements.ToList();
            var updatedStatements = new List<MethodBodyStatement>(originalStatements.Count);
            foreach (var statement in originalStatements)
            {
                updatedStatements.Add(TryUpdateETagHeader(statement, eTagParameters, out var updatedStatement)
                    ? updatedStatement
                    : statement);
            }

            method.Update(bodyStatements: updatedStatements);
        }

        private static bool TryUpdateETagHeader(
            MethodBodyStatement statement,
            IReadOnlyDictionary<string, ParameterProvider> eTagParameters,
            out MethodBodyStatement updatedStatement)
        {
            updatedStatement = statement;
            switch (statement)
            {
                // Required headers are set without a null check.
                case ExpressionStatement when TryCreateAddETagHeaderStatement(statement, eTagParameters, out var addHeaderStatement):
                    updatedStatement = addHeaderStatement;
                    return true;
                // Optional headers are set within a null check.
                case IfStatement { Body: not null } ifStatement:
                    foreach (var bodyStatement in ifStatement.Body)
                    {
                        if (TryCreateAddETagHeaderStatement(bodyStatement, eTagParameters, out var addOptionalHeaderStatement))
                        {
                            ifStatement.Update(body: addOptionalHeaderStatement);
                            updatedStatement = ifStatement;
                            return true;
                        }
                    }
                    return false;
                default:
                    return false;
            }
        }

        private static bool TryCreateAddETagHeaderStatement(
            MethodBodyStatement statement,
            IReadOnlyDictionary<string, ParameterProvider> eTagParameters,
            [NotNullWhen(true)] out MethodBodyStatement? addHeaderStatement)
        {
            addHeaderStatement = null;
            if (statement is ExpressionStatement
                {
                    Expression: InvokeMethodExpression
                    {
                        InstanceReference: MemberExpression { Inner: VariableExpression variableExpression }
                    } invokeExpression
                } &&
                variableExpression.Type.Equals(variableExpression.ToApi<HttpRequestApi>().Type) &&
                ExtractLiteralHeaderName(invokeExpression) is string headerName &&
                eTagParameters.TryGetValue(headerName, out var parameter))
            {
                // RequestHeaders.Add(string, ETag) formats the value using the ETag header format ("H").
                ValueExpression eTagValue = parameter.Type.IsNullable ? parameter.Property(nameof(Nullable<ETag>.Value)) : parameter;
                addHeaderStatement = variableExpression.As<Request>().AddHeaderValue(headerName, eTagValue);
                return true;
            }

            return false;
        }

        protected override TypeProvider? VisitType(TypeProvider type)
        {
            // reset the collection definition if it exists so any changes are properly reflected
            if (type is CollectionResultDefinition)
            {
                type.Reset();
            }

            return base.VisitType(type);
        }

        private static bool TryGetMethodRequestConditionInfo(
            ScmMethodProvider method,
            out RequestConditionHeaders headerFlags,
            out IReadOnlyList<ParameterProvider> matchConditionParams)
        {
            headerFlags = RequestConditionHeaders.None;
            matchConditionParams = [];

            if (method.ServiceMethod == null || !ContainsOptionalMatchConditionParameters(method.ServiceMethod))
            {
                return false;
            }

            // Parse header flags from the method
            headerFlags = ParseMatchConditionHeaders(method);
            if (headerFlags == RequestConditionHeaders.None)
            {
                return false;
            }

            matchConditionParams = GetMatchConditionParameters(method.Signature.Parameters, headerFlags);
            return matchConditionParams.Count > 0;
        }

        private static void UpdateMethodParameters(
            ScmMethodProvider method,
            RequestConditionHeaders headerFlags,
            IReadOnlyList<ParameterProvider> matchConditionParams)
        {
            switch (headerFlags)
            {
                case RequestConditionHeaders.IfMatch:
                case RequestConditionHeaders.IfNoneMatch:
                    // Handle the case where only a single IfMatch or IfNoneMatch parameter exists
                    // In this case, replace with ETag? type instead of RequestConditions/MatchConditions
                    matchConditionParams[0].Update(type: ETagType);
                    break;

                case RequestConditionHeaders.IfMatch | RequestConditionHeaders.IfNoneMatch:
                    // Handle the case where both IfMatch/IfNoneMatch parameters are present
                    // Group them into a single MatchConditions parameter
                    UpdateMethodWithConditionsParameter(method, matchConditionParams, headerFlags);
                    break;

                default:
                    // Default to RequestConditions type
                    UpdateMethodWithConditionsParameter(method, matchConditionParams, headerFlags);
                    break;
            }
        }

        private static void UpdateMethodWithConditionsParameter(
            ScmMethodProvider method,
            IReadOnlyList<ParameterProvider> matchConditionParams,
            RequestConditionHeaders headerFlags)
        {
            var originalMatchConditionsParameter = matchConditionParams[0];
            var updatedConditionsParameter = GetConditionsParameter(
                originalMatchConditionsParameter,
                headerFlags);

            // Set serialized name to empty string since this is a synthetic parameter
            // The actual headers are added via extension methods with fixed header names
            var customWireInfo = new WireInformation(
                originalMatchConditionsParameter.WireInfo.SerializationFormat,
                string.Empty);
            updatedConditionsParameter.Update(wireInfo: customWireInfo);

            var updatedParams = new List<ParameterProvider>();
            var xmlParameterDocs = new List<XmlDocParamStatement>();
            bool addedConditionsParameter = false;

            foreach (var param in method.Signature.Parameters)
            {
                if (matchConditionParams.Contains(param))
                {
                    if (!addedConditionsParameter)
                    {
                        updatedParams.Add(updatedConditionsParameter);
                        xmlParameterDocs.Add(new XmlDocParamStatement(updatedConditionsParameter));
                        addedConditionsParameter = true;
                    }
                    // Skip the grouped conditional header parameters
                }
                else
                {
                    updatedParams.Add(param);
                    xmlParameterDocs.Add(new XmlDocParamStatement(param));
                }
            }

            // Update the method signature & xml docs with the new parameters
            if (method.Kind != ScmMethodKind.CreateRequest)
            {
                method.XmlDocs.Update(parameters: xmlParameterDocs);
            }

            method.Signature.Update(parameters: updatedParams);
        }

        private static RequestConditionHeaders ParseMatchConditionHeaders(ScmMethodProvider method)
        {
            var flags = RequestConditionHeaders.None;

            var allParameters = method.Kind == ScmMethodKind.Protocol || method.Kind == ScmMethodKind.CreateRequest
                ? method.ServiceMethod!.Operation.Parameters
                : method.ServiceMethod!.Parameters;

            foreach (var parameter in allParameters)
            {
                // skip optional or non-header parameters
                if (parameter.IsRequired ||
                    ((parameter is InputMethodParameter inputParameter && inputParameter.Location != InputRequestLocation.Header) ||
                     (parameter is not InputMethodParameter && parameter is not InputHeaderParameter)))
                {
                    continue;
                }

                flags |= GetRequestConditionHeader(parameter.SerializedName);
            }

            return flags;
        }

        private static RequestConditionHeaders GetRequestConditionHeader(string headerName)
        {
            // Map header names to flags using string comparison
            if (string.Equals(headerName, IfMatch, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(headerName, IfMatch.ToIdentifierName(), StringComparison.OrdinalIgnoreCase))
            {
                return RequestConditionHeaders.IfMatch;
            }
            if (string.Equals(headerName, IfNoneMatch, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(headerName, IfNoneMatch.ToIdentifierName(), StringComparison.OrdinalIgnoreCase))
            {
                return RequestConditionHeaders.IfNoneMatch;
            }
            if (string.Equals(headerName, IfModifiedSince, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(headerName, IfModifiedSince.ToIdentifierName(), StringComparison.OrdinalIgnoreCase))
            {
                return RequestConditionHeaders.IfModifiedSince;
            }
            if (string.Equals(headerName, IfUnmodifiedSince, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(headerName, IfUnmodifiedSince.ToIdentifierName(), StringComparison.OrdinalIgnoreCase))
            {
                return RequestConditionHeaders.IfUnmodifiedSince;
            }

            return RequestConditionHeaders.None;
        }

        private static string? ParseRequestConditionsSerializationFormat(IReadOnlyList<ParameterProvider> matchConditionParams)
        {
            foreach (var parameter in matchConditionParams)
            {
                var wireName = parameter.WireInfo.SerializedName;
                if (string.Equals(wireName, IfModifiedSince, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(wireName, IfUnmodifiedSince, StringComparison.OrdinalIgnoreCase))
                {
                    return parameter.WireInfo.SerializationFormat.ToFormatSpecifier();
                }
            }

            return null;
        }

        private static bool HasSingleRequestConditionHeader(RequestConditionHeaders headers) =>
            headers is RequestConditionHeaders.IfMatch or RequestConditionHeaders.IfNoneMatch;

        private static bool HasMultipleRequestConditionHeaders(RequestConditionHeaders headers) =>
            headers.HasFlag(RequestConditionHeaders.IfMatch) && headers.HasFlag(RequestConditionHeaders.IfNoneMatch);

        private static bool HasModificationTimeHeaders(RequestConditionHeaders headers) =>
            headers.HasFlag(RequestConditionHeaders.IfModifiedSince) || headers.HasFlag(RequestConditionHeaders.IfUnmodifiedSince);

        private static ParameterProvider GetConditionsParameter(ParameterProvider originalMatchConditionsParameter, RequestConditionHeaders headerFlags)
        {
            bool isRequired = originalMatchConditionsParameter.DefaultValue == null;
            bool useRequestConditions = HasModificationTimeHeaders(headerFlags);

            return (useRequestConditions, isRequired) switch
            {
                (true, true) => KnownAzureParameters.RequestConditionsParameter,
                (true, false) => KnownAzureParameters.OptionalRequestConditionsParameter,
                (false, true) => KnownAzureParameters.MatchConditionsParameter,
                (false, false) => KnownAzureParameters.OptionalMatchConditionsParameter
            };
        }

        private static void UpdateClientMethodBody(
            ScmMethodProvider method,
            RequestConditionHeaders headerFlags,
            IReadOnlyList<ParameterProvider> matchConditionParams)
        {
            if (method.BodyStatements == null)
            {
                return;
            }

            var updatedStatements = new List<MethodBodyStatement>();
            var requestConditionsParameter = GetConditionsParameter(matchConditionParams[0], headerFlags);

            if (method.Kind == ScmMethodKind.Protocol && HasModificationTimeHeaders(headerFlags))
            {
                // Add validation statements for unsupported headers
                var unsupportedHeaders = new[]
                {
                    (RequestConditionHeaders.IfMatch, nameof(RequestConditions.IfMatch)),
                    (RequestConditionHeaders.IfNoneMatch, nameof(RequestConditions.IfNoneMatch)),
                    (RequestConditionHeaders.IfModifiedSince, nameof(RequestConditions.IfModifiedSince)),
                    (RequestConditionHeaders.IfUnmodifiedSince, nameof(RequestConditions.IfUnmodifiedSince))
                };

                foreach (var (flag, propertyName) in unsupportedHeaders)
                {
                    if (!headerFlags.HasFlag(flag))
                    {
                        var validationStatement = new IfStatement(
                            Snippet.NullConditional(requestConditionsParameter).Property(propertyName).NotEqual(Null))
                        {
                            Throw(New.Instance(new CSharpType(typeof(ArgumentException)),
                                Literal($"Service does not support the {_requestConditionsFlagMap[flag]} header for this operation.")))
                        };
                        updatedStatements.Add(validationStatement);
                    }
                }

                if (updatedStatements.Count > 0)
                {
                    updatedStatements.Add(MethodBodyStatement.EmptyLine);
                }
            }

            var matchConditionExpressions = new HashSet<VariableExpression>(matchConditionParams.Select(p => (VariableExpression)p));
            foreach (var statement in method.BodyStatements)
            {
                var updatedStatement = UpdateMethodInvocationStatement(
                    method.Kind == ScmMethodKind.Protocol,
                    statement,
                    requestConditionsParameter,
                    matchConditionExpressions);
                updatedStatements.Add(updatedStatement);
            }

            method.Update(bodyStatements: updatedStatements);
        }

        private static MethodBodyStatement UpdateMethodInvocationStatement(
            bool isProtocolMethod,
            MethodBodyStatement statement,
            ParameterProvider replacementParameter,
            IReadOnlySet<VariableExpression> matchConditionExpressions)
        {
            switch (statement)
            {
                case TryCatchFinallyStatement tryCatch when isProtocolMethod:
                    foreach (var tryBodyStatement in tryCatch.Try.Body)
                    {
                        if (tryBodyStatement is ExpressionStatement { Expression: AssignmentExpression { Value: InvokeMethodExpression invoke } } expr &&
                            IsCreateRequestMethodInvocation(invoke))
                        {
                            UpdateInvokeMethodArguments(invoke, replacementParameter, matchConditionExpressions);
                            expr.Update(expression: new AssignmentExpression(((AssignmentExpression)expr.Expression).Variable, invoke));
                        }
                        else if (tryBodyStatement is ExpressionStatement { Expression: KeywordExpression { Expression: NewInstanceExpression newInstanceExpression } keyword } expr1)
                        {
                            var updatedNewInstanceExpression1 = GetNewInstanceExpression(newInstanceExpression, replacementParameter, matchConditionExpressions);
                            keyword.Update(keyword.Keyword, updatedNewInstanceExpression1);
                            expr1.Update(expression: keyword);
                        }
                    }
                    break;

                case ExpressionStatement { Expression: KeywordExpression { Expression: InvokeMethodExpression invoke } keyword } expr:
                    UpdateInvokeMethodArguments(invoke, replacementParameter, matchConditionExpressions);
                    keyword.Update(keyword.Keyword, invoke);
                    expr.Update(expression: keyword);
                    break;
                case ExpressionStatement { Expression: AssignmentExpression { Value: ClientResponseApi { Original: InvokeMethodExpression invoke } } }:
                    UpdateInvokeMethodArguments(invoke, replacementParameter, matchConditionExpressions);
                    break;
                case ExpressionStatement { Expression: AssignmentExpression { Value: InvokeMethodExpression invoke } }:
                    UpdateInvokeMethodArguments(invoke, replacementParameter, matchConditionExpressions);
                    break;
                case ExpressionStatement { Expression: KeywordExpression { Expression: NewInstanceExpression newInstanceExpression } keyword } expr:
                    var updatedNewInstanceExpression = GetNewInstanceExpression(newInstanceExpression, replacementParameter, matchConditionExpressions);
                    keyword.Update(keyword.Keyword, updatedNewInstanceExpression);
                    expr.Update(expression: keyword);
                    break;
            }

            return statement;

            static void UpdateInvokeMethodArguments(
                InvokeMethodExpression invokeExpression,
                ParameterProvider replacementParameter,
                IReadOnlySet<VariableExpression> matchConditionExpressions)
            {
                var updatedArguments = ReplaceConditionalHeaderArguments(invokeExpression.Arguments, replacementParameter, matchConditionExpressions);
                invokeExpression.Update(arguments: updatedArguments);
            }

            static NewInstanceExpression GetNewInstanceExpression(
                NewInstanceExpression newInstanceExpression,
                ParameterProvider replacementParameter,
                IReadOnlySet<VariableExpression> matchConditionExpressions)
            {
                var updatedArguments = ReplaceConditionalHeaderArguments(newInstanceExpression.Parameters, replacementParameter, matchConditionExpressions);
                return new NewInstanceExpression(newInstanceExpression.Type, updatedArguments, newInstanceExpression.InitExpression);
            }

            static List<ValueExpression> ReplaceConditionalHeaderArguments(
                IReadOnlyList<ValueExpression> arguments,
                ParameterProvider replacementParameter,
                IReadOnlySet<VariableExpression> matchConditionExpressions)
            {
                var updatedArguments = new List<ValueExpression>();
                bool addedMatchConditions = false;

                foreach (var argument in arguments)
                {
                    if (argument is VariableExpression variable && matchConditionExpressions.Contains(variable))
                    {
                        if (!addedMatchConditions)
                        {
                            updatedArguments.Add(replacementParameter);
                            addedMatchConditions = true;
                        }
                    }
                    else
                    {
                        updatedArguments.Add(argument);
                    }
                }

                return updatedArguments;
            }
        }

        private static bool IsCreateRequestMethodInvocation(InvokeMethodExpression invocation)
            => invocation.MethodSignature?.Name is { } methodName &&
                methodName.StartsWith("Create") &&
                methodName.EndsWith("Request");

        private static void UpdateCreateRequestMethodBody(
            ScmMethodProvider method,
            RequestConditionHeaders headerFlags,
            IReadOnlyList<ParameterProvider> matchConditionParams)
        {
            if (method.BodyStatements == null)
            {
                return;
            }

            var updatedStatements = new List<MethodBodyStatement>();
            bool updatedIfStatement = false;
            bool writeOptionalHeadersSeparately = HasModificationTimeHeaders(headerFlags) &&
                method.ServiceMethod != null &&
                method.ServiceMethod.Operation.Parameters.Any(parameter =>
                    parameter.IsRequired && parameter is InputHeaderParameter &&
                    GetRequestConditionHeader(parameter.SerializedName) != RequestConditionHeaders.None);

            foreach (var statement in method.BodyStatements)
            {
                if (!TryUpdateIfStatement(statement, headerFlags, matchConditionParams, writeOptionalHeadersSeparately, out var updatedStatement))
                {
                    updatedStatements.Add(statement);
                }
                else if (!updatedIfStatement || writeOptionalHeadersSeparately)
                {
                    updatedIfStatement = true;
                    updatedStatements.Add(updatedStatement);
                }
            }

            method.Update(bodyStatements: updatedStatements);
        }

        private static bool TryUpdateIfStatement(
            MethodBodyStatement statement,
            RequestConditionHeaders headerFlags,
            IReadOnlyList<ParameterProvider> matchConditionParams,
            bool writeOptionalHeadersSeparately,
            out MethodBodyStatement updatedStatement)
        {
            updatedStatement = statement;
            if (statement is not IfStatement ifStatement || ifStatement.Body == null)
            {
                return false;
            }

            foreach (var bodyStatement in ifStatement.Body)
            {
                if (bodyStatement is ExpressionStatement expressionStatement &&
                    expressionStatement.Expression is InvokeMethodExpression invokeExpression &&
                    invokeExpression.InstanceReference is MemberExpression { Inner: VariableExpression variableExpression } &&
                    variableExpression.Type.Equals(variableExpression.ToApi<HttpRequestApi>().Type))
                {
                    var headerName = ExtractHeaderName(invokeExpression);
                    if (headerName != null)
                    {
                        switch (headerFlags)
                        {
                            case var flags when HasSingleRequestConditionHeader(flags):
                                if (matchConditionParams.Count == 0)
                                {
                                    return false;
                                }
                                ifStatement.Update(body: variableExpression.As<Request>().AddHeaderValue(headerName, matchConditionParams[0].Property("Value")));
                                break;
                            case var flags when HasModificationTimeHeaders(flags):
                                if (writeOptionalHeadersSeparately)
                                {
                                    var flag = GetRequestConditionHeader(headerName);
                                    if (!flags.HasFlag(flag))
                                    {
                                        return false;
                                    }

                                    string? propertyName = flag switch
                                    {
                                        RequestConditionHeaders.IfMatch => nameof(RequestConditions.IfMatch),
                                        RequestConditionHeaders.IfNoneMatch => nameof(RequestConditions.IfNoneMatch),
                                        RequestConditionHeaders.IfModifiedSince => nameof(RequestConditions.IfModifiedSince),
                                        RequestConditionHeaders.IfUnmodifiedSince => nameof(RequestConditions.IfUnmodifiedSince),
                                        _ => null
                                    };
                                    if (propertyName == null)
                                    {
                                        AzureClientGenerator.Instance.Emitter.ReportDiagnostic(
                                            "MCH001",
                                            $"Unsupported conditional header '{headerName}'. Skipping conditional header rewrite.");
                                        return false;
                                    }
                                    var conditions = KnownAzureParameters.RequestConditionsParameter;
                                    var property = conditions.Property(propertyName);
                                    string? format = flag is RequestConditionHeaders.IfModifiedSince or RequestConditionHeaders.IfUnmodifiedSince
                                        ? matchConditionParams.FirstOrDefault(p => GetRequestConditionHeader(p.WireInfo.SerializedName) == flag)?.WireInfo.SerializationFormat.ToFormatSpecifier() ?? "R"
                                        : null;
                                    ifStatement.Update(
                                        condition: Snippet.NullConditional(conditions).Property(propertyName).NotEqual(Null),
                                        body: variableExpression.As<Request>().AddHeaderValue(headerName, property.Property(nameof(Nullable<ETag>.Value)), format));
                                    break;
                                }
                                string? serializationFormat = ParseRequestConditionsSerializationFormat(matchConditionParams);
                                ifStatement.Update(
                                    condition: KnownAzureParameters.RequestConditionsParameter.NotEqual(Null),
                                    body: variableExpression.As<Request>().AddHeader(KnownAzureParameters.RequestConditionsParameter, serializationFormat));
                                break;
                            case var flags when HasMultipleRequestConditionHeaders(flags):
                                ifStatement.Update(
                                    condition: KnownAzureParameters.MatchConditionsParameter.NotEqual(Null),
                                    body: variableExpression.As<Request>().AddHeader(KnownAzureParameters.MatchConditionsParameter));
                                break;
                            default:
                                return false;
                        }

                        updatedStatement = ifStatement;
                        return true;
                    }
                }
            }

            return false;
        }

        private static List<ParameterProvider> GetMatchConditionParameters(
            IReadOnlyList<ParameterProvider> parameters,
            RequestConditionHeaders headerFlags)
        {
            var matchConditionParams = new List<ParameterProvider>();

            foreach (var parameter in parameters)
            {
                // Only include the optional conditional headers represented in the header flags.
                // Required conditional headers are kept as separate parameters.
                if (parameter.Location == ParameterLocation.Header &&
                    GetRequestConditionHeader(parameter.WireInfo.SerializedName) is var headerFlag &&
                    headerFlag != RequestConditionHeaders.None &&
                    headerFlags.HasFlag(headerFlag))
                {
                    matchConditionParams.Add(parameter);
                }
            }

            return matchConditionParams;
        }

        private static string? ExtractHeaderName(InvokeMethodExpression invokeExpression)
        {
            var headerName = ExtractLiteralHeaderName(invokeExpression);
            if (headerName != null && _conditionalHeaders.Contains(headerName))
            {
                return headerName;
            }

            return null;
        }

        private static string? ExtractLiteralHeaderName(InvokeMethodExpression invokeExpression)
        {
            return invokeExpression.Arguments.FirstOrDefault() is ScopedApi<string>
            {
                Original: LiteralExpression { Literal: string headerName }
            }
                ? headerName
                : null;
        }

        private static bool ContainsOptionalMatchConditionParameters(InputServiceMethod inputServiceMethod)
        {
            return inputServiceMethod.Parameters.Concat(inputServiceMethod.Operation.Parameters)
                .Any(parameter => !parameter.IsRequired &&
                    ((parameter is InputMethodParameter inputMethodParameter && inputMethodParameter.Location == InputRequestLocation.Header) ||
                     parameter is InputHeaderParameter) &&
                    _conditionalHeaders.Contains(parameter.SerializedName));
        }

        [Flags]
        private enum RequestConditionHeaders
        {
            None = 0,
            IfMatch = 1,
            IfNoneMatch = 2,
            IfModifiedSince = 4,
            IfUnmodifiedSince = 8
        }
    }
}
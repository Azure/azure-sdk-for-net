// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Snippets;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Snippets
{
    internal static class ProtocolOperationHelpersSnippets
    {
        /// <summary>
        /// Rewrites a <c>ProtocolOperationHelpers.ProcessMessage</c> call into <c>ProcessMessageWithMonitor</c>, which wraps the
        /// started operation with <paramref name="createOperation"/> and supplies the latest status-monitor response.
        /// </summary>
        public static InvokeMethodExpression ProcessMessageWithMonitor(
            InvokeMethodExpression processMessage, CSharpType? resultType, CSharpType operationType, ValueExpression createOperation)
        {
            var response = new VariableExpression(typeof(Response), "response");
            var resultSelector = new FuncExpression([response.Declaration], resultType is null
                ? New.Instance(typeof(VoidValue))
                : response.Property(nameof(Response.Content)));
            return Static(typeof(ProtocolOperationHelpers)).Invoke(
                processMessage.CallAsAsync
                    ? nameof(ProtocolOperationHelpers.ProcessMessageWithMonitorAsync)
                    : nameof(ProtocolOperationHelpers.ProcessMessageWithMonitor),
                [.. processMessage.Arguments, resultSelector, createOperation],
                [resultType ?? typeof(VoidValue), operationType],
                processMessage.CallAsAsync);
        }

        public static ValueExpression GetOperationId(
            ValueExpression operation, ValueExpression monitorResponse, ValueExpression propertySegments,
            ValueExpression pollingLinkHeader, ValueExpression pollingRoute, ValueExpression pathParameter)
            => Static(typeof(ProtocolOperationHelpers)).Invoke(nameof(ProtocolOperationHelpers.GetOperationId),
                [operation, monitorResponse, propertySegments, pollingLinkHeader, pollingRoute, pathParameter]);
    }
}

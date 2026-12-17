// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable enable

using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.Pipeline;

namespace Azure.Core
{
    internal static class ProtocolOperationHelpers
    {
        /// <summary>
        /// Starts a long-running operation and wraps it with <paramref name="createOperation"/>, which receives a
        /// function returning the latest successful status-monitor response, or null before the first poll.
        /// </summary>
        public static async ValueTask<TOperation> ProcessMessageWithMonitorAsync<T, TOperation>(
            HttpPipeline pipeline, HttpMessage message, ClientDiagnostics clientDiagnostics,
            string scopeName, OperationFinalStateVia finalStateVia, RequestContext? requestContext,
            WaitUntil waitUntil, Func<Response, T> resultSelector,
            Func<Operation<T>, Func<Response?>, TOperation> createOperation)
            where T : notnull
            where TOperation : Operation
        {
            var response = await pipeline.ProcessMessageAsync(message, requestContext).ConfigureAwait(false);
            // The initial response is not a status-monitor response, even when its body has the selected property.
            Response? monitorResponse = null;
            var innerOperation = new ProtocolOperation<T>(
                clientDiagnostics, pipeline, message.Request, response, finalStateVia, scopeName,
                resultSelector, received => monitorResponse = received);
            var operation = createOperation(innerOperation, () => monitorResponse);
            if (waitUntil == WaitUntil.Completed)
            {
                await innerOperation.WaitForCompletionAsync(requestContext?.CancellationToken ?? default).ConfigureAwait(false);
            }
            return operation;
        }

        /// <inheritdoc cref="ProcessMessageWithMonitorAsync{T, TOperation}"/>
        public static TOperation ProcessMessageWithMonitor<T, TOperation>(
            HttpPipeline pipeline, HttpMessage message, ClientDiagnostics clientDiagnostics,
            string scopeName, OperationFinalStateVia finalStateVia, RequestContext? requestContext,
            WaitUntil waitUntil, Func<Response, T> resultSelector,
            Func<Operation<T>, Func<Response?>, TOperation> createOperation)
            where T : notnull
            where TOperation : Operation
        {
            var response = pipeline.ProcessMessage(message, requestContext);
            // The initial response is not a status-monitor response, even when its body has the selected property.
            Response? monitorResponse = null;
            var innerOperation = new ProtocolOperation<T>(
                clientDiagnostics, pipeline, message.Request, response, finalStateVia, scopeName,
                resultSelector, received => monitorResponse = received);
            var operation = createOperation(innerOperation, () => monitorResponse);
            if (waitUntil == WaitUntil.Completed)
            {
                innerOperation.WaitForCompletion(requestContext?.CancellationToken ?? default);
            }
            return operation;
        }

        // Monitor responses are immutable once received, so the selected ID is read at most once per response instead of on every Id access.
        private static readonly ConditionalWeakTable<Response, MonitorOperationId> s_monitorOperationIds = new();

        /// <summary>
        /// Gets the operation ID selected with <c>@lroOperationId</c>. A string monitor-body property takes precedence;
        /// otherwise the path parameter is read from the polling URI. When a polling link is selected, both are only read
        /// while the operation polls that link. Returns <c>NOT_SET</c> when neither is available.
        /// </summary>
        /// <param name="operation">The operation whose polling URI is read.</param>
        /// <param name="monitorResponse">The latest status-monitor response, or null before the first poll.</param>
        /// <param name="propertySegments">The wire names leading to the selected monitor-body property, or null.</param>
        /// <param name="pollingLinkHeader">
        /// The response header that supplies the selected polling link (<c>Operation-Location</c>, <c>Azure-AsyncOperation</c> or <c>Location</c>),
        /// or null when no polling link is selected.
        /// </param>
        /// <param name="pollingRoute">
        /// The polling operation's route, in which the selected parameter keeps its RFC 6570 expansion operator,
        /// for example <c>/jobs/{+jobId}/status</c> for a reserved expansion, or null.
        /// </param>
        /// <param name="pathParameter">The serialized name of the selected route parameter, or null.</param>
        public static string GetOperationId(
            Operation operation, Response? monitorResponse, string[]? propertySegments,
            string? pollingLinkHeader, string? pollingRoute, string? pathParameter)
        {
            Uri? pollingUri = pollingLinkHeader is null ? null : GetPollingUri(operation, pollingLinkHeader);
            // The selected link leads to the selected status monitor; another link's monitor body and URI don't carry its ID.
            if (pollingLinkHeader is not null && pollingUri is null)
            {
                return NextLinkOperationImplementation.NotSet;
            }
            if (propertySegments is not null && GetMonitorOperationId(monitorResponse, propertySegments) is { } id)
            {
                return id;
            }
            return pollingUri is not null && pollingRoute is not null && pathParameter is not null &&
                GetPathParameter(pollingUri.AbsolutePath, pollingRoute, pathParameter) is { } value
                ? value
                : NextLinkOperationImplementation.NotSet;
        }

        private static Uri? GetPollingUri(Operation operation, string pollingLinkHeader)
            => (operation as IPollingUriOperation)?.GetPollingUri(pollingLinkHeader);

        /// <summary>
        /// Reads a path parameter from a URI path by aligning the route's '/'-separated segments with the end of the path,
        /// because the client endpoint can contribute leading segments. Only the selected parameter's expansion is known,
        /// so another parameter's placeholder matches any text within its segment. Returns null when the path does not match,
        /// or when a reserved expansion could start at more than one position.
        /// </summary>
        private static string? GetPathParameter(string path, string route, string name)
        {
            int query = route.IndexOf('?');
            if (query >= 0)
            {
                route = route.Substring(0, query);
            }
            // A fragment is never sent to the service, so it cannot carry the operation ID.
            if (!TryFindPlaceholder(route, name, out int start, out int end, out char expansion) || expansion == '#')
            {
                return null;
            }

            // A path expansion ("{/id}") starts a new segment.
            string[] before = (route.Substring(0, start) + (expansion == '/' ? "/" : string.Empty)).Split('/');
            string[] after = route.Substring(end).Split('/');
            string[] segments = path.Split('/');
            string leading = before[before.Length - 1];
            string trailing = after[0];
            // Another placeholder in the value's own segment makes the value's boundary ambiguous.
            if (leading.IndexOf('{') >= 0 || trailing.IndexOf('{') >= 0)
            {
                return null;
            }

            // The value ends in this segment; every route segment before the value needs a path segment.
            int last = segments.Length - after.Length;
            int firstPossible = before.Length - 1;
            if (last < firstPossible)
            {
                return null;
            }
            for (int i = 1; i < after.Length; i++)
            {
                if (!SegmentMatches(after[i], segments[last + i]))
                {
                    return null;
                }
            }

            // A reserved expansion ("{+id}") can span several segments, so it can start at any position where the preceding route
            // segments and the value's literal prefix match. Without the endpoint's path, several such positions are ambiguous.
            // Candidates are checked segment by segment, so only the selected one is joined.
            if (!segments[last].EndsWith(trailing, StringComparison.Ordinal))
            {
                return null;
            }
            // A reserved value can't be empty, so it needs a character between the literals when it ends in its first segment.
            int minimumLength = leading.Length + trailing.Length + (expansion == '+' ? 1 : 0);
            int match = -1;
            for (int first = expansion == '+' ? firstPossible : last; first <= last; first++)
            {
                if (!segments[first].StartsWith(leading, StringComparison.Ordinal) ||
                    (first == last && segments[last].Length < minimumLength) ||
                    !PrecedingSegmentsMatch(before, segments, first))
                {
                    continue;
                }
                if (match >= 0)
                {
                    return null;
                }
                match = first;
            }
            if (match < 0)
            {
                return null;
            }
            string value = string.Join("/", segments, match, last - match + 1);
            return Unexpand(value.Substring(leading.Length, value.Length - leading.Length - trailing.Length), expansion, name);
        }

        private static bool TryFindPlaceholder(string route, string name, out int start, out int end, out char expansion)
        {
            // '\0' is a simple expansion ("{id}"); the others are RFC 6570 operators.
            foreach (char candidate in "\0+./;#")
            {
                string placeholder = candidate == '\0' ? "{" + name + "}" : "{" + candidate + name + "}";
                start = route.IndexOf(placeholder, StringComparison.Ordinal);
                if (start >= 0)
                {
                    end = start + placeholder.Length;
                    expansion = candidate;
                    return true;
                }
            }
            start = end = -1;
            expansion = '\0';
            return false;
        }

        // before[0] is the route root, which the client endpoint can extend, so it matches any leading path segments.
        private static bool PrecedingSegmentsMatch(string[] before, string[] segments, int first)
        {
            int rootIndex = before[0].Length == 0 ? 1 : 0;
            for (int i = before.Length - 2; i >= rootIndex; i--)
            {
                if (!SegmentMatches(before[i], segments[first - (before.Length - 1 - i)]))
                {
                    return false;
                }
            }
            return true;
        }

        // Another parameter's placeholder matches any text within the segment, but the literal text around and between placeholders must match.
        // A placeholder never matches a '/', so another parameter's path expansion ("{/region}") is not supported.
        private static bool SegmentMatches(string routeSegment, string pathSegment)
        {
            int open = routeSegment.IndexOf('{');
            if (open < 0)
            {
                return string.Equals(routeSegment, pathSegment, StringComparison.Ordinal);
            }
            if (pathSegment.Length < open || string.CompareOrdinal(routeSegment, 0, pathSegment, 0, open) != 0)
            {
                return false;
            }

            int position = open;
            while (true)
            {
                int close = routeSegment.IndexOf('}', open);
                if (close < 0)
                {
                    return false;
                }
                int literalStart = close + 1;
                open = routeSegment.IndexOf('{', literalStart);
                if (open < 0)
                {
                    int trailingLength = routeSegment.Length - literalStart;
                    return pathSegment.Length - trailingLength >= position &&
                        string.CompareOrdinal(routeSegment, literalStart, pathSegment, pathSegment.Length - trailingLength, trailingLength) == 0;
                }
                // Matching each literal between placeholders at its first occurrence leaves the most room for the rest.
                if (open > literalStart)
                {
                    int found = pathSegment.IndexOf(routeSegment.Substring(literalStart, open - literalStart), position, StringComparison.Ordinal);
                    if (found < 0)
                    {
                        return false;
                    }
                    position = found + open - literalStart;
                }
            }
        }

        // Removes the expansion operator's prefix: ".value" for a label, ";name" or ";name=value" for a matrix parameter.
        private static string? Unexpand(string value, char expansion, string name)
        {
            switch (expansion)
            {
                case '.':
                    return value.StartsWith(".", StringComparison.Ordinal) ? Uri.UnescapeDataString(value.Substring(1)) : null;
                case ';':
                    string prefix = ";" + name;
                    if (!value.StartsWith(prefix, StringComparison.Ordinal))
                    {
                        return null;
                    }
                    if (value.Length == prefix.Length)
                    {
                        return string.Empty;
                    }
                    // A further ';' would start another matrix parameter.
                    return value[prefix.Length] == '=' && value.IndexOf(';', prefix.Length) < 0
                        ? Uri.UnescapeDataString(value.Substring(prefix.Length + 1))
                        : null;
                default:
                    return value.Length == 0 ? null : Uri.UnescapeDataString(value);
            }
        }

        private static string? GetMonitorOperationId(Response? response, string[] propertySegments)
        {
            if (response is null)
            {
                return null;
            }
            if (!s_monitorOperationIds.TryGetValue(response, out var entry))
            {
                entry = s_monitorOperationIds.GetValue(response,
                    r => new MonitorOperationId(propertySegments, ReadMonitorOperationId(r, propertySegments)));
            }
            // Each generated operation type selects one property, so a monitor response is only read with other segments in error.
            return entry.IsFor(propertySegments) ? entry.Value : ReadMonitorOperationId(response, propertySegments);
        }

        private static string? ReadMonitorOperationId(Response response, string[] propertySegments)
        {
            try
            {
                // The pipeline leaves seekable streams unbuffered, so only a MemoryStream is available through Content.
                if (response.ContentStream is MemoryStream)
                {
                    using var document = JsonDocument.Parse(response.Content);
                    return GetString(document.RootElement, propertySegments);
                }
                if (response.ContentStream is not { CanSeek: true } stream || stream.Length == 0)
                {
                    return null;
                }
                long position = stream.Position;
                try
                {
                    stream.Position = 0;
                    using var document = JsonDocument.Parse(stream);
                    return GetString(document.RootElement, propertySegments);
                }
                finally
                {
                    stream.Position = position;
                }
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static string? GetString(JsonElement element, string[] propertySegments)
        {
            foreach (var segment in propertySegments)
            {
                if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(segment, out element))
                {
                    return null;
                }
            }
            return element.ValueKind == JsonValueKind.String ? element.GetString() : null;
        }

        private sealed class MonitorOperationId
        {
            private readonly string[] _propertySegments;

            public MonitorOperationId(string[] propertySegments, string? value)
            {
                _propertySegments = propertySegments;
                Value = value;
            }

            public string? Value { get; }

            public bool IsFor(string[] propertySegments)
            {
                if (ReferenceEquals(propertySegments, _propertySegments))
                {
                    return true;
                }
                if (propertySegments.Length != _propertySegments.Length)
                {
                    return false;
                }
                for (int i = 0; i < propertySegments.Length; i++)
                {
                    if (!string.Equals(propertySegments[i], _propertySegments[i], StringComparison.Ordinal))
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        public static Operation<TTo> Convert<TFrom, TTo>(Operation<TFrom> operation, Func<Response, TTo> convertFunc, ClientDiagnostics diagnostics, string scopeName)
            where TFrom : notnull
            where TTo : notnull
            => new ConvertOperation<TFrom, TTo>(operation, diagnostics, scopeName, convertFunc);

        public static ValueTask<Operation<VoidValue>> ProcessMessageWithoutResponseValueAsync(HttpPipeline pipeline, HttpMessage message, ClientDiagnostics clientDiagnostics, string scopeName, OperationFinalStateVia finalStateVia, RequestContext? requestContext, WaitUntil waitUntil)
            => ProcessMessageAsync(pipeline, message, clientDiagnostics, scopeName, finalStateVia, requestContext, waitUntil, _ => new VoidValue());

        public static Operation<VoidValue> ProcessMessageWithoutResponseValue(HttpPipeline pipeline, HttpMessage message, ClientDiagnostics clientDiagnostics, string scopeName, OperationFinalStateVia finalStateVia, RequestContext? requestContext, WaitUntil waitUntil)
            => ProcessMessage(pipeline, message, clientDiagnostics, scopeName, finalStateVia, requestContext, waitUntil, _ => new VoidValue());

        public static ValueTask<Operation<BinaryData>> ProcessMessageAsync(HttpPipeline pipeline, HttpMessage message, ClientDiagnostics clientDiagnostics, string scopeName, OperationFinalStateVia finalStateVia, RequestContext? requestContext, WaitUntil waitUntil)
            => ProcessMessageAsync(pipeline, message, clientDiagnostics, scopeName, finalStateVia, requestContext, waitUntil, r => r.Content);

        public static Operation<BinaryData> ProcessMessage(HttpPipeline pipeline, HttpMessage message, ClientDiagnostics clientDiagnostics, string scopeName, OperationFinalStateVia finalStateVia, RequestContext? requestContext, WaitUntil waitUntil)
            => ProcessMessage(pipeline, message, clientDiagnostics, scopeName, finalStateVia, requestContext, waitUntil, r => r.Content);

        public static async ValueTask<Operation<T>> ProcessMessageAsync<T>(HttpPipeline pipeline, HttpMessage message, ClientDiagnostics clientDiagnostics, string scopeName, OperationFinalStateVia finalStateVia, RequestContext? requestContext, WaitUntil waitUntil, Func<Response, T> resultSelector) where T : notnull
        {
            var response = await pipeline.ProcessMessageAsync(message, requestContext).ConfigureAwait(false);
            var operation = new ProtocolOperation<T>(clientDiagnostics, pipeline, message.Request, response, finalStateVia, scopeName, resultSelector);
            if (waitUntil == WaitUntil.Completed)
            {
                await operation.WaitForCompletionAsync(requestContext?.CancellationToken ?? default).ConfigureAwait(false);
            }
            return operation;
        }

        public static Operation<T> ProcessMessage<T>(HttpPipeline pipeline, HttpMessage message, ClientDiagnostics clientDiagnostics, string scopeName, OperationFinalStateVia finalStateVia, RequestContext? requestContext, WaitUntil waitUntil, Func<Response, T> resultSelector) where T : notnull
        {
            var response = pipeline.ProcessMessage(message, requestContext);
            var operation = new ProtocolOperation<T>(clientDiagnostics, pipeline, message.Request, response, finalStateVia, scopeName, resultSelector);
            if (waitUntil == WaitUntil.Completed)
            {
                operation.WaitForCompletion(requestContext?.CancellationToken ?? default);
            }
            return operation;
        }

        private class ConvertOperation<TFrom, TTo> : Operation<TTo>
            where TFrom : notnull
            where TTo : notnull
        {
            private readonly Operation<TFrom> _operation;
            private readonly ClientDiagnostics _diagnostics;
            private readonly string _waitForCompletionScopeName;
            private readonly string _updateStatusScopeName;
            private readonly Func<Response, TTo> _convertFunc;
            private Response<TTo>? _response;

            public ConvertOperation(Operation<TFrom> operation, ClientDiagnostics diagnostics, string operationName, Func<Response, TTo> convertFunc)
            {
                _operation = operation;
                _diagnostics = diagnostics;
                _waitForCompletionScopeName = $"{operationName}.{nameof(WaitForCompletion)}";
                _updateStatusScopeName = $"{operationName}.{nameof(UpdateStatus)}";
                _convertFunc = convertFunc;
                _response = null;
            }

            public override string Id => _operation.Id;
            public override TTo Value => GetOrCreateValue();
            public override bool HasValue => _operation.HasValue;
            public override bool HasCompleted => _operation.HasCompleted;
            public override RehydrationToken? GetRehydrationToken() => _operation.GetRehydrationToken();
            public override Response GetRawResponse() => _operation.GetRawResponse();

            public override Response UpdateStatus(CancellationToken cancellationToken = default)
            {
                if (HasCompleted)
                {
                    return GetRawResponse();
                }

                using var scope = CreateScope(_updateStatusScopeName);
                try
                {
                    return _operation.UpdateStatus(cancellationToken);
                }
                catch (Exception e)
                {
                    scope.Failed(e);
                    throw;
                }
            }

            public override async ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default)
            {
                if (HasCompleted)
                {
                    return GetRawResponse();
                }

                using var scope = CreateScope(_updateStatusScopeName);
                try
                {
                    return await _operation.UpdateStatusAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (Exception e)
                {
                    scope.Failed(e);
                    throw;
                }
            }

            public override Response<TTo> WaitForCompletion(CancellationToken cancellationToken = default)
            {
                if (_response != null)
                {
                    return _response;
                }

                using var scope = CreateScope(_waitForCompletionScopeName);
                try
                {
                    var result = _operation.WaitForCompletion(cancellationToken);
                    return CreateResponseOfTTo(result);
                }
                catch (Exception e)
                {
                    scope.Failed(e);
                    throw;
                }
            }

            public override Response<TTo> WaitForCompletion(TimeSpan pollingInterval, CancellationToken cancellationToken)
            {
                if (_response != null)
                {
                    return _response;
                }

                using var scope = CreateScope(_waitForCompletionScopeName);
                try
                {
                    var result = _operation.WaitForCompletion(pollingInterval, cancellationToken);
                    return CreateResponseOfTTo(result);
                }
                catch (Exception e)
                {
                    scope.Failed(e);
                    throw;
                }
            }

            public override async ValueTask<Response<TTo>> WaitForCompletionAsync(CancellationToken cancellationToken = default)
            {
                if (_response != null)
                {
                    return _response;
                }

                using var scope = CreateScope(_waitForCompletionScopeName);
                try
                {
                    var result = await _operation.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false);
                    return CreateResponseOfTTo(result);
                }
                catch (Exception e)
                {
                    scope.Failed(e);
                    throw;
                }
            }

            public override async ValueTask<Response<TTo>> WaitForCompletionAsync(TimeSpan pollingInterval, CancellationToken cancellationToken)
            {
                if (_response != null)
                {
                    return _response;
                }

                using var scope = CreateScope(_waitForCompletionScopeName);
                try
                {
                    var result = await _operation.WaitForCompletionAsync(pollingInterval, cancellationToken).ConfigureAwait(false);
                    return CreateResponseOfTTo(result);
                }
                catch (Exception e)
                {
                    scope.Failed(e);
                    throw;
                }
            }

            private TTo GetOrCreateValue()
                => _response != null ? _response.Value : CreateResponseOfTTo(GetRawResponse()).Value;

            private Response<TTo> CreateResponseOfTTo(Response<TFrom> responseTFrom)
                => CreateResponseOfTTo(responseTFrom.GetRawResponse());

            private Response<TTo> CreateResponseOfTTo(Response rawResponse)
            {
                var value = _convertFunc(rawResponse);
                var response = Response.FromValue(value, rawResponse);
                Interlocked.CompareExchange(ref _response, response, null);
                return _response;
            }

            private DiagnosticScope CreateScope(string name)
            {
                var scope = _diagnostics.CreateScope(name);
                scope.Start();
                return scope;
            }
        }
    }

    /// <summary>Exposes the URI a long-running operation polls.</summary>
    internal interface IPollingUriOperation
    {
        /// <summary>Gets the polling URI when it was obtained from the <paramref name="pollingLinkHeader"/> response header, or null otherwise.</summary>
        Uri? GetPollingUri(string pollingLinkHeader);
    }
}

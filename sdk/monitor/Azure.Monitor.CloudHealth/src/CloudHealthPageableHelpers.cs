// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Monitor.CloudHealth
{
    internal static class CloudHealthPageableHelpers
    {
        internal static Response Send(
            HttpPipeline pipeline,
            ClientDiagnostics diagnostics,
            string diagnosticScope,
            HttpMessage message,
            RequestContext context)
        {
            using (message)
            {
                using DiagnosticScope scope = diagnostics.CreateScope(diagnosticScope);
                scope.Start();
                try
                {
                    pipeline.ProcessMessage(message, context);
                    return DetachResponse(message);
                }
                catch (Exception exception)
                {
                    scope.Failed(exception);
                    throw;
                }
            }
        }

        internal static async ValueTask<Response> SendAsync(
            HttpPipeline pipeline,
            ClientDiagnostics diagnostics,
            string diagnosticScope,
            HttpMessage message,
            RequestContext context,
            CancellationToken cancellationToken)
        {
            using (message)
            {
                using DiagnosticScope scope = diagnostics.CreateScope(diagnosticScope);
                scope.Start();
                try
                {
                    await pipeline.SendAsync(message, cancellationToken).ConfigureAwait(false);
                    ErrorOptions errorOptions = context?.ErrorOptions ?? ErrorOptions.Default;
                    if (message.Response.IsError && (errorOptions & ErrorOptions.NoThrow) != ErrorOptions.NoThrow)
                    {
                        throw new RequestFailedException(message.Response);
                    }

                    return DetachResponse(message);
                }
                catch (Exception exception)
                {
                    scope.Failed(exception);
                    throw;
                }
            }
        }

        internal static IEnumerable<Page<BinaryData>> AsRawPages(
            Func<int?, Uri, Response> getNextResponse,
            string continuationToken,
            int? pageSizeHint)
        {
            Uri nextLink = continuationToken == null ? null : new Uri(continuationToken, UriKind.RelativeOrAbsolute);
            do
            {
                Response response = getNextResponse(pageSizeHint, nextLink);
                if (response == null)
                {
                    yield break;
                }

                yield return CreateRawPage(response, out nextLink);
            }
            while (nextLink != null);
        }

        internal static async IAsyncEnumerable<Page<BinaryData>> AsRawPagesAsync(
            Func<int?, Uri, CancellationToken, ValueTask<Response>> getNextResponse,
            string continuationToken,
            int? pageSizeHint,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            Uri nextLink = continuationToken == null ? null : new Uri(continuationToken, UriKind.RelativeOrAbsolute);
            do
            {
                Response response = await getNextResponse(pageSizeHint, nextLink, cancellationToken).ConfigureAwait(false);
                if (response == null)
                {
                    yield break;
                }

                yield return CreateRawPage(response, out nextLink);
            }
            while (nextLink != null);
        }

        private static Response DetachResponse(HttpMessage message)
        {
            Response response = message.Response;
            // The page, rather than the disposed request message, owns the response.
            message.Response = null;
            return response;
        }

        private static Page<BinaryData> CreateRawPage(Response response, out Uri nextLink)
        {
            Page<BinaryData> page = null;
            try
            {
                using JsonDocument document = JsonDocument.Parse(response.Content);
                JsonElement root = document.RootElement;
                var values = new List<BinaryData>();
                foreach (JsonElement value in root.GetProperty("value").EnumerateArray())
                {
                    values.Add(BinaryData.FromString(value.GetRawText()));
                }

                string continuationToken = root.TryGetProperty("nextLink", out JsonElement link) && link.ValueKind != JsonValueKind.Null
                    ? link.GetString()
                    : null;
                nextLink = continuationToken == null ? null : new Uri(continuationToken, UriKind.RelativeOrAbsolute);
                page = Page<BinaryData>.FromValues(values, continuationToken, response);
                return page;
            }
            finally
            {
                if (page == null)
                {
                    response.Dispose();
                }
            }
        }
    }
}

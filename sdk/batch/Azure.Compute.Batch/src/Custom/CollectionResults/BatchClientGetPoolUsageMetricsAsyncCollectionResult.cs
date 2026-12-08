// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Compute.Batch
{
    internal partial class BatchClientGetPoolUsageMetricsAsyncCollectionResult : AsyncPageable<BinaryData>
    {
        private readonly BatchClient _client;
        private readonly TimeSpan? _timeout;
        private readonly DateTimeOffset? _requestOn;
        private readonly int? _maxResults;
        private readonly DateTimeOffset? _starttime;
        private readonly DateTimeOffset? _endtime;
        private readonly string _filter;
        private readonly RequestContext _context;
        private readonly string _diagnosticScope;

        /// <summary> Initializes a new instance of BatchClientGetPoolUsageMetricsAsyncCollectionResult, which is used to iterate over the pages of a collection. </summary>
        /// <param name="client"> The BatchClient client used to send requests. </param>
        /// <param name="timeout"> The maximum time that the server can spend processing the request, in seconds. The default is 30 seconds. If the value is larger than 30, the default will be used instead.". </param>
        /// <param name="requestOn">
        /// The time the request was issued. Client libraries typically set this to the
        /// current system clock time; set it explicitly if you are calling the REST API
        /// directly.
        /// </param>
        /// <param name="maxResults">
        /// The maximum number of items to return in the response. A maximum of 1000
        /// applications can be returned.
        /// </param>
        /// <param name="starttime">
        /// The earliest time from which to include metrics. This must be at least two and
        /// a half hours before the current time. If not specified this defaults to the
        /// start time of the last aggregation interval currently available.
        /// </param>
        /// <param name="endtime">
        /// The latest time from which to include metrics. This must be at least two hours
        /// before the current time. If not specified this defaults to the end time of the
        /// last aggregation interval currently available.
        /// </param>
        /// <param name="filter">
        /// An OData $filter clause. For more information on constructing this filter, see
        /// https://learn.microsoft.com/rest/api/batchservice/odata-filters-in-batch#list-account-usage-metrics.
        /// </param>
        /// <param name="context"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
        /// <param name="diagnosticScope"> The diagnostic scope name. </param>
        public BatchClientGetPoolUsageMetricsAsyncCollectionResult(BatchClient client, TimeSpan? timeout, DateTimeOffset? requestOn, int? maxResults, DateTimeOffset? starttime, DateTimeOffset? endtime, string filter, RequestContext context, string diagnosticScope) : base(context?.CancellationToken ?? default)
        {
            _client = client;
            _timeout = timeout;
            _requestOn = requestOn;
            _maxResults = maxResults;
            _starttime = starttime;
            _endtime = endtime;
            _filter = filter;
            _context = context;
            _diagnosticScope = diagnosticScope;
        }

        /// <summary> Gets the pages of BatchClientGetPoolUsageMetricsAsyncCollectionResult as an enumerable collection. </summary>
        /// <param name="continuationToken"> A continuation token indicating where to resume paging. </param>
        /// <param name="pageSizeHint"> The number of items per page. </param>
        /// <returns> The pages of BatchClientGetPoolUsageMetricsAsyncCollectionResult as an enumerable collection. </returns>
        public override IAsyncEnumerable<Page<BinaryData>> AsPages(string continuationToken, int? pageSizeHint)
        {
            return AsPagesAsync(continuationToken, pageSizeHint, _context?.CancellationToken ?? default);
        }

        /// <param name="continuationToken"> A continuation token indicating where to resume paging. </param>
        /// <param name="pageSizeHint"> The number of items per page. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        private async IAsyncEnumerable<Page<BinaryData>> AsPagesAsync(string continuationToken, int? pageSizeHint, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            Uri nextPage = continuationToken != null ? new Uri(continuationToken, UriKind.RelativeOrAbsolute) : null;
            while (true)
            {
                Response response = await GetNextResponseAsync(pageSizeHint, nextPage, cancellationToken).ConfigureAwait(false);
                if (response is null)
                {
                    yield break;
                }
                BatchPoolListUsageMetricsResult result = (BatchPoolListUsageMetricsResult)response;
                nextPage = result.OdataNextLink;
                List<BinaryData> items = new List<BinaryData>();
                foreach (var item in result.Value)
                {
                    items.Add(ModelReaderWriter.Write(item, ModelReaderWriterOptions.Json, AzureComputeBatchContext.Default));
                }
                yield return Page<BinaryData>.FromValues(items, nextPage?.IsAbsoluteUri == true ? nextPage.AbsoluteUri : nextPage?.OriginalString, response);
                if (nextPage == null)
                {
                    yield break;
                }
            }
        }

        /// <summary> Get next page. </summary>
        /// <param name="pageSizeHint"> The number of items per page. </param>
        /// <param name="nextLink"> The next link to use for the next page of results. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        private async ValueTask<Response> GetNextResponseAsync(int? pageSizeHint, Uri nextLink, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            HttpMessage message = nextLink != null ? _client.CreateNextGetPoolUsageMetricsRequest(nextLink, _timeout, _requestOn, _maxResults, _starttime, _endtime, _filter, _context) : _client.CreateGetPoolUsageMetricsRequest(_timeout, _requestOn, _maxResults, _starttime, _endtime, _filter, _context);
            using DiagnosticScope scope = _client.ClientDiagnostics.CreateScope(_diagnosticScope);
            scope.Start();
            try
            {
                ErrorOptions errorOptions = _context?.ErrorOptions ?? ErrorOptions.Default;
                await _client.Pipeline.SendAsync(message, cancellationToken).ConfigureAwait(false);

                if (message.Response.IsError && (errorOptions & ErrorOptions.NoThrow) != ErrorOptions.NoThrow)
                {
                    throw new RequestFailedException(message.Response);
                }

                return message.Response;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }
    }
}

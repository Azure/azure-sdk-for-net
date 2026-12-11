// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Compute.Batch
{
    public partial class BatchClient
    {
        private void EnsureUsageMetricsSupported()
        {
            if (_apiVersion != "2025-06-01")
            {
                throw new NotSupportedException("Pool usage metrics require BatchClientOptions.ServiceVersion.V2025_06_01.");
            }
        }

        /// <summary>
        /// [Protocol Method] If you do not specify a $filter clause including a poolId, the response
        /// includes all Pools that existed in the Account in the time range of the
        /// returned aggregation intervals. If you do not specify a $filter clause
        /// including a startTime or endTime these filters default to the start and end
        /// times of the last aggregation interval currently available; that is, only the
        /// last aggregation interval is returned.
        /// <list type="bullet">
        /// <item>
        /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="timeout"> The maximum time that the server can spend processing the request, in seconds. The default is 30 seconds. If the value is larger than 30, the default will be used instead.". </param>
        /// <param name="requestDate">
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
        /// <exception cref="RequestFailedException"> Service returned a non-success status code. </exception>
        /// <remarks> Requires <see cref="BatchClientOptions.ServiceVersion.V2025_06_01"/>. </remarks>
        /// <exception cref="NotSupportedException"> The client uses a service version other than <see cref="BatchClientOptions.ServiceVersion.V2025_06_01"/>, including the default service version. </exception>
        /// <returns> The response returned from the service. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Pageable<BinaryData> GetPoolUsageMetrics(TimeSpan? timeout, DateTimeOffset? requestDate, int? maxResults, DateTimeOffset? starttime, DateTimeOffset? endtime, string filter, RequestContext context)
        {
            EnsureUsageMetricsSupported();
            return new BatchClientGetPoolUsageMetricsCollectionResult(
                this,
                timeout,
                requestDate,
                maxResults,
                starttime,
                endtime,
                filter,
                context,
                "BatchClient.GetPoolUsageMetrics");
        }

        /// <summary>
        /// [Protocol Method] If you do not specify a $filter clause including a poolId, the response
        /// includes all Pools that existed in the Account in the time range of the
        /// returned aggregation intervals. If you do not specify a $filter clause
        /// including a startTime or endTime these filters default to the start and end
        /// times of the last aggregation interval currently available; that is, only the
        /// last aggregation interval is returned.
        /// <list type="bullet">
        /// <item>
        /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="timeout"> The maximum time that the server can spend processing the request, in seconds. The default is 30 seconds. If the value is larger than 30, the default will be used instead.". </param>
        /// <param name="requestDate">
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
        /// <exception cref="RequestFailedException"> Service returned a non-success status code. </exception>
        /// <remarks> Requires <see cref="BatchClientOptions.ServiceVersion.V2025_06_01"/>. </remarks>
        /// <exception cref="NotSupportedException"> The client uses a service version other than <see cref="BatchClientOptions.ServiceVersion.V2025_06_01"/>, including the default service version. </exception>
        /// <returns> The response returned from the service. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual AsyncPageable<BinaryData> GetPoolUsageMetricsAsync(TimeSpan? timeout, DateTimeOffset? requestDate, int? maxResults, DateTimeOffset? starttime, DateTimeOffset? endtime, string filter, RequestContext context)
        {
            EnsureUsageMetricsSupported();
            return new BatchClientGetPoolUsageMetricsAsyncCollectionResult(
                this,
                timeout,
                requestDate,
                maxResults,
                starttime,
                endtime,
                filter,
                context,
                "BatchClient.GetPoolUsageMetrics");
        }

        /// <summary>
        /// If you do not specify a $filter clause including a poolId, the response
        /// includes all Pools that existed in the Account in the time range of the
        /// returned aggregation intervals. If you do not specify a $filter clause
        /// including a startTime or endTime these filters default to the start and end
        /// times of the last aggregation interval currently available; that is, only the
        /// last aggregation interval is returned.
        /// </summary>
        /// <param name="timeout"> The maximum time that the server can spend processing the request, in seconds. The default is 30 seconds. If the value is larger than 30, the default will be used instead.". </param>
        /// <param name="requestDate">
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
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        /// <exception cref="RequestFailedException"> Service returned a non-success status code. </exception>
        /// <remarks> Requires <see cref="BatchClientOptions.ServiceVersion.V2025_06_01"/>. </remarks>
        /// <exception cref="NotSupportedException"> The client uses a service version other than <see cref="BatchClientOptions.ServiceVersion.V2025_06_01"/>, including the default service version. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Pageable<BatchPoolUsageMetrics> GetPoolUsageMetrics(TimeSpan? timeout = default, DateTimeOffset? requestDate = default, int? maxResults = default, DateTimeOffset? starttime = default, DateTimeOffset? endtime = default, string filter = default, CancellationToken cancellationToken = default)
        {
            EnsureUsageMetricsSupported();
            return new BatchClientGetPoolUsageMetricsCollectionResultOfT(
                this,
                timeout,
                requestDate,
                maxResults,
                starttime,
                endtime,
                filter,
                cancellationToken.ToRequestContext(),
                "BatchClient.GetPoolUsageMetrics");
        }

        /// <summary>
        /// If you do not specify a $filter clause including a poolId, the response
        /// includes all Pools that existed in the Account in the time range of the
        /// returned aggregation intervals. If you do not specify a $filter clause
        /// including a startTime or endTime these filters default to the start and end
        /// times of the last aggregation interval currently available; that is, only the
        /// last aggregation interval is returned.
        /// </summary>
        /// <param name="timeout"> The maximum time that the server can spend processing the request, in seconds. The default is 30 seconds. If the value is larger than 30, the default will be used instead.". </param>
        /// <param name="requestDate">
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
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        /// <exception cref="RequestFailedException"> Service returned a non-success status code. </exception>
        /// <remarks> Requires <see cref="BatchClientOptions.ServiceVersion.V2025_06_01"/>. </remarks>
        /// <exception cref="NotSupportedException"> The client uses a service version other than <see cref="BatchClientOptions.ServiceVersion.V2025_06_01"/>, including the default service version. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual AsyncPageable<BatchPoolUsageMetrics> GetPoolUsageMetricsAsync(TimeSpan? timeout = default, DateTimeOffset? requestDate = default, int? maxResults = default, DateTimeOffset? starttime = default, DateTimeOffset? endtime = default, string filter = default, CancellationToken cancellationToken = default)
        {
            EnsureUsageMetricsSupported();
            return new BatchClientGetPoolUsageMetricsAsyncCollectionResultOfT(
                this,
                timeout,
                requestDate,
                maxResults,
                starttime,
                endtime,
                filter,
                cancellationToken.ToRequestContext(),
                "BatchClient.GetPoolUsageMetrics");
        }

        internal HttpMessage CreateGetPoolUsageMetricsRequest(TimeSpan? timeout, DateTimeOffset? requestOn, int? maxResults, DateTimeOffset? starttime, DateTimeOffset? endtime, string filter, RequestContext context)
        {
            RawRequestUriBuilder uri = new RawRequestUriBuilder();
            uri.Reset(_endpoint);
            uri.AppendPath("/poolusagemetrics", false);
            if (_apiVersion != null)
            {
                uri.AppendQuery("api-version", _apiVersion, true);
            }
            if (timeout != null)
            {
                uri.AppendQuery("timeOut", TypeFormatters.ConvertToString(timeout, SerializationFormat.Duration_Seconds), true);
            }
            if (maxResults != null)
            {
                uri.AppendQuery("maxresults", TypeFormatters.ConvertToString(maxResults), true);
            }
            if (starttime != null)
            {
                uri.AppendQuery("startTime", TypeFormatters.ConvertToString(starttime, SerializationFormat.DateTime_RFC3339), true);
            }
            if (endtime != null)
            {
                uri.AppendQuery("endtime", TypeFormatters.ConvertToString(endtime, SerializationFormat.DateTime_RFC3339), true);
            }
            if (filter != null)
            {
                uri.AppendQuery("$filter", filter, true);
            }
            HttpMessage message = Pipeline.CreateMessage(context, PipelineMessageClassifier200);
            Request request = message.Request;
            request.Uri = uri;
            request.Method = RequestMethod.Get;
            if (requestOn != null)
            {
                request.Headers.SetValue("ocp-date", TypeFormatters.ConvertToString(requestOn, SerializationFormat.DateTime_RFC7231));
            }
            request.Headers.SetValue("Accept", "application/json");
            request.Headers.SetValue("return-client-request-id", "true");
            request.Headers.SetValue("client-request-id", request.ClientRequestId);
            return message;
        }

        internal HttpMessage CreateNextGetPoolUsageMetricsRequest(Uri nextPage, TimeSpan? timeout, DateTimeOffset? requestOn, int? maxResults, DateTimeOffset? starttime, DateTimeOffset? endtime, string filter, RequestContext context)
        {
            RawRequestUriBuilder uri = new RawRequestUriBuilder();
            if (nextPage.IsAbsoluteUri)
            {
                uri.Reset(nextPage);
            }
            else
            {
                uri.Reset(new Uri(_endpoint, nextPage));
            }
            if (_apiVersion != null)
            {
                uri.UpdateQuery("api-version", _apiVersion);
            }
            HttpMessage message = Pipeline.CreateMessage(context, PipelineMessageClassifier200);
            Request request = message.Request;
            request.Uri = uri;
            request.Method = RequestMethod.Get;
            request.Headers.SetValue("Accept", "application/json");
            request.Headers.SetValue("return-client-request-id", "true");
            request.Headers.SetValue("client-request-id", request.ClientRequestId);
            return message;
        }
    }
}

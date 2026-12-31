// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;

namespace Azure.Security.Ledger
{
    // One controlled send, including primary redirects. A new instance is used for every poll.
    internal sealed class LedgerRequest : ResponseClassifier
    {
        internal const string IdHeader = "x-ms-ccf-transaction-id";

        private TimeSpan _retryAfter;
        private TimeSpan? _absoluteRetryAt;

        internal LedgerWrite.Phase Phase { get; set; } = LedgerWrite.Phase.Identity;
        internal string CorrelationId { get; private set; }
        internal string ClientRequestId { get; set; }
        internal bool Dispatched { get; private set; }
        internal Response Response { get; private set; }
        internal bool Accepted { get; private set; }
        internal string TransactionId { get; private set; }
        internal string CachedPrimary { get; set; }
        internal string RedirectedPrimary { get; set; }
        internal TimeSpan Deadline { get; set; }

        internal static bool IsTransientStatus(int status) => status == 408 || status == 429 || status >= 500;

        // An HTTP date is fixed at headers. Numeric delays still apply after the response is read.
        internal TimeSpan GetRetryAt(TimeSpan now) => _absoluteRetryAt ?? now + _retryAfter;

        internal static TimeSpan GetRetryAfter(Response response, out bool isDate)
        {
            isDate = false;
            if (response == null)
            {
                return TimeSpan.Zero;
            }

            // Keep Azure.Core's millisecond precedence, but parse HTTP dates independently of the caller's calendar.
            ResponseHeaders headers = response.Headers;
            if ((headers.TryGetValue("retry-after-ms", out string value) || headers.TryGetValue("x-ms-retry-after-ms", out value)) &&
                int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int milliseconds))
            {
                return TimeSpan.FromMilliseconds(Math.Max(0, milliseconds));
            }
            if (!headers.TryGetValue("Retry-After", out value))
            {
                return TimeSpan.Zero;
            }
            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int seconds))
            {
                return TimeSpan.FromSeconds(Math.Max(0, seconds));
            }
            if (RetryConditionHeaderValue.TryParse(value, out var hint) && hint.Date is DateTimeOffset date)
            {
                isDate = true;
                TimeSpan delay = date - DateTimeOffset.UtcNow;
                return delay > TimeSpan.Zero ? delay : TimeSpan.Zero;
            }
            return TimeSpan.Zero;
        }

        // A repeated field must not turn an ambiguous response into proof of commitment or invalidation.
        internal static JsonDocument ReadJson(Response response) =>
            JsonDocument.Parse(response.Content, new JsonDocumentOptions { AllowDuplicateProperties = false });

        public override bool IsRetriable(HttpMessage message, Exception exception) => false;
        public override bool IsRetriableResponse(HttpMessage message) => false;
        public override bool IsRetriableException(Exception exception) => false;

        internal async ValueTask SendAsync(LedgerConnection ledger, HttpMessage message, bool async, CancellationToken cancellationToken)
        {
            CorrelationId = message.Request.ClientRequestId;
            message.ResponseClassifier = this;
            if (async)
            {
                await ledger.Pipeline.SendAsync(message, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                ledger.Pipeline.Send(message, cancellationToken);
            }
            // The operation or the failure now owns the buffered response.
            message.Response = null;
        }

        internal void Sending(RequestMethod method)
        {
            if (Dispatched)
            {
                throw new InvalidOperationException("A controlled ledger request cannot be replayed by the pipeline.");
            }
            Dispatched = true;
            Phase = method == RequestMethod.Post ? LedgerWrite.Phase.Submit : LedgerWrite.Phase.Poll;
        }

        internal void Received(HttpMessage message, Func<TimeSpan> clock)
        {
            Response = message.Response;
            if (message.Request.Method == RequestMethod.Post)
            {
                bool hasId = Response.Headers.TryGetValue(IdHeader, out string id);
                Accepted = hasId || Response.Status == 303 || Response.Status / 100 == 2;
                if (hasId && LedgerEndpoint.IsTransactionId(id))
                {
                    TransactionId = id;
                }
            }
            _retryAfter = GetRetryAfter(Response, out bool isDate);
            _absoluteRetryAt = isDate ? clock() + _retryAfter : null;
        }

        internal void Redirect()
        {
            Dispatched = false;
            Response = null;
            _retryAfter = TimeSpan.Zero;
            _absoluteRetryAt = null;
            Phase = LedgerWrite.Phase.Authenticate;
        }
    }
}

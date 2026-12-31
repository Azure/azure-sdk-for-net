// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using Azure.Core;

namespace Azure.Security.Ledger
{
    internal sealed class LedgerWrite
    {
        internal enum State
        {
            NotSubmitted,
            Rejected,
            Uncertain,
            Accepted,
            Invalidated
        }

        internal enum Phase
        {
            Select,
            Identity,
            Authenticate,
            Submit,
            Poll
        }

        private readonly Func<LedgerWrite, Exception, RequestFailedException> _failure;
        private readonly Func<Response, string> _readError;
        private readonly List<string> _uncertain = new();

        internal LedgerWrite(LedgerSetOptions options, Func<LedgerWrite, Exception, RequestFailedException> failure,
            Func<Response, string> readError, string collectionId)
        {
            Options = options;
            _failure = failure;
            _readError = readError;
            CollectionId = collectionId;
            UncertainAttempts = _uncertain.AsReadOnly();
        }

        internal LedgerSetOptions Options { get; }
        // Selection precedes Azure.Core's request ID scope. Keep a stable correlation ID
        // across those decisions and all sends, even when the wire ID changes.
        internal string CorrelationId { get; } = Guid.NewGuid().ToString();
        internal string RequestId => Request.ClientRequestId ?? CorrelationId;
        internal LedgerConnection Ledger { get; set; }
        internal string TransactionId { get; set; }
        internal string CollectionId { get; set; }
        internal bool ConflictingIds { get; set; }
        internal Exception SubmissionError { get; private set; }
        internal IReadOnlyList<string> UncertainAttempts { get; }
        internal State Outcome { get; set; }
        internal LedgerRequest Request { get; set; } = new() { Phase = Phase.Select };
        internal Response Response => Request.Response;
        internal Response ServiceResponse { get; private set; }
        internal int Status { get; private set; }
        internal string ErrorCode { get; private set; }
        internal int ConsecutiveNotFound { get; private set; }
        internal string Message => Ledger == null ? "No ledger was available before the deadline." :
            $"Ledger '{Ledger.Name}' {Request.Phase} failed. Write outcome: {Outcome}.";

        internal void RecordResponse(Exception cause, CancellationToken caller)
        {
            // A later deadline can replace the immediate exception, but not the last service failure.
            var failure = cause as RequestFailedException;
            ServiceResponse = Response ?? failure?.GetRawResponse();
            Status = ServiceResponse?.Status ?? failure?.Status ?? 0;
            ErrorCode = failure?.ErrorCode;
            ConsecutiveNotFound = cause == null && Response?.Status == 404 ? ConsecutiveNotFound + 1 : 0;
            if (cause == null && Response != null && Response.Status >= 400 && Response.ContentStream is MemoryStream)
            {
                ErrorCode = _readError(Response);
                // A closed frontend affects future placement, not permission to replay this write.
                if (Status == 404 && ErrorCode == "FrontendNotOpen" && !caller.IsCancellationRequested)
                {
                    Ledger.ForgetPrimary(Request.CachedPrimary);
                    Ledger.MarkUnavailable(Options.Clock());
                    Options.Log?.Routing(Ledger.Name, "Frontend not open", 0, CorrelationId);
                }
            }
        }

        internal static string ReadJsonError(Response response)
        {
            try
            {
                using JsonDocument doc = LedgerRequest.ReadJson(response);
                if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                    doc.RootElement.TryGetProperty("error", out JsonElement error) && error.ValueKind == JsonValueKind.Object &&
                    error.TryGetProperty("code", out JsonElement code) && code.ValueKind == JsonValueKind.String)
                {
                    return code.GetString();
                }
            }
            catch (Exception e) when (e is JsonException || e is InvalidOperationException)
            {
                // Preserve the HTTP failure when an intermediary returned a non-JSON error.
            }
            return null;
        }

        internal Exception Failure(Exception cause, CancellationToken caller)
        {
            if (cause is OperationCanceledException && !caller.IsCancellationRequested)
            {
                cause = new TimeoutException("The ledger request timed out.", cause);
            }
            var failure = _failure(this, cause);
            return caller.IsCancellationRequested ? CreateCancellationException(failure, caller) : failure;
        }

        internal static OperationCanceledException CreateCancellationException(Exception failure, CancellationToken caller) =>
            new OperationCanceledException("Waiting for the ledger was canceled.", failure, caller);

        internal void FinishSubmission(CancellationToken caller)
        {
            if (SubmissionError != null || caller.IsCancellationRequested)
            {
                throw Failure(SubmissionError, caller);
            }
            Ledger.RememberPrimary(Request.RedirectedPrimary);
        }

        internal bool ClassifySubmission(Exception cause, CancellationToken caller)
        {
            Response response = Response;
            bool transient = false;
            bool retry = false;
            Outcome = State.NotSubmitted;
            if (Request.Accepted)
            {
                TransactionId = Request.TransactionId;
                Outcome = State.Accepted;
                SubmissionError = cause;
                transient = LedgerRequest.IsTransientStatus(response.Status) || IsTransportFailure(cause);
            }
            else if (response != null ? LedgerRequest.IsTransientStatus(response.Status)
                                      : Request.Dispatched && !DefinitelyUnsent(cause))
            {
                Outcome = State.Uncertain;
                _uncertain.Add(Ledger.Name);
                transient = true;
                retry = Options.RetryAmbiguousWrites && (response != null || IsTransportFailure(cause));
            }
            else if (response != null)
            {
                Outcome = State.Rejected;
            }
            else if (cause is LedgerConnection.LedgerThrottledException)
            {
                retry = true;
            }
            else if (Request.Phase == Phase.Identity)
            {
                // A shared Identity Service outage must not mark every cold ledger as unhealthy.
                int status = (cause as RequestFailedException)?.Status ?? 0;
                transient = status == 404;
                retry = transient || LedgerRequest.IsTransientStatus(status) || IsTransportFailure(cause);
            }
            else if (Request.Dispatched)
            {
                transient = retry = true;
            }
            if (transient && !caller.IsCancellationRequested)
            {
                Ledger.MarkUnavailable(Options.Clock());
            }
            return retry && !caller.IsCancellationRequested;
        }

        internal static bool IsTransportFailure(Exception error) =>
            error is HttpRequestException || error is SocketException || error is WebException ||
            error is IOException || error is TimeoutException || error is OperationCanceledException ||
            error is RequestFailedException { Status: 0 };

        private static bool DefinitelyUnsent(Exception error)
        {
            if (error is RequestFailedException { Status: 0 })
            {
                error = error.InnerException;
            }
            if (error is HttpRequestException http)
            {
#if NET8_0_OR_GREATER
                if (http.HttpRequestError is HttpRequestError.NameResolutionError or
                    HttpRequestError.ConnectionError or HttpRequestError.SecureConnectionError)
                {
                    return true;
                }
#endif
                error = http.InnerException;
            }
            if (error is WebException web)
            {
                return web.Status == WebExceptionStatus.NameResolutionFailure || web.Status == WebExceptionStatus.ConnectFailure ||
                    web.Status == WebExceptionStatus.TrustFailure || web.Status == WebExceptionStatus.SecureChannelFailure;
            }
            return error is SocketException socket &&
                (socket.SocketErrorCode == SocketError.ConnectionRefused || socket.SocketErrorCode == SocketError.HostNotFound);
        }
    }
}

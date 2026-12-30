// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Security.Ledger
{
    // This half of the operation only has a GET factory for the accepting ledger. It cannot submit.
    internal sealed class LedgerPoller<TResult> where TResult : class
    {
        private static readonly DelayStrategy DefaultDelay = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.FromMilliseconds(100));
        private readonly LedgerWrite _write;
        private readonly Func<HttpMessage> _createPoll;
        private readonly Func<Response, TResult> _readResult;
        private readonly ClientDiagnostics _diagnostics;
        private readonly string _scopeName;
        private volatile TResult _value;
        private volatile ExceptionDispatchInfo _terminalFailure;
        private Response _response;
        private TimeSpan _nextPoll;
        private int _polling;

        internal LedgerPoller(LedgerWrite write, Func<HttpMessage> createPoll, Func<Response, TResult> readResult,
            ClientDiagnostics diagnostics, string scopeName, TResult initialResult = null)
        {
            _write = write;
            _createPoll = createPoll;
            _readResult = readResult;
            _diagnostics = diagnostics;
            _scopeName = scopeName;
            _value = initialResult;
            _response = write.Response;
            _nextPoll = write.Options.Clock() + write.Request.RetryAfter;
            write.Request.Phase = LedgerWrite.Phase.Poll;
        }

        internal bool HasValue => _value != null;
        internal bool HasCompleted => HasValue || _terminalFailure != null;
        internal TResult Value
        {
            get
            {
                _terminalFailure?.Throw();
                return _value ?? throw new InvalidOperationException("The operation has not yet completed.");
            }
        }

        internal Response RawResponse => _response ?? throw new InvalidOperationException("The resumed operation has not been polled yet.");

        internal async ValueTask<Response<TResult>> WaitAsync(bool async, CancellationToken cancellationToken,
            TimeSpan? pollingInterval = null, DelayStrategy strategy = null, LedgerBudget budget = null)
        {
            if (pollingInterval < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(pollingInterval));
            }
            Response response = await RunAsync(async, true, cancellationToken, pollingInterval, strategy, budget).ConfigureAwait(false);
            return Response.FromValue(Value, response);
        }

        internal ValueTask<Response> UpdateAsync(bool async, CancellationToken cancellationToken) =>
            RunAsync(async, false, cancellationToken, null, null, null);

        private async ValueTask<Response> RunAsync(bool async, bool wait, CancellationToken cancellationToken,
            TimeSpan? interval, DelayStrategy strategy, LedgerBudget budget)
        {
            if (Interlocked.CompareExchange(ref _polling, 1, 0) != 0)
            {
                throw new InvalidOperationException("The operation is already being polled.");
            }
            using var scope = _diagnostics.CreateScope(_scopeName + (wait ? ".WaitForCompletion" : ".UpdateStatus"));
            scope.Start();
            using var localBudget = budget == null ? new LedgerBudget(_write.Options, cancellationToken) : null;
            budget ??= localBudget;
            LedgerConnection ledger = _write.Ledger;
            int polls = 0;
            int pending = 0;
            int failures = 0;
            bool unavailable = false;
            try
            {
                if (_terminalFailure != null && cancellationToken.IsCancellationRequested)
                {
                    throw LedgerWrite.CreateCancellationException(_terminalFailure.SourceException, cancellationToken);
                }
                _terminalFailure?.Throw();
                while (!HasValue)
                {
                    TimeSpan now = _write.Options.Clock();
                    TimeSpan retryAt = ledger.RetryAt;
                    TimeSpan nextPoll = retryAt > _nextPoll ? retryAt : _nextPoll;
                    if (nextPoll > now)
                    {
                        await budget.DelayAsync(nextPoll - now, async).ConfigureAwait(false);
                    }
                    using var attempt = budget.StartAttempt(out LedgerRequest request);
                    polls++;
                    _write.Options.Log?.Routing(ledger.Name, "Poll", polls, _write.CorrelationId);
                    Exception cause = null;
                    try
                    {
                        using HttpMessage message = _createPoll();
                        message.Request.ClientRequestId = _write.CorrelationId;
                        await request.SendAsync(ledger, message, async, attempt.Token).ConfigureAwait(false);
                    }
                    catch (LedgerConnection.LedgerThrottledException)
                    {
                        // A concurrent request extended the server delay before this poll was dispatched.
                        continue;
                    }
                    catch (Exception e)
                    {
                        cause = e;
                    }
                    _write.Request = request;
                    _write.RecordResponse(cause, cancellationToken);
                    Response response = request.Response;
                    if (response != null)
                    {
                        _response?.Dispose();
                        _response = response;
                    }
                    int status = _write.Status;
                    bool identity = request.Phase == LedgerWrite.Phase.Identity;
                    // A cached identity failure still carries the original relative Retry-After.
                    TimeSpan received = _write.Options.Clock();
                    _nextPoll = identity ? ledger.NextIdentityLookup : received + request.RetryAfter;
                    TimeSpan retryAfter = _nextPoll - received;
                    bool retry = (identity || request.Dispatched) &&
                        (LedgerRequest.IsTransientStatus(status) || LedgerWrite.IsTransportFailure(cause) && (status == 0 || status / 100 == 2));
                    unavailable = identity ? status == 404 : retry;
                    _write.Options.Log?.Result(ledger.Name, request.Phase.ToString(), unavailable ? "Unavailable" : "Poll", status,
                        (long)(_write.Options.Clock() - now).TotalMilliseconds, _write.RequestId, _write.CorrelationId);
                    if (retry)
                    {
                        pending = 0;
                        failures++;
                        if (!wait || cancellationToken.IsCancellationRequested)
                        {
                            throw _write.Failure(cause, cancellationToken);
                        }
                    }
                    else if (cause != null)
                    {
                        throw _write.Failure(cause, cancellationToken);
                    }
                    else
                    {
                        failures = 0;
                        _value = _readResult(response);
                        if (HasValue || !wait)
                        {
                            _write.Options.Log?.Routing(ledger.Name, HasValue ? "Completed" : "Pending", polls, _write.CorrelationId);
                            return response;
                        }
                        pending++;
                    }

                    TimeSpan delay;
                    try
                    {
                        // Give replicas the same time to catch up as the single-ledger ACL client on a tolerated 404.
                        delay = interval ?? strategy?.GetNextDelay(response, polls) ??
                            (status == 404 ? TimeSpan.FromSeconds(1) : DefaultDelay.GetNextDelay(null, polls));
                    }
                    catch (RequestFailedException e)
                    {
                        throw _write.Failure(e, cancellationToken);
                    }
                    if (retry)
                    {
                        TimeSpan backoff = _write.Options.Backoff.GetNextDelay(null, failures);
                        delay = backoff > delay ? backoff : delay;
                    }
                    delay = delay < retryAfter ? retryAfter : delay;
                    _write.Options.Log?.Delay("Poll", (long)delay.TotalMilliseconds, _write.RequestId, _write.CorrelationId);
                    await budget.DelayAsync(delay, async).ConfigureAwait(false);
                }
                return RawResponse;
            }
            catch (Exception e)
            {
                if (_write.Outcome == LedgerWrite.State.Invalidated && e is RequestFailedException)
                {
                    _terminalFailure ??= ExceptionDispatchInfo.Capture(e);
                }
                if (!cancellationToken.IsCancellationRequested &&
                    (unavailable || pending >= 2 && (e is TimeoutException || budget.Token.IsCancellationRequested)))
                {
                    ledger.MarkUnavailable(_write.Options.Clock());
                    _write.Options.Log?.Routing(ledger.Name, "Completion outage", polls, _write.CorrelationId);
                }
                _write.Options.Log?.Routing(ledger.Name, cancellationToken.IsCancellationRequested ? "Canceled" : _write.Outcome.ToString(), polls, _write.CorrelationId);
                scope.Failed(e.GetType().Name);
                if (e is RequestFailedException || e is OperationCanceledException { InnerException: RequestFailedException })
                {
                    throw;
                }
                throw _write.Failure(e, cancellationToken);
            }
            finally
            {
                Volatile.Write(ref _polling, 0);
            }
        }
    }
}

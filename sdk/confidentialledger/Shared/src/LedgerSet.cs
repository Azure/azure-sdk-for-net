// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Security.Ledger
{
    internal sealed class LedgerSet<TClient> : IDisposable
    {
        private const int MaxLedgers = 10;
        private readonly Dictionary<string, (LedgerConnection Connection, TClient Client)> _members = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<LedgerConnection> _writers = new();
        private readonly Func<LedgerWrite, Exception, RequestFailedException> _failure;
        private readonly Func<Response, string> _readError;
        private int _cursor = -1;
        private bool _disposed;

        internal LedgerSet(IEnumerable<(Uri Endpoint, bool IsWriter)> destinations, LedgerSetOptions snapshot,
            Func<Uri, LedgerSetOptions, LedgerConnection> connect, Func<LedgerConnection, TClient> createClient,
            Func<LedgerWrite, Exception, RequestFailedException> failure, Func<Response, string> readError)
        {
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Create("BROWSER")))
            {
                throw new PlatformNotSupportedException("Ledger sets require a transport that supports certificate pinning.");
            }
            Options = snapshot;
            _failure = failure;
            _readError = readError;
            try
            {
                foreach ((Uri endpoint, bool isWriter) in destinations)
                {
                    string name = LedgerEndpoint.GetName(endpoint);
                    if (_members.Count == MaxLedgers || _members.ContainsKey(name))
                    {
                        throw new ArgumentException("Specify up to ten distinct ledger endpoints.", nameof(destinations));
                    }
                    LedgerConnection connection = connect(endpoint, Options);
                    _members.Add(name, (connection, createClient(connection)));
                    if (isWriter)
                    {
                        _writers.Add(connection);
                    }
                }
                if (_members.Count == 0)
                {
                    throw new ArgumentException("Specify at least one ledger.", nameof(destinations));
                }
            }
            catch
            {
                Dispose();
                throw;
            }
            Diagnostics = new LedgerPipelineOptions(Options.Diagnostics).CreateDiagnostics<TClient>();
        }

        internal LedgerSetOptions Options { get; }
        internal ClientDiagnostics Diagnostics { get; }

        internal (LedgerConnection Connection, TClient Client) Get(string ledgerName, string parameterName = null)
        {
            CheckDisposed();
            parameterName ??= nameof(ledgerName);
            Argument.AssertNotNullOrEmpty(ledgerName, parameterName);
            if (!_members.TryGetValue(ledgerName, out var member))
            {
                throw new ArgumentException("The ledger is not in this client.", parameterName);
            }
            return member;
        }

        internal LedgerWrite Resume(string name, string id, string collectionId = null) =>
            new LedgerWrite(Options, _failure, _readError, collectionId)
            {
                Ledger = Get(name, nameof(id)).Connection,
                TransactionId = id,
                Outcome = LedgerWrite.State.Accepted
            };

        internal async ValueTask<LedgerWrite> SubmitAsync(bool async, string ledgerName, string collectionId,
            Func<TClient, HttpMessage> createRequest, LedgerBudget budget)
        {
            CheckDisposed();
            LedgerConnection named = ledgerName == null ? null : Get(ledgerName).Connection;
            if (named == null && _writers.Count == 0)
            {
                throw new InvalidOperationException("The ledger set has no automatic writers.");
            }
            budget.Caller.ThrowIfCancellationRequested();
            uint start = named != null || Options.Ordered ? 0 : unchecked((uint)Interlocked.Increment(ref _cursor));
            var write = new LedgerWrite(Options, _failure, _readError, collectionId) { Ledger = named };
            int number = 0;
            Exception cause = null;
            var candidates = new List<LedgerConnection>(_writers.Count);
            try
            {
                for (int pass = 0; pass <= Options.MaxAdditionalPasses; pass++)
                {
                    if (pass > 0)
                    {
                        TimeSpan backoff = Options.Backoff.GetNextDelay(null, pass);
                        Options.Log?.Delay("Backoff", (long)backoff.TotalMilliseconds, write.RequestId, write.CorrelationId);
                        await budget.DelayAsync(backoff, async).ConfigureAwait(false);
                    }

                    TimeSpan wait;
                    while ((wait = Select(candidates, named, pass > 0, write.CorrelationId)) > TimeSpan.Zero)
                    {
                        Options.Log?.Delay("Retry-After", (long)wait.TotalMilliseconds, write.RequestId, write.CorrelationId);
                        await budget.DelayAsync(wait, async).ConfigureAwait(false);
                    }
                    int offset = (int)(start % (uint)candidates.Count);
                    for (int i = 0; i < candidates.Count; i++)
                    {
                        LedgerConnection ledger = candidates[(offset + i) % candidates.Count];
                        using var attempt = budget.StartAttempt(out LedgerRequest request);
                        TimeSpan before = Options.Clock();
                        TimeSpan? recoveringFrom = null;
                        if (named == null && !ledger.TryBeginAutomaticWrite(before, i + 1 < candidates.Count, out recoveringFrom))
                        {
                            Options.Log?.Routing(ledger.Name, "Cooling", 0, write.CorrelationId);
                            continue;
                        }

                        bool retry;
                        try
                        {
                            write.Response?.Dispose();
                            write.Ledger = ledger;
                            write.Request = request;
                            number++;
                            Options.Log?.Routing(ledger.Name, named == null ? "Automatic" : "Named", number, write.CorrelationId);
                            cause = null;
                            try
                            {
                                using HttpMessage message = createRequest(_members[ledger.Name].Client);
                                message.Request.ClientRequestId = write.CorrelationId;
                                await request.SendAsync(ledger, message, async, attempt.Token).ConfigureAwait(false);
                            }
                            catch (Exception error)
                            {
                                // Preserve any headers observed before a buffering, authentication or transport failure.
                                cause = error;
                            }
                            retry = write.ClassifySubmission(cause, budget.Caller);
                            write.RecordResponse(cause, budget.Caller);
                        }
                        finally
                        {
                            if (recoveringFrom.HasValue)
                            {
                                ledger.EndRecovery(recoveringFrom.Value, cause == null && request.Response != null && !budget.Caller.IsCancellationRequested);
                            }
                        }
                        Options.Log?.Result(ledger.Name, request.Phase.ToString(), write.Outcome.ToString(), write.Status,
                            (long)(Options.Clock() - before).TotalMilliseconds, write.RequestId, write.CorrelationId);
                        if (request.Accepted && (write.Response.Status / 100 == 2 || write.Response.Status == 303))
                        {
                            // Reconcile the product's acceptance evidence before reporting cancellation or a body failure.
                            return write;
                        }
                        if (!retry)
                        {
                            throw write.Failure(cause, budget.Caller);
                        }
                    }
                }
            }
            catch (Exception e) when (e is TimeoutException || e is OperationCanceledException && e.InnerException == null)
            {
                throw write.Failure(e, budget.Caller);
            }
            throw write.Failure(cause, budget.Caller);
        }

        // Named writes bypass soft cooldowns, not server delays or identity lookup throttles.
        private TimeSpan Select(List<LedgerConnection> candidates, LedgerConnection named, bool retry, string correlationId)
        {
            // Don't spend a retry pass rethrowing a cached bootstrap failure.
            TimeSpan NotBefore(LedgerConnection ledger)
            {
                TimeSpan server = ledger.RetryAt;
                TimeSpan identity = retry ? ledger.NextIdentityLookup : TimeSpan.Zero;
                return server > identity ? server : identity;
            }

            candidates.Clear();
            TimeSpan now = Options.Clock();
            if (named != null)
            {
                candidates.Add(named);
                return NotBefore(named) - now;
            }

            TimeSpan earliest = TimeSpan.MaxValue;
            LedgerConnection oldest = null;
            foreach (LedgerConnection ledger in _writers)
            {
                TimeSpan notBefore = NotBefore(ledger);
                if (notBefore > now)
                {
                    earliest = notBefore < earliest ? notBefore : earliest;
                    Options.Log?.Routing(ledger.Name, "Retry-After", 0, correlationId);
                }
                else if (ledger.IsRecovering || (ledger.LastFailure >= TimeSpan.Zero && now - ledger.LastFailure < Options.FailedLedgerSkipDuration))
                {
                    if (oldest == null || ledger.LastFailure < oldest.LastFailure)
                    {
                        oldest = ledger;
                    }
                    Options.Log?.Routing(ledger.Name, "Cooling", 0, correlationId);
                }
                else
                {
                    candidates.Add(ledger);
                }
            }
            if (candidates.Count == 0 && oldest != null)
            {
                candidates.Add(oldest);
            }
            return candidates.Count == 0 ? earliest - now : TimeSpan.Zero;
        }

        private void CheckDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(typeof(TClient).Name);
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                foreach (var member in _members.Values)
                {
                    member.Connection.Dispose();
                }
            }
        }
    }
}

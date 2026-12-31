// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Security.Ledger
{
    // A connection belongs to exactly one ledger. The native child and the coordinator share its pool.
    internal sealed class LedgerConnection : HttpPipelinePolicy, IDisposable
    {
        private const int MaxRedirects = 5;
        private readonly LedgerSetOptions _settings;
        private readonly LedgerIdentity _identity;
        private readonly HttpPipelinePolicy _nativeRedirects;
        private string _primary;
        private long _lastFailure = -1;
        private int _recovering;
        private long _retryAt;
        private bool _disposed;

        internal string Name { get; }
        internal Uri Endpoint { get; }
        internal DisposableHttpPipeline Pipeline { get; }
        internal LedgerPipelineOptions Options { get; }
        internal TimeSpan LastFailure => TimeSpan.FromTicks(Interlocked.Read(ref _lastFailure));
        internal bool IsRecovering => Volatile.Read(ref _recovering) != 0;
        internal TimeSpan RetryAt => TimeSpan.FromTicks(Interlocked.Read(ref _retryAt));
        internal TimeSpan NextIdentityLookup => _identity?.NextBootstrap ?? TimeSpan.Zero;

        internal LedgerConnection(Uri endpoint, LedgerSetOptions settings, LedgerIdentity identity,
            Func<HttpPipelineTransportOptions, HttpPipelinePolicy> authentication,
            X509Certificate2 certificate = null, HttpPipelinePolicy nativeRedirects = null, LedgerPipelineOptions options = null)
        {
            Name = endpoint.Host.Split('.')[0];
            Endpoint = endpoint;
            Options = options ?? new LedgerPipelineOptions(settings.Diagnostics);
            _settings = settings;
            _identity = identity;
            _nativeRedirects = nativeRedirects;
            var transport = new HttpPipelineTransportOptions
            {
                ServerCertificateCustomValidationCallback = args => identity.Validate(args.Certificate)
            };
            if (certificate != null)
            {
                transport.ClientCertificates.Add(certificate);
            }
            if (settings.TestTransport != null)
            {
                Options.Transport = settings.TestTransport(endpoint);
            }
            Options.AddPolicy(new TransportGuard(this), HttpPipelinePosition.BeforeTransport);
            Pipeline = HttpPipelineBuilder.Build(Options, new HttpPipelinePolicy[] { this },
                authentication == null ? Array.Empty<HttpPipelinePolicy>() : new[] { authentication(transport) },
                transport, new ResponseClassifier());
        }

        internal void MarkUnavailable(TimeSpan now) => Extend(ref _lastFailure, now.Ticks);

        // Reserve only the write actually being attempted, not every candidate in the pass.
        internal bool TryBeginAutomaticWrite(TimeSpan now, bool hasAlternative, out TimeSpan? recoveringFrom)
        {
            recoveringFrom = null;
            if (_settings.FailedLedgerSkipDuration == TimeSpan.Zero || LastFailure < TimeSpan.Zero)
            {
                return true;
            }
            if (Interlocked.CompareExchange(ref _recovering, 1, 0) != 0)
            {
                return !hasAlternative;
            }

            // A previous attempt could have succeeded or restarted the cooldown since selection.
            TimeSpan failure = LastFailure;
            if (failure >= TimeSpan.Zero && now - failure >= _settings.FailedLedgerSkipDuration)
            {
                recoveringFrom = failure;
                return true;
            }
            Volatile.Write(ref _recovering, 0);
            return failure < TimeSpan.Zero || !hasAlternative;
        }

        internal void EndRecovery(TimeSpan failure, bool responded)
        {
            if (responded)
            {
                // Never clear a newer failure, including one recorded by this response.
                Interlocked.CompareExchange(ref _lastFailure, -1, failure.Ticks);
            }
            Volatile.Write(ref _recovering, 0);
        }

        private static void Extend(ref long value, long candidate)
        {
            long previous;
            do
            {
                previous = Interlocked.Read(ref value);
                if (previous >= candidate)
                {
                    return;
                }
            }
            while (Interlocked.CompareExchange(ref value, candidate, previous) != previous);
        }

        internal void RememberPrimary(string host)
        {
            if (host != null)
            {
                Volatile.Write(ref _primary, host);
            }
        }

        // Keep a newer primary learned by a concurrent request.
        internal void ForgetPrimary(string cached) => Interlocked.CompareExchange(ref _primary, null, cached);

        public override void Process(HttpMessage message, ReadOnlyMemory<HttpPipelinePolicy> pipeline) =>
            ProcessAsync(message, pipeline, false).EnsureCompleted();

        public override ValueTask ProcessAsync(HttpMessage message, ReadOnlyMemory<HttpPipelinePolicy> pipeline) =>
            ProcessAsync(message, pipeline, true);

        private async ValueTask ProcessAsync(HttpMessage message, ReadOnlyMemory<HttpPipelinePolicy> pipeline, bool async)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(LedgerConnection));
            }
            LedgerEndpoint.RequireOrigin(Endpoint, message.Request.Uri.ToUri());
            LedgerRequest managed = message.ResponseClassifier as LedgerRequest;
            if (managed != null)
            {
                // Azure.Core may have applied a caller's request ID scope for this send.
                managed.ClientRequestId = message.Request.ClientRequestId;
            }
            bool hop = message.TryGetProperty(typeof(LedgerConnection), out object originalPipeline);
            if (hop)
            {
                // Use the original pipeline suffix, including the child's RequestContext policies.
                // The outer send awaits every hop before Azure.Core returns that array to the pool.
                pipeline = (ReadOnlyMemory<HttpPipelinePolicy>)originalPipeline;
            }
            else
            {
                if (_identity != null)
                {
                    await _identity.EnsureAsync(async, message.CancellationToken).ConfigureAwait(false);
                }
                if (managed != null)
                {
                    managed.Phase = LedgerWrite.Phase.Authenticate;
                }
                else if (_nativeRedirects != null && message.Request.Method == RequestMethod.Post)
                {
                    // Direct MST calls retain the native 303-to-GET flow, never used for a managed write.
                    if (async)
                    {
                        await _nativeRedirects.ProcessAsync(message, pipeline).ConfigureAwait(false);
                    }
                    else
                    {
                        _nativeRedirects.Process(message, pipeline);
                    }
                    return;
                }
            }

            bool write = message.Request.Method != RequestMethod.Get;
            string cached = write && !hop ? Volatile.Read(ref _primary) : null;
            if (!hop && managed != null)
            {
                managed.CachedPrimary = cached;
            }
            if (cached != null)
            {
                message.Request.Uri.Host = cached;
            }
            Uri original = message.Request.Uri.ToUri();
            try
            {
                if (async)
                {
                    await ProcessNextAsync(message, pipeline).ConfigureAwait(false);
                }
                else
                {
                    ProcessNext(message, pipeline);
                }
                // HttpWebRequest can report a clean EOF on a truncated synchronous response.
                if (managed != null && message.BufferResponse && message.Response.Headers.ContentLengthLong is long expected &&
                    (message.Response.ContentStream?.Length ?? 0) < expected)
                {
                    throw new EndOfStreamException("The ledger response ended before its declared content length.");
                }
                if (hop)
                {
                    return;
                }

                string primary = null;
                Uri current = original;
                int count = 0;
                while ((message.Response.Status == 307 || message.Response.Status == 308) && managed?.Accepted != true)
                {
                    if (++count > MaxRedirects)
                    {
                        throw new InvalidDataException("Too many primary redirects.");
                    }
                    Uri target = LedgerEndpoint.ResolveLocation(Endpoint, current, message.Response);
                    if (target.AbsolutePath != original.AbsolutePath || (target.Query.Length != 0 && target.Query != original.Query))
                    {
                        throw new InvalidDataException("A primary redirect changed the requested ledger operation.");
                    }

                    // Authorize a fresh message on the validated authority. Never copy Authorization or
                    // follow a Location's query in place of the original collection, tags or API version.
                    primary = target.Host;
                    string correlationId = managed?.CorrelationId ?? message.Request.ClientRequestId;
                    _settings.Log?.Routing(Name, "Primary redirect", count, correlationId);
                    TimeSpan now = _settings.Clock();
                    TimeSpan retryAt = managed?.GetRetryAt(now) ?? now;
                    if (retryAt > now)
                    {
                        TimeSpan delay = retryAt - now;
                        _settings.Log?.Delay("Primary redirect", (long)delay.TotalMilliseconds, message.Request.ClientRequestId, correlationId);
                        await LedgerBudget.DelayAsync(_settings, delay, managed.Deadline, async, message.CancellationToken).ConfigureAwait(false);
                    }
                    message.Response.Dispose();
                    managed?.Redirect();
                    using HttpMessage next = Pipeline.CreateMessage();
                    next.SetProperty(typeof(LedgerConnection), pipeline);
                    next.ResponseClassifier = message.ResponseClassifier;
                    next.BufferResponse = message.BufferResponse;
                    next.NetworkTimeout = message.NetworkTimeout;
                    next.Request.Method = message.Request.Method;
                    next.Request.ClientRequestId = message.Request.ClientRequestId;
                    next.Request.Uri.Reset(original);
                    next.Request.Uri.Host = primary;
                    current = next.Request.Uri.ToUri();
                    foreach (string header in new[] { "Accept", "Content-Type" })
                    {
                        if (message.Request.Headers.TryGetValue(header, out string value))
                        {
                            next.Request.Headers.SetValue(header, value);
                        }
                    }
                    next.Request.Content = message.Request.Content;
                    try
                    {
                        message.CancellationToken.ThrowIfCancellationRequested();
                        if (async)
                        {
                            await Pipeline.SendAsync(next, message.CancellationToken).ConfigureAwait(false);
                        }
                        else
                        {
                            Pipeline.Send(next, message.CancellationToken);
                        }
                        message.Response = next.Response;
                        next.Response = null;
                    }
                    finally
                    {
                        next.Request.Content = null;
                    }
                }

                if (message.Response.Status >= 500)
                {
                    ForgetPrimary(cached);
                }
                else if (write && primary != null)
                {
                    if (managed != null)
                    {
                        managed.RedirectedPrimary = primary;
                    }
                    else if (message.Response.Status / 100 == 2)
                    {
                        RememberPrimary(primary);
                    }
                }
            }
            catch
            {
                ForgetPrimary(cached);
                throw;
            }
        }

        internal sealed class LedgerThrottledException : Exception
        {
            internal LedgerThrottledException() : base("A concurrent request received a server retry delay.") { }
        }

        private sealed class TransportGuard : HttpPipelineSynchronousPolicy
        {
            private readonly LedgerConnection _connection;

            internal TransportGuard(LedgerConnection connection) => _connection = connection;

            public override void OnSendingRequest(HttpMessage message)
            {
                message.CancellationToken.ThrowIfCancellationRequested();
                LedgerEndpoint.RequireOrigin(_connection.Endpoint, message.Request.Uri.ToUri());
                RedirectPolicy.SetAllowAutoRedirect(message, false);
                if (message.ResponseClassifier is LedgerRequest managed)
                {
                    if (_connection.RetryAt > _connection._settings.Clock())
                    {
                        throw new LedgerThrottledException();
                    }
                    managed.Sending(message.Request.Method);
                }
            }

            public override void OnReceivedResponse(HttpMessage message)
            {
                // Publish acceptance and server delays before buffering can fail or be canceled.
                if (message.ResponseClassifier is LedgerRequest managed)
                {
                    managed.Received(message, _connection._settings.Clock);
                    if (LedgerRequest.IsTransientStatus(message.Response.Status))
                    {
                        TimeSpan now = _connection._settings.Clock();
                        TimeSpan retryAt = managed.GetRetryAt(now);
                        if (retryAt > now)
                        {
                            Extend(ref _connection._retryAt, retryAt.Ticks);
                        }
                    }
                }
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                Pipeline.Dispose();
                _identity?.Dispose();
            }
        }
    }
}

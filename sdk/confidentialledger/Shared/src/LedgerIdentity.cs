// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Security.Ledger
{
    internal sealed class LedgerIdentity : IDisposable
    {
        private readonly string _name;
        private readonly LedgerSetOptions _options;
        private readonly Func<string, bool, CancellationToken, ValueTask<Response>> _lookup;
        private readonly Func<X509Certificate2, X509Certificate2, bool> _validate;
        private readonly TimeSpan? _lifetime;
        // A TLS callback can outlive a canceled send. Leave the gate usable for its release;
        // we never access AvailableWaitHandle, so it owns no native handle.
        private readonly SemaphoreSlim _lookupGate = new(1, 1);
        private readonly object _pinLock = new();
        private bool _disposed;
        private X509Certificate2 _pin;
        private TimeSpan _expires;
        private long _nextRefreshTicks;
        private ExceptionDispatchInfo _lookupFailure;

        private TimeSpan NextRefresh
        {
            get => TimeSpan.FromTicks(Interlocked.Read(ref _nextRefreshTicks));
            set => Interlocked.Exchange(ref _nextRefreshTicks, value.Ticks);
        }

        internal TimeSpan NextBootstrap
        {
            get
            {
                TimeSpan next = NextRefresh;
                return Volatile.Read(ref _pin) == null ? next : TimeSpan.Zero;
            }
        }

        internal LedgerIdentity(string name, LedgerSetOptions options,
            Func<string, bool, CancellationToken, ValueTask<Response>> lookup,
            Func<X509Certificate2, X509Certificate2, bool> validate, TimeSpan? lifetime = null)
        {
            _name = name;
            _options = options;
            _lookup = lookup;
            _validate = validate;
            _lifetime = lifetime;
        }

        internal ValueTask EnsureAsync(bool async, CancellationToken cancellationToken)
        {
            lock (_pinLock)
            {
                // A pooled connection is already authenticated. Validate enforces expiry on each new handshake.
                if (_pin != null)
                {
                    return default;
                }
            }
            return RefreshAsync(null, async, cancellationToken);
        }

        internal bool Validate(X509Certificate2 presented)
        {
            if (presented == null)
            {
                return false;
            }
            X509Certificate2 observed;
            lock (_pinLock)
            {
                observed = _pin;
                if (IsValid(presented))
                {
                    return true;
                }
            }

            // TLS callbacks are synchronous. Bound the independent lookup even if the sender stops waiting.
            using var timeout = new CancellationTokenSource(_options.AttemptTimeout);
            try
            {
                RefreshAsync(observed, false, timeout.Token).EnsureCompleted();
            }
            catch (Exception e) when (e is RequestFailedException || e is OperationCanceledException ||
                                      e is InvalidDataException || e is CryptographicException || e is JsonException)
            {
                _options.Log?.Identity(_name, "Identity refresh failed");
                return false;
            }
            lock (_pinLock)
            {
                return IsValid(presented);
            }
        }

        private bool IsValid(X509Certificate2 presented) =>
            _pin != null && _options.Clock() < _expires && _validate(presented, _pin);

        private async ValueTask RefreshAsync(X509Certificate2 observed, bool async, CancellationToken cancellationToken)
        {
            if (async)
            {
                await _lookupGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            }
            else
            {
                _lookupGate.Wait(cancellationToken);
            }
            bool started = false;
            try
            {
                lock (_pinLock)
                {
                    if (_disposed || (_pin != observed && _pin != null && _options.Clock() < _expires))
                    {
                        return;
                    }
                    if (_options.Clock() < NextRefresh)
                    {
                        _lookupFailure?.Throw();
                        return;
                    }
                }

                started = true;
                // A connection-level lookup can serve multiple requests, including TLS handshakes.
                _options.Log?.Identity(_name, "Resolving identity");
                using Response response = await _lookup(_name, async, cancellationToken).ConfigureAwait(false).EnsureCompleted(async);
                if (response.Status != 200)
                {
                    throw new RequestFailedException(response);
                }
                using JsonDocument document = LedgerRequest.ReadJson(response);
                JsonElement root = document.RootElement;
                if (root.ValueKind != JsonValueKind.Object ||
                    (root.TryGetProperty("ledgerId", out JsonElement id) &&
                     (id.ValueKind != JsonValueKind.String || !string.Equals(id.GetString(), _name, StringComparison.OrdinalIgnoreCase))) ||
                    !root.TryGetProperty("ledgerTlsCertificate", out JsonElement pem) || pem.ValueKind != JsonValueKind.String)
                {
                    throw new InvalidDataException("The Identity Service did not return the requested ledger identity.");
                }

                X509Certificate2 pin = PemReader.LoadCertificate(pem.GetString().AsSpan(), null, PemReader.KeyType.Auto, true);
                lock (_pinLock)
                {
                    if (_disposed)
                    {
                        pin.Dispose();
                        return;
                    }
                    _pin?.Dispose();
                    _pin = pin;
                    _expires = _lifetime.HasValue ? _options.Clock() + _lifetime.Value : TimeSpan.MaxValue;
                    NextRefresh = observed == null ? TimeSpan.Zero : _options.Clock() + TimeSpan.FromSeconds(30);
                    _lookupFailure = null;
                }
            }
            catch (Exception e) when (started && (observed != null || !(e is OperationCanceledException)))
            {
                // A handshake refresh has its own timeout. Never cache a caller's canceled bootstrap.
                _lookupFailure = ExceptionDispatchInfo.Capture(e);
                TimeSpan cooldown = TimeSpan.FromSeconds(observed == null ? 1 : 30);
                TimeSpan retryAfter = LedgerRequest.GetRetryAfter((e as RequestFailedException)?.GetRawResponse(), out _);
                NextRefresh = _options.Clock() + (retryAfter > cooldown ? retryAfter : cooldown);
                throw;
            }
            finally
            {
                _lookupGate.Release();
            }
        }

        public void Dispose()
        {
            lock (_pinLock)
            {
                _disposed = true;
                _pin?.Dispose();
                _pin = null;
            }
        }
    }
}

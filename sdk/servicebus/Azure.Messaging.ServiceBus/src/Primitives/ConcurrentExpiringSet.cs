// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.Messaging.ServiceBus.Primitives
{
    internal sealed class ConcurrentExpiringSet<TKey> : IDisposable
    {
        private readonly ConcurrentDictionary<TKey, DateTimeOffset> _dictionary;

        private readonly ICollection<KeyValuePair<TKey, DateTimeOffset>> _dictionaryAsCollection;

        private readonly CancellationTokenSource _tokenSource = new();

        private volatile TaskCompletionSource<bool> _cleanupTaskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

        private int _disposeSignaled;

        public bool IsDisposed => Volatile.Read(ref _disposeSignaled) != 0;

        private static readonly TimeSpan DefaultDelayBetweenCleanups = TimeSpan.FromSeconds(30);

        private readonly TimeSpan _delayBetweenCleanups;

        internal Action OnBeforeAddInsert { get; set; }

        internal Action OnBeforeCleanupReset { get; set; }

        public ConcurrentExpiringSet() : this(DefaultDelayBetweenCleanups)
        {
        }

        internal ConcurrentExpiringSet(TimeSpan delayBetweenCleanups)
        {
            _delayBetweenCleanups = delayBetweenCleanups;
            _dictionary = new ConcurrentDictionary<TKey, DateTimeOffset>();
            _dictionaryAsCollection = _dictionary;
            _ = CollectExpiredEntriesAsync(_tokenSource.Token);
        }

        public void AddOrUpdate(TKey key, DateTimeOffset expiration)
        {
            ThrowIfDisposed();

            OnBeforeAddInsert?.Invoke();

            _dictionary[key] = expiration;
            if (IsDisposed)
            {
                _dictionary.TryRemove(key, out _);
                ThrowIfDisposed();
            }

            _cleanupTaskCompletionSource.TrySetResult(true);
        }

        public bool Contains(TKey key)
        {
            ThrowIfDisposed();

            return _dictionary.TryGetValue(key, out var expiration) && expiration > DateTimeOffset.UtcNow;
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposeSignaled, 1) != 0)
            {
                return;
            }

            _tokenSource.Cancel();
            _cleanupTaskCompletionSource.TrySetCanceled();
            _dictionary.Clear();
            _tokenSource.Dispose();
        }

        public async Task CollectExpiredEntriesAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await _cleanupTaskCompletionSource.Task.ConfigureAwait(false);
                    await Task.Delay(_delayBetweenCleanups, token).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    return;
                }

                var utcNow = DateTimeOffset.UtcNow;
                foreach (var kvp in _dictionary)
                {
                    if (utcNow > kvp.Value)
                    {
                        _dictionaryAsCollection.Remove(kvp);
                    }
                }

                if (_dictionary.IsEmpty)
                {
                    var newTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    OnBeforeCleanupReset?.Invoke();
                    _cleanupTaskCompletionSource = newTcs;
                    if (!_dictionary.IsEmpty || _disposeSignaled != 0)
                    {
                        newTcs.TrySetResult(true);
                    }
                }
            }
        }

        private void ThrowIfDisposed()
        {
            if (IsDisposed)
            {
                throw new ObjectDisposedException($"ConcurrentExpiringSet has already been closed. Please create a new set instead.");
            }
        }
    }
}

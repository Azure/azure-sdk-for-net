// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.Security.Ledger
{
    internal sealed class LedgerBudget : IDisposable
    {
        private readonly LedgerSetOptions _options;
        private readonly TimeSpan _end;
        private readonly CancellationTokenSource _source;

        internal LedgerBudget(LedgerSetOptions options, CancellationToken cancellationToken)
        {
            _options = options;
            Caller = cancellationToken;
            _end = options.Clock() + options.OperationTimeout;
            _source = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _source.CancelAfter(options.OperationTimeout);
        }

        internal CancellationToken Caller { get; }
        internal CancellationToken Token => _source.Token;

        internal CancellationTokenSource StartAttempt(out LedgerRequest request)
        {
            Token.ThrowIfCancellationRequested();
            TimeSpan now = _options.Clock();
            if (now >= _end)
            {
                throw new TimeoutException("The ledger operation deadline expired.");
            }
            TimeSpan end = now + _options.AttemptTimeout;
            request = new LedgerRequest { Deadline = end < _end ? end : _end };
            var attempt = CancellationTokenSource.CreateLinkedTokenSource(Token);
            attempt.CancelAfter(_options.AttemptTimeout);
            return attempt;
        }

        internal ValueTask DelayAsync(TimeSpan delay, bool async) => DelayAsync(_options, delay, _end, async, Token);

        internal static async ValueTask DelayAsync(LedgerSetOptions options, TimeSpan delay, TimeSpan deadline, bool async, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (delay >= deadline - options.Clock())
            {
                throw new TimeoutException("The required delay exceeds the remaining ledger operation budget.");
            }
            if (delay > TimeSpan.Zero)
            {
                if (options.TestDelay != null)
                {
                    options.TestDelay(delay);
                }
                else if (async)
                {
                    await Task.Delay(delay, token).ConfigureAwait(false);
                }
                else if (token.WaitHandle.WaitOne(delay))
                {
                    token.ThrowIfCancellationRequested();
                }
            }
        }

        public void Dispose() => _source.Dispose();
    }
}

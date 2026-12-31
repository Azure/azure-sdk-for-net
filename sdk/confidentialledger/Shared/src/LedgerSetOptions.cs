// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Security.Ledger
{
    internal sealed class LedgerSetOptions
    {
        internal DiagnosticsOptions Diagnostics { get; private set; } = LedgerPipelineOptions.SnapshotDiagnostics();
        internal LedgerEventSource Log => Diagnostics.IsLoggingEnabled ? LedgerEventSource.Log : null;
        internal bool Ordered { get; set; }
        internal bool RetryAmbiguousWrites { get; set; }
        internal int MaxAdditionalPasses { get; set; } = 1;
        internal TimeSpan AttemptTimeout { get; set; } = TimeSpan.FromSeconds(5);
        internal TimeSpan OperationTimeout { get; set; } = TimeSpan.FromSeconds(30);
        internal TimeSpan FailedLedgerSkipDuration { get; set; } = TimeSpan.FromSeconds(30);
        internal RetryMode RetryMode { get; set; } = RetryMode.Exponential;
        internal TimeSpan RetryDelay { get; set; } = TimeSpan.FromMilliseconds(200);
        internal TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromSeconds(2);

        internal Func<Uri, HttpPipelineTransport> TestTransport { get; set; }
        internal Func<TimeSpan> Clock { get; set; }
        internal Action<TimeSpan> TestDelay { get; set; }
        internal DelayStrategy Backoff { get; private set; }

        internal LedgerSetOptions Snapshot()
        {
            var copy = (LedgerSetOptions)MemberwiseClone();
            Validate(copy);
            copy.Diagnostics = LedgerPipelineOptions.SnapshotDiagnostics(copy.Diagnostics);
            var timer = Stopwatch.StartNew();
            copy.Clock ??= () => timer.Elapsed;
            copy.Backoff = new PassDelay(copy);
            return copy;
        }

        private static void Validate(LedgerSetOptions options)
        {
            CheckRange(options.MaxAdditionalPasses, 0, int.MaxValue - 1, nameof(MaxAdditionalPasses));
            if (options.RetryMode != RetryMode.Fixed && options.RetryMode != RetryMode.Exponential)
            {
                throw new ArgumentOutOfRangeException(nameof(options), options.RetryMode, $"{nameof(RetryMode)} must be Fixed or Exponential.");
            }
            TimeSpan maximum = TimeSpan.FromMilliseconds(int.MaxValue);
            CheckRange(options.AttemptTimeout, TimeSpan.FromMilliseconds(1), maximum, nameof(AttemptTimeout));
            CheckRange(options.OperationTimeout, TimeSpan.FromMilliseconds(1), maximum, nameof(OperationTimeout));
            CheckRange(options.FailedLedgerSkipDuration, TimeSpan.Zero, maximum, nameof(FailedLedgerSkipDuration));
            CheckRange(options.RetryDelay, TimeSpan.Zero, maximum, nameof(RetryDelay));
            CheckRange(options.MaxRetryDelay, options.RetryDelay, maximum, nameof(MaxRetryDelay));

            static void CheckRange<T>(T value, T minimum, T maximum, string property) where T : IComparable<T>
            {
                if (value.CompareTo(minimum) < 0 || value.CompareTo(maximum) > 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(options), value, $"{property} must be between {minimum} and {maximum}.");
                }
            }
        }

        private sealed class PassDelay : DelayStrategy
        {
            private readonly LedgerSetOptions _options;

            internal PassDelay(LedgerSetOptions options) : base(options.MaxRetryDelay) => _options = options;

            protected override TimeSpan GetNextDelayCore(Response response, int retryNumber)
            {
                // Saturate before constructing the TimeSpan, even for large pass counts.
                double factor = _options.RetryMode == RetryMode.Fixed ? 1 : Math.Pow(2, Math.Min(31, retryNumber - 1));
                return TimeSpan.FromMilliseconds(Math.Min(_options.MaxRetryDelay.TotalMilliseconds, _options.RetryDelay.TotalMilliseconds * factor));
            }
        }
    }
}

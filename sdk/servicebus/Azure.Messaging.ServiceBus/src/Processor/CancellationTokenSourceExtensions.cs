// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.
#nullable enable

using System;
using System.Threading;

namespace Azure.Messaging.ServiceBus
{
    internal static class CancellationTokenSourceExtensions
    {
        // CancellationTokenSource.CancelAfter(TimeSpan) throws ArgumentOutOfRangeException when delay exceeds
        // int.MaxValue milliseconds on netstandard2.0 (~24.85 days) or uint.MaxValue - 1 ms on .NET 6+ (~49.71 days).
        private static readonly TimeSpan MaxCancelAfterDelay = TimeSpan.FromMilliseconds(int.MaxValue);

        public static void CancelAfterLockExpired(
            this CancellationTokenSource? cancellationTokenSource,
            ServiceBusReceivedMessage receivedMessage)
        {
            if (cancellationTokenSource is null || receivedMessage.LockedUntil == default)
            {
                return;
            }

            CancelAfterDelay(cancellationTokenSource, receivedMessage.LockedUntil.Subtract(DateTimeOffset.UtcNow));
        }

        public static void CancelAfterLockExpired(
            this CancellationTokenSource? cancellationTokenSource,
            ServiceBusSessionReceiver? sessionReceiver)
        {
            if (cancellationTokenSource is null || sessionReceiver is null)
            {
                return;
            }

            CancelAfterDelay(cancellationTokenSource, sessionReceiver.SessionLockedUntil.Subtract(DateTimeOffset.UtcNow));
        }

        private static void CancelAfterDelay(CancellationTokenSource cancellationTokenSource, TimeSpan delay)
        {
            if (delay > MaxCancelAfterDelay)
            {
                cancellationTokenSource.CancelAfter(Timeout.InfiniteTimeSpan);
            }
            else if (delay > TimeSpan.Zero)
            {
                cancellationTokenSource.CancelAfter(delay);
            }
            else
            {
                cancellationTokenSource.Cancel();
            }
        }
    }
}

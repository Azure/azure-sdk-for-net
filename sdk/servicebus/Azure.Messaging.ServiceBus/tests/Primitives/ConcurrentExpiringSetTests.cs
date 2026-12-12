// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus.Primitives;
using NUnit.Framework;

namespace Azure.Messaging.ServiceBus.Tests.Primitives
{
    public class ConcurrentExpiringSetTests
    {
        [Test]
        public async Task AddOrUpdateRacingWithCleanupResetDoesNotLoseWakeup()
        {
            using var atResetWindow = new ManualResetEventSlim(false);
            using var resumeReset = new ManualResetEventSlim(false);
            int hookCalls = 0;

            using var set = new ConcurrentExpiringSet<int>(TimeSpan.Zero);
            var dict = (ConcurrentDictionary<int, DateTimeOffset>)typeof(ConcurrentExpiringSet<int>)
                .GetField("_dictionary", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(set);

            set.OnBeforeCleanupReset = () =>
            {
                if (Interlocked.Increment(ref hookCalls) == 1)
                {
                    atResetWindow.Set();
                    Assert.IsTrue(resumeReset.Wait(TimeSpan.FromSeconds(5)));
                }
            };

            // Trigger an initial cleanup pass that drains key 1 and pauses right after observing
            // _dictionary.IsEmpty and before publishing the replacement TaskCompletionSource.
            set.AddOrUpdate(1, DateTimeOffset.UtcNow.AddSeconds(-1));
            Assert.IsTrue(atResetWindow.Wait(TimeSpan.FromSeconds(5)), "Cleanup loop did not reach the reset window.");

            // Insert an already-expired entry while paused in the window, signaling the old TCS,
            // then allow cleanup to publish its replacement TCS.
            set.AddOrUpdate(2, DateTimeOffset.UtcNow.AddSeconds(-1));
            resumeReset.Set();

            var deadline = DateTimeOffset.UtcNow.AddSeconds(5);
            while (!dict.IsEmpty && DateTimeOffset.UtcNow < deadline)
            {
                await Task.Delay(10);
            }

            Assert.IsTrue(dict.IsEmpty, "Lost wakeup: expired entry inserted during cleanup reset window was never evicted.");
        }

        [Test]
        public void AddOrUpdateRacingWithDisposeThrowsAndLeavesDictionaryEmpty()
        {
            using var afterDisposedCheck = new ManualResetEventSlim(false);
            using var resumeInsert = new ManualResetEventSlim(false);

            using var set = new ConcurrentExpiringSet<int>(TimeSpan.FromSeconds(30));
            var dict = (ConcurrentDictionary<int, DateTimeOffset>)typeof(ConcurrentExpiringSet<int>)
                .GetField("_dictionary", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(set);

            set.OnBeforeAddInsert = () =>
            {
                afterDisposedCheck.Set();
                Assert.IsTrue(resumeInsert.Wait(TimeSpan.FromSeconds(5)));
            };

            var addTask = Task.Run(() => set.AddOrUpdate(42, DateTimeOffset.UtcNow.AddMinutes(5)));
            Assert.IsTrue(afterDisposedCheck.Wait(TimeSpan.FromSeconds(5)), "AddOrUpdate did not reach the post-disposed-check window.");

            // Dispose completes and clears _dictionary before AddOrUpdate writes its entry.
            set.Dispose();
            resumeInsert.Set();

            Assert.ThrowsAsync<ObjectDisposedException>(async () => await addTask);
            Assert.IsTrue(dict.IsEmpty, "Entry inserted concurrently with Dispose remained leaked in _dictionary.");
        }
    }
}

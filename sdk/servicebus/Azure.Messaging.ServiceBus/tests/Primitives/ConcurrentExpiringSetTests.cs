// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Reflection;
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
            using var set = new ConcurrentExpiringSet<int>(TimeSpan.Zero);
            var dict = (ConcurrentDictionary<int, DateTimeOffset>)typeof(ConcurrentExpiringSet<int>)
                .GetField("_dictionary", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(set);

            // Repeatedly add a single already-expired entry right as the background cleanup loop
            // drains the previous entry and transitions through the empty-set TCS reset window.
            for (int i = 0; i < 1000; i++)
            {
                set.AddOrUpdate(i, DateTimeOffset.UtcNow.AddSeconds(-1));

                var deadline = DateTimeOffset.UtcNow.AddMilliseconds(250);
                while (!dict.IsEmpty && DateTimeOffset.UtcNow < deadline)
                {
                    await Task.Yield();
                }

                Assert.IsTrue(
                    dict.IsEmpty,
                    $"Lost wakeup on iteration {i}: expired entry remained uncollected in _dictionary.");
            }
        }
    }
}

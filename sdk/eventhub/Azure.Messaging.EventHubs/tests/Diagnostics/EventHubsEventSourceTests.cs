// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics.Tracing;
using Azure.Core.TestFramework;
using Azure.Messaging.EventHubs.Diagnostics;
using NUnit.Framework;

namespace Azure.Messaging.EventHubs.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class EventHubsEventSourceTests
    {
        private const int BufferedProducerIdleCompleteId = 127;

        /// <summary>
        ///   Makes sure that a listener receives the logged values.
        /// </summary>
        [Test]
        [TestCase("hub", "operation", 0.0)]
        [TestCase("hub", "a-longer-operation-id", 1.25)]
        [TestCase(null, null, 30.5)]
        public void BufferedProducerIdleCompleteWritesPayload(string eventHubName,
                                                              string operationId,
                                                              double durationSeconds)
        {
            using var listener = new TestEventListener();
            var identifier = Guid.NewGuid().ToString();

            listener.EnableEvents(EventHubsEventSource.Log, EventLevel.Verbose);
            EventHubsEventSource.Log.BufferedProducerIdleComplete(identifier, eventHubName, operationId, durationSeconds);

            var logged = listener.SingleEventById(BufferedProducerIdleCompleteId, args => identifier.Equals(args.Payload[0]));

            Assert.That(logged.Payload, Is.EqualTo(new object[] { identifier, eventHubName ?? string.Empty, operationId ?? string.Empty, durationSeconds }));
        }
    }
}

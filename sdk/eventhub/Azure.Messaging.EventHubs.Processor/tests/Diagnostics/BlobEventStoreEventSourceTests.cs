// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics.Tracing;
using Azure.Core.TestFramework;
using Azure.Messaging.EventHubs.Processor.Diagnostics;
using NUnit.Framework;

namespace Azure.Messaging.EventHubs.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class BlobEventStoreEventSourceTests
    {
        private const int ListOwnershipCompleteId = 22;

        /// <summary>
        ///   Makes sure that a listener receives the logged values.
        /// </summary>
        [Test]
        [TestCase("hub", "$Default", 0)]
        [TestCase("hub", "my-consumer-group", 5)]
        [TestCase("hub", "my-consumer-group", int.MaxValue)]
        [TestCase(null, null, 1)]
        public void ListOwnershipCompleteWritesPayload(string eventHubName,
                                                       string consumerGroup,
                                                       int ownershipCount)
        {
            using var listener = new TestEventListener();
            var fullyQualifiedNamespace = Guid.NewGuid().ToString();

            listener.EnableEvents(BlobEventStoreEventSource.Log, EventLevel.Verbose);
            BlobEventStoreEventSource.Log.ListOwnershipComplete(fullyQualifiedNamespace, eventHubName, consumerGroup, ownershipCount);

            var logged = listener.SingleEventById(ListOwnershipCompleteId, args => fullyQualifiedNamespace.Equals(args.Payload[0]));

            Assert.That(logged.Payload, Is.EqualTo(new object[] { fullyQualifiedNamespace, eventHubName ?? string.Empty, consumerGroup ?? string.Empty, ownershipCount }));
        }
    }
}

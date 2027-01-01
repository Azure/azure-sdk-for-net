// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics.Tracing;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Storage.DataMovement.Tests
{
    [NonParallelizable]
    public class DataMovementEventSourceTests
    {
        [TestCase(1, "TransferQueued", false)]
        [TestCase(5, "ResumeTransfer", false)]
        [TestCase(1, "TransferQueued", true)]
        [TestCase(5, "ResumeTransfer", true)]
        public void TransferEventsLogOnlyAllowedUriParameters(int eventId, string eventName, bool includeResourceIdentifiers)
        {
            const string transferId = "test-transfer";
            const string sourcePath = "https://source.example/container/path%3Fpart";
            const string destinationPath = "https://destination.example/container";
            const string snapshot = "snapshot=2026-01-01T00%3A00%3A00.0000000Z";
            const string version = "VersionId=2026-01-02T00%3A00%3A00.0000000Z";
            const string shareSnapshot = "sharesnapshot=2026-01-03T00%3A00%3A00.0000000Z";
            string sourceQuery = includeResourceIdentifiers
                ? $"?sv=sample&{snapshot}&sig=sample&{version}&sig=duplicate"
                : "?parameter=sample";
            string destinationQuery = includeResourceIdentifiers ? $"?{shareSnapshot}&other=sample" : "?other=sample";
            var source = new MockStorageResourceContainer(new Uri(sourcePath + sourceQuery));
            var destination = new MockStorageResourceContainer(new Uri(destinationPath + destinationQuery + "#fragment"));
            DataMovementEventSource eventSource = DataMovementEventSource.Singleton;
            using var listener = new TestEventListener();
            listener.EnableEvents(eventSource, EventLevel.Informational);

            if (eventId == 1)
            {
                eventSource.TransferQueued(transferId, source, destination);
            }
            else
            {
                eventSource.ResumeTransfer(transferId, source, destination);
            }

            EventWrittenEventArgs writtenEvent = listener.SingleEventById(eventId);
            Assert.AreEqual(eventName, writtenEvent.EventName);
            Assert.AreEqual(EventLevel.Informational, writtenEvent.Level);
            CollectionAssert.AreEqual(
                new[]
                {
                    transferId,
                    includeResourceIdentifiers ? $"{sourcePath}?{snapshot}&{version}" : sourcePath,
                    includeResourceIdentifiers ? $"{destinationPath}?{shareSnapshot}" : destinationPath,
                },
                writtenEvent.Payload);
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.Diagnostics;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.PersistentStorage;
using OpenTelemetry.PersistentStorage.Abstractions;

namespace Azure.Monitor.OpenTelemetry.Exporter.Internals.MultiEndpoint
{
    /// <summary>
    /// The only handle on a partition's storage that <see cref="MultiEndpointStorage"/> hands out.
    /// Reads pass straight through; writes go through the shared budget.
    /// </summary>
    /// <remarks>
    /// Callers such as <c>HttpPipelineHelper.ProcessTransmissionResult</c> take a
    /// <see cref="PersistentBlobProvider"/> and persist through it directly. Giving them the
    /// underlying <see cref="RetryBlobProvider"/> left each partition enforcing only its own cap, so
    /// the process-wide budget was really that budget multiplied by the partition count. Wrapping
    /// makes the bypass impossible to reintroduce without changing a type.
    /// </remarks>
    internal sealed class BudgetedBlobProvider : PersistentBlobProvider
    {
        private readonly MultiEndpointStorage _owner;
        private readonly RetryBlobProvider _inner;
        private readonly string _ingestionEndpoint;

        internal BudgetedBlobProvider(MultiEndpointStorage owner, RetryBlobProvider inner, string ingestionEndpoint)
        {
            _owner = owner;
            _inner = inner;
            _ingestionEndpoint = ingestionEndpoint;
        }

        protected override IEnumerable<PersistentBlob> OnGetBlobs() => _inner.GetBlobs();

        protected override bool OnTryGetBlob(out PersistentBlob blob)
        {
            var found = _inner.TryGetBlob(out var inner);
            blob = inner!;

            return found;
        }

        protected override bool OnTryCreateBlob(byte[] buffer, out PersistentBlob blob)
            => TryCreate(buffer, leasePeriodMilliseconds: 0, out blob);

        protected override bool OnTryCreateBlob(byte[] buffer, int leasePeriodMilliseconds, out PersistentBlob blob)
            => TryCreate(buffer, leasePeriodMilliseconds, out blob);

        private bool TryCreate(byte[] buffer, int leasePeriodMilliseconds, out PersistentBlob blob)
        {
            PersistentBlob? inner = null;
            var created = _inner.IsUsable && _owner.TryCreateBlobWithinBudget(_inner, buffer, leasePeriodMilliseconds, _ingestionEndpoint, out inner);
            blob = inner!;

            if (!created)
            {
                // Every routed write reaches storage through here, so this is the one place that can
                // report a drop no matter which failure path produced it.
                AzureMonitorExporterEventSource.Log.FailedToPersistRoutedTelemetry(_ingestionEndpoint);
            }

            return created;
        }
    }
}

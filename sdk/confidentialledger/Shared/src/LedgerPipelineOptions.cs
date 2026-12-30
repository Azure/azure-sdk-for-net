// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Security.Ledger
{
    internal sealed class LedgerPipelineOptions : ClientOptions
    {
        // The ordinary constructor copies arbitrary process-wide transports, policies and logging allowlists.
#pragma warning disable SCME0002 // Use the configuration constructor to avoid inheriting ClientOptions.Default.
        internal LedgerPipelineOptions(DiagnosticsOptions diagnostics = null) : base(null, diagnostics)
#pragma warning restore SCME0002
        {
        }

        internal static DiagnosticsOptions SnapshotDiagnostics(DiagnosticsOptions configured = null)
        {
            var snapshot = new LedgerPipelineOptions().Diagnostics;
            var source = configured ?? Default.Diagnostics;
            snapshot.ApplicationId = source.ApplicationId;
            snapshot.IsLoggingEnabled = source.IsLoggingEnabled;
            snapshot.IsDistributedTracingEnabled = source.IsDistributedTracingEnabled;
            snapshot.IsTelemetryEnabled = source.IsTelemetryEnabled;

            // Content logging and additional unredacted fields must be enabled explicitly on the set.
            if (configured != null)
            {
                snapshot.IsLoggingContentEnabled = configured.IsLoggingContentEnabled;
                snapshot.LoggedContentSizeLimit = configured.LoggedContentSizeLimit;
                Copy(configured.LoggedHeaderNames, snapshot.LoggedHeaderNames);
                Copy(configured.LoggedQueryParameters, snapshot.LoggedQueryParameters);
            }
            return snapshot;

            static void Copy(IList<string> values, IList<string> target)
            {
                target.Clear();
                foreach (string value in values)
                {
                    target.Add(value);
                }
            }
        }

        internal ClientDiagnostics CreateDiagnostics<TClient>() =>
            new(typeof(TClient).Namespace, "Microsoft.ConfidentialLedger", Diagnostics, true);
    }
}

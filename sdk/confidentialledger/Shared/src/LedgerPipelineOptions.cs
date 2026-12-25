// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Security.Ledger
{
    internal sealed class LedgerPipelineOptions : ClientOptions
    {
        // The ordinary constructor copies arbitrary process-wide transports, policies and logging allowlists.
#pragma warning disable SCME0002 // Use the configuration constructor to avoid inheriting ClientOptions.Default.
        internal LedgerPipelineOptions() : base(null, null)
#pragma warning restore SCME0002
        {
            Diagnostics.IsLoggingEnabled = Default.Diagnostics.IsLoggingEnabled;
            Diagnostics.IsDistributedTracingEnabled = Default.Diagnostics.IsDistributedTracingEnabled;
            Diagnostics.IsTelemetryEnabled = Default.Diagnostics.IsTelemetryEnabled;
        }

        internal ClientDiagnostics CreateDiagnostics<TClient>() =>
            new(typeof(TClient).Namespace, "Microsoft.ConfidentialLedger", Diagnostics, true);
    }
}

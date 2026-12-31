// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics.Tracing;
using Azure.Core.Diagnostics;

namespace Azure.Security.Ledger
{
    [EventSource(Name = EventSourceName)]
    internal sealed class LedgerEventSource : AzureEventSource
    {
        // Manifest generation reads the attribute without constructing the source.
#if ConfidentialLedgerSDK
        private const string EventSourceName = "Azure-Security-ConfidentialLedger";
#elif CodeTransparencySDK
        private const string EventSourceName = "Azure-Security-CodeTransparency";
#endif

        internal static readonly LedgerEventSource Log = new();

        private LedgerEventSource() : base(EventSourceName) { }

        [Event(1, Level = EventLevel.Informational, Message = "{0}: {1}, attempt {2}, correlation {3}")]
        public void Routing(string ledger, string action, int attempt, string correlationId)
        {
            if (IsEnabled())
            {
                WriteEvent(1, ledger, action, attempt, correlationId);
            }
        }

        [Event(2, Level = EventLevel.Informational, Message = "{0} {1}: {2}, status {3}, elapsed {4} ms, request {5}, correlation {6}")]
        public void Result(string ledger, string phase, string outcome, int status, long elapsedMilliseconds, string requestId, string correlationId)
        {
            if (IsEnabled())
            {
                WriteEvent(2, ledger, phase, outcome, status, elapsedMilliseconds, requestId, correlationId);
            }
        }

        [Event(3, Level = EventLevel.Informational, Message = "{0}: {1} ms, request {2}, correlation {3}")]
        public void Delay(string reason, long delayMilliseconds, string requestId, string correlationId)
        {
            if (IsEnabled())
            {
                WriteEvent(3, reason, delayMilliseconds, requestId, correlationId);
            }
        }

        [Event(4, Level = EventLevel.Informational, Message = "{0}: {1}")]
        public void Identity(string ledger, string action)
        {
            if (IsEnabled())
            {
                WriteEvent(4, ledger, action);
            }
        }
    }
}

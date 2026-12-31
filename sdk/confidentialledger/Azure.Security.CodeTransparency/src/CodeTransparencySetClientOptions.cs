// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Azure.Security.Ledger;

namespace Azure.Security.CodeTransparency
{
    /// <summary> Controls automatic and named registrations through a <see cref="CodeTransparencySetClient"/>. </summary>
    /// <remarks> The client takes a snapshot. Native child calls use their own retry behavior. </remarks>
    public sealed class CodeTransparencySetClientOptions
    {
        internal LedgerSetOptions Settings { get; } = new();

        /// <summary> Supported versions of the Code Transparency API. </summary>
        public enum ServiceVersion
        {
            /// <summary> Service version 2026-03-26. </summary>
            V2026_03_26 = 1
        }

        /// <summary> Initializes the options for a ledger set. </summary>
        /// <param name="version"> The service API version to use for all members. </param>
        public CodeTransparencySetClientOptions(ServiceVersion version = ServiceVersion.V2026_03_26)
        {
            if (version != ServiceVersion.V2026_03_26)
            {
                throw new ArgumentOutOfRangeException(nameof(version));
            }
        }

        /// <summary> Gets diagnostics settings for the set, its ledger clients and identity lookups. </summary>
        /// <remarks> Content logging and custom logging allowlists aren't inherited from global settings. Enabling them can expose signed statements and receipts. </remarks>
        public DiagnosticsOptions Diagnostics => Settings.Diagnostics;

        /// <summary> Gets or sets how to choose a writer. Defaults to round-robin. </summary>
        public CodeTransparencyWriteStrategy WriteStrategy
        {
            get => Settings.Ordered ? CodeTransparencyWriteStrategy.Ordered : CodeTransparencyWriteStrategy.RoundRobin;
            set => Settings.Ordered = value switch
            {
                CodeTransparencyWriteStrategy.RoundRobin => false,
                CodeTransparencyWriteStrategy.Ordered => true,
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };
        }

        /// <summary> Gets or sets whether to retry when a registration may have executed. Off by default. Enabling this can produce multiple valid registrations and receipts. </summary>
        public bool IsAmbiguousWriteRetryEnabled { get => Settings.RetryAmbiguousWrites; set => Settings.RetryAmbiguousWrites = value; }

        /// <summary> Gets or sets the number of additional writer passes. Defaults to one. Zero still allows each eligible writer once when safe. </summary>
        public int MaxAdditionalPasses { get => Settings.MaxAdditionalPasses; set => Settings.MaxAdditionalPasses = value; }

        /// <summary> Gets or sets the timeout for one registration attempt or receipt check. Defaults to five seconds. </summary>
        /// <remarks> Allow time for ledger identity lookup and primary redirects. If you use a bearer token, obtain and renew it separately. </remarks>
        public TimeSpan AttemptTimeout { get => Settings.AttemptTimeout; set => Settings.AttemptTimeout = value; }

        /// <summary> Gets or sets the total budget for submission and requested completion, or for a subsequent wait. Defaults to 30 seconds. </summary>
        public TimeSpan OperationTimeout { get => Settings.OperationTimeout; set => Settings.OperationTimeout = value; }

        /// <summary> Gets or sets the cooldown for future automatic writes after a transient failure. Defaults to 30 seconds. </summary>
        public TimeSpan FailedLedgerSkipDuration { get => Settings.FailedLedgerSkipDuration; set => Settings.FailedLedgerSkipDuration = value; }

        /// <summary> Gets or sets the backoff mode between passes. Defaults to exponential with jitter. </summary>
        public RetryMode RetryMode { get => Settings.RetryMode; set => Settings.RetryMode = value; }

        /// <summary> Gets or sets the initial delay between passes. Defaults to 200 milliseconds. </summary>
        public TimeSpan RetryDelay { get => Settings.RetryDelay; set => Settings.RetryDelay = value; }

        /// <summary> Gets or sets the delay cap between passes, excluding server delays. Defaults to two seconds. </summary>
        public TimeSpan MaxRetryDelay { get => Settings.MaxRetryDelay; set => Settings.MaxRetryDelay = value; }
    }
}

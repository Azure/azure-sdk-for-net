// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Monitor.OpenTelemetry.Exporter.Internals
{
    /// <summary>
    /// Struct to hold user/operation context information extracted from log attributes
    /// for mapping to Application Insights envelope tags instead of customDimensions.
    /// </summary>
    internal struct LogContextInfo
    {
        public string? MicrosoftClientIp;
        public string? EndUserPseudoId;
        public string? EndUserId;
        public string? UserAgent;
        public string? OperationName;
        public string? SessionId;
        public string? DeviceId;
        public string? DeviceModel;
        public string? DeviceType;
        public string? DeviceOsVersion;
        public string? SyntheticSource;
        public string? UserAccountId;

        /// <summary>
        /// <c>microsoft.exception.problem_id</c> set by the caller, which replaces the computed problem id of
        /// exception telemetry. Not a context tag, so it is excluded from <see cref="HasValues"/>.
        /// </summary>
        public string? ExceptionProblemId;

        /// <summary>
        /// Validated <c>microsoft.sample_rate</c> for the envelope sampleRate. Not a context tag, so it
        /// is excluded from <see cref="HasValues"/>.
        /// </summary>
        public float? SampleRate;
        /// <summary>
        /// Returns true if any context field has been set.
        /// </summary>
        internal readonly bool HasValues =>
            MicrosoftClientIp != null ||
            EndUserPseudoId != null ||
            EndUserId != null ||
            UserAgent != null ||
            OperationName != null ||
            SessionId != null ||
            DeviceId != null ||
            DeviceModel != null ||
            DeviceType != null ||
            DeviceOsVersion != null ||
            SyntheticSource != null ||
            UserAccountId != null;
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.AI.Projects.Agents;

public readonly partial struct TelemetryEndpointKind
{
    // CUSTOM: Rename the generated OTLP member to Otlp so the public acronym follows .NET PascalCase
    // naming guidelines and matches OtlpTelemetryEndpoint. The wire value remains "OTLP".
    /// <summary> OpenTelemetry Protocol (OTLP) endpoint. </summary>
    [CodeGenMember("OTLP")]
    public static TelemetryEndpointKind Otlp { get; } = new TelemetryEndpointKind(OTLPValue);
}

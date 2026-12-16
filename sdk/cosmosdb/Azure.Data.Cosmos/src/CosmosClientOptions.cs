// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace Azure.Data.Cosmos;

/// <summary>Amount of detail in the diagnostic JSON for a completed call.</summary>
public enum CosmosDiagnosticsVerbosity
{
    /// <summary>Use the driver's default (currently summary).</summary>
    Default = 0,
    /// <summary>Include totals, final status and contacted regions.</summary>
    Summary = 1,
    /// <summary>Also include retained per-attempt records.</summary>
    Detailed = 2,
}

/// <summary>Observation of a completed item call. The diagnostic payload is owned, not a borrowed native view.</summary>
public sealed class CosmosOperationDiagnostic
{
    internal CosmosOperationDiagnostic(string operation, string databaseId, string containerId, CosmosDiagnostics diagnostics, Exception error)
    {
        Operation = operation;
        DatabaseId = databaseId;
        ContainerId = containerId;
        DiagnosticsSnapshot = diagnostics;
        Error = error;
    }

    /// <summary>The item operation that was attempted.</summary>
    public string Operation { get; }
    /// <summary>The database addressed by the call.</summary>
    public string DatabaseId { get; }
    /// <summary>The container addressed by the call.</summary>
    public string ContainerId { get; }
    /// <summary>Owned diagnostics for the observed outcome, or null if the call returned before delivery.</summary>
    public CosmosDiagnostics DiagnosticsSnapshot { get; }
    /// <summary>Native diagnostics as UTF-8 JSON, or null when no diagnostics were available.</summary>
    public BinaryData Diagnostics => DiagnosticsSnapshot?.Json;
    /// <summary>The exception returned by the call, or null on success.</summary>
    public Exception Error { get; }
}

/// <summary>Configuration for an account client using the native Cosmos DB driver.</summary>
public sealed class CosmosClientOptions
{
    /// <summary>Execution resources shared by attached clients. Null selects the process-wide runtime.</summary>
    /// <remarks>Same-account clients on one runtime can share cached credentials. Supply separate runtimes for identity isolation.</remarks>
    public CosmosRuntime Runtime { get; init; }
    /// <summary>Client operation defaults, below request overrides and above runtime defaults. These do not bound initial account discovery.</summary>
    public CosmosOperationOptions Operation { get; init; }
    /// <summary>Preferred region order, not an allowlist. Null leaves the order to the account.</summary>
    public CosmosRoutingStrategy Routing { get; init; }
    /// <summary>Whether to validate user-defined resource names, including item IDs for create and upsert. Null keeps the native default (enabled).</summary>
    public bool? ResourceNameValidation { get; init; }
    /// <summary>Verbosity of the client's diagnostic JSON.</summary>
    public CosmosDiagnosticsVerbosity DiagnosticsVerbosity { get; init; }
    /// <summary>Optional observer for completed item calls. It must support concurrent calls and is invoked after releasing the client's operation lease.</summary>
    public Action<CosmosOperationDiagnostic> DiagnosticsHandler { get; init; }

    internal CosmosClientOptions Snapshot()
    {
        if (!Enum.IsDefined(DiagnosticsVerbosity)) throw new ArgumentOutOfRangeException(nameof(DiagnosticsVerbosity));
        Operation?.Validate();
        // All option groups are immutable, including their owned collections. Runtime and observer intentionally retain identity.
        return (CosmosClientOptions)MemberwiseClone();
    }
}
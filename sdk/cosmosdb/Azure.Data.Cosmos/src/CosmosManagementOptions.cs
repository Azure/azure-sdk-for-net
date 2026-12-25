// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Data.Cosmos;

/// <summary>Common options for a database, container, or throughput request.</summary>
public abstract class CosmosManagementOptions
{
    private protected CosmosManagementOptions() { }
    /// <summary>Per-request driver settings. Unset fields inherit the configured defaults.</summary>
    public CosmosOperationOptions Operation { get; init; }
}

/// <summary>Options for creating a database. The response always requests the created resource.</summary>
public sealed class CosmosCreateDatabaseOptions : CosmosManagementOptions
{
    /// <summary>Shared throughput to provision. Null uses the service default.</summary>
    public CosmosThroughputProperties Throughput { get; init; }
}

/// <summary>Options for reading database metadata.</summary>
public sealed class CosmosReadDatabaseOptions : CosmosManagementOptions { }

/// <summary>Options for deleting a database.</summary>
public sealed class CosmosDeleteDatabaseOptions : CosmosManagementOptions { }

/// <summary>Options for creating a container. The response always requests the created resource.</summary>
public sealed class CosmosCreateContainerOptions : CosmosManagementOptions
{
    /// <summary>Dedicated throughput to provision. Null uses the service default.</summary>
    public CosmosThroughputProperties Throughput { get; init; }
}

/// <summary>Options for reading container metadata.</summary>
public sealed class CosmosReadContainerOptions : CosmosManagementOptions { }

/// <summary>Options for replacing container properties.</summary>
public sealed class CosmosReplaceContainerOptions : CosmosManagementOptions
{
    /// <summary>Replace only if the container has this ETag. Null is unconditional.</summary>
    public string IfMatchETag { get; init; }
}

/// <summary>Options for deleting a container.</summary>
public sealed class CosmosDeleteContainerOptions : CosmosManagementOptions { }

/// <summary>Options for reading a resource's own throughput offer.</summary>
public sealed class CosmosReadThroughputOptions : CosmosManagementOptions { }

/// <summary>Options for replacing a resource's own throughput offer.</summary>
public sealed class CosmosBeginReplaceThroughputOptions : CosmosManagementOptions
{
    /// <summary>Require this ETag on the offer replacement only, not on discovery or polling.</summary>
    public string IfMatchETag { get; init; }
}
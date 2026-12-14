// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

public partial class CosmosClient
{
#pragma warning disable AZC0004, AZC0015 // Native operations are asynchronous and return Cosmos metadata, not an Azure.Core HTTP pipeline response.
    /// <summary>Creates a database, optionally provisioning shared throughput. Requires account-key authentication.</summary>
    public virtual Task<CosmosDatabaseResponse> CreateDatabaseAsync(CosmosDatabaseProperties properties, CosmosCreateDatabaseOptions options = null, CancellationToken cancellationToken = default)
    {
        byte[] body = CosmosManagementJson.DatabaseBody(properties);
        return DatabaseOperationAsync(new(ManagementKind.CreateDatabase, Body: body, Operation: options?.Operation, Throughput: options?.Throughput), cancellationToken);
    }

#pragma warning restore AZC0004, AZC0015
    internal async Task<CosmosDatabaseResponse> DatabaseOperationAsync(NativeManagementRequest request, CancellationToken token) =>
        new(await ManagementOperationAsync(request, token).ConfigureAwait(false));

    internal async Task<CosmosContainerResponse> ContainerOperationAsync(NativeManagementRequest request, CancellationToken token) =>
        new(await ManagementOperationAsync(request, token).ConfigureAwait(false));

    internal async Task<CosmosResponse> ManagementOperationAsync(NativeManagementRequest request, CancellationToken token)
    {
        request.Validate();
        if (request.Kind is not (ManagementKind.ReadDatabase or ManagementKind.ReadContainer)) RequireKey();
        return new CosmosResponse(await ExecuteAsync(native => native.SubmitManagementAsync(request, token), token).ConfigureAwait(false));
    }
}

public partial class CosmosDatabase
{
    /// <summary>Reads database metadata. Account keys and appropriately authorized Microsoft Entra credentials are supported.</summary>
    public Task<CosmosDatabaseResponse> ReadAsync(CosmosReadDatabaseOptions options = null, CancellationToken cancellationToken = default) =>
        Client.DatabaseOperationAsync(new(ManagementKind.ReadDatabase, Id, Operation: options?.Operation), cancellationToken);

    /// <summary>Deletes this database and its containers. Requires account-key authentication.</summary>
    public Task<CosmosDatabaseResponse> DeleteAsync(CosmosDeleteDatabaseOptions options = null, CancellationToken cancellationToken = default) =>
        Client.DatabaseOperationAsync(new(ManagementKind.DeleteDatabase, Id, Operation: options?.Operation), cancellationToken);

    /// <summary>Creates a container, optionally provisioning dedicated throughput. Requires account-key authentication.</summary>
    public Task<CosmosContainerResponse> CreateContainerAsync(CosmosContainerProperties properties, CosmosCreateContainerOptions options = null, CancellationToken cancellationToken = default) =>
        Client.ContainerOperationAsync(new(ManagementKind.CreateContainer, Id, Body: CosmosManagementJson.ContainerBody(properties),
            Operation: options?.Operation, Throughput: options?.Throughput), cancellationToken);
}

public partial class CosmosContainer
{
    /// <summary>Reads container metadata. Account keys and appropriately authorized Microsoft Entra credentials are supported.</summary>
    public Task<CosmosContainerResponse> ReadAsync(CosmosReadContainerOptions options = null, CancellationToken cancellationToken = default) =>
        Database.Client.ContainerOperationAsync(new(ManagementKind.ReadContainer, Database.Id, Id, Operation: options?.Operation), cancellationToken);

    /// <summary>Replaces this container's configuration. Requires account-key authentication.</summary>
    /// <remarks>Modify the properties from a read to retain immutable and unknown service fields. Use its ETag to guard against lost updates.</remarks>
    public Task<CosmosContainerResponse> ReplaceAsync(CosmosContainerProperties properties, CosmosReplaceContainerOptions options = null, CancellationToken cancellationToken = default) =>
        Database.Client.ContainerOperationAsync(new(ManagementKind.ReplaceContainer, Database.Id, Id, CosmosManagementJson.ContainerBody(properties, Id),
            options?.Operation, IfMatchETag: options?.IfMatchETag), cancellationToken);

    /// <summary>Deletes this container and its items. Requires account-key authentication.</summary>
    public Task<CosmosContainerResponse> DeleteAsync(CosmosDeleteContainerOptions options = null, CancellationToken cancellationToken = default) =>
        Database.Client.ContainerOperationAsync(new(ManagementKind.DeleteContainer, Database.Id, Id, Operation: options?.Operation), cancellationToken);
}

/// <summary>The raw service response and, when present, decoded management resource.</summary>
public abstract class CosmosManagementResponse<T> where T : CosmosResourceProperties
{
    private protected CosmosManagementResponse(CosmosResponse response, JsonTypeInfo<T> typeInfo)
    {
        Response = response;
        if (response.Content != null && !response.Content.ToMemory().IsEmpty)
        {
            try { Properties = response.Content.ToObjectFromJson(typeInfo) ?? throw new JsonException("Expected a resource object."); }
            catch (Exception ex) when (ex is JsonException or ArgumentOutOfRangeException)
            {
                ex.Data[nameof(CosmosResponse)] = response;
                throw;
            }
        }
    }

    /// <summary>Raw response including copied body and headers, even for an empty delete response.</summary>
    public CosmosResponse Response { get; }
    /// <summary>Owned diagnostics for the management operation, when available.</summary>
    public CosmosDiagnostics DiagnosticsSnapshot => Response.DiagnosticsSnapshot;
    /// <summary>Resource properties, or null when the operation returned no body.</summary>
    public T Properties { get; }
    /// <summary>HTTP status code.</summary>
    public int Status => Response.Status;
    /// <summary>Request units consumed by the operation.</summary>
    public double RequestCharge => Response.RequestCharge;
    /// <summary>Service activity identifier.</summary>
    public string ActivityId => Response.ActivityId;
    /// <summary>ETag from the response headers.</summary>
    public string ETag => Response.ETag;
    /// <summary>Session token from the response headers.</summary>
    public string SessionToken => Response.SessionToken;
}

/// <summary>The response to a database management operation.</summary>
public sealed class CosmosDatabaseResponse : CosmosManagementResponse<CosmosDatabaseProperties>
{
    internal CosmosDatabaseResponse(CosmosResponse response) : base(response, CosmosJsonContext.Default.CosmosDatabaseProperties) { }
}

/// <summary>The response to a container management operation.</summary>
public sealed class CosmosContainerResponse : CosmosManagementResponse<CosmosContainerProperties>
{
    internal CosmosContainerResponse(CosmosResponse response) : base(response, CosmosJsonContext.Default.CosmosContainerProperties) { }
}

internal static class CosmosManagementJson
{
    private static readonly JsonTypeInfo<CosmosContainerProperties> ContainerWriteInfo = CreateContainerWriteInfo();

    private static JsonTypeInfo<CosmosContainerProperties> CreateContainerWriteInfo()
    {
        var options = new JsonSerializerOptions(CosmosJsonContext.Default.Options)
        {
            TypeInfoResolver = CosmosJsonContext.Default.WithAddedModifier(CosmosIndexingPolicy.ConfigureWire),
        };
        options.MakeReadOnly();
        return (JsonTypeInfo<CosmosContainerProperties>)options.GetTypeInfo(typeof(CosmosContainerProperties));
    }

    internal static byte[] DatabaseBody(CosmosDatabaseProperties properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        CosmosItemJson.ValidateText(properties.Id, nameof(properties.Id), true);
        // Never replay the server's _rid, _self or _etag on database creation.
        return CosmosItemJson.Encode(json =>
        {
            json.WriteStartObject();
            json.WriteString("id", properties.Id);
            json.WriteEndObject();
        });
    }

    internal static byte[] ContainerBody(CosmosContainerProperties properties, string expectedId = null)
    {
        ArgumentNullException.ThrowIfNull(properties);
        CosmosItemJson.ValidateText(properties.Id, nameof(properties.Id), true);
        if (expectedId != null && expectedId != properties.Id) throw new ArgumentException("The replacement ID must match this container.", nameof(properties));
        if (!(properties.PartitionKeyDefinition?.Paths?.Count > 0)) throw new ArgumentException("At least one partition key path is required.", nameof(properties));
        return JsonSerializer.SerializeToUtf8Bytes(properties, ContainerWriteInfo);
    }
}
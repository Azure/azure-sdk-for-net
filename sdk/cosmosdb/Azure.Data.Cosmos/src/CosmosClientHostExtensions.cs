// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Diagnostics.CodeAnalysis;
using Azure.Identity;
using Microsoft.Extensions.Hosting;

namespace Azure.Data.Cosmos;

/// <summary>Registers lazy singleton Cosmos clients using the Azure client configuration conventions.</summary>
[Experimental("SCME0002")]
public static class CosmosClientHostExtensions
{
    /// <summary>Registers a singleton <see cref="CosmosClient"/> from the named configuration section.</summary>
    public static IClientBuilder AddCosmosClient(this IHostApplicationBuilder host, string sectionName) =>
        host.AddAzureClient<CosmosClient, CosmosClientSettings>(sectionName);

    /// <summary>Registers a singleton client and customizes its settings after binding.</summary>
    public static IClientBuilder AddCosmosClient(this IHostApplicationBuilder host, string sectionName,
        Action<CosmosClientSettings> configureSettings) =>
        host.AddAzureClient<CosmosClient, CosmosClientSettings>(sectionName, configureSettings);

    /// <summary>Registers a keyed singleton <see cref="CosmosClient"/> from the named configuration section.</summary>
    public static IClientBuilder AddKeyedCosmosClient(this IHostApplicationBuilder host, string key, string sectionName) =>
        host.AddKeyedAzureClient<CosmosClient, CosmosClientSettings>(key, sectionName);

    /// <summary>Registers a keyed singleton client and customizes its settings after binding.</summary>
    public static IClientBuilder AddKeyedCosmosClient(this IHostApplicationBuilder host, string key, string sectionName,
        Action<CosmosClientSettings> configureSettings) =>
        host.AddKeyedAzureClient<CosmosClient, CosmosClientSettings>(key, sectionName, configureSettings);
}
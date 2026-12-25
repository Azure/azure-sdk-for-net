// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Diagnostics.CodeAnalysis;
using Azure.Identity;
using Microsoft.Extensions.Hosting;

namespace Azure.Data.Cosmos.Interop
{
    [Experimental("SCME0002")]
    internal static class GatewayPrototypeHostExtensions
    {
        public static IClientBuilder AddCosmosPrototypeClient(
            this IHostApplicationBuilder host,
            string sectionName)
            => host.AddAzureClient<GatewayPrototypeClient, GatewayPrototypeClientSettings>(sectionName);

        public static IClientBuilder AddCosmosPrototypeClient(
            this IHostApplicationBuilder host,
            string sectionName,
            Action<GatewayPrototypeClientSettings> configureSettings)
            => host.AddAzureClient<GatewayPrototypeClient, GatewayPrototypeClientSettings>(sectionName, configureSettings);

        public static IClientBuilder AddKeyedCosmosPrototypeClient(
            this IHostApplicationBuilder host,
            string key,
            string sectionName)
            => host.AddKeyedAzureClient<GatewayPrototypeClient, GatewayPrototypeClientSettings>(key, sectionName);

        public static IClientBuilder AddKeyedCosmosPrototypeClient(
            this IHostApplicationBuilder host,
            string key,
            string sectionName,
            Action<GatewayPrototypeClientSettings> configureSettings)
            => host.AddKeyedAzureClient<GatewayPrototypeClient, GatewayPrototypeClientSettings>(key, sectionName, configureSettings);
    }
}

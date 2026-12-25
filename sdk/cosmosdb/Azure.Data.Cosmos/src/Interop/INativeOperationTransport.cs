// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading.Tasks;

namespace Azure.Data.Cosmos.Interop
{
    internal interface INativeOperationTransport : IDisposable
    {
        Task<NativeResponse> CreateDatabaseAsync(string databaseId, GatewaySettings operationOptions);

        Task<NativeResponse> CreateContainerAsync(
            string databaseId,
            string containerId,
            string partitionKeyPath,
            GatewaySettings operationOptions);

        Task<NativeResponse> CreateItemAsync(
            string databaseId,
            string containerId,
            string partitionKeyValue,
            ReadOnlyMemory<byte> itemJson,
            GatewaySettings operationOptions);
    }

    internal delegate INativeOperationTransport NativeOperationTransportFactory(
        Uri endpoint,
        string accountKey,
        GatewaySettings clientOptions);
}

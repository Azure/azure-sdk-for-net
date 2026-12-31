// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Moved out of Generated because the source specification has not yet been migrated to TypeSpec.

#nullable disable

using System.ClientModel.Primitives;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;

namespace Azure.ResourceManager.Resources
{
    internal class ArmApplicationOperationSource : IOperationSource<ArmApplicationResource>
    {
        private readonly ArmClient _client;

        internal ArmApplicationOperationSource(ArmClient client)
        {
            _client = client;
        }

        ArmApplicationResource IOperationSource<ArmApplicationResource>.CreateResult(Response response, CancellationToken cancellationToken)
        {
            var data = ModelReaderWriter.Read<ArmApplicationData>(response.Content, ModelReaderWriterOptions.Json, AzureResourceManagerResourcesContext.Default);
            return new ArmApplicationResource(_client, data);
        }

        async ValueTask<ArmApplicationResource> IOperationSource<ArmApplicationResource>.CreateResultAsync(Response response, CancellationToken cancellationToken)
        {
            var data = ModelReaderWriter.Read<ArmApplicationData>(response.Content, ModelReaderWriterOptions.Json, AzureResourceManagerResourcesContext.Default);
            return await Task.FromResult(new ArmApplicationResource(_client, data)).ConfigureAwait(false);
        }
    }
}

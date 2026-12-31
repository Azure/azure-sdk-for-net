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
    internal class ArmApplicationDefinitionOperationSource : IOperationSource<ArmApplicationDefinitionResource>
    {
        private readonly ArmClient _client;

        internal ArmApplicationDefinitionOperationSource(ArmClient client)
        {
            _client = client;
        }

        ArmApplicationDefinitionResource IOperationSource<ArmApplicationDefinitionResource>.CreateResult(Response response, CancellationToken cancellationToken)
        {
            var data = ModelReaderWriter.Read<ArmApplicationDefinitionData>(response.Content, ModelReaderWriterOptions.Json, AzureResourceManagerResourcesContext.Default);
            return new ArmApplicationDefinitionResource(_client, data);
        }

        async ValueTask<ArmApplicationDefinitionResource> IOperationSource<ArmApplicationDefinitionResource>.CreateResultAsync(Response response, CancellationToken cancellationToken)
        {
            var data = ModelReaderWriter.Read<ArmApplicationDefinitionData>(response.Content, ModelReaderWriterOptions.Json, AzureResourceManagerResourcesContext.Default);
            return await Task.FromResult(new ArmApplicationDefinitionResource(_client, data)).ConfigureAwait(false);
        }
    }
}

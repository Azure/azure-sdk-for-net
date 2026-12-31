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
    internal class JitRequestOperationSource : IOperationSource<JitRequestResource>
    {
        private readonly ArmClient _client;

        internal JitRequestOperationSource(ArmClient client)
        {
            _client = client;
        }

        JitRequestResource IOperationSource<JitRequestResource>.CreateResult(Response response, CancellationToken cancellationToken)
        {
            var data = ModelReaderWriter.Read<JitRequestData>(response.Content, ModelReaderWriterOptions.Json, AzureResourceManagerResourcesContext.Default);
            return new JitRequestResource(_client, data);
        }

        async ValueTask<JitRequestResource> IOperationSource<JitRequestResource>.CreateResultAsync(Response response, CancellationToken cancellationToken)
        {
            var data = ModelReaderWriter.Read<JitRequestData>(response.Content, ModelReaderWriterOptions.Json, AzureResourceManagerResourcesContext.Default);
            return await Task.FromResult(new JitRequestResource(_client, data)).ConfigureAwait(false);
        }
    }
}

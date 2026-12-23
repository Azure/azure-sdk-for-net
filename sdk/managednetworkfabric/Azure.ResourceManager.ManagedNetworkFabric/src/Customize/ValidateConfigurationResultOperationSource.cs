// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core;
using Azure.ResourceManager.ManagedNetworkFabric.Models;

namespace Azure.ResourceManager.ManagedNetworkFabric
{
    // Deserializes ValidateConfiguration long-running operation responses (including the 2026-01-15-preview
    // ValidateConfigurationResponseV2 envelope) into the preserved GA ValidateConfigurationResult model.
    internal partial class ValidateConfigurationResultOperationSource : IOperationSource<ValidateConfigurationResult>
    {
        ValidateConfigurationResult IOperationSource<ValidateConfigurationResult>.CreateResult(Response response, CancellationToken cancellationToken)
        {
            using JsonDocument document = JsonDocument.Parse(response.ContentStream);
            return ValidateConfigurationResult.DeserializeValidateConfigurationResult(document.RootElement, ModelSerializationExtensions.WireOptions);
        }

        async ValueTask<ValidateConfigurationResult> IOperationSource<ValidateConfigurationResult>.CreateResultAsync(Response response, CancellationToken cancellationToken)
        {
            using JsonDocument document = await JsonDocument.ParseAsync(response.ContentStream, default, cancellationToken).ConfigureAwait(false);
            return ValidateConfigurationResult.DeserializeValidateConfigurationResult(document.RootElement, ModelSerializationExtensions.WireOptions);
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using Azure.ResourceManager.ResilienceManagement.Models;

namespace Azure.ResourceManager.ResilienceManagement
{
    // Workaround for https://github.com/Azure/typespec-azure/issues/6491
    // and https://github.com/microsoft/typespec/issues/12905.
    // Register the custom UnknownDatabaseRecoveryConfiguration proxy with the ModelReaderWriter AOT context.
    // Remove with the custom proxy after a generator upgrade emits its replacement and context registration.
    [ModelReaderWriterBuildable(typeof(UnknownDatabaseRecoveryConfiguration))]
    public partial class AzureResourceManagerResilienceManagementContext
    {
    }
}

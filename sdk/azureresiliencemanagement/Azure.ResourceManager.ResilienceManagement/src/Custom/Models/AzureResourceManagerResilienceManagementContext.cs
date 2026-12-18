// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using Azure.ResourceManager.ResilienceManagement.Models;

namespace Azure.ResourceManager.ResilienceManagement
{
    // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65628:
    // Register the custom UnknownDatabaseRecoveryConfig proxy with the ModelReaderWriter AOT context.
    [ModelReaderWriterBuildable(typeof(UnknownDatabaseRecoveryConfig))]
    public partial class AzureResourceManagerResilienceManagementContext
    {
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using Azure.ResourceManager.Confluent.Models;

namespace Azure.ResourceManager.Confluent
{
    // Legacy records are no longer generated, but still need source-generated serialization support.
    [ModelReaderWriterBuildable(typeof(SCClusterRecord))]
    [ModelReaderWriterBuildable(typeof(SCEnvironmentRecord))]
    public partial class AzureResourceManagerConfluentContext
    {
    }
}

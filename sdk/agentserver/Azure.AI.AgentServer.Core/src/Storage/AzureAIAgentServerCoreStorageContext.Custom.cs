// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.AI.AgentServer.Core.Storage
{
    // Preserve the shipped public context name and namespace; without a global emitter namespace
    // the generator derives AzureAIAgentServerCoreContext in Azure.AI.AgentServer.Core.
    [CodeGenType("AzureAIAgentServerCoreContext")]
    public partial class AzureAIAgentServerCoreStorageContext
    {
    }
}

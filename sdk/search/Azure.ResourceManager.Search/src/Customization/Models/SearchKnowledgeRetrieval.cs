// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Search.Models
{
    // Preserve the GA 1.4.0 type name while TypeSpec uses a clearer billing-plan name for future clients.
    [CodeGenType("SearchKnowledgeRetrievalBillingPlan")]
    public readonly partial struct SearchKnowledgeRetrieval
    {
    }
}

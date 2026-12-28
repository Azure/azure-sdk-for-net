// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;

namespace Azure.ResourceManager.Advisor
{
    public partial class AdvisorServiceGroupRecommendationResource
    {
        // Service group recommendation list responses can include recommendations whose data.Id is scoped
        // to an individual Azure resource rather than the service group. This constructor lets
        // AdvisorServiceGroupRecommendationCollection bind the wrapper to the service-group-scoped
        // ResourceIdentifier so subsequent Get/Update calls target the service group while preserving wire Data.
        internal AdvisorServiceGroupRecommendationResource(ArmClient client, ResourceIdentifier id, AdvisorRecommendationData data) : this(client, id)
        {
            HasData = true;
            _data = data;
        }
    }
}

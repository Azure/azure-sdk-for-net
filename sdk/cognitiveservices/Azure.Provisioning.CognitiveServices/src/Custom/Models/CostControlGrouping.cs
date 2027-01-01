// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Provisioning.CognitiveServices
{
    public partial class CostControlGrouping : IBicepValue
    {
        // The spec allows a single value for the required type property, but generation
        // leaves it unset. Assign the value until the provisioning generator initializes required
        // single-value literals.
        partial void DefineAdditionalProperties()
        {
            if (RequiredLiteralCustomization.IsInExistingResource(this))
            {
                return;
            }

            _type.Assign("AdditionalInfoKey");
        }

        bool IBicepValue.IsEmpty => RequiredLiteralCustomization.IsEmpty(this, _type);
    }
}

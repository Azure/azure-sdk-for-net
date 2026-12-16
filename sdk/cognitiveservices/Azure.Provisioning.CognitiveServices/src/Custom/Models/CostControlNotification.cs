// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Provisioning.CognitiveServices
{
    public partial class CostControlNotification : IBicepValue
    {
        // The spec allows a single value for the required operator property, but generation
        // leaves it unset. Assign the value until the provisioning generator initializes required
        // single-value literals.
        partial void DefineAdditionalProperties()
        {
            if (RequiredLiteralCustomization.IsInExistingResource(this))
            {
                return;
            }

            _operator.Assign("GreaterThanOrEqualTo");
        }

        bool IBicepValue.IsEmpty => RequiredLiteralCustomization.IsEmpty(this, _operator);
    }
}

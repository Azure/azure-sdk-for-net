// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Provisioning.CognitiveServices
{
    public partial class CostControlAction : IBicepValue
    {
        // The spec allows a single value for each of the required type and operator
        // properties, but generation leaves them unset. Assign the values until the provisioning
        // generator initializes required single-value literals.
        partial void DefineAdditionalProperties()
        {
            if (RequiredLiteralCustomization.IsInExistingResource(this))
            {
                return;
            }

            _type.Assign("Block");
            _operator.Assign("GreaterThanOrEqualTo");
        }

        bool IBicepValue.IsEmpty => RequiredLiteralCustomization.IsEmpty(this, _type, _operator);
    }
}

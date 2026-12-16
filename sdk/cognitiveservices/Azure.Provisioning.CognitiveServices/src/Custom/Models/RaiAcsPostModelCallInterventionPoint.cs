// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Provisioning.CognitiveServices
{
    public partial class RaiAcsPostModelCallInterventionPoint : IBicepValue
    {
        // The spec allows a single value for each of the required policy_target and policy_target_kind
        // properties, but generation leaves them unset. Assign the values until the provisioning
        // generator initializes required single-value literals.
        partial void DefineAdditionalProperties()
        {
            if (RequiredLiteralCustomization.IsInExistingResource(this))
            {
                return;
            }

            _policyTarget.Assign("$snap.response");
            _policyTargetKind.Assign("model_response");
        }

        bool IBicepValue.IsEmpty => RequiredLiteralCustomization.IsEmpty(this, _policyTarget, _policyTargetKind);
    }
}

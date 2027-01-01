// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Linq;
using Azure.Provisioning.Primitives;

namespace Azure.Provisioning.CognitiveServices
{
    // Supports the models that assign their required single-value literals in DefineAdditionalProperties.
    internal static class RequiredLiteralCustomization
    {
        // Values of an existing resource are only read, so they must keep referencing the deployed values.
        public static bool IsInExistingResource(ProvisionableConstruct construct)
        {
            for (ProvisionableConstruct current = construct; current != null; current = ((IBicepValue)current).Self?.Construct)
            {
                if (current is ProvisionableResource resource)
                {
                    return resource.IsExistingResource;
                }
            }

            return false;
        }

        // A model that only holds its fixed literal values isn't part of the Bicep payload. Treating it
        // as empty keeps a property read from emitting a partial object.
        public static bool IsEmpty(ProvisionableConstruct construct, params IBicepValue[] fixedValues)
        {
            BicepValueKind kind = ((IBicepValue)construct).Kind;
            if (kind != BicepValueKind.Literal)
            {
                return kind == BicepValueKind.Unset;
            }

            return construct.ProvisionableProperties.Values.All(
                property => property.IsEmpty || fixedValues.Any(fixedValue => ReferenceEquals(fixedValue, property)));
        }
    }
}

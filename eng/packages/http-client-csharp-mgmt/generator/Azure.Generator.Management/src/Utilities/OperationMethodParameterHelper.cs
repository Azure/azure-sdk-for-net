// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Generator.Management.Models;
using Azure.Generator.Management.Primitives;
using Azure.Generator.Management.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Azure.Generator.Management.Utilities
{
    internal static class OperationMethodParameterHelper
    {
        /// <summary>
        /// Builds the operation method parameters by taking parameters from the convenience method
        /// and filtering out contextual parameters that can be derived from the resource identifier.
        /// </summary>
        public static IReadOnlyList<ParameterProvider> GetOperationMethodParameters(
            InputServiceMethod serviceMethod,
            MethodProvider convenienceMethod,
            ParameterContextRegistry parameterMapping,
            TypeProvider? enclosingTypeProvider,
            bool shouldApplyLroHandling = false,
            ParameterProvider? scopeParameter = null,
            string? methodName = null)
        {
            var requiredParameters = new List<ParameterProvider>();
            var optionalParameters = new List<ParameterProvider>();
            var scopeParameterTransformed = false;

            // Add WaitUntil parameter when this method should be generated with LRO handling.
            if (shouldApplyLroHandling)
            {
                requiredParameters.Add(KnownAzureParameters.WaitUntil);
            }

            // Add scope parameter for extension-scoped non-resource methods on ArmClient
            if (scopeParameter != null)
            {
                requiredParameters.Add(scopeParameter);
                scopeParameterTransformed = true;
            }

            // Iterate through the convenience method parameters directly
            // The convenience method has already been processed by visitors (e.g., MatchConditionsHeadersVisitor)
            // and contains the correct types (e.g., MatchConditions instead of separate ifMatch/ifNoneMatch)
            foreach (var convenienceParam in convenienceMethod.Signature.Parameters)
            {
                // Skip CancellationToken - we add it at the end
                if (convenienceParam.Type.Equals(typeof(System.Threading.CancellationToken)))
                {
                    continue;
                }

                // Get the serialized name from WireInfo if available
                var serializedName = convenienceParam.WireInfo?.SerializedName;

                // Check if this is a contextual parameter (can be derived from resource ID)
                // If contextual, skip it - it will be resolved from the resource identifier
                if (serializedName != null &&
                    parameterMapping.TryGetValue(serializedName, out var mapping) &&
                    mapping.ContextualParameter is not null)
                {
                    continue;
                }

                ParameterProvider outputParameter = convenienceParam;
                if (GetResourceDataTypeOverride(enclosingTypeProvider, convenienceParam.Type) is { } resourceDataTypeOverride)
                {
                    outputParameter = RenameWithNewInstance(outputParameter, outputParameter.Name, type: resourceDataTypeOverride, preserveName: outputParameter.InputParameter?.IsExactName == true);
                }

                // Normalize body parameter names based on the type name (e.g., "patch", "details", "data", "content", or camelCase type name)
                if (convenienceParam.Location == ParameterLocation.Body)
                {
                    // Rename body parameters for Resource/ResourceCollection/MockableArmClient/MockableResource operations
                    if (enclosingTypeProvider is ResourceClientProvider or ResourceCollectionClientProvider or MockableArmClientProvider or MockableResourceProvider &&
                        (serviceMethod.Operation.HttpMethod == "PUT" || serviceMethod.Operation.HttpMethod == "POST" || serviceMethod.Operation.HttpMethod == "PATCH"))
                    {
                        var normalizedName = BodyParameterNameNormalizer.GetNormalizedBodyParameterName(outputParameter);
                        if (normalizedName != null)
                        {
                            outputParameter = RenameWithNewInstance(outputParameter, normalizedName, preserveName: true);
                        }
                    }
                }

                // Apply name transformations as needed
                // For extension-scoped operations in MockableArmClient, transform the first string parameter to ResourceIdentifier scope.
                // Override validation to AssertNotNull because the original string-based AssertNotNullOrEmpty no longer applies.
                if (enclosingTypeProvider is MockableArmClientProvider &&
                    !scopeParameterTransformed &&
                    convenienceParam.Type.Equals(typeof(string)))
                {
                    // Drop WireInfo from the synthetic "scope" parameter: it is no longer a wire-level argument
                    // (the underlying request gets its values from the ResourceIdentifier via the OperationContext),
                    // and keeping the original string parameter's WireInfo would let it collide with real wire
                    // parameters that share the serialized name "scope" in ParameterContextRegistry.
                    outputParameter = RenameWithNewInstance(outputParameter, "scope", description: $"The scope that the resource will apply against.", typeof(ResourceIdentifier), validation: ParameterValidationType.AssertNotNull, preserveWireInfo: false);
                    scopeParameterTransformed = true;
                }

                // For PUT/PATCH operations, the body parameter is always required.
                // Clear DefaultValue so that "= default" is not written in the output.
                if (convenienceParam.Location == ParameterLocation.Body &&
                    (serviceMethod.Operation.HttpMethod == "PUT" || serviceMethod.Operation.HttpMethod == "PATCH"))
                {
                    outputParameter.DefaultValue = null;
                }

                if (outputParameter.DefaultValue == null)
                {
                    requiredParameters.Add(outputParameter);
                }
                else
                {
                    optionalParameters.Add(outputParameter);
                }
            }

            optionalParameters.Add(KnownParameters.CancellationTokenParameter);

            List<ParameterProvider> parameters = [.. requiredParameters, .. optionalParameters];
            if (enclosingTypeProvider is not null && methodName is not null)
            {
                var parameterTypes = parameters.Select(p => p.Type).ToArray();
                for (int index = 0; index < parameters.Count; index++)
                {
                    var parameter = parameters[index];
                    if (parameter.Location == ParameterLocation.Body &&
                        parameter.InputParameter?.IsExactName != true &&
                        SynthesizedParameterNameHelper.GetExistingParameterName(enclosingTypeProvider, methodName, parameterTypes, index) is { } existingName)
                    {
                        parameters[index] = RenameWithNewInstance(parameter, existingName, preserveName: true);
                    }
                }
            }

            return parameters;
        }

        private static ParameterProvider RenameWithNewInstance(ParameterProvider outputParameter, string normalizedName, FormattableString? description = null, CSharpType? type = null, ParameterValidationType? validation = null, bool preserveWireInfo = true, bool preserveName = false)
        {
            ParameterProvider parameter = new(
                    name: normalizedName,
                    description: description ?? outputParameter.Description,
                    type: type ?? outputParameter.Type,
                    defaultValue: outputParameter.DefaultValue,
                    isRef: outputParameter.IsRef,
                    isOut: outputParameter.IsOut,
                    isIn: outputParameter.IsIn,
                    isParams: outputParameter.IsParams,
                    attributes: outputParameter.Attributes,
                    property: outputParameter.Property,
                    field: outputParameter.Field,
                    initializationValue: outputParameter.InitializationValue,
                    location: outputParameter.Location,
                    // When preserveWireInfo is false, pass an explicit WireInformation with an empty SerializedName
                    // rather than null. The ParameterProvider constructor defaults a null wireInfo to
                    // `new WireInformation(SerializationFormat.Default, name)`, which would re-introduce a
                    // SerializedName equal to the new parameter name (e.g. "scope") and could collide with a
                    // real wire parameter sharing that serialized name (e.g. an @query("scope")) when
                    // ParameterContextRegistry.PopulateArguments matches arguments by WireInfo.SerializedName.
                    // See issue #58484.
                    wireInfo: preserveWireInfo ? outputParameter.WireInfo : new WireInformation(SerializationFormat.Default, string.Empty),
                    validation: validation ?? outputParameter.Validation,
                    inputParameter: outputParameter.InputParameter);
            return preserveName ? SynthesizedParameterNameHelper.PreserveName(parameter) : parameter;
        }

        private static CSharpType? GetResourceDataTypeOverride(TypeProvider? enclosingTypeProvider, CSharpType type)
        {
            var resource = enclosingTypeProvider switch
            {
                ResourceClientProvider resourceClient => resourceClient,
                ResourceCollectionClientProvider collectionClient => collectionClient.Resource,
                _ => null
            };

            if (resource is not null &&
                resource.TryGetResourceDataTypeOverride(type, out var resourceDataType))
            {
                return resourceDataType;
            }

            return null;
        }
    }
}

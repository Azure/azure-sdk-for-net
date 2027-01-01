// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Primitives;
using Azure.Generator.Management.Utilities;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Azure.Generator.Management.Visitors
{
    internal class ModelFactoryVisitor : ScmLibraryVisitor
    {
        private HashSet<CSharpType>? _modelTypes;
        private HashSet<CSharpType>? _modelFactoryModelTypes;

        protected override TypeProvider? VisitType(TypeProvider type)
        {
            if (type is ModelFactoryProvider modelFactory)
            {
                var updatedMethods = new List<MethodProvider>();
                foreach (var method in modelFactory.Methods)
                {
                    var returnType = method.Signature.ReturnType;
                    if (returnType is not null && KnownManagementTypes.IsKnownManagementType(returnType))
                    {
                        continue;
                    }

                    if (returnType is not null
                        && IsModelType(returnType)
                        && !IsModelFactoryModelType(returnType))
                    {
                        updatedMethods.Add(method);
                    }
                    else if (returnType is not null && IsModelFactoryModelType(returnType))
                    {
                        // Fix ArgumentNullException XML documentation for parameters that are nullable
                        // Model factory methods should allow all parameters to be null for mocking purposes
                        FixArgumentNullExceptionXmlDoc(method);

                        // Update parameter names for specific properties
                        UpdateParameterNames(method);

                        updatedMethods.Add(method);
                    }
                }
                AddMissingLastContractModelMethods(modelFactory, updatedMethods);
                modelFactory.Update(methods: updatedMethods);
                ModelFactoryBackwardCompatHelper.FixModelFactoryConstructorCalls(modelFactory.Methods);
                return modelFactory;
            }
            return base.VisitType(type);
        }

        private void AddMissingLastContractModelMethods(ModelFactoryProvider modelFactory, List<MethodProvider> updatedMethods)
        {
            var previousMethods = modelFactory.LastContractView?.Methods;
            if (previousMethods is null || previousMethods.Count == 0)
            {
                return;
            }

            var customMethods = modelFactory.CustomCodeView?.Methods ?? [];
            var restoredOverloads = new List<(MethodProvider Method, MethodSignature PreviousSignature)>();
            foreach (var previousMethod in previousMethods)
            {
                var returnType = previousMethod.Signature.ReturnType;
                if (returnType is null
                    || KnownManagementTypes.IsKnownManagementType(returnType)
                    || IsRemovalAcceptedInBaseline(modelFactory, previousMethod.Signature)
                    || updatedMethods.Any(method => HasSameCSharpSignature(method.Signature, previousMethod.Signature))
                    || customMethods.Any(method => HasSameCSharpSignature(method.Signature, previousMethod.Signature))
                    || !ModelFactoryBackwardCompatHelper.TryCreateBackwardCompatMethod(previousMethod, modelFactory, out var restoredMethod))
                {
                    continue;
                }

                // If the only change to the factory signature is a lifted value-type leaf,
                // retain the historical signature as the primary method. Adding both
                // optional overloads would make calls that omit the leaf ambiguous.
                var replacementIndex = updatedMethods.FindIndex(current =>
                    HasOnlyLiftedValueTypeDifferences(current.Signature, previousMethod.Signature));
                if (replacementIndex >= 0 && !previousMethods.Any(previous =>
                    HasSameCSharpSignature(previous.Signature, updatedMethods[replacementIndex].Signature)))
                {
                    // This is the primary factory, not a hidden compatibility overload.
                    // Preserve the historical method's visibility attributes.
                    restoredMethod.Signature.Update(attributes: previousMethod.Signature.Attributes);
                    updatedMethods[replacementIndex] = restoredMethod;
                }
                else
                {
                    restoredOverloads.Add((restoredMethod, previousMethod.Signature));
                    updatedMethods.Add(restoredMethod);
                }
            }

            foreach (var (restoredMethod, previousSignature) in restoredOverloads)
            {
                var hasCompetingOverload = updatedMethods.Any(method => !ReferenceEquals(method, restoredMethod)
                        && method.Signature.Name == previousSignature.Name)
                    || customMethods.Any(method => method.Signature.Name == previousSignature.Name);
                if (!hasCompetingOverload)
                {
                    restoredMethod.Signature.Update(attributes: previousSignature.Attributes);
                }
                else
                {
                    // Hidden compatibility overloads require every argument (TypeSpec #11832).
                    // A sole restored primary retains its historical defaults and visibility.
                    foreach (var parameter in restoredMethod.Signature.Parameters)
                    {
                        parameter.DefaultValue = null;
                    }
                }
            }
        }

        private static bool HasOnlyLiftedValueTypeDifferences(MethodSignature current, MethodSignature previous)
        {
            return current.Name == previous.Name
                && current.Parameters.Count == previous.Parameters.Count
                && current.Parameters.Zip(previous.Parameters).All(pair =>
                    pair.First.Type.HasSamePublicType(pair.Second.Type, ignoreNullable: true))
                && current.Parameters.Zip(previous.Parameters).Any(pair =>
                    pair.First.Type.IsValueType && pair.First.Type.IsNullable && !pair.Second.Type.IsNullable);
        }

        /// <summary>
        /// Determines whether a previously shipped model factory overload must stay removed. An overload is left out
        /// when the ApiCompat baseline records its removal, or when its return type or any parameter type refers to a
        /// type whose removal the baseline already accepted. Without the second check the generator would resurrect an
        /// overload whose signature names a type that is no longer generated, producing code that does not compile.
        /// </summary>
        internal static bool IsRemovalAcceptedInBaseline(ModelFactoryProvider modelFactory, MethodSignature previousSignature)
        {
            var baseline = CodeModelGenerator.Instance.SourceInputModel?.ApiCompatBaseline;
            if (baseline is null || baseline.IsEmpty)
            {
                return false;
            }

            if (baseline.IsMethodRemovalSuppressed(
                    modelFactory.Type.FullyQualifiedName,
                    previousSignature.Name,
                    [.. previousSignature.Parameters.Select(parameter => parameter.Type)]))
            {
                return true;
            }

            return baseline.ReferencesSuppressedType(previousSignature.ReturnType)
                || previousSignature.Parameters.Any(parameter => baseline.ReferencesSuppressedType(parameter.Type));
        }

        private bool IsModelType(CSharpType type) => ContainsModelType(ModelTypes, type.WithNullable(false));

        private bool IsModelFactoryModelType(CSharpType type) => ContainsModelType(ModelFactoryModelTypes, type.WithNullable(false));

        private static bool ContainsModelType(HashSet<CSharpType> modelTypes, CSharpType type)
            => modelTypes.Contains(type) || modelTypes.Any(modelType => modelType.AreNamesEqual(type));

        private HashSet<CSharpType> ModelTypes
        {
            get
            {
                BuildModelTypes();
                return _modelTypes!;
            }
        }

        private HashSet<CSharpType> ModelFactoryModelTypes
        {
            get
            {
                BuildModelTypes();
                return _modelFactoryModelTypes!;
            }
        }

        private void BuildModelTypes()
        {
            if (_modelTypes is not null && _modelFactoryModelTypes is not null)
            {
                return;
            }

            var modelTypes = new HashSet<CSharpType>();
            var modelFactoryModelTypes = new HashSet<CSharpType>();

            foreach (var inputModel in ManagementClientGenerator.Instance.InputLibrary.InputNamespace.Models)
            {
                var model = ManagementClientGenerator.Instance.TypeFactory.CreateModel(inputModel);
                if (model is null)
                {
                    continue;
                }

                AddModelProvider(model, modelTypes, modelFactoryModelTypes);
            }

            foreach (var model in ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ModelProvider>())
            {
                AddModelProvider(model, modelTypes, modelFactoryModelTypes);
            }

            _modelTypes = modelTypes;
            _modelFactoryModelTypes = modelFactoryModelTypes;
        }

        private static void AddModelProvider(
            ModelProvider model,
            HashSet<CSharpType> modelTypes,
            HashSet<CSharpType> modelFactoryModelTypes)
        {
            var type = model.Type.WithNullable(false);
            modelTypes.Add(type);
            if (IsModelFactoryModel(model))
            {
                modelFactoryModelTypes.Add(type);
            }
        }

        private static bool IsModelFactoryModel(ModelProvider model)
        {
            // A model is a model factory model if it is public and it has at least one public property without a setter.
            return model.DeclarationModifiers.HasFlag(TypeSignatureModifiers.Public) && EnumerateAllPublicProperties(model).Any(prop => !prop.Body.HasSetter);

            IEnumerable<PropertyProvider> EnumerateAllPublicProperties(ModelProvider current)
            {
                var currentModel = current;
                foreach (var property in currentModel.Properties)
                {
                    if (property.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                    {
                        yield return property;
                    }
                }

                while (currentModel.BaseModelProvider is not null)
                {
                    currentModel = currentModel.BaseModelProvider;
                    foreach (var property in currentModel.Properties)
                    {
                        if (property.Modifiers.HasFlag(MethodSignatureModifiers.Public))
                        {
                            yield return property;
                        }
                    }
                }
            }
        }

        internal static bool HasSameCSharpSignature(MethodSignature first, MethodSignature second)
        {
            return first.Name == second.Name
                && first.Parameters.Count == second.Parameters.Count
                && first.Parameters.Zip(second.Parameters).All(pair => HasSameEmittedParameterType(
                    pair.First.Type, pair.Second.Type));
        }

        private static bool HasSameEmittedParameterType(CSharpType first, CSharpType second)
        {
            // Last-contract types can differ from generated types in metadata such as
            // IsFrameworkType or IsStruct while emitting the same C# type name. Neither
            // distinction permits a second method with the same parameter signature.
            // Nullable<T> does create a distinct overload; reference annotations do not.
            return first.FullyQualifiedName == second.FullyQualifiedName
                && (first.IsNullable == second.IsNullable || (!first.IsValueType && !second.IsValueType))
                && first.Arguments.Count == second.Arguments.Count
                && first.Arguments.Zip(second.Arguments).All(pair => HasSameEmittedParameterType(
                    pair.First, pair.Second));
        }

        private void FixArgumentNullExceptionXmlDoc(MethodProvider method)
        {
            // Model factory methods are for mocking and should not have ArgumentNullException validation
            // The method implementation uses ternary operators to handle null values gracefully
            // Remove any ArgumentNullException documentation by clearing the exceptions list
            if (method.XmlDocs != null)
            {
                // Clear exceptions to remove ArgumentNullException documentation
                method.XmlDocs.Update(exceptions: Array.Empty<XmlDocExceptionStatement>());
            }
        }

        private void UpdateParameterNames(MethodProvider method)
        {
            if (PreservePreviousParameterNames(method))
            {
                // Update the method signature to refresh documentation after parameter renames.
                method.Update(signature: method.Signature);
            }
        }

        private static bool PreservePreviousParameterNames(MethodProvider method)
        {
            var previousMethods = method.EnclosingType.LastContractView?.Methods;
            if (previousMethods is null || previousMethods.Count == 0)
            {
                return false;
            }

            var previousMethod = previousMethods.FirstOrDefault(previous => MethodSignature.MethodSignatureComparer.Equals(method.Signature, previous.Signature));
            if (previousMethod is null)
            {
                return false;
            }

            var currentParameters = method.Signature.Parameters;
            var previousParameters = previousMethod.Signature.Parameters;
            if (currentParameters.Count != previousParameters.Count)
            {
                return false;
            }

            var updated = false;
            var currentParameterNames = currentParameters.Select(parameter => parameter.Name).ToHashSet(StringComparer.Ordinal);
            for (int i = 0; i < currentParameters.Count; i++)
            {
                var previousName = previousParameters[i].Name;
                var currentParameter = currentParameters[i];
                if (string.IsNullOrEmpty(previousName) || currentParameter.Name == previousName)
                {
                    continue;
                }

                if (currentParameterNames.Contains(previousName))
                {
                    continue;
                }

                currentParameterNames.Remove(currentParameter.Name);
                currentParameter.Update(name: previousName);
                currentParameterNames.Add(previousName);
                updated = true;
            }

            return updated;
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Primitives;
using Azure.Generator.Management.Utilities;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Visitors
{
    internal class FlattenPropertyVisitor : ScmLibraryVisitor
    {
        private static CSharpType WirePathAttributeType => ManagementClientGenerator.Instance.OutputLibrary.WirePathAttributeDefinition.Type;

        // Drop any WirePath attribute that may be attached to the inner property (e.g., copied verbatim from a
        // customization partial class). When a property is flattened, its wire path changes (e.g., "left" becomes
        // "properties.left"), so any WirePath attribute copied from the inner property is stale and incorrect.
        // WirePathVisitor will add the correct combined wire-path attribute on the flattened property after it
        // is created; keeping the original attribute here can cause duplicate or malformed attributes.
        internal static IReadOnlyList<AttributeStatement> FilterAttributesForFlatten(IReadOnlyList<AttributeStatement> attributes)
        {
            if (attributes is null || attributes.Count == 0)
            {
                return attributes ?? [];
            }
            var wirePathType = WirePathAttributeType;
            return [.. attributes.Where(a => !IsWirePathAttribute(a, wirePathType))];
        }

        internal static bool IsWirePathAttribute(AttributeStatement attribute, CSharpType wirePathType)
        {
            // Resolving AttributeStatement.Type walks through Data!.AttributeClass!.GetCSharpType(); for
            // source-parsed attributes that fail to bind (e.g., the attribute type is not visible to the
            // customization compilation), that chain can throw. Fall through to a best-effort name compare
            // using whatever we can safely read.
            CSharpType? type = null;
            try
            {
                type = attribute.Type;
            }
            catch
            {
                return false;
            }

            if (type is null)
            {
                return false;
            }

            if (type.Equals(wirePathType))
            {
                return true;
            }
            // Source-parsed attributes (from a customization partial class) may have a different CSharpType
            // instance, so fall back to a name comparison.
            var name = type.Name;
            return name == wirePathType.Name || name == "WirePath";
        }

        protected override TypeProvider? VisitType(TypeProvider type)
        {
            if (type is ModelProvider model)
            {
                // If this model type has already been flattened, we don't need to flatten it again.
                if (!_flattenedModelTypes.ContainsKey(model.Type))
                {
                    FlattenModel(model);
                }
            }
            return base.VisitType(type);
        }

        protected override TypeProvider? PostVisitType(TypeProvider type)
        {
            if (type is ModelFactoryProvider modelFactory)
            {
                // If this is a model factory, we need to ensure that the flattened properties are also included in the factory methods.
                UpdateModelFactory(modelFactory);
            }

            return base.PostVisitType(type);
        }

        private void UpdateModelFactory(ModelFactoryProvider modelFactory)
        {
            // Update primary methods (replace 'properties' param with flattened params, fix body)
            foreach (var method in modelFactory.Methods)
            {
                var returnType = method.Signature.ReturnType;
                if (returnType is not null && TryGetFlattenPropertyInfo(returnType, out var propertyNameMap))
                {
                    UpdateModelFactoryMethod(method, propertyNameMap);
                }
            }
        }

        /// <summary>
        /// Checks if a property has the [Obsolete] attribute. Properties marked obsolete
        /// in custom code (partial classes) should be skipped during flattening to avoid
        /// generating code that references obsolete members, which causes CS0618 warnings.
        /// </summary>
        internal static bool IsObsoleteProperty(PropertyProvider property)
        {
            return property.Attributes.Any(a =>
                a.Type is { IsFrameworkType: true } && a.Type.FrameworkType == typeof(System.ObsoleteAttribute));
        }

        private static bool IsPublicModelProperty(PropertyProvider property)
        {
            return property.Modifiers.HasFlag(MethodSignatureModifiers.Public)
                && IsEffectiveModelProperty(property);
        }

        private static bool IsEffectiveModelProperty(PropertyProvider property)
            => !IsObsoleteProperty(property)
                && !IsJsonPatchProperty(property)
                && !property.Modifiers.HasFlag(MethodSignatureModifiers.Static);

#pragma warning disable SCME0001 // JsonPatch is experimental.
        private static bool IsJsonPatchProperty(PropertyProvider property)
            => property.Type.Equals(typeof(System.ClientModel.Primitives.JsonPatch));
#pragma warning restore SCME0001

        private static bool IsFlattenableProperty(PropertyProvider property)
            => IsPublicModelProperty(property) && property.WireInfo is not null;

        private bool TryGetFlattenPropertyInfo(CSharpType returnType, [NotNullWhen(true)] out Dictionary<string, List<FlattenPropertyInfo>>? propertyNameMap)
        {
            Dictionary<string, List<FlattenPropertyInfo>>? mergedPropertyNameMap = null;
            var currentType = returnType;
            var foundFlattenedProperties = false;
            var visited = new HashSet<CSharpType>(new CSharpTypeNameComparer());

            void MergeFlattenedProperties(Dictionary<string, List<FlattenPropertyInfo>> source)
            {
                mergedPropertyNameMap ??= new Dictionary<string, List<FlattenPropertyInfo>>();
                foreach (var (parameterName, flattenInfoList) in source)
                {
                    if (mergedPropertyNameMap.TryGetValue(parameterName, out var existing))
                    {
                        existing.AddRange(flattenInfoList);
                    }
                    else
                    {
                        mergedPropertyNameMap[parameterName] = [.. flattenInfoList];
                    }
                }

                foundFlattenedProperties = true;
            }
            // Walk up the inheritance chain because flattened properties can come from
            // both the current leaf model and any ancestor model in the hierarchy.
            ModelProvider? currentModel;
            do
            {
                // Guard against cycles in the BaseType chain (e.g., ResourceData → ResourceData
                // when a Custom/ partial class forces a plain model to inherit from ResourceData
                // and KnownManagementTypes maps multiple TypeSpec types to the same CSharpType).
                if (!visited.Add(currentType))
                {
                    break;
                }

                if (_flattenedModelTypes.TryGetValue(currentType, out var value))
                {
                    MergeFlattenedProperties(value);
                }

                currentModel = ManagementClientGenerator.Instance.TypeFactory.CSharpTypeMap.TryGetValue(currentType, out var typeProvider)
                    && typeProvider is ModelProvider model
                    && model.BaseType is not null
                    ? model
                    : null;

                if (currentModel is not null)
                {
                    currentType = currentModel.BaseType!;
                }
            }
            while (currentModel is not null);

            propertyNameMap = mergedPropertyNameMap;
            return foundFlattenedProperties;
        }

        private void UpdateModelFactoryMethod(MethodProvider method, Dictionary<string, List<FlattenPropertyInfo>> propertyNameMap)
        {
            var parameterMap = new Dictionary<ParameterProvider, ParameterProvider>();
            var updatedParameters = new List<ParameterProvider>(method.Signature.Parameters.Count);
            var updated = false;
            foreach (var parameter in method.Signature.Parameters)
            {
                if (propertyNameMap.TryGetValue(parameter.Name, out var value))
                {
                    updated = true;
                    foreach (var (flattenedProperty, _) in value)
                    {
                        // If the flattened property is a value type, we need to ensure that we handle the nullability correctly.
                        var propertyParameter = flattenedProperty.AsParameter;

                        // Skip if we've already processed this parameter (can happen when multiple flattened properties share the same underlying parameter)
                        if (parameterMap.ContainsKey(propertyParameter))
                        {
                            continue;
                        }

                        // The same parameter is used in public constructor, we need a new copy for model factory method with different nullability.
                        // When the flattened property was lifted (wrapper is optional), the model factory
                        // parameter is nullable so callers can omit it when mocking — regardless of
                        // whether the inner is a value type or a reference type.
                        // Always start from InputType so collections become IEnumerable<T> in the
                        // factory signature (preserves the long-standing factory-collection convention).
                        var liftedToNullable = (flattenedProperty as Primitives.FlattenedPropertyProvider)?.IsLiftedToNullable == true;
                        var newParamType = liftedToNullable
                            ? propertyParameter.Type.InputType.WithNullable(true)
                            : propertyParameter.Type.InputType;
                        var updatedParameter = new ParameterProvider(propertyParameter.Name, propertyParameter.Description, newParamType, propertyParameter.DefaultValue,
                            propertyParameter.IsRef, propertyParameter.IsOut, propertyParameter.IsIn, propertyParameter.IsParams, propertyParameter.Attributes, propertyParameter.Property,
                            propertyParameter.Field, propertyParameter.InitializationValue, propertyParameter.Location, propertyParameter.WireInfo, propertyParameter.Validation);

                        updatedParameter.DefaultValue = Default; // Ensure that the default value is set to null for nullable types

                        parameterMap.Add(propertyParameter, updatedParameter);
                        updatedParameters.Add(updatedParameter);
                    }
                }
                else
                {
                    updatedParameters.Add(parameter);
                }
            }
            if (updated)
            {
                method.Signature.Update(parameters: updatedParameters);

                // The model factory method return a new instance of the model type, update the constructor arguments with the flattened properties of internalized properties.
                if (method.BodyStatements is not null)
                {
                    var updatedBodyStatements = new List<MethodBodyStatement>();
                    foreach (var statement in method.BodyStatements)
                    {
                        // If the statement is returning a NewInstanceExpression, we need to update its parameters with the flattened properties.
                        if (statement is ExpressionStatement expressionStatement && (expressionStatement.Expression as KeywordExpression)?.Expression is NewInstanceExpression newInstanceExpression)
                        {
                            // We need to update the parameters of the new instance expression with the flattened properties, the key is property name.
                            var updatedInstanceParameters = new List<ValueExpression>(newInstanceExpression.Parameters.Count);
                            foreach (var parameter in newInstanceExpression.Parameters)
                            {
                                if (parameter is VariableExpression variable && propertyNameMap.TryGetValue(variable.Declaration.RequestedName, out var value))
                                {
                                    // Flatten the property to the new instance parameters
                                    // If the property is null, we need to ensure that we create a new instance of the model type.
                                    // If the property is not null, we can use the existing value.
                                    var ctorParams = BuildConstructorParameters(variable.Type, value, parameterMap);
                                    if (ctorParams is not null)
                                    {
                                        var condition = BuildConditionExpression(value, parameterMap);
                                        if (condition is null)
                                        {
                                            // No nullable params to test (e.g., all flattened leaves are required value types) -
                                            // always construct the parent.
                                            updatedInstanceParameters.Add(New.Instance(variable.Type, ctorParams));
                                        }
                                        else
                                        {
                                            updatedInstanceParameters.Add(
                                            new TernaryConditionalExpression(
                                                condition,
                                                Default,
                                                New.Instance(variable.Type, ctorParams)));
                                        }
                                    }
                                    else
                                    {
                                        // Type not found in CSharpTypeMap, fall back to default to avoid referencing a removed parameter
                                        updatedInstanceParameters.Add(Default);
                                    }
                                }
                                else
                                {
                                    updatedInstanceParameters.Add(parameter);
                                }
                            }
                            updatedBodyStatements.Add(Return(New.Instance(newInstanceExpression.Type!, updatedInstanceParameters)));
                        }
                        else
                        {
                            updatedBodyStatements.Add(statement);
                        }
                    }
                    method.Update(signature: method.Signature, bodyStatements: updatedBodyStatements);
                }
            }
        }

        private static ValueExpression? BuildConditionExpression(List<FlattenPropertyInfo> flattenedProperties, IReadOnlyDictionary<ParameterProvider, ParameterProvider>? parameterMap = null, bool publicConstructor = false)
        {
            // Whether the wrapper that owns these flattened leaves is optional. When the wrapper
            // is required, we must always construct it (returning null here makes
            // UpdateModelFactoryMethod emit unconditional construction). When the wrapper is
            // optional, every leaf is lifted to nullable in the model-factory signature, so we
            // gate construction on "all leaves are null".
            // For the public constructor path we still want the legacy behaviour of skipping
            // non-nullable params (a required leaf in a public ctor cannot be null), so this
            // wrapper-required short-circuit only applies to the model-factory path.
            var wrapperIsOptional = flattenedProperties.Any(p =>
                (p.FlattenedProperty as Primitives.FlattenedPropertyProvider)?.IsLiftedToNullable == true);
            if (!publicConstructor && !wrapperIsOptional)
            {
                return null;
            }

            ScopedApi<bool>? result = null;
            foreach (var (flattenProperty, _) in flattenedProperties)
            {
                var propertyParameter = flattenProperty.AsParameter;
                var effectiveParameter = (parameterMap is not null && parameterMap.TryGetValue(propertyParameter, out var updatedParameter))
                    ? updatedParameter
                    : propertyParameter;

                // A non-nullable parameter (e.g. a required value type kept as `T` in the
                // public constructor) can never be null, so it must not appear in the
                // "all params null → default the parent" guard.
                if (!effectiveParameter.Type.IsNullable)
                {
                    continue;
                }

                if (result is null)
                {
                    result = effectiveParameter.Is(Null);
                }
                else
                {
                    result = result.And(effectiveParameter.Is(Null));
                }
            }
            return result;
        }

        // Use the flattened property as the parameter, if it is an overridden value type, we need to use the Value property.
        private ValueExpression[]? BuildConstructorParameters(CSharpType propertyType, List<FlattenPropertyInfo> flattenedProperties, IReadOnlyDictionary<ParameterProvider, ParameterProvider>? parameterMap = null, bool publicConstructor = false)
        {
            if (!TryGetModelProvider(propertyType, out var propertyModelType))
            {
                return null;
            }
            var constructorParameters = publicConstructor
                ? propertyModelType.Constructors.First(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)).Signature.Parameters
                : propertyModelType.FullConstructor.Signature.Parameters;

            var parameters = new List<ValueExpression>();
            var additionalPropertyIndex = GetAdditionalPropertyIndex();
            var usedFlattenedPropertyIndices = new HashSet<int>();
            for (int fullConstructorParameterIndex = 0; fullConstructorParameterIndex < constructorParameters.Count; fullConstructorParameterIndex++)
            {
                if (fullConstructorParameterIndex == additionalPropertyIndex)
                {
                    // If the additionalProperties parameter exists, we need to pass a new instance for it.
                    parameters.Add(Null);
                    continue;
                }

                var constructorParameter = constructorParameters[fullConstructorParameterIndex];
                var constructorParameterType = constructorParameter.Type;

                // First, try to find a match by name (ignoring case) in all unused flattened properties
                var nameMatchIndex = -1;
                for (int i = 0; i < flattenedProperties.Count; i++)
                {
                    if (!usedFlattenedPropertyIndices.Contains(i) &&
                        string.Equals(constructorParameter.Name, flattenedProperties[i].FlattenedProperty.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        nameMatchIndex = i;
                        break;
                    }
                }

                if (nameMatchIndex >= 0)
                {
                    // Found a name match - use that flattened property
                    var (flattenedProperty, _) = flattenedProperties[nameMatchIndex];
                    var propertyParameter = flattenedProperty.AsParameter;
                    var parameter = (parameterMap is not null && parameterMap.TryGetValue(propertyParameter, out var updatedParameter)
                        ? updatedParameter
                        : propertyParameter);

                    // TODO: Ideally we could just call parameter.ToPublicInputParameter() to build the input type parameter, which is not working properly
                    // update the parameter type to match the constructor parameter type for now
                    parameter.Update(type: parameter.Type.InputType);

                    parameters.Add(parameter.Type.IsValueType && parameter.Type.IsNullable && !constructorParameterType.IsNullable
                        ? parameter.Invoke(nameof(Nullable<int>.GetValueOrDefault))
                        : NeedNullCoalesce(parameter) ? parameter.NullCoalesce(New.Instance(ManagementClientGenerator.Instance.TypeFactory.ListInitializationType.MakeGenericType(parameter.Type.Arguments))).ToList() : parameter);

                    usedFlattenedPropertyIndices.Add(nameMatchIndex);
                }
                else
                {
                    // No name match found, try to match by type with unused flattened properties
                    var typeMatchIndex = -1;
                    for (int i = 0; i < flattenedProperties.Count; i++)
                    {
                        if (usedFlattenedPropertyIndices.Contains(i))
                        {
                            continue;
                        }
                        var flattenedPropertyType = flattenedProperties[i].FlattenedProperty.Type;
                        if (constructorParameterType.AreNamesEqual(flattenedPropertyType?.InputType) ||
                            constructorParameterType.AreNamesEqual(flattenedPropertyType))
                        {
                            typeMatchIndex = i;
                            break;
                        }
                    }

                    if (typeMatchIndex >= 0)
                    {
                        var (flattenedProperty, _) = flattenedProperties[typeMatchIndex];
                        var propertyParameter = flattenedProperty.AsParameter;
                        var parameter = (parameterMap is not null && parameterMap.TryGetValue(propertyParameter, out var updatedParameter)
                            ? updatedParameter
                            : propertyParameter);

                        // TODO: Ideally we could just call parameter.ToPublicInputParameter() to build the input type parameter, which is not working properly
                        // update the parameter type to match the constructor parameter type for now
                        parameters.Add(parameter.Type.IsValueType && parameter.Type.IsNullable && !constructorParameterType.IsNullable
                            ? parameter.Invoke(nameof(Nullable<int>.GetValueOrDefault))
                            : NeedNullCoalesce(parameter) ? parameter.NullCoalesce(New.Instance(ManagementClientGenerator.Instance.TypeFactory.ListInitializationType.MakeGenericType(parameter.Type.Arguments))).ToList() : parameter);

                        usedFlattenedPropertyIndices.Add(typeMatchIndex);
                    }
                    else
                    {
                        // This is a nested flattened property case - the constructor parameter is a complex type
                        // We need to find the correct internal property by matching the constructor parameter name,
                        // then recursively collect all nested flattened properties for that specific internal property
                        if (TryGetFlattenedModelType(propertyType, out var propertyNameMap))
                        {
                            // Try to match the constructor parameter name with an internal property name
                            if (propertyNameMap.TryGetValue(constructorParameter.Name, out var list) && list.Count > 0)
                            {
                                // Found the internal property by name, now collect all nested flattened properties
                                // that correspond to this internal property from the current flattened properties list
                                // Note: list.Count > 0 check above ensures list[0] is safe to access
                                var internalProperty = list[0].InternalProperty;
                                var innerFlattenedProperties = CollectNestedFlattenedProperties(internalProperty, flattenedProperties);

                                if (innerFlattenedProperties.Count > 0)
                                {
                                    var innerParameters = BuildConstructorParameters(constructorParameterType, innerFlattenedProperties, parameterMap);
                                    if (innerParameters is not null)
                                    {
                                        parameters.Add(New.Instance(constructorParameterType, innerParameters));
                                    }
                                    else
                                    {
                                        parameters.Add(Default.CastTo(constructorParameterType));
                                    }
                                }
                                else
                                {
                                    // If innerFlattenedProperties is empty, we still need to add a parameter
                                    // to maintain the correct parameter count for the constructor.
                                    // This can happen when the nested model has no required properties, and all
                                    // flattened properties are optional.
                                    // Use Default.CastTo to handle both value types and reference types correctly.
                                    parameters.Add(Default.CastTo(constructorParameterType));
                                }
                            }
                            else
                            {
                                // Constructor parameter not found in propertyNameMap, add default as parameter
                                // Use Default.CastTo to handle both value types and reference types correctly.
                                parameters.Add(Default.CastTo(constructorParameterType));
                            }
                        }
                        else
                        {
                            // propertyType not found in _flattenedModelTypes, add default as parameter
                            // Use Default.CastTo to handle both value types and reference types correctly.
                            parameters.Add(Default.CastTo(constructorParameterType));
                        }
                    }
                }
            }

            // If the additionalProperties parameter is missing at the end, we need to pass a new instance for it.
            if (parameters.Count < constructorParameters.Count && additionalPropertyIndex == constructorParameters.Count - 1)
            {
                parameters.Add(Null);
            }
            return parameters.ToArray();

            int GetAdditionalPropertyIndex()
            {
                var additionalPropertyIndex = -1;
                for (var index = 0; index < constructorParameters.Count; index++)
                {
                    if (constructorParameters[index].Name.Equals("additionalBinaryDataProperties"))
                    {
                        additionalPropertyIndex = index;
                        break;
                    }
                }
                return additionalPropertyIndex;
            }

            bool NeedNullCoalesce(ParameterProvider parameter)
                => (!publicConstructor || parameter.Type.IsNullable) && IsNonReadOnlyMemoryList(parameter);

            bool IsNonReadOnlyMemoryList(ParameterProvider parameter) =>
                parameter.Type is { IsList: true, IsReadOnlyMemory: false };
        }

        // This dictionary holds the flattened model types, where the key is the CSharpType of the model and the value is a dictionary of property names to flattened PropertyProvider.
        // So that, we can use this to update the model factory methods later.
        private readonly Dictionary<CSharpType, Dictionary<string, List<FlattenPropertyInfo>>> _flattenedModelTypes = new(new CSharpTypeNameComparer());
        private readonly Dictionary<FlattenedSetterCacheKey, bool> _flattenedIntoParentWithLastContractSetterCache = [];
        private readonly HashSet<CSharpType> _visitedModelTypes = new();
        private void FlattenModel(ModelProvider model)
        {
            if (_visitedModelTypes.Contains(model.Type))
            {
                // already visiting this model type, we have a cycle, return
                return;
            }
            _visitedModelTypes.Add(model.Type);

            // Ensure base model types are flattened first so that inherited properties
            // are in their final state (e.g., safe-flattened single-property models become internal)
            // before this model processes them via GetAllProperties.
            if (model.BaseModelProvider is ModelProvider baseModel && !_flattenedModelTypes.ContainsKey(baseModel.Type))
            {
                FlattenModel(baseModel);
            }

            var isFlattenProperty = false;
            var isSafeFlatten = false;
            var propertyMap = new Dictionary<PropertyProvider, List<FlattenPropertyInfo>>();
            foreach (var internalProperty in model.Properties.Concat(model.CustomCodeView?.Properties ?? []))
            {
                // only flatten complex type properties
                var propertyType = internalProperty.Type;
                if (!TryGetModelProvider(propertyType, out var modelProvider))
                {
                    continue;
                }

                // we need to flatten the inner property type first if its type is also a model type
                if (!propertyType.IsFrameworkType && !_flattenedModelTypes.ContainsKey(propertyType) && propertyType != model.Type)
                {
                    FlattenModel(modelProvider);
                }

                var innerProperties = PropertyHelpers.GetAllProperties(modelProvider);

                // handle `@flattenProperty`
                // Use name-based matching instead of reference equality because custom code
                // may override the property, creating a different PropertyProvider instance
                // than the one cached in OutputFlattenPropertyMap.
                if (ManagementClientGenerator.Instance.OutputLibrary.OutputFlattenPropertyMap.TryGetValue(model, out var propertiesToFlatten) && propertiesToFlatten.Any(p => p.Name == internalProperty.Name))
                {
                    isFlattenProperty = true;
                    PropertyFlatten(model, modelProvider, innerProperties, propertyMap, internalProperty);
                    continue;
                }
                // safe flatten single property
                else
                {
                    // A wrapper property that was public in the GA contract must remain public. Safe flattening
                    // would internalize it and replace it with its child, changing the shipped API shape.
                    if (ShouldPreserveLastContractProperty(model, internalProperty))
                    {
                        continue;
                    }

                    // Count independent instance properties, but do not count a backing wrapper
                    // again when its data is already represented by flattened properties.
                    var flattenedWrappers = innerProperties.OfType<FlattenedPropertyProvider>()
                        .Select(p => p.FlattenedProperty).ToHashSet();
                    var effectiveProperties = innerProperties
                        .Where(p => IsEffectiveModelProperty(p) && !flattenedWrappers.Contains(p)).ToArray();
                    if (effectiveProperties.Length != 1 || !IsFlattenableProperty(effectiveProperties[0]))
                    {
                        continue;
                    }

                    // skip if internal property type is base abstract discriminator model
                    if (modelProvider.DeclarationModifiers.HasFlag(TypeSignatureModifiers.Abstract))
                    {
                        continue;
                    }

                    // skip if internal property type is a discriminator base model (has a discriminator property),
                    // because flattening would make the base type internal, breaking the polymorphic hierarchy
                    if (innerProperties.Any(p => p.IsDiscriminator))
                    {
                        continue;
                    }

                    // skip if the inner model opts out of safe-flatten via
                    // @@clientOption(InnerModel, "disable-safe-flatten", true, "csharp")
                    if (ManagementClientGenerator.Instance.OutputLibrary.SafeFlattenDisabledModels.Contains(modelProvider))
                    {
                        continue;
                    }

                    isSafeFlatten = SafeFlatten(model, innerProperties, propertyMap, internalProperty, modelProvider);
                }
            }

            foreach (var (wrapper, flattened) in propertyMap)
            {
                PreserveOptionalCollectionWrapper(model, wrapper, flattened);
            }

            var propertyNameMap = propertyMap.ToDictionary(kvp => kvp.Key.Name.ToVariableName(), kvp => kvp.Value);

            if (isSafeFlatten || isFlattenProperty)
            {
                var flattenedProperties = propertyMap.Values.SelectMany(x => x.Select(item => item.FlattenedProperty));
                model.Update(properties: [.. model.Properties, .. flattenedProperties]);
                _flattenedModelTypes.Add(model.Type, propertyNameMap);
            }

            // A derived model can flatten properties of its own while also inheriting a
            // flattened constructor parameter. Transform both sets together so its base
            // initializer agrees with the flattened base constructor.
            if (TryGetFlattenPropertyInfo(model.Type, out var constructorPropertyNameMap))
            {
                UpdatePublicConstructor(model, constructorPropertyNameMap);
            }
        }

        private static bool IsTrackableCollection(CSharpType type)
            => type is { IsCollection: true, IsReadOnlyMemory: false };

        private static bool HasAccessibleParameterlessConstructor(ModelProvider model)
            => model.Constructors.Concat(model.SerializationProviders.SelectMany(p => p.Constructors))
                .Any(c => c.Signature.Parameters.Count == 0 &&
                    (c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public) || c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Internal)));

        private static bool TryGetFlattenedWrapperModel(ModelProvider model, PropertyProvider wrapper, [NotNullWhen(true)] out ModelProvider? wrapperModel)
        {
            if (model.Properties.Contains(wrapper) &&
                model.CustomCodeView?.Properties.Any(p => p.Name == wrapper.Name) != true &&
                TryGetModelProvider(wrapper.Type, out wrapperModel) &&
                !wrapperModel.DeclarationModifiers.HasFlag(TypeSignatureModifiers.Abstract) &&
                HasAccessibleParameterlessConstructor(wrapperModel))
            {
                return true;
            }

            wrapperModel = null;
            return false;
        }

        private static void PreserveOptionalCollectionWrapper(ModelProvider model, PropertyProvider wrapper, List<FlattenPropertyInfo> flattened)
        {
            if (TryInitializeOutputOnlyRequiredCollectionWrapper(model, wrapper, flattened))
            {
                return;
            }

            if (wrapper.WireInfo?.IsRequired != false ||
                wrapper.Body is not AutoPropertyBody { InitializationExpression: null } autoBody ||
                !TryGetFlattenedWrapperModel(model, wrapper, out var wrapperModel))
            {
                return;
            }

            var leaves = flattened.Select(info => info.FlattenedProperty).OfType<FlattenedPropertyProvider>().ToArray();
            var collections = leaves.Where(leaf => IsTrackableCollection(leaf.Type)).ToArray();
            if (collections.Length == 0)
            {
                return;
            }

            var backingName = "_flattened" + wrapper.Name;
            var hasWrapperName = "_hasFlattened" + wrapper.Name;
            if (model.Fields.Any(f => f.Name == backingName || f.Name == hasWrapperName))
            {
                return;
            }

            var backing = This.Property(backingName);
            var hasWrapper = This.Property(hasWrapperName).As<bool>();
            model.Update(fields:
            [
                .. model.Fields,
                new FieldProvider(FieldModifiers.Private, wrapper.Type, backingName, model),
                new FieldProvider(FieldModifiers.Private, typeof(bool), hasWrapperName, model)
            ]);

            wrapper.Update(body: BuildOptionalWrapperPropertyBody(backing, hasWrapper, collections, autoBody));
            UpdatePropagateSetForLazyWrapper(model, wrapper, backing, hasWrapper);
            UpdateFlattenedLeavesForLazyWrapper(leaves, wrapperModel, backing, hasWrapper);
        }

        private static bool TryInitializeOutputOnlyRequiredCollectionWrapper(ModelProvider model, PropertyProvider wrapper, List<FlattenPropertyInfo> flattened)
        {
            // Output-only intermediate models have no public constructor for the existing
            // required-wrapper initialization path. Initialize their required collection
            // wrapper for default construction; the full constructor still overwrites it.
            if (wrapper.WireInfo?.IsRequired != true ||
                wrapper.Body is not AutoPropertyBody { HasSetter: false, InitializationExpression: null } requiredBody ||
                model.Constructors.Any(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)) ||
                !flattened.Any(info => IsTrackableCollection(info.FlattenedProperty.Type)) ||
                !TryGetFlattenedWrapperModel(model, wrapper, out var requiredModel))
            {
                return false;
            }

            wrapper.Update(body: requiredBody with { InitializationExpression = New.Instance(requiredModel.Type) });
            return true;
        }

        private static MethodPropertyBody BuildOptionalWrapperPropertyBody(
            ValueExpression backing,
            ScopedApi<bool> hasWrapper,
            FlattenedPropertyProvider[] collections,
            AutoPropertyBody autoBody)
        {
            var definedCollections = collections.Select(leaf =>
            {
                var collection = backing.Property(leaf.OriginalProperty.Name);
                return collection.IsNot(Null).And(Static<OptionalDefinition>().Invoke("IsCollectionDefined", [collection]).As<bool>());
            }).Aggregate((left, right) => left.Or(right));

            var isPresent = hasWrapper.Or(backing.IsNot(Null).And(definedCollections));
            return new MethodPropertyBody(
                new MethodBodyStatement[]
                {
                    new IfStatement(isPresent) { Return(backing) },
                    Return(Null)
                },
                new MethodBodyStatement[]
                {
                    backing.Assign(Value).Terminate(),
                    hasWrapper.Assign(Value.IsNot(Null)).Terminate()
                },
                autoBody.HasSetter ? autoBody.SetterModifiers : MethodSignatureModifiers.Private);
        }

        private static void UpdatePropagateSetForLazyWrapper(
            ModelProvider model,
            PropertyProvider wrapper,
            ValueExpression backing,
            ScopedApi<bool> hasWrapper)
        {
            // Patch propagation must see a lazily created wrapper that was previously returned to the
            // caller; otherwise a patch recorded on the parent can hide later collection mutations.
            foreach (var propagateSet in model.SerializationProviders.SelectMany(p => p.Methods)
                .Where(m => m.Signature.Name == "PropagateSet" && m.Signature.Parameters.Count > 0 && m.BodyStatements is not null))
            {
                var localPath = propagateSet.Signature.Parameters[0].Invoke("SliceToStartOfPropertyName");
                var matchesWrapper = localPath.Invoke("StartsWith", LiteralU8(wrapper.WireInfo!.SerializedName)).As<bool>();
                var promote = new IfStatement(Not(hasWrapper).And(backing.IsNot(Null)).And(matchesWrapper))
                {
                    hasWrapper.Assign(True).Terminate()
                };
                propagateSet.Update(bodyStatements: new MethodBodyStatement[] { promote, propagateSet.BodyStatements! });
            }
        }

        private static void UpdateFlattenedLeavesForLazyWrapper(
            FlattenedPropertyProvider[] leaves,
            ModelProvider wrapperModel,
            ValueExpression backing,
            ScopedApi<bool> hasWrapper)
        {
            foreach (var leaf in leaves)
            {
                if (IsTrackableCollection(leaf.Type) && leaf.Body is MethodPropertyBody collectionBody)
                {
                    var innerName = leaf.OriginalProperty.Name;
                    var setter = collectionBody.Setter is not null
                        ? PrependLazyWrapperPromotion(collectionBody.Setter, backing, hasWrapper, guardNullableValue: false)
                        : null;
                    leaf.Update(body: new MethodPropertyBody(new MethodBodyStatement[]
                    {
                        backing.Assign(New.Instance(wrapperModel.Type), nullCoalesce: true).Terminate(),
                        Return(backing.Property(innerName))
                    }, setter, collectionBody.SetterModifiers));
                }
                else if (leaf.Body is MethodPropertyBody { Setter: not null } body)
                {
                    var guardNullableValue = leaf.Type.IsNullable && leaf.OriginalProperty.Type.IsValueType && !leaf.OriginalProperty.Type.IsNullable;
                    leaf.Update(body: new MethodPropertyBody(
                        body.Getter,
                        PrependLazyWrapperPromotion(body.Setter, backing, hasWrapper, guardNullableValue),
                        body.SetterModifiers));
                }
            }
        }

        private static MethodBodyStatement PrependLazyWrapperPromotion(
            MethodBodyStatement setter,
            ValueExpression backing,
            ScopedApi<bool> hasWrapper,
            bool guardNullableValue)
        {
            MethodBodyStatement promote = new IfStatement(Not(hasWrapper).And(backing.IsNot(Null)))
            {
                hasWrapper.Assign(True).Terminate()
            };
            if (guardNullableValue)
            {
                promote = new IfStatement(Value.Property(nameof(Nullable<int>.HasValue))) { promote };
            }
            return new MethodBodyStatement[] { promote, setter };
        }

        private void PropertyFlatten(ModelProvider model, ModelProvider propertyModel, IReadOnlyList<PropertyProvider> innerProperties, Dictionary<PropertyProvider, List<FlattenPropertyInfo>> propertyMap, PropertyProvider internalProperty)
        {
            foreach (var innerProperty in innerProperties)
            {
                if (!IsFlattenableProperty(innerProperty))
                {
                    continue;
                }
                UpdateFlattenTypeCollectionProperty(internalProperty, innerProperty, model);
                // flatten the property to public and associate it with the internal property
                var (_, includeGetterNullCheck, _) = PropertyHelpers.GetFlags(internalProperty, innerProperty);
                var flattenPropertyName = ResolveFlattenedDateTimePropertyName(
                    model,
                    innerProperty,
                    innerProperty.Name,
                    propertyMap,
                    static historicalName => historicalName); // TODO: handle name conflicts

                // New properties reflect wrapper optionality; shipped value-type nullability
                // takes precedence without changing the serialized inner property.
                var shouldLiftToNullable = ShouldLiftToNullable(internalProperty);
                var propertyType = GetFlattenedPropertyType(model, flattenPropertyName, innerProperty, shouldLiftToNullable);
                var shouldPreserveSetter = ShouldPreserveLastContractSetter(model, flattenPropertyName);
                var flattenPropertyBody = new MethodPropertyBody(
                    PropertyHelpers.BuildGetter(includeGetterNullCheck, internalProperty, propertyModel, innerProperty, propertyType),
                    !internalProperty.Body.HasSetter || !innerProperty.Body.HasSetter ? null : PropertyHelpers.BuildSetterForPropertyFlatten(propertyModel, internalProperty, innerProperty, propertyType.IsNullable, shouldPreserveSetter)
                );

                var flattenedProperty =
                    new FlattenedPropertyProvider(
                        innerProperty.Description,
                        innerProperty.Modifiers,
                        propertyType,
                        flattenPropertyName,
                        flattenPropertyBody,
                        model,
                        internalProperty,
                        innerProperty,
                        innerProperty.ExplicitInterface,
                        ConstructFlattenPropertyWireInfo(internalProperty, innerProperty),
                        innerProperty.IsRef,
                        FilterAttributesForFlatten(innerProperty.Attributes),
                        isLiftedToNullable: shouldLiftToNullable);
                ManagementClientGenerator.Instance.DateTimePropertyMatcher.RegisterDerivedProperty(flattenedProperty, innerProperty);

                PreserveConstructorParameterType(model, flattenedProperty, innerProperty, shouldLiftToNullable);

                if (propertyMap.TryGetValue(internalProperty, out var value))
                {
                    value.Add(new(flattenedProperty, internalProperty));
                }
                else
                {
                    propertyMap.Add(internalProperty, new List<FlattenPropertyInfo> { new(flattenedProperty, internalProperty) });
                }
            }
            // make the internalized properties internal
            internalProperty.Update(modifiers: internalProperty.Modifiers & ~MethodSignatureModifiers.Public | MethodSignatureModifiers.Internal);
            ManagementClientGenerator.Instance.OutputLibrary.RegisterFlattenedModel(propertyModel);
        }

        private static PropertyWireInformation? ConstructFlattenPropertyWireInfo(PropertyProvider internalProperty, PropertyProvider innerProperty)
        {
            var innerPropertyWireInfo = innerProperty.WireInfo;
            var internalPropertyWireInfo = internalProperty.WireInfo;
            if (innerPropertyWireInfo is null || internalPropertyWireInfo is null)
            {
                return null;
            }
            return new PropertyWireInformation(innerPropertyWireInfo.SerializationFormat,
                innerPropertyWireInfo.IsRequired && internalPropertyWireInfo.IsRequired,
                innerPropertyWireInfo.IsReadOnly || internalPropertyWireInfo.IsReadOnly,
                innerPropertyWireInfo.IsNullable || internalPropertyWireInfo.IsNullable,
                innerPropertyWireInfo.IsDiscriminator,
                innerPropertyWireInfo.SerializedName,
                innerPropertyWireInfo.IsHttpMetadata,
                innerPropertyWireInfo.IsApiVersion);
        }

        private bool SafeFlatten(ModelProvider model, IReadOnlyList<PropertyProvider> innerProperties, Dictionary<PropertyProvider, List<FlattenPropertyInfo>> propertyMap, PropertyProvider internalProperty, ModelProvider modelProvider)
        {
            bool isFlattened;
            // Get the single public wire property from innerProperties.
            var innerProperty = innerProperties.Single(IsFlattenableProperty);
            isFlattened = true;

            UpdateFlattenTypeCollectionProperty(internalProperty, innerProperty, model);
            // flatten the single property to public and associate it with the internal property
            var (isFlattenedPropertyReadOnly, includeGetterNullCheck, includeSetterNullCheck) = PropertyHelpers.GetFlags(internalProperty, innerProperty);
            var flattenPropertyName = ResolveFlattenedDateTimePropertyName(
                model,
                innerProperty,
                PropertyHelpers.GetCombinedPropertyName(innerProperty, internalProperty),
                propertyMap,
                historicalName => PropertyHelpers.GetCombinedPropertyName(innerProperty, internalProperty, historicalName)); // TODO: handle name conflicts

            // Apply the same historical type preservation as explicit property flattening.
            var shouldLiftToNullable = ShouldLiftToNullable(internalProperty);
            var propertyType = GetFlattenedPropertyType(model, flattenPropertyName, innerProperty, shouldLiftToNullable);

            var shouldPreserveSetter = ShouldPreserveLastContractSetter(model, flattenPropertyName);
            var shouldEmitCollectionSetter = shouldPreserveSetter
                || IsFlattenedIntoParentWithLastContractSetter(model, flattenPropertyName);
            var flattenPropertyBody = new MethodPropertyBody(
                PropertyHelpers.BuildGetter(includeGetterNullCheck, internalProperty, modelProvider, innerProperty, propertyType),
                // Emit collection setters only when compatibility or parent delegation requires them.
                isFlattenedPropertyReadOnly || (innerProperty.Type.IsCollection && !shouldEmitCollectionSetter) ? null : PropertyHelpers.BuildSetterForSafeFlatten(includeSetterNullCheck, modelProvider, internalProperty, innerProperty, propertyType.IsNullable)
            );

            var flattenedProperty =
                new FlattenedPropertyProvider(
                    innerProperty.Description,
                    innerProperty.Modifiers,
                    propertyType,
                    flattenPropertyName,
                    flattenPropertyBody,
                    model,
                    internalProperty,
                    innerProperty,
                    innerProperty.ExplicitInterface,
                    ConstructFlattenPropertyWireInfo(internalProperty, innerProperty),
                    innerProperty.IsRef,
                    FilterAttributesForFlatten(innerProperty.Attributes),
                    isLiftedToNullable: shouldLiftToNullable);
            ManagementClientGenerator.Instance.DateTimePropertyMatcher.RegisterDerivedProperty(flattenedProperty, innerProperty);
            PreserveConstructorParameterType(model, flattenedProperty, innerProperty, shouldLiftToNullable);

            // make the internalized properties internal
            internalProperty.Update(modifiers: internalProperty.Modifiers & ~MethodSignatureModifiers.Public | MethodSignatureModifiers.Internal);
            ManagementClientGenerator.Instance.OutputLibrary.RegisterFlattenedModel(modelProvider);
            if (propertyMap.TryGetValue(internalProperty, out var value))
            {
                value.Add(new(flattenedProperty, internalProperty));
            }
            else
            {
                propertyMap.Add(internalProperty, new List<FlattenPropertyInfo> { new(flattenedProperty, internalProperty) });
            }
            return isFlattened;
        }

        private static CSharpType GetFlattenedPropertyType(ModelProvider model, string name, PropertyProvider innerProperty, bool lifted)
        {
            var currentType = lifted ? innerProperty.Type.WithNullable(true) : innerProperty.Type;
            var previous = model.LastContractView?.Properties.FirstOrDefault(p => p.Name == name && IsPublicApi(p.Modifiers));
            if (previous is null || previous.Type.HasSamePublicType(currentType)
                || model.CustomCodeView?.Properties.Any(p => p.Name == name) == true
                || ModelCompatibilityValidator.IsPropertyRemovalAccepted(model, previous))
            {
                return currentType;
            }

            if (previous.Type.HasSamePublicType(currentType, ignoreNullable: true))
            {
                return currentType.IsValueType ? previous.Type : currentType;
            }

            return currentType;
        }

        private static void PreserveConstructorParameterType(ModelProvider model, PropertyProvider flattenedProperty, PropertyProvider innerProperty, bool lifted)
        {
            // Keep constructor parameter nullability independent of the property's wrapper lifting.
            // Mixed T/T? overloads are restored separately after upstream compatibility processing.
            var parameter = flattenedProperty.AsParameter;
            var previousTypes = model.LastContractView?.Constructors
                .Where(c => IsPublicApi(c.Signature.Modifiers)
                    && !ModelCompatibilityValidator.IsConstructorRemovalAccepted(model, c.Signature))
                .SelectMany(c => c.Signature.Parameters)
                .Where(p => p.Name == parameter.Name && p.Type.HasSamePublicType(parameter.Type, ignoreNullable: true))
                .Select(p => p.Type)
                .Distinct()
                .ToArray();
            if (previousTypes?.Length == 1)
            {
                parameter.Update(type: previousTypes[0]);
            }
            else if (lifted)
            {
                parameter.Update(type: innerProperty.Type);
            }
        }

        private static bool ShouldPreserveLastContractProperty(ModelProvider model, PropertyProvider property)
        {
            return model.LastContractView?.Properties.Any(p =>
                IsPublicApi(p.Modifiers) &&
                p.Name == property.Name &&
                p.Type.HasSamePublicType(property.Type, ignoreNullable: true)) == true;
        }

        private static bool ShouldPreserveLastContractSetter(ModelProvider model, string propertyName)
        {
            return model.LastContractView?.Properties.Any(p => p.Name == propertyName && p.Body.HasSetter) == true;
        }

        private static bool IsPublicApi(MethodSignatureModifiers modifiers)
            => (modifiers.HasFlag(MethodSignatureModifiers.Public) || modifiers.HasFlag(MethodSignatureModifiers.Protected)) &&
                !modifiers.HasFlag(MethodSignatureModifiers.Private);

        private static string ResolveFlattenedDateTimePropertyName(
            ModelProvider model,
            PropertyProvider innerProperty,
            string currentName,
            IReadOnlyDictionary<PropertyProvider, List<FlattenPropertyInfo>> propertyMap,
            Func<string, string> buildHistoricalFlattenedName)
        {
            var lastContractProperties = model.LastContractView?.Properties;
            if (lastContractProperties is null ||
                lastContractProperties.Any(p =>
                    p.Name == currentName &&
                    p.Type.HasSamePublicType(innerProperty.Type, ignoreNullable: true)))
            {
                return currentName;
            }

            var matcher = ManagementClientGenerator.Instance.DateTimePropertyMatcher;
            if (!matcher.TryGetPreviousMpgDateTimePropertyName(innerProperty, out var historicalInnerName))
            {
                return currentName;
            }

            var historicalName = buildHistoricalFlattenedName(historicalInnerName);
            var previousProperty = lastContractProperties.FirstOrDefault(p =>
                p.Name == historicalName &&
                p.Type.HasSamePublicType(innerProperty.Type, ignoreNullable: true));
            if (previousProperty is null ||
                model.Properties.Any(p => p.Name == historicalName) ||
                model.CustomCodeView?.Properties.Any(p => p.Name == historicalName) == true ||
                propertyMap.Values.SelectMany(v => v).Any(info => info.FlattenedProperty.Name == historicalName))
            {
                return currentName;
            }

            return previousProperty.Name;
        }

        private bool IsFlattenedIntoParentWithLastContractSetter(ModelProvider model, string propertyName)
        {
            var cacheKey = new FlattenedSetterCacheKey(model.Type.Namespace, model.Type.Name, propertyName);
            if (_flattenedIntoParentWithLastContractSetterCache.TryGetValue(cacheKey, out var result))
            {
                return result;
            }

            foreach (var parent in ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ModelProvider>())
            {
                if (parent == model || !ShouldPreserveLastContractSetter(parent, propertyName) || HasCustomSetter(parent, propertyName))
                {
                    continue;
                }

                if (ManagementClientGenerator.Instance.OutputLibrary.OutputFlattenPropertyMap.TryGetValue(parent, out var propertiesToFlatten)
                    && propertiesToFlatten.Any(p => p.Type.AreNamesEqual(model.Type)))
                {
                    _flattenedIntoParentWithLastContractSetterCache[cacheKey] = true;
                    return true;
                }
            }

            _flattenedIntoParentWithLastContractSetterCache[cacheKey] = false;
            return false;
        }

        private sealed record FlattenedSetterCacheKey(string? Namespace, string Name, string PropertyName);

        private static bool HasCustomSetter(ModelProvider model, string propertyName)
            => model.CustomCodeView?.Properties.Any(p => p.Name == propertyName && p.Body.HasSetter) == true;

        private void UpdateFlattenTypeCollectionProperty(PropertyProvider internalProperty, PropertyProvider innerProperty, ModelProvider modelProvider)
        {
            // Skip updating the body if the inner property is a flattened property from safe-flatten
            // These properties need a custom getter that wires to the backing object, not initialization
            if (innerProperty is FlattenedPropertyProvider)
            {
                return;
            }

            if (innerProperty.Type.IsCollection)
            {
                // add initialization for collection type property
                if (innerProperty.Type.IsList)
                {
                    innerProperty.Update(body: new AutoPropertyBody(false, InitializationExpression: New.Instance(ManagementClientGenerator.Instance.TypeFactory.ListInitializationType.MakeGenericType(innerProperty.Type.Arguments))));
                }
                else if (innerProperty.Type.IsDictionary)
                {
                    innerProperty.Update(body: new AutoPropertyBody(false, InitializationExpression: New.Instance(ManagementClientGenerator.Instance.TypeFactory.DictionaryInitializationType.MakeGenericType(innerProperty.Type.Arguments))));
                }
            }
        }

        private void UpdatePublicConstructor(ModelProvider model, Dictionary<string, List<FlattenPropertyInfo>> map)
        {
            var publicConstructor = model.Constructors.SingleOrDefault(m => m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public));
            if (publicConstructor is null)
            {
                return;
            }

            var updated = false;
            var updateParameters = new List<ParameterProvider>();
            foreach (var parameter in publicConstructor.Signature.Parameters)
            {
                if (map.TryGetValue(parameter.Name, out var value))
                {
                    updated = true;
                    foreach (var (flattenedProperty, _) in value)
                    {
                        var flattenedParameter = flattenedProperty.AsParameter;
                        if (ShouldIncludeFlattenedPropertyInPublicConstructor(flattenedProperty))
                        {
                            updateParameters.Add(flattenedParameter);
                        }
                    }
                }
                else
                {
                    updateParameters.Add(parameter);
                }
            }

            UpdatePublicConstructorBody(model, map, publicConstructor);

            if (updated)
            {
                if (updateParameters.Count == 0)
                {
                    // All flattened parameters were optional — the public constructor becomes
                    // parameterless. This is valid: users create the object and set optional
                    // properties via setters. Update the signature to remove the old parameters.
                    publicConstructor.Signature.Update(parameters: updateParameters);
                    publicConstructor.Update(signature: publicConstructor.Signature);

                    // The serialization type may have already added an internal parameterless
                    // constructor (for deserialization) before this visitor ran. Now that the
                    // model has a public parameterless constructor, the internal one is redundant
                    // and would cause CS0111. Remove it.
                    RemoveDuplicateSerializationConstructor(model);
                }
                else
                {
                    publicConstructor.Signature.Update(parameters: updateParameters);
                    publicConstructor.Update(signature: publicConstructor.Signature); // workaround to update the xml docs
                }

                // If this constructor delegates to a base constructor, update the base initializer
                // arguments to reference the new flattened parameters instead of the old ones.
                UpdatePublicConstructorBaseInitializer(publicConstructor, map);
            }
        }

        /// <summary>
        /// Updates the base constructor initializer arguments when the base model's public
        /// constructor signature was changed by property flattening. Replaces each argument
        /// that corresponded to a now-flattened parameter with the new flattened parameter.
        /// </summary>
        private static void UpdatePublicConstructorBaseInitializer(ConstructorProvider publicConstructor, Dictionary<string, List<FlattenPropertyInfo>> map)
        {
            var sig = publicConstructor.Signature;
            var initializer = sig.Initializer;
            if (initializer is null || !initializer.IsBase)
            {
                return;
            }

            var updatedArgs = new List<ValueExpression>();
            var changed = false;
            foreach (var arg in initializer.Arguments)
            {
                if (arg is VariableExpression variable && map.TryGetValue(variable.Declaration.RequestedName, out var flattenInfoList))
                {
                    changed = true;
                    foreach (var (flattenedProperty, _) in flattenInfoList)
                    {
                        if (ShouldIncludeFlattenedPropertyInPublicConstructor(flattenedProperty))
                        {
                            updatedArgs.Add(flattenedProperty.AsParameter);
                        }
                    }
                }
                else
                {
                    updatedArgs.Add(arg);
                }
            }

            if (changed)
            {
                var newInitializer = new ConstructorInitializer(initializer.IsBase, updatedArgs);
                var newSig = new ConstructorSignature(sig.Type, sig.Description, sig.Modifiers, sig.Parameters, sig.Attributes, newInitializer);
                publicConstructor.Update(signature: newSig);
            }
        }

        private static bool ShouldIncludeFlattenedPropertyInPublicConstructor(PropertyProvider flattenedProperty)
        {
            // We only include the flattened property in the public constructor if it is required
            return flattenedProperty.WireInfo?.IsRequired == true;
        }

        /// <summary>
        /// Removes the internal parameterless constructor from the serialization type if one exists.
        /// The serialization type adds an internal parameterless constructor for deserialization
        /// before the flatten visitor runs. When flattening makes the model's public constructor
        /// parameterless, the serialization constructor becomes a duplicate and must be removed.
        /// </summary>
        private static void RemoveDuplicateSerializationConstructor(ModelProvider model)
        {
            foreach (var serializationType in model.SerializationProviders)
            {
                var ctors = serializationType.Constructors;
                var parameterlessCtor = ctors.SingleOrDefault(c => !c.Signature.Parameters.Any());
                if (parameterlessCtor is not null)
                {
                    var updatedCtors = ctors.Where(c => c != parameterlessCtor).ToList();
                    serializationType.Update(constructors: updatedCtors);
                }
            }
        }

        private void UpdatePublicConstructorBody(ModelProvider model, Dictionary<string, List<FlattenPropertyInfo>> flattenPropertyMap, ConstructorProvider publicConstructor)
        {
            var body = publicConstructor.BodyStatements;
            if (body is not null)
            {
                var updatedBodyStatements = new List<MethodBodyStatement>();
                foreach (var statement in body)
                {
                    // If the statement is validating a parameter, we need to update it to validate the flattened properties.
                    if (statement is ExpressionStatement expressionStatement && expressionStatement.Expression is InvokeMethodExpression invokeExpression)
                    {
                        var methodName = invokeExpression.MethodName;
                        if (invokeExpression.InstanceReference is TypeReferenceExpression typeReference && typeReference.Type?.Name == "Argument") // get the validation expression
                        {
                            var parameterName = invokeExpression.Arguments[0].ToDisplayString(); // we can ensure the first argument is always the parameter for validation expression
                            // Remove the @ prefix if present (for C# keywords)
                            var normalizedParameterName = parameterName.StartsWith("@") ? parameterName[1..] : parameterName;
                            if (flattenPropertyMap.TryGetValue(normalizedParameterName, out var value))
                            {
                                foreach (var (flattenProperty, _) in value)
                                {
                                    if (ShouldIncludeFlattenedPropertyInPublicConstructor(flattenProperty))
                                    {
                                        updatedBodyStatements.Add(ArgumentSnippets.ValidateParameter(flattenProperty.AsParameter));
                                    }
                                }
                            }
                            else
                            {
                                updatedBodyStatements.Add(statement);
                            }
                        }
                        else
                        {
                            updatedBodyStatements.Add(statement);
                        }
                    }
                    // If the statement is assigning a parameter, we need to update it to validate the flattened properties.
                    else if (statement is ExpressionStatement expression && expression.Expression is AssignmentExpression assignment && assignment.Value is VariableExpression variable)
                    {
                        PropertyProvider? currentInternalProperty = null;
                        var flattenedProperties = new HashSet<PropertyProvider>();
                        if (flattenPropertyMap.TryGetValue(variable.Declaration.RequestedName, out var value))
                        {
                            // collect all internal properties to assign
                            foreach (var (flattenProperty, internalProperty) in value)
                            {
                                if (ShouldIncludeFlattenedPropertyInPublicConstructor(flattenProperty))
                                {
                                    currentInternalProperty = internalProperty;
                                    flattenedProperties.Add(flattenProperty);
                                }
                            }

                            // Construct the nested flattened property model and assign it to the internal property.
                            // When the nested model has a public constructor, use its parameters to match
                            // flattened properties by name; otherwise fall back to FullConstructor for
                            // Output-only models that only have internal constructors.
                            if (currentInternalProperty is not null)
                            {
                                var properties = value.Where(x => flattenedProperties.Contains(x.FlattenedProperty)).ToList();
                                bool nestedHasPublicCtor = false;
                                if (TryGetModelProvider(variable.Type, out var nestedModelType))
                                {
                                    nestedHasPublicCtor = nestedModelType.Constructors.Any(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public));
                                }
                                var conditionExpression = BuildConditionExpression(properties, publicConstructor: nestedHasPublicCtor);
                                var ctorParams = BuildConstructorParameters(variable.Type, properties, publicConstructor: nestedHasPublicCtor);
                                if (ctorParams is not null)
                                {
                                    var instanceExpression = New.Instance(variable.Type, ctorParams);
                                    var assignmentExpression =
                                        conditionExpression is null
                                        ? instanceExpression
                                        : new TernaryConditionalExpression(
                                        conditionExpression,
                                        Default,
                                        instanceExpression
                                        );
                                    updatedBodyStatements.Add(((MemberExpression)currentInternalProperty).Assign(assignmentExpression).Terminate());
                                }
                                else
                                {
                                    // Type not found in CSharpTypeMap; emit a safe assignment that does not reference the original parameter
                                    updatedBodyStatements.Add(((MemberExpression)currentInternalProperty).Assign(Default).Terminate());
                                }
                            }
                            else
                            {
                                // No required leaves remain to initialize this wrapper in the public
                                // constructor. A required getter-only collection wrapper must still
                                // be usable, so initialize it inline without changing optional wrappers.
                                foreach (var internalProperty in value.Where(x => x.FlattenedProperty.Type.IsCollection)
                                    .Select(x => x.InternalProperty).Distinct())
                                {
                                    if (internalProperty.WireInfo?.IsRequired == true
                                        && internalProperty.Body is AutoPropertyBody { HasSetter: false, InitializationExpression: null } autoBody
                                        && TryGetModelProvider(internalProperty.Type, out var nestedModel)
                                        && nestedModel.Constructors.Any(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)
                                            && c.Signature.Parameters.Count == 0))
                                    {
                                        internalProperty.Update(body: autoBody with { InitializationExpression = New.Instance(internalProperty.Type) });
                                    }
                                }
                            }
                        }
                        else
                        {
                            updatedBodyStatements.Add(statement);
                        }
                    }
                    else
                    {
                        updatedBodyStatements.Add(statement);
                    }
                }
                publicConstructor.Update(signature: publicConstructor.Signature, bodyStatements: updatedBodyStatements);
            }
        }

        private static bool TryGetModelProvider(CSharpType type, [NotNullWhen(true)] out ModelProvider? modelProvider)
        {
            if (ManagementClientGenerator.Instance.TypeFactory.CSharpTypeMap.TryGetValue(type, out var typeProvider) && typeProvider is ModelProvider model)
            {
                modelProvider = model;
                return true;
            }
            modelProvider = null;
            return false;
        }

        private class CSharpTypeNameComparer : IEqualityComparer<CSharpType>
        {
            public bool Equals(CSharpType? x, CSharpType? y)
            {
                if (x is null && y is null)
                {
                    return true;
                }
                if (x is null || y is null)
                {
                    return false;
                }
                return x.Namespace == y.Namespace && x.Name == y.Name;
            }

            public int GetHashCode(CSharpType obj)
            {
                HashCode hashCode = new HashCode();
                hashCode.Add(obj.Namespace);
                hashCode.Add(obj.Name);
                return hashCode.ToHashCode();
            }
        }

        private record FlattenPropertyInfo(PropertyProvider FlattenedProperty, PropertyProvider InternalProperty);

        /// <summary>
        /// Returns true when the flattened public property's type should be made
        /// <c>Nullable&lt;T&gt;</c> / <c>T?</c>. The decision is driven solely by whether
        /// the wrapping parent (the internalized property, e.g. <c>properties?:</c>) may be
        /// absent at runtime. When the wrapper is required, the flattened property keeps
        /// the inner property's original type. When the wrapper is optional, the flattened
        /// property is effectively optional too and must surface that absence to callers.
        /// Applies to both value types and reference types.
        /// </summary>
        private static bool ShouldLiftToNullable(PropertyProvider internalProperty)
        {
            return internalProperty.Type.IsNullable
                || internalProperty.WireInfo?.IsRequired == false;
        }

        /// <summary>
        /// Looks up the flattened model type map for the given type, also checking base types
        /// when the type itself has no entry (handles inherited flattened properties).
        /// </summary>
        private bool TryGetFlattenedModelType(CSharpType type, [NotNullWhen(true)] out Dictionary<string, List<FlattenPropertyInfo>>? propertyNameMap)
        {
            if (_flattenedModelTypes.TryGetValue(type, out propertyNameMap))
            {
                return true;
            }
            // Check base types for inherited flattened properties
            if (TryGetModelProvider(type, out var model))
            {
                var baseModel = model.BaseModelProvider;
                while (baseModel is not null)
                {
                    if (_flattenedModelTypes.TryGetValue(baseModel.Type, out propertyNameMap))
                    {
                        return true;
                    }
                    baseModel = baseModel.BaseModelProvider;
                }
            }
            return false;
        }

        /// <summary>
        /// Recursively collects all nested flattened properties for a given internal property.
        /// This handles cases where properties are flattened multiple levels deep.
        /// </summary>
        /// <param name="internalProperty">The internal property to collect nested flattened properties for</param>
        /// <param name="flattenedProperties">The list of all flattened properties at the current level</param>
        /// <returns>A list of FlattenPropertyInfo for all nested flattened properties</returns>
        private List<FlattenPropertyInfo> CollectNestedFlattenedProperties(PropertyProvider internalProperty, List<FlattenPropertyInfo> flattenedProperties)
        {
            var result = new List<FlattenPropertyInfo>();

            // Find all flattened properties at the current level that originate from this internal property
            foreach (var flattenedInfo in flattenedProperties)
            {
                if (flattenedInfo.FlattenedProperty is FlattenedPropertyProvider flattenedProvider)
                {
                    // Check if this flattened property comes from a chain that includes the target internal property
                    if (IsInFlattenChain(flattenedProvider, internalProperty))
                    {
                        result.Add(flattenedInfo);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Checks if the given internal property is in the flattening chain of the flattened property.
        /// This handles multi-level flattening by recursively checking the chain.
        /// Note: The recursion depth is typically very shallow (2-3 levels at most) in practice,
        /// as TypeSpec models rarely have deeply nested flattening structures.
        /// </summary>
        /// <param name="flattenedProvider">The flattened property provider to check</param>
        /// <param name="targetInternalProperty">The internal property to look for in the chain</param>
        /// <returns>True if the internal property is in the flattening chain</returns>
        private bool IsInFlattenChain(FlattenedPropertyProvider flattenedProvider, PropertyProvider targetInternalProperty)
        {
            // The FlattenedProperty is the immediate parent (the property this was flattened from)
            // The OriginalProperty is the actual property from the inner model

            // Check if the OriginalProperty is itself a FlattenedPropertyProvider (multi-level flattening)
            if (flattenedProvider.OriginalProperty is FlattenedPropertyProvider innerFlattened)
            {
                // The inner flattened property's FlattenedProperty is what we need to check
                if (innerFlattened.FlattenedProperty == targetInternalProperty)
                {
                    return true;
                }

                // Recursively check deeper levels
                return IsInFlattenChain(innerFlattened, targetInternalProperty);
            }

            // For single-level flattening, check if FlattenedProperty matches
            // This handles the case where we're at the last level of flattening
            return flattenedProvider.FlattenedProperty == targetInternalProperty;
        }
    }
}

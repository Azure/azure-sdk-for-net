// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Primitives;
using Azure.Generator.Management.Visitors;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Azure.Generator.Management.Utilities
{
    internal static class ConstructorProviderHelpers
    {
        // Work around MTG dropping historical constructor overloads that differ by value-type nullability.
        // https://github.com/microsoft/typespec/issues/12407
        internal static IReadOnlyList<ConstructorProvider> RestoreValueTypeNullabilityOverloads(
            ModelProvider model,
            IReadOnlyList<ConstructorProvider> originalConstructors,
            IReadOnlyList<ConstructorProvider> restoredConstructors)
        {
            if (model.LastContractView is not { Constructors.Count: > 0 } contract)
            {
                return restoredConstructors;
            }

            // Custom constructor bodies and initializers are not represented by the generated providers.
            if (model.CustomCodeView is { Constructors.Count: > 0 })
            {
                return restoredConstructors;
            }

            var affectedSignatures = contract.Constructors.Where(h => h.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)
                && !ModelCompatibilityValidator.IsConstructorRemovalAccepted(model, h.Signature)
                && restoredConstructors.Any(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)
                    && HaveSameParameters(h.Signature, c.Signature, ignoreNullable: true)
                    && !HaveSameParameters(h.Signature, c.Signature))).Select(c => c.Signature).ToArray();
            var initializers = new List<(ConstructorProvider Constructor, ConstructorInitializer Initializer)>();
            foreach (var existing in restoredConstructors)
            {
                if (existing.Signature.Initializer is not { IsBase: false } initializer
                    || !affectedSignatures.Any(s => AcceptsArgumentCount(s, initializer.Arguments.Count)))
                {
                    continue;
                }

                var targets = restoredConstructors.Where(c => c != existing
                    && AcceptsArgumentCount(c.Signature, initializer.Arguments.Count)).ToArray();
                if (targets.Length != 1 || targets[0].Signature.Parameters.Count != initializer.Arguments.Count
                    || targets[0].Signature.Parameters.Any(p => p.IsParams || p.IsRef || p.IsOut || p.IsIn)
                    || initializer.Arguments.Any(a => a is PositionalParameterReferenceExpression or ArgumentExpression))
                {
                    return restoredConstructors;
                }

                // Preserve target typing before adding an overload: this(default) must not change null to zero.
                var arguments = initializer.Arguments.Select((argument, i) =>
                    (ValueExpression)new CastExpression(argument, targets[0].Signature.Parameters[i].Type)).ToArray();
                initializers.Add((existing, new ConstructorInitializer(false, arguments)));
            }

            var constructors = restoredConstructors.ToList();
            var changed = false;
            foreach (var constructor in restoredConstructors.Where(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)))
            {
                // Upstream signature matching ignores T versus T?. Retain both CLR overloads
                // by forwarding to a constructor that can represent every historical null value.
                var previous = contract.Constructors.Where(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)
                    && !ModelCompatibilityValidator.IsConstructorRemovalAccepted(model, c.Signature)
                    && HaveSameParameters(c.Signature, constructor.Signature, ignoreNullable: true)).ToArray();
                if (previous.Length == 0)
                {
                    continue;
                }

                var parameters = constructor.Signature.Parameters;
                var isRestored = !originalConstructors.Contains(constructor);
                var nullableParameters = parameters.Select((p, i) => p.Type.IsValueType && !p.Type.IsNullable
                    && previous.Any(c => c.Signature.Parameters[i].Type.IsNullable)).ToArray();
                if (parameters.Where((_, i) => nullableParameters[i]).Any(p => !isRestored
                    || p.Property is not FlattenedPropertyProvider { Type.IsNullable: true }
                    || constructor.Signature.Initializer?.Arguments.OfType<VariableExpression>()
                        .Any(a => a.Declaration.RequestedName == p.Name) == true))
                {
                    continue;
                }

                // Keep the existing parameter instances: the restored assignment body refers to them.
                for (int i = 0; i < parameters.Count; i++)
                {
                    if (nullableParameters[i])
                    {
                        parameters[i].Update(type: parameters[i].Type.WithNullable(true));
                        changed = true;
                    }
                }
                if (isRestored && !previous.Any(c => HaveSameParameters(c.Signature, constructor.Signature)))
                {
                    constructor.Signature.Update(modifiers: MethodSignatureModifiers.Internal);
                }

                foreach (var historical in previous)
                {
                    if (constructors.Concat(model.CustomCodeView?.Constructors ?? [])
                        .Any(c => HaveSameParameters(c.Signature, historical.Signature)))
                    {
                        continue;
                    }

                    var forwardingParameters = historical.Signature.Parameters.Select(p => BackCompatHelper.CloneParameter(p)).ToArray();
                    var arguments = forwardingParameters.Select((p, i) => p.Type.Equals(parameters[i].Type)
                        ? (ValueExpression)p
                        : new CastExpression(p, parameters[i].Type)).ToArray();
                    var signature = new ConstructorSignature(model.Type, historical.Signature.Description,
                        historical.Signature.Modifiers, forwardingParameters, historical.Signature.Attributes,
                        new ConstructorInitializer(false, arguments));
                    constructors.Add(new ConstructorProvider(signature, MethodBodyStatement.Empty, model));
                    changed = true;
                }
            }
            if (changed)
            {
                foreach (var (constructor, initializer) in initializers)
                {
                    var signature = constructor.Signature;
                    constructor.Update(signature: new ConstructorSignature(signature.Type, signature.Description,
                        signature.Modifiers, signature.Parameters, signature.Attributes, initializer));
                }
            }
            return constructors;
        }

        private static bool AcceptsArgumentCount(ConstructorSignature signature, int count)
            => (signature.Parameters.LastOrDefault()?.IsParams == true && count >= signature.Parameters.Count - 1)
                || (signature.Parameters.Count >= count && signature.Parameters.Skip(count).All(p => p.DefaultValue is not null));

        private static bool HaveSameParameters(ConstructorSignature first, ConstructorSignature second, bool ignoreNullable = false)
            => first.Parameters.Count == second.Parameters.Count
                && first.Parameters.Zip(second.Parameters).All(pair => pair.First.Name == pair.Second.Name
                    && pair.First.Type.HasSamePublicType(pair.Second.Type,
                        ignoreNullable: ignoreNullable || !pair.First.Type.IsValueType));

        /// <summary>
        /// Builds a constructor for the enclosing type for mocking purposes.
        /// </summary>
        /// <param name="enclosingType">The type provider to build the constructor for.</param>
        public static ConstructorProvider BuildMockingConstructor(TypeProvider enclosingType)
        {
            return new ConstructorProvider(
                new ConstructorSignature(enclosingType.Type, $"Initializes a new instance of {enclosingType.Name} for mocking.", MethodSignatureModifiers.Protected, []),
                new MethodBodyStatement[] { MethodBodyStatement.Empty },
                enclosingType);
        }

        private sealed record ConstructorExclusionInfo(
            ConstructorProvider Constructor,
            IReadOnlyList<ParameterProvider> OriginalParameters,
            HashSet<int> RemovedIndices);

        private static readonly ConditionalWeakTable<ModelProvider, List<ConstructorExclusionInfo>> _constructorExclusions = new();

        /// <summary>
        /// Excludes custom getter-only non-auto properties (such as computed aliases like
        /// <c>public string OrganizationName => Name;</c>) from generated constructors so the
        /// generator does not emit uncompilable <c>CS0200</c> assignments or unused constructor parameters.
        /// </summary>
        internal static ConstructorProvider[] ExcludeNonAssignableCustomProperties(
            ModelProvider model,
            ConstructorProvider[] constructors)
        {
            var ownExcluded = GetOwnNonAssignableCustomProperties(model);
            var excludedByOwner = BuildExcludedPropertiesByOwner(model, ownExcluded);
            if (excludedByOwner.Count == 0)
            {
                _constructorExclusions.Remove(model);
                return constructors;
            }

            if (model.BaseModelProvider is { } baseModel
                && baseModel is not SystemObjectModelProvider
                && HasNonAssignableCustomProperties(baseModel))
            {
                _ = baseModel.Constructors;
            }

            var fullConstructor = model.FullConstructor;
            var allConstructors = constructors.Contains(fullConstructor)
                ? constructors
                : [.. constructors, fullConstructor];

            var ownExclusions = new List<ConstructorExclusionInfo>(allConstructors.Length);
            foreach (var constructor in allConstructors)
            {
                var originalParameters = constructor.Signature.Parameters;
                var removedIndices = new HashSet<int>();
                for (var i = 0; i < originalParameters.Count; i++)
                {
                    if (IsExcludedParameter(originalParameters[i], excludedByOwner))
                    {
                        removedIndices.Add(i);
                    }
                }
                ownExclusions.Add(new ConstructorExclusionInfo(constructor, originalParameters, removedIndices));
            }
            _constructorExclusions.AddOrUpdate(model, ownExclusions);

            List<ConstructorExclusionInfo>? baseExclusions = null;
            if (model.BaseModelProvider is { } targetBase && targetBase is not SystemObjectModelProvider)
            {
                _constructorExclusions.TryGetValue(targetBase, out baseExclusions);
            }

            foreach (var info in ownExclusions)
            {
                UpdateConstructorForExcludedProperties(info, ownExcluded, ownExclusions, baseExclusions);
            }

            return DeduplicateConstructors(model, constructors);
        }

        private static ConstructorProvider[] DeduplicateConstructors(
            ModelProvider model,
            ConstructorProvider[] constructors)
        {
            var customConstructors = model.CustomCodeView?.Constructors;
            var kept = new List<ConstructorProvider>(constructors.Length);

            foreach (var constructor in constructors)
            {
                if (customConstructors is not null
                    && customConstructors.Any(custom => HasSameClrParameterTypes(custom.Signature, constructor.Signature)))
                {
                    continue;
                }

                if (kept.Any(existing => HasSameClrParameterTypes(existing.Signature, constructor.Signature)))
                {
                    continue;
                }

                kept.Add(constructor);
            }

            return kept.Count == constructors.Length ? constructors : [.. kept];
        }

        private static bool HasSameClrParameterTypes(ConstructorSignature first, ConstructorSignature second)
            => first.Parameters.Count == second.Parameters.Count
                && first.Parameters.Zip(second.Parameters).All(pair =>
                    pair.First.Type.HasSamePublicType(pair.Second.Type, ignoreNullable: !pair.First.Type.IsValueType));

        internal static IReadOnlyList<ParameterProvider> GetFullConstructorParameters(ModelProvider model)
        {
            _ = model.Constructors;
            return model.FullConstructor.Signature.Parameters;
        }

        internal static bool HasNonAssignableCustomProperties(ModelProvider model)
        {
            for (var current = model; current is not null; current = current.BaseModelProvider)
            {
                if (current is SystemObjectModelProvider)
                {
                    continue;
                }

                if (GetOwnNonAssignableCustomProperties(current).Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static Dictionary<TypeProvider, HashSet<string>> BuildExcludedPropertiesByOwner(
            ModelProvider model,
            HashSet<string> ownExcluded)
        {
            var excludedByOwner = new Dictionary<TypeProvider, HashSet<string>>();
            if (model is not SystemObjectModelProvider && ownExcluded.Count > 0)
            {
                excludedByOwner[model] = ownExcluded;
                if (model.CustomCodeView is { } customView)
                {
                    excludedByOwner[customView] = ownExcluded;
                }
            }

            for (var current = model.BaseModelProvider; current is not null; current = current.BaseModelProvider)
            {
                if (current is SystemObjectModelProvider)
                {
                    continue;
                }

                var currentExcluded = GetOwnNonAssignableCustomProperties(current);
                if (currentExcluded.Count > 0)
                {
                    excludedByOwner[current] = currentExcluded;
                    if (current.CustomCodeView is { } customView)
                    {
                        excludedByOwner[customView] = currentExcluded;
                    }
                }
            }

            return excludedByOwner;
        }

        private static bool IsExcludedParameter(
            ParameterProvider parameter,
            Dictionary<TypeProvider, HashSet<string>> excludedByOwner)
            => parameter.Property is { } property
                && excludedByOwner.TryGetValue(property.EnclosingType, out var excludedNames)
                && excludedNames.Contains(property.Name);

        private static HashSet<string> GetOwnNonAssignableCustomProperties(ModelProvider model)
        {
            var excluded = new HashSet<string>(StringComparer.Ordinal);
            if (model.CustomCodeView is not { } customCodeView)
            {
                return excluded;
            }

            var customization = ManagementClientGenerator.Instance.SourceInputModel.Customization;
            if (customization is null)
            {
                return excluded;
            }

            var metadataName = string.IsNullOrEmpty(customCodeView.Type.Namespace)
                ? customCodeView.Type.Name
                : $"{customCodeView.Type.Namespace}.{customCodeView.Type.Name}";
            var typeSymbol = customization.GetTypeByMetadataName(metadataName);
            if (typeSymbol is null)
            {
                return excluded;
            }

            foreach (var member in typeSymbol.GetMembers())
            {
                if (member is IPropertySymbol property && IsNonAssignableCustomGetterOnlyProperty(property))
                {
                    excluded.Add(property.Name);
                }
            }

            return excluded;
        }

        private static bool IsNonAssignableCustomGetterOnlyProperty(IPropertySymbol property)
        {
            if (property.IsStatic || property.IsIndexer || property.SetMethod is not null)
            {
                return false;
            }

            if (property.IsAbstract || property.IsExtern)
            {
                return true;
            }

            foreach (var syntaxReference in property.DeclaringSyntaxReferences)
            {
                if (syntaxReference.GetSyntax() is PropertyDeclarationSyntax propertySyntax)
                {
                    if (propertySyntax.ExpressionBody is not null)
                    {
                        return true;
                    }

                    if (propertySyntax.AccessorList is { Accessors: var accessors })
                    {
                        foreach (var accessor in accessors)
                        {
                            if (accessor.IsKind(SyntaxKind.GetAccessorDeclaration)
                                && (accessor.Body is not null || accessor.ExpressionBody is not null))
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        private static void UpdateConstructorForExcludedProperties(
            ConstructorExclusionInfo info,
            HashSet<string> ownExcluded,
            List<ConstructorExclusionInfo> ownExclusions,
            List<ConstructorExclusionInfo>? baseExclusions)
        {
            var constructor = info.Constructor;
            var signature = constructor.Signature;
            var removedParameters = new HashSet<ParameterProvider>();
            var removedParameterNames = new HashSet<string>(StringComparer.Ordinal);
            var keptParameters = new List<ParameterProvider>(signature.Parameters.Count);

            for (var i = 0; i < signature.Parameters.Count; i++)
            {
                var parameter = signature.Parameters[i];
                if (info.RemovedIndices.Contains(i))
                {
                    removedParameters.Add(parameter);
                    removedParameterNames.Add(parameter.Name);
                }
                else
                {
                    keptParameters.Add(parameter);
                }
            }

            var updatedInitializer = signature.Initializer;
            var initializerChanged = false;
            if (updatedInitializer is not null)
            {
                var targetExclusions = updatedInitializer.IsBase ? baseExclusions : ownExclusions;
                var targetRemovedIndices = FindTargetInitializerRemovedIndices(
                    updatedInitializer,
                    targetExclusions,
                    constructor,
                    removedParameters,
                    removedParameterNames);

                if (removedParameters.Count > 0 || targetRemovedIndices is { Count: > 0 })
                {
                    var keptArguments = new List<ValueExpression>(updatedInitializer.Arguments.Count);
                    for (var i = 0; i < updatedInitializer.Arguments.Count; i++)
                    {
                        var argument = updatedInitializer.Arguments[i];
                        if ((targetRemovedIndices is not null && targetRemovedIndices.Contains(i))
                            || ReferencesAnyRemovedParameter(argument, removedParameters, removedParameterNames))
                        {
                            initializerChanged = true;
                        }
                        else
                        {
                            keptArguments.Add(argument);
                        }
                    }

                    if (initializerChanged)
                    {
                        updatedInitializer = new ConstructorInitializer(updatedInitializer.IsBase, keptArguments);
                    }
                }
            }

            MethodBodyStatement? updatedBody = constructor.BodyStatements;
            var bodyChanged = false;
            if (constructor.BodyStatements is not null)
            {
                var keptStatements = new List<MethodBodyStatement>();
                foreach (var statement in constructor.BodyStatements)
                {
                    if (IsExcludedPropertyAssignment(statement, ownExcluded)
                        || (removedParameters.Count > 0 && IsRemovedParameterValidation(statement, removedParameters, removedParameterNames)))
                    {
                        bodyChanged = true;
                        continue;
                    }
                    keptStatements.Add(statement);
                }

                if (bodyChanged)
                {
                    updatedBody = keptStatements.Count == 0
                        ? MethodBodyStatement.Empty
                        : keptStatements;
                }
            }

            if (removedParameters.Count == 0 && !initializerChanged && !bodyChanged)
            {
                return;
            }

            var updatedSignature = new ConstructorSignature(
                signature.Type,
                signature.Description,
                signature.Modifiers,
                keptParameters,
                signature.Attributes,
                updatedInitializer);
            constructor.Update(bodyStatements: updatedBody, signature: updatedSignature);
        }

        private static HashSet<int>? FindTargetInitializerRemovedIndices(
            ConstructorInitializer initializer,
            List<ConstructorExclusionInfo>? targetExclusions,
            ConstructorProvider currentConstructor,
            HashSet<ParameterProvider> removedParameters,
            HashSet<string> removedParameterNames)
        {
            if (targetExclusions is null || initializer.Arguments.Count == 0)
            {
                return null;
            }

            var candidates = targetExclusions
                .Where(candidate => (initializer.IsBase || !ReferenceEquals(candidate.Constructor, currentConstructor))
                    && candidate.OriginalParameters.Count == initializer.Arguments.Count
                    && candidate.RemovedIndices.Count > 0)
                .ToArray();

            if (candidates.Length == 0)
            {
                return null;
            }

            if (candidates.Length == 1)
            {
                return candidates[0].RemovedIndices;
            }

            // If multiple target constructors share the same arity, prefer one whose removed positions
            // align with any removed variable arguments in the initializer.
            foreach (var candidate in candidates)
            {
                var allAligned = true;
                for (var i = 0; i < initializer.Arguments.Count; i++)
                {
                    if (ReferencesAnyRemovedParameter(initializer.Arguments[i], removedParameters, removedParameterNames)
                        && !candidate.RemovedIndices.Contains(i))
                    {
                        allAligned = false;
                        break;
                    }
                }

                if (allAligned)
                {
                    return candidate.RemovedIndices;
                }
            }

            return candidates[0].RemovedIndices;
        }

        private static bool IsExcludedPropertyAssignment(MethodBodyStatement statement, HashSet<string> ownExcluded)
            => ownExcluded.Count > 0
                && statement is ExpressionStatement { Expression: AssignmentExpression { Variable: MemberExpression member } }
                && ownExcluded.Contains(member.MemberName);

        private static bool IsRemovedParameterValidation(
            MethodBodyStatement statement,
            HashSet<ParameterProvider> removedParameters,
            HashSet<string> removedParameterNames)
            => statement is ExpressionStatement { Expression: InvokeMethodExpression { InstanceReference: TypeReferenceExpression { Type.Name: "Argument" } } invoke }
                && invoke.Arguments.Any(arg => ReferencesAnyRemovedParameter(arg, removedParameters, removedParameterNames));

        private static bool ReferencesAnyRemovedParameter(
            ValueExpression expression,
            HashSet<ParameterProvider> removedParameters,
            HashSet<string> removedParameterNames)
            => expression switch
            {
                VariableExpression variable => removedParameters.Any(p => ReferenceEquals((VariableExpression)p, variable))
                    || removedParameterNames.Contains(variable.Declaration.RequestedName),
                PositionalParameterReferenceExpression positional => removedParameterNames.Contains(positional.ParameterName),
                _ => false,
            };
    }
}

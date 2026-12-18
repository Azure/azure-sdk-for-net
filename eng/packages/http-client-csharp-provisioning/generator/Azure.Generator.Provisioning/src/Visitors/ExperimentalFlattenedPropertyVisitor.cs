// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Provisioning.Providers;
using Azure.Generator.Provisioning.Utilities;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Azure.Generator.Provisioning.Visitors
{
    /// <summary>
    /// Reconciles <see cref="System.Diagnostics.CodeAnalysis.ExperimentalAttribute"/> on flattened properties
    /// after management's <c>FlattenPropertyVisitor</c> runs.
    /// </summary>
    /// <remarks>
    /// <c>FlattenPropertyVisitor</c> copies attributes only from the inner leaf property, which causes two
    /// issues when flattening interacts with preview-only types and members:
    /// <list type="number">
    /// <item>
    /// <description>
    /// On a non-experimental type (or an experimental type flattening a wrapper with a distinct diagnostic ID),
    /// flattening through a preview-only wrapper property or model (whose leaf property has no
    /// <c>[Experimental]</c> because its type is already experimental or shared with stable paths) drops the
    /// wrapper's restriction and exposes an unmarked scalar. This visitor walks the forwarding getter chain
    /// (including nested and inherited flattening) and propagates any non-redundant <c>[Experimental]</c>
    /// attribute to the promoted property without mutating shared stable leaf models.
    /// </description>
    /// </item>
    /// <item>
    /// <description>
    /// On an already-experimental type, flattening a preview-only leaf property from a non-experimental
    /// inner model copies <c>[Experimental]</c> onto the flattened member. This visitor strips only copied
    /// <c>[Experimental]</c> attributes whose diagnostic ID matches the enclosing type's diagnostic ID,
    /// preserving any distinct experimental diagnostic IDs.
    /// </description>
    /// </item>
    /// </list>
    /// </remarks>
    internal class ExperimentalFlattenedPropertyVisitor : ScmLibraryVisitor
    {
        protected override TypeProvider? VisitType(TypeProvider type)
        {
            var enclosingDiagnosticId = ApiVersionHelpers.GetExperimentalDiagnosticId(type);
            if (enclosingDiagnosticId is not null)
            {
                foreach (var property in type.Properties)
                {
                    if (property.Attributes.Any(attribute => IsMatchingDiagnosticId(attribute, enclosingDiagnosticId)))
                    {
                        property.Update(attributes: [.. property.Attributes.Where(attribute => !IsMatchingDiagnosticId(attribute, enclosingDiagnosticId))]);
                    }
                }
            }

            foreach (var property in type.Properties)
            {
                if (property is not ProvisioningPropertyProvider
                    && property.WireInfo is not null
                    && !property.Attributes.Any(ApiVersionHelpers.IsExperimental)
                    && FindExperimentalAttribute(property, new HashSet<PropertyProvider>(), enclosingDiagnosticId, includeEnclosingType: false) is { } attribute)
                {
                    property.Update(attributes: [.. property.Attributes, attribute]);
                }
            }

            return base.VisitType(type);
        }

        private static AttributeStatement? FindExperimentalAttribute(
            PropertyProvider property,
            HashSet<PropertyProvider> visited,
            string? excludedDiagnosticId,
            bool includeEnclosingType)
        {
            if (!visited.Add(property))
            {
                return null;
            }

            var attribute = FindNonRedundantExperimentalAttribute(property.Attributes, excludedDiagnosticId)
                ?? (includeEnclosingType ? FindNonRedundantExperimentalAttribute(property.EnclosingType, excludedDiagnosticId) : null);
            if (attribute is not null)
            {
                return attribute;
            }

            if (property is ProvisioningPropertyProvider || GetForwardedMember(property.Body) is not
                { Inner: MemberExpression { Inner: null } outerMember } forwarded)
            {
                return null;
            }

            // The management flattening provider is internal to the pinned dependency. Its
            // public getter AST retains the forwarding path, including nested and inherited
            // flattening. Follow that path without changing attributes on shared stable leaf providers.
            var outer = FindPropertyInHierarchy(property.EnclosingType, outerMember);
            if (outer is null)
            {
                return null;
            }

            var includeOuterEnclosingType = includeEnclosingType || !ReferenceEquals(outer.EnclosingType, property.EnclosingType);
            attribute = FindExperimentalAttribute(outer, visited, excludedDiagnosticId, includeOuterEnclosingType);
            if (attribute is not null)
            {
                return attribute;
            }

            var innerType = ResolveTypeProvider(outer.Type);
            if (innerType is null)
            {
                return null;
            }

            foreach (var current in GetTypeHierarchy(innerType))
            {
                attribute = FindNonRedundantExperimentalAttribute(current, excludedDiagnosticId);
                if (attribute is not null)
                {
                    return attribute;
                }

                var inner = FindPropertyOnType(current, forwarded.MemberName);
                if (inner is not null)
                {
                    return FindExperimentalAttribute(inner, visited, excludedDiagnosticId, includeEnclosingType: true);
                }
            }

            return null;
        }

        private static bool IsMatchingDiagnosticId(AttributeStatement attribute, string? diagnosticId)
            => diagnosticId is not null
                && string.Equals(ApiVersionHelpers.GetExperimentalDiagnosticId(attribute), diagnosticId, StringComparison.Ordinal);

        private static AttributeStatement? FindNonRedundantExperimentalAttribute(
            IEnumerable<AttributeStatement> attributes,
            string? excludedDiagnosticId)
            => attributes.FirstOrDefault(attribute =>
                ApiVersionHelpers.IsExperimental(attribute)
                && !IsMatchingDiagnosticId(attribute, excludedDiagnosticId));

        private static AttributeStatement? FindNonRedundantExperimentalAttribute(
            TypeProvider type,
            string? excludedDiagnosticId)
            => FindNonRedundantExperimentalAttribute(type.Attributes, excludedDiagnosticId)
                ?? (type.CustomCodeView is { } customCodeView
                    ? FindNonRedundantExperimentalAttribute(customCodeView.Attributes, excludedDiagnosticId)
                    : null);

        private static PropertyProvider? FindPropertyInHierarchy(TypeProvider startType, MemberExpression member)
        {
            foreach (var current in GetTypeHierarchy(startType))
            {
                PropertyProvider? nameMatch = null;
                foreach (var candidate in GetCandidateProperties(current))
                {
                    if (ReferenceEquals((MemberExpression)candidate, member))
                    {
                        return candidate;
                    }

                    nameMatch ??= string.Equals(candidate.Name, member.MemberName, StringComparison.Ordinal)
                        ? candidate
                        : null;
                }

                if (nameMatch is not null)
                {
                    return nameMatch;
                }
            }

            return null;
        }

        private static PropertyProvider? FindPropertyOnType(TypeProvider type, string memberName)
            => type.CanonicalView.Properties.FirstOrDefault(candidate => string.Equals(candidate.Name, memberName, StringComparison.Ordinal))
                ?? type.Properties.FirstOrDefault(candidate => string.Equals(candidate.Name, memberName, StringComparison.Ordinal))
                ?? type.CustomCodeView?.Properties.FirstOrDefault(candidate => string.Equals(candidate.Name, memberName, StringComparison.Ordinal));

        private static IEnumerable<PropertyProvider> GetCandidateProperties(TypeProvider type)
            => type.Properties
                .Concat(type.CustomCodeView?.Properties ?? [])
                .Concat(type.CanonicalView.Properties);

        private static IEnumerable<TypeProvider> GetTypeHierarchy(TypeProvider startType)
        {
            var visitedTypes = new HashSet<CSharpType>();
            TypeProvider? current = startType;

            while (current is not null && visitedTypes.Add(current.Type))
            {
                yield return current;
                current = current.BaseType is { } baseType ? ResolveTypeProvider(baseType) : null;
            }
        }

        private static TypeProvider? ResolveTypeProvider(CSharpType type)
        {
            var typeFactory = ProvisioningGenerator.Instance.TypeFactory;
            if (typeFactory.CSharpTypeMap.TryGetValue(type, out var provider))
            {
                return provider;
            }

            if (string.IsNullOrEmpty(type.Namespace))
            {
                return null;
            }

            return ProvisioningGenerator.Instance.SourceInputModel.FindForTypeInCurrentCompilation(
                type.Namespace,
                type.Name,
                type.DeclaringType?.Name,
                includeReferencedAssemblies: true);
        }

        private static MemberExpression? GetForwardedMember(PropertyBody body)
        {
            if (body is not MethodPropertyBody methodBody)
            {
                return null;
            }

            var statement = methodBody.Getter is MethodBodyStatements statements
                ? statements.Statements.LastOrDefault()
                : methodBody.Getter;
            if (statement is not ExpressionStatement { Expression: KeywordExpression { Keyword: "return" } returned })
            {
                return null;
            }

            var expression = returned.Expression is TernaryConditionalExpression conditional
                ? conditional.Alternative
                : returned.Expression;
            return expression as MemberExpression;
        }
    }
}

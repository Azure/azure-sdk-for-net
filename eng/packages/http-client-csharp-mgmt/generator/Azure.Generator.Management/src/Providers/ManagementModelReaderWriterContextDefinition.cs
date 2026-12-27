// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Providers
{
    /// <summary>
    /// Extends <see cref="ModelReaderWriterContextDefinition"/> to include internal models
    /// whose wrapping properties were internalized by <see cref="Visitors.FlattenPropertyVisitor"/>.
    /// </summary>
    internal class ManagementModelReaderWriterContextDefinition : ModelReaderWriterContextDefinition
    {
        private const string DefaultObsoleteDiagnosticId = "CS0618";
        private const string ExperimentalAttributeFullName = "System.Diagnostics.CodeAnalysis.ExperimentalAttribute";
        private static readonly CSharpType s_buildableAttributeType = new CSharpType(typeof(ModelReaderWriterBuildableAttribute));

        protected override IReadOnlyList<MethodBodyStatement> BuildAttributes()
        {
            var baseAttributes = base.BuildAttributes();
            var flattenedModels = ManagementClientGenerator.Instance.OutputLibrary.FlattenedModels;
            if (flattenedModels.Count == 0)
            {
                return baseAttributes;
            }

            var attributes = new Dictionary<string, MethodBodyStatement>(StringComparer.Ordinal);
            var others = new List<MethodBodyStatement>();
            foreach (var attribute in baseAttributes)
            {
                var identity = GetBuildableAttributeIdentity(attribute);
                if (identity is not null)
                {
                    attributes[identity] = attribute;
                }
                else
                {
                    others.Add(attribute);
                }
            }

            var customizedBuildableTypes = BuildCustomizedBuildableTypes();
            var added = false;

            foreach (var model in flattenedModels)
            {
                if (!ShouldWriteProvider(model)
                    || !IsResolvableBuildableType(model.Type)
                    || !HasWritableModelReaderWriterSerialization(model))
                {
                    continue;
                }

                var identity = GetTypeIdentity(model.Type);
                if (attributes.ContainsKey(identity) || customizedBuildableTypes.Contains(identity))
                {
                    continue;
                }

                var attributeStatement = new AttributeStatement(s_buildableAttributeType, TypeOf(model.Type));
                AddAttributeForType(attributes, attributeStatement, model, identity);
                added = true;
            }

            if (!added)
            {
                return baseAttributes;
            }

            return [.. attributes.OrderBy(a => GetSimpleTypeName(a.Key)).Select(kvp => kvp.Value), .. others];
        }

        private static bool HasWritableModelReaderWriterSerialization(ModelProvider model)
            => model.SerializationProviders
                .OfType<MrwSerializationTypeDefinition>()
                .Any(ShouldWriteProvider);

        private static void AddAttributeForType(
            Dictionary<string, MethodBodyStatement> attributes,
            AttributeStatement attributeStatement,
            TypeProvider typeProvider,
            string key)
        {
            AttributeStatement? experimentalOrObsoleteAttribute = typeProvider.CanonicalView.Attributes
                .FirstOrDefault(a => IsExperimentalAttribute(a) || a.Type.Equals(typeof(ObsoleteAttribute)));

            if (experimentalOrObsoleteAttribute is not null && IsExperimentalAttribute(experimentalOrObsoleteAttribute))
            {
                string justification = $"{typeProvider.Type} is experimental and may change in future versions.";
                attributes.Add(key, new SuppressionStatement(attributeStatement, experimentalOrObsoleteAttribute.Arguments[0], justification));
            }
            else if (experimentalOrObsoleteAttribute?.Type.Equals(typeof(ObsoleteAttribute)) == true)
            {
                string justification = $"{typeProvider.Type} is obsolete and may be removed in future versions.";
                attributes.Add(key, new SuppressionStatement(attributeStatement, Literal(DefaultObsoleteDiagnosticId), justification));
            }
            else
            {
                attributes.Add(key, attributeStatement);
            }
        }

        private static bool IsExperimentalAttribute(AttributeStatement attribute)
            => string.Equals(attribute.Type.FullyQualifiedName, ExperimentalAttributeFullName, StringComparison.Ordinal);

        private HashSet<string> BuildCustomizedBuildableTypes()
        {
            var customizedTypes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var attribute in CustomCodeView?.Attributes ?? [])
            {
                var identity = GetBuildableAttributeIdentity(attribute);
                if (identity is not null)
                {
                    customizedTypes.Add(identity);
                }
            }

            return customizedTypes;
        }

        private static string? GetBuildableAttributeIdentity(MethodBodyStatement attribute)
        {
            var attributeStatement = attribute switch
            {
                AttributeStatement direct => direct,
                SuppressionStatement suppression => suppression.AsStatement<AttributeStatement>(),
                _ => null
            };

            if (attributeStatement is null || !string.Equals(
                attributeStatement.Type.FullyQualifiedName,
                s_buildableAttributeType.FullyQualifiedName,
                StringComparison.Ordinal))
            {
                return null;
            }

            foreach (var argument in attributeStatement.Arguments)
            {
                if (argument is TypeOfExpression typeOf)
                {
                    return GetTypeIdentity(typeOf.Type);
                }
            }

            return null;
        }

        private static string GetTypeIdentity(CSharpType type)
        {
            var name = type.FullyQualifiedName.TrimStart('.');
            return type.Arguments.Count == 0
                ? name
                : $"{name}<{string.Join(",", type.Arguments.Select(GetTypeIdentity))}>";
        }

        private static string GetSimpleTypeName(string fullyQualifiedName)
        {
            var lastDotIndex = fullyQualifiedName.LastIndexOf('.');
            return lastDotIndex >= 0 ? fullyQualifiedName[(lastDotIndex + 1)..] : fullyQualifiedName;
        }
    }
}

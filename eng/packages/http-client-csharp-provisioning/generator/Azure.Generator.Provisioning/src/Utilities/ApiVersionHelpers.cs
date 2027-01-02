// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Provisioning.Utilities
{
    internal static class ApiVersionHelpers
    {
        internal static bool IsPreviewApiVersion(string version)
            => version.Contains("preview", StringComparison.OrdinalIgnoreCase)
                || version.Contains("beta", StringComparison.OrdinalIgnoreCase);

        internal static bool IsStablePackage(string outputDirectory, string packageName)
        {
            if (string.IsNullOrWhiteSpace(outputDirectory) || string.IsNullOrWhiteSpace(packageName))
            {
                return false;
            }

            try
            {
                var path = Path.Combine(outputDirectory, "src", $"{packageName}.csproj");
                if (!File.Exists(path))
                {
                    return false;
                }

                var versions = XDocument.Load(path).Root?.Elements()
                    .Where(element => element.Name.LocalName == "PropertyGroup")
                    .Elements()
                    .Where(element => element.Name.LocalName == "Version")
                    .ToArray();
                return versions is { Length: 1 } && IsStablePackageVersion(versions[0].Value);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or XmlException)
            {
                return false;
            }
        }

        internal static bool IsStablePackageVersion(string? version)
        {
            if (string.IsNullOrWhiteSpace(version))
            {
                return false;
            }

            var trimmed = version.Trim();
            var plusIndex = trimmed.IndexOf('+');
            if (plusIndex >= 0)
            {
                if (plusIndex == trimmed.Length - 1)
                {
                    return false;
                }

                trimmed = trimmed[..plusIndex];
            }

            return !trimmed.Contains('-')
                && trimmed.All(c => c is >= '0' and <= '9' or '.')
                && Version.TryParse(trimmed, out _);
        }

        internal static IReadOnlyList<AttributeStatement> BuildExperimentalAttributes(IReadOnlyList<string> apiVersions)
            => ProvisioningGenerator.Instance.IsStablePackage
                && apiVersions.Count > 0
                && apiVersions.All(IsPreviewApiVersion)
                ? [new AttributeStatement(typeof(ExperimentalAttribute), [Literal("AZPROVISION001")])]
                : [];

        internal static bool IsExperimental(AttributeStatement attribute)
            => attribute.Type.Name == nameof(ExperimentalAttribute)
                && attribute.Type.Namespace == typeof(ExperimentalAttribute).Namespace;

        internal static string? GetExperimentalDiagnosticId(AttributeStatement attribute)
        {
            if (!IsExperimental(attribute) || attribute.Arguments.Count == 0)
            {
                return null;
            }

            var argument = attribute.Arguments[0];
            while (argument is ScopedApi scoped)
            {
                argument = scoped.Original;
            }

            return argument is LiteralExpression { Literal: string diagnosticId }
                ? diagnosticId
                : null;
        }

        internal static string? GetExperimentalDiagnosticId(TypeProvider type)
            => type.Attributes.Select(GetExperimentalDiagnosticId).FirstOrDefault(id => id is not null)
                ?? type.CustomCodeView?.Attributes.Select(GetExperimentalDiagnosticId).FirstOrDefault(id => id is not null);

        internal static bool HasExperimentalAttribute(TypeProvider type)
            => type.Attributes.Any(IsExperimental)
                || type.CustomCodeView?.Attributes.Any(IsExperimental) == true;

        internal static IReadOnlyList<MethodBodyStatement> BuildTypeAttributes(
            TypeProvider provider,
            IReadOnlyList<MethodBodyStatement> attributes,
            IReadOnlyList<string> apiVersions)
            => attributes.OfType<AttributeStatement>().Any(IsExperimental)
                || provider.CustomCodeView?.Attributes.Any(IsExperimental) == true
                ? attributes
                : [.. attributes, .. BuildExperimentalAttributes(apiVersions)];
    }
}

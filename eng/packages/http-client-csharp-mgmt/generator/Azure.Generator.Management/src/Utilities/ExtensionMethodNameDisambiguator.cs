// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Models;
using System.Collections.Generic;
using System.Linq;

namespace Azure.Generator.Management.Utilities
{
    /// <summary>
    /// Resolves naming collisions among <see cref="ResourceOperationKind.List"/> extension methods
    /// belonging to the same resource on a single mockable host provider.
    /// </summary>
    internal static class ExtensionMethodNameDisambiguator
    {
        /// <summary>
        /// Disambiguates any colliding <see cref="ResourceOperationKind.List"/> sync method names in
        /// <paramref name="resolvedSyncNames"/> by appending a <c>By{Suffix}</c> discriminator derived from
        /// differing scope patterns or intermediate operation path segments. Methods that remain ambiguous
        /// are set to <see langword="null"/> so the caller falls back to the REST convenience method name.
        /// </summary>
        internal static void DisambiguateCollidingListNames(
            Dictionary<ResourceMethod, string?> resolvedSyncNames,
            RequestPathPattern resourceScopeIdPattern)
        {
            var collidingGroups = resolvedSyncNames
                .Where(kvp => kvp.Key.Kind == ResourceOperationKind.List && kvp.Value is not null)
                .GroupBy(kvp => kvp.Value!, kvp => kvp.Key)
                .Where(g => g.Count() > 1)
                .ToList();

            foreach (var group in collidingGroups)
            {
                var baseSyncName = group.Key;
                var colliding = group.ToList();

                var candidates = colliding.Select(m => m.Scope.ScopeIdPattern).Distinct().Count() > 1
                    ? BuildScopeCandidates(colliding, baseSyncName, resourceScopeIdPattern)
                    : BuildExtraPathSegmentCandidates(colliding, baseSyncName);

                ApplyUniqueCandidates(resolvedSyncNames, candidates);
            }
        }

        private static Dictionary<ResourceMethod, string?> BuildScopeCandidates(
            IReadOnlyList<ResourceMethod> colliding,
            string baseSyncName,
            RequestPathPattern resourceScopeIdPattern)
        {
            var ownScopeMatches = colliding
                .Where(m => m.Scope.ScopeIdPattern.Equals(resourceScopeIdPattern))
                .ToList();
            var primaryMethod = ownScopeMatches.Count == 1 ? ownScopeMatches[0] : null;

            var candidates = new Dictionary<ResourceMethod, string?>(colliding.Count);
            foreach (var method in colliding)
            {
                if (ReferenceEquals(method, primaryMethod))
                {
                    candidates[method] = baseSyncName;
                }
                else if (TryGetScopeSuffix(method.Scope.ScopeIdPattern) is { Length: > 0 } scopeSuffix)
                {
                    candidates[method] = $"{baseSyncName}By{scopeSuffix}";
                }
                else
                {
                    candidates[method] = null;
                }
            }

            return candidates;
        }

        private static Dictionary<ResourceMethod, string?> BuildExtraPathSegmentCandidates(
            IReadOnlyList<ResourceMethod> colliding,
            string baseSyncName)
        {
            var candidates = new Dictionary<ResourceMethod, string?>(colliding.Count);
            foreach (var method in colliding)
            {
                var extraSegment = TryGetExtraPathSegmentSuffix(method.OperationPath, method.Scope.ScopeIdPattern);
                candidates[method] = extraSegment is { Length: > 0 }
                    ? $"{baseSyncName}By{extraSegment}"
                    : baseSyncName;
            }

            return candidates;
        }

        private static void ApplyUniqueCandidates(
            Dictionary<ResourceMethod, string?> resolvedSyncNames,
            IReadOnlyDictionary<ResourceMethod, string?> candidates)
        {
            foreach (var (method, candidate) in candidates)
            {
                resolvedSyncNames[method] = candidate is not null && candidates.Values.Count(c => c == candidate) == 1
                    ? candidate
                    : null;
            }
        }

        internal static string? TryGetScopeSuffix(RequestPathPattern scopeIdPattern)
        {
            if (scopeIdPattern.ResourceType.Count > 1 && scopeIdPattern.ResourceType[^1].IsConstant)
            {
                return scopeIdPattern.ResourceType[^1].Value.SingularizeLastWord();
            }

            for (int i = scopeIdPattern.Count - 1; i >= 0; i--)
            {
                var segment = scopeIdPattern[i];
                if (segment.IsConstant && !segment.IsProvidersSegment)
                {
                    return segment.Value.SingularizeLastWord();
                }
            }

            return null;
        }

        internal static string? TryGetExtraPathSegmentSuffix(RequestPathPattern operationPath, RequestPathPattern scopeIdPattern)
        {
            var startIndex = scopeIdPattern.Count;
            // Skip leading /providers/{providerNamespace} after the scope prefix.
            if (startIndex < operationPath.Count && operationPath[startIndex].IsProvidersSegment)
            {
                startIndex += 2;
            }

            // Exclude the final resource collection segment (operationPath.Count - 1) and look for
            // the last constant intermediate segment (e.g. "locations" in ".../locations/{location}/foos").
            for (int i = operationPath.Count - 2; i >= startIndex; i--)
            {
                var segment = operationPath[i];
                if (segment.IsConstant && !segment.IsProvidersSegment)
                {
                    return segment.Value.SingularizeLastWord();
                }
            }

            return null;
        }
    }
}

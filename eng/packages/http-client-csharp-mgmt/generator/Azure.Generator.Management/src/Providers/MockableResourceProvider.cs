// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Generator.Management.Models;
using Azure.Generator.Management.Providers.OperationMethodProviders;
using Azure.Generator.Management.Snippets;
using Azure.Generator.Management.Utilities;
using Azure.ResourceManager;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Providers
{
    internal class MockableResourceProvider : TypeProvider
    {
        private protected readonly IReadOnlyList<ResourceClientProvider> _resources;
        private protected readonly IReadOnlyDictionary<ResourceClientProvider, IReadOnlyList<ResourceMethod>> _resourceMethods;
        private protected readonly IReadOnlyList<NonResourceMethod> _nonResourceMethods;
        private readonly Dictionary<InputClient, RestClientInfo> _clientInfos;

        private readonly OperationContext _operationContext;

        /// <summary>
        /// Creates a new instance of the <see cref="MockableResourceProvider"/> class.
        /// </summary>
        /// <param name="resourceScope">the scope of this mockable resource.</param>
        /// <param name="resources">the resources in this scope.</param>
        /// <param name="resourceMethods">the resource methods that belong to this scope.</param>
        /// <param name="nonResourceMethods">the non-resource methods that belong to this scope.</param>
        private MockableResourceProvider(ResourceScope resourceScope, IReadOnlyList<ResourceClientProvider> resources, IReadOnlyDictionary<ResourceClientProvider, IReadOnlyList<ResourceMethod>> resourceMethods, IReadOnlyList<NonResourceMethod> nonResourceMethods)
            : this(ResourceHelpers.GetArmCoreTypeFromScope(resourceScope), OperationContext.Create(RequestPathPattern.GetFromScope(resourceScope)), resources, resourceMethods, nonResourceMethods)
        {
        }

        /// <summary>
        /// Creates a new instance of <see cref="MockableResourceProvider"/> if there are resources or methods to generate.
        /// </summary>
        /// <param name="resourceScope">The scope of this mockable resource.</param>
        /// <param name="resources">The resources in this scope.</param>
        /// <param name="resourceMethods">The resource methods that belong to this scope.</param>
        /// <param name="nonResourceMethods">The non-resource methods that belong to this scope.</param>
        /// <returns>A new instance of <see cref="MockableResourceProvider"/> if there are resources or methods, otherwise null.</returns>
        public static MockableResourceProvider? TryCreate(ResourceScope resourceScope, IReadOnlyList<ResourceClientProvider> resources, IReadOnlyDictionary<ResourceClientProvider, IReadOnlyList<ResourceMethod>> resourceMethods, IReadOnlyList<NonResourceMethod> nonResourceMethods)
        {
            if (resources.Count == 0 && resourceMethods.Count == 0 && nonResourceMethods.Count == 0)
            {
                return null;
            }
            return new MockableResourceProvider(resourceScope, resources, resourceMethods, nonResourceMethods);
        }

        private protected MockableResourceProvider(CSharpType armCoreType, OperationContext operationContext, IReadOnlyList<ResourceClientProvider> resources, IReadOnlyDictionary<ResourceClientProvider, IReadOnlyList<ResourceMethod>> resourceMethods, IReadOnlyList<NonResourceMethod> nonResourceMethods)
        {
            _resources = resources;
            _resourceMethods = resourceMethods;
            _nonResourceMethods = nonResourceMethods;
            ArmCoreType = armCoreType;
            _operationContext = operationContext;
            _clientInfos = BuildRestClientInfos(resourceMethods.Values.SelectMany(m => m).Select(m => m.InputClient).Concat(nonResourceMethods.Select(m => m.InputClient)), this);
        }

        private static Dictionary<InputClient, RestClientInfo> BuildRestClientInfos(
            IEnumerable<InputClient> inputClients,
            TypeProvider enclosingType)
        {
            var clientInfos = new Dictionary<InputClient, RestClientInfo>();
            foreach (var inputClient in inputClients)
            {
                if (clientInfos.ContainsKey(inputClient))
                {
                    continue;
                }

                var thisResource = This.As<ArmResource>();
                var restClientProvider = ManagementClientGenerator.Instance.TypeFactory.CreateClient(inputClient)!;

                var clientDiagnosticsField = new FieldProvider(
                    FieldModifiers.Private,
                    typeof(ClientDiagnostics),
                    ResourceHelpers.GetClientDiagnosticsFieldName(restClientProvider.Name),
                    enclosingType);
                var clientDiagnosticsProperty = new PropertyProvider(
                    null,
                    MethodSignatureModifiers.Private,
                    typeof(ClientDiagnostics),
                    ResourceHelpers.GetClientDiagnosticsPropertyName(restClientProvider.Name),
                    new ExpressionPropertyBody(
                        clientDiagnosticsField.Assign(
                            New.Instance(typeof(ClientDiagnostics), Literal(enclosingType.Type.Namespace), ProviderConstantsProvider.DefaultProviderNamespace, thisResource.Diagnostics()),
                            nullCoalesce: true)),
                    enclosingType);

                var restClientField = new FieldProvider(
                    FieldModifiers.Private,
                    restClientProvider.Type,
                    ResourceHelpers.GetRestClientFieldName(restClientProvider.Name),
                    enclosingType);
                var restClientProperty = new PropertyProvider(
                    null,
                    MethodSignatureModifiers.Private,
                    restClientProvider.Type,
                    ResourceHelpers.GetRestClientPropertyName(restClientProvider.Name),
                    new ExpressionPropertyBody(
                        restClientField.Assign(
                            New.Instance(restClientProvider.Type, [clientDiagnosticsProperty, thisResource.Pipeline(), thisResource.Diagnostics().Property(nameof(DiagnosticsOptions.ApplicationId)), thisResource.Endpoint(), .. inputClient.NeedsApiVersionField ? new[] { inputClient.ConstructorApiVersion is { } constructorVersion
                            ? InputClientExtensions.BuildConstructorApiVersion(constructorVersion)
                            : Literal(inputClient.CurrentApiVersion) } : [], .. inputClient.NeedsApiVersionResolver ? new[] { InputClientExtensions.BuildApiVersionResolver() } : []]),
                            nullCoalesce: true)),
                    enclosingType);

                clientInfos.Add(inputClient, new RestClientInfo(restClientProvider, restClientField, restClientProperty, clientDiagnosticsField, clientDiagnosticsProperty));
            }
            return clientInfos;
        }

        internal CSharpType ArmCoreType { get; }

        protected override string BuildNamespace() => $"{base.BuildNamespace()}.Mocking";

        protected override string BuildName() => $"Mockable{ManagementClientGenerator.Instance.TypeFactory.ResourceProviderName}{ArmCoreType.Name}";

        protected override FormattableString BuildDescription() => $"A class to add extension methods to {ArmCoreType:C}.";

        protected override string BuildRelativeFilePath() => Path.Combine("src", "Generated", "Extensions", $"{Name}.cs");

        protected override IReadOnlyList<CSharpType> BuildBodyDependencyTypes()
            => ManagementMethodProvider.GetBodyDependencyTypes(Methods);

        protected override CSharpType? BuildBaseType() => typeof(ArmResource);

        protected override ConstructorProvider[] BuildConstructors()
            => [ConstructorProviderHelpers.BuildMockingConstructor(this), BuildResourceIdentifierConstructor()];

        private ConstructorProvider BuildResourceIdentifierConstructor()
        {
            var idParameter = new ParameterProvider("id", $"The identifier of the resource that is the target of operations.", typeof(ResourceIdentifier));
            var parameters = new List<ParameterProvider>
            {
                new("client", $"The client parameters to use in these operations.", typeof(ArmClient)),
                idParameter
            };

            var initializer = new ConstructorInitializer(true, parameters);
            var signature = new ConstructorSignature(
                Type,
                $"Initializes a new instance of {Type:C} class.",
                MethodSignatureModifiers.Internal,
                parameters,
                null,
                initializer);

            return new ConstructorProvider(signature, MethodBodyStatement.Empty, this);
        }

        protected override FieldProvider[] BuildFields()
        {
            var fields = new List<FieldProvider>(_clientInfos.Count * 2);
            foreach (var clientInfo in _clientInfos.Values)
            {
                // add the client diagnostics field
                fields.Add(clientInfo.DiagnosticsField);
                // add the rest client field
                fields.Add(clientInfo.RestClientField);
            }

            return [.. fields];
        }

        protected override PropertyProvider[] BuildProperties()
        {
            var properties = new List<PropertyProvider>(_clientInfos.Count * 2);
            foreach (var clientInfo in _clientInfos.Values)
            {
                if (clientInfo.DiagnosticProperty is not null)
                {
                    // add the client diagnostics property
                    properties.Add(clientInfo.DiagnosticProperty);
                }
                if (clientInfo.RestClientProperty is not null)
                {
                    // add the rest client property
                    properties.Add(clientInfo.RestClientProperty);
                }
            }

            return [.. properties];
        }

        protected override IReadOnlyList<MethodProvider> BuildMethodsForBackCompatibility(IEnumerable<MethodProvider> originalMethods)
        {
            if (LastContractView?.Methods == null || LastContractView.Methods.Count == 0)
            {
                return [.. originalMethods];
            }

            var originalMethodList = originalMethods as IReadOnlyList<MethodProvider> ?? [.. originalMethods];
            var backCompatMethods = base.BuildMethodsForBackCompatibility(originalMethodList);

            return BackCompatHelper.DecorateBackwardCompatibilityMethods(backCompatMethods, originalMethodList);
        }

        protected override MethodProvider[] BuildMethods()
        {
            var methods = new List<MethodProvider>(_resources.Count * 3 + _resourceMethods.Count * 2 + _nonResourceMethods.Count * 2);
            foreach (var resource in _resources)
            {
                methods.AddRange(BuildMethodsForResource(resource));
            }

            foreach (var (resource, resourceMethods) in _resourceMethods)
            {
                var resolvedSyncNames = ResolveResourceMethodSyncNames(resource, resourceMethods);
                foreach (var resourceMethod in resourceMethods)
                {
                    methods.Add(BuildResourceServiceMethod(resource, resourceMethod, true, _operationContext, resolvedSyncNames[resourceMethod]));
                    methods.Add(BuildResourceServiceMethod(resource, resourceMethod, false, _operationContext, resolvedSyncNames[resourceMethod]));
                }
            }

            foreach (var method in _nonResourceMethods)
            {
                // Process both async and sync method variants
                methods.Add(BuildServiceMethod(method.InputMethod, method.InputClient, true));
                methods.Add(BuildServiceMethod(method.InputMethod, method.InputClient, false));
            }

            return [.. methods];
        }

        private IEnumerable<MethodProvider> BuildMethodsForResource(ResourceClientProvider resource)
        {
            if (resource.IsSingleton)
            {
                var resourceMethodSignature = resource.FactoryMethodSignature;
                var bodyStatement = Return(
                    New.Instance(
                        resource.Type,
                        This.As<ArmResource>().Client(),
                        BuildSingletonResourceIdentifier(This.As<ArmResource>().Id(), resource.ResourceTypeValue, resource.SingletonResourceName!)));
                var method = new MethodProvider(
                    resourceMethodSignature,
                    bodyStatement,
                    this);

                // Copy the enhanced XML documentation from the singleton resource's Get method if available
                var getMethod = resource.Methods.FirstOrDefault(m => m.Signature.Name == "Get");
                if (getMethod?.XmlDocs?.Summary != null)
                {
                    method.XmlDocs?.Update(summary: getMethod.XmlDocs.Summary);
                }

                yield return method;
            }
            else
            {
                // the first method is returning the collection
                var collection = resource.ResourceCollection!;
                var collectionMethodSignature = resource.FactoryMethodSignature;

                var thisResource = This.As<ArmResource>();
                MethodBodyStatement bodyStatement;
                if (collectionMethodSignature.Parameters.Count > 0)
                {
                    // GetCachedClient keys only on the collection type, so it would ignore different path parameter values.
                    bodyStatement = Return(New.Instance(collection.Type,
                        [thisResource.Client(), thisResource.Id(), .. collectionMethodSignature.Parameters]));
                }
                else
                {
                    bodyStatement = Return(thisResource.GetCachedClient(new CodeWriterDeclaration("client"),
                        client => New.Instance(collection.Type, client, thisResource.Id())));
                }
                yield return new MethodProvider(
                    collectionMethodSignature,
                    bodyStatement,
                    this);
                // the second and third methods are the sync and async version of the Get method on the collection
                // find the method
                var getMethod = collection.Methods.FirstOrDefault(m => m.Signature.Name == "Get");
                var getAsyncMethod = collection.Methods.FirstOrDefault(m => m.Signature.Name == "GetAsync");
                if (getAsyncMethod is not null)
                {
                    // we should be sure that this would never be null, but this null check here is just ensuring that we never crash
                    yield return BuildGetMethod(this, getAsyncMethod, collectionMethodSignature, $"Get{resource.ResourceName}Async");
                }

                if (getMethod is not null)
                {
                    // we should be sure that this would never be null, but this null check here is just ensuring that we never crash
                    yield return BuildGetMethod(this, getMethod, collectionMethodSignature, $"Get{resource.ResourceName}");
                }

                static MethodProvider BuildGetMethod(TypeProvider enclosingType, MethodProvider resourceGetMethod, MethodSignature collectionGetSignature, string methodName)
                {
                    var signature = new MethodSignature(
                        methodName,
                        resourceGetMethod.Signature.Description,
                        resourceGetMethod.Signature.Modifiers,
                        resourceGetMethod.Signature.ReturnType,
                        resourceGetMethod.Signature.ReturnDescription,
                        [.. collectionGetSignature.Parameters, .. resourceGetMethod.Signature.Parameters],
                        Attributes: [new AttributeStatement(typeof(ForwardsClientCallsAttribute))]);

                    var method = new MethodProvider(
                        signature,
                        // invoke on a MethodSignature would handle the async extra calls and keyword automatically
                        Return(This.Invoke(collectionGetSignature).Invoke(resourceGetMethod.Signature)),
                        enclosingType);

                    // Copy the enhanced XML documentation from the collection's Get method
                    if (resourceGetMethod.XmlDocs?.Summary != null)
                    {
                        method.XmlDocs?.Update(summary: resourceGetMethod.XmlDocs.Summary);
                    }

                    return method;
                }
            }
        }

        private protected virtual bool HostsSingletonFactory(ResourceClientProvider resource) =>
            resource.IsSingleton && _resources.Contains(resource);

        private string? GetBaseResourceMethodSyncNameOverride(ResourceClientProvider resource, ResourceMethod method)
        {
            // Explicit List client names override the synthesized plural extension method name.
            if (method.Kind == ResourceOperationKind.List &&
                ManagementClientGenerator.Instance.InputLibrary.ClientNameOverriddenMethods.Contains(method.InputMethod))
            {
                return null;
            }

            var pluralName = resource.PreserveResourceNameCasing ? resource.PluralResourceName : null;
            var syncName = ResourceHelpers.GetExtensionOperationMethodName(method.Kind, resource.ResourceName, isAsync: false, pluralName);

            // When a singleton's List method is hosted on the same extension class as its factory method
            // and the pluralized name collides with the factory name (e.g. "DiagnosticSettings"),
            // fall back to "GetAll{ResourceName}" to avoid shadowing.
            if (HostsSingletonFactory(resource) &&
                method.Kind == ResourceOperationKind.List &&
                syncName is not null &&
                syncName == resource.FactoryMethodSignature.Name)
            {
                return $"GetAll{resource.ResourceName}";
            }

            return syncName;
        }

        private protected IReadOnlyDictionary<ResourceMethod, string?> ResolveResourceMethodSyncNames(
            ResourceClientProvider resource,
            IReadOnlyList<ResourceMethod> resourceMethods)
        {
            var resolved = new Dictionary<ResourceMethod, string?>(resourceMethods.Count);
            foreach (var method in resourceMethods)
            {
                resolved[method] = GetBaseResourceMethodSyncNameOverride(resource, method);
            }

            // Detect and disambiguate colliding List methods hosted on the same provider.
            foreach (var group in resourceMethods
                .Where(m => m.Kind == ResourceOperationKind.List && resolved[m] is not null)
                .GroupBy(m => resolved[m]!)
                .Where(g => g.Count() > 1))
            {
                var baseSyncName = group.Key;
                var colliding = group.ToList();

                // 1. Try disambiguating by ScopeIdPattern when methods target different scopes
                //    (e.g. multiple extension scopes hosted on MockableArmClientProvider).
                var distinctScopes = colliding.Select(m => m.Scope.ScopeIdPattern).Distinct().Count();
                if (distinctScopes > 1)
                {
                    var ownScopeMatches = colliding
                        .Where(m => m.Scope.ScopeIdPattern.Equals(resource.ResourceScopeIdPattern))
                        .ToList();
                    var primaryMethod = ownScopeMatches.Count == 1 ? ownScopeMatches[0] : null;

                    var scopeCandidates = new Dictionary<ResourceMethod, string?>(colliding.Count);
                    foreach (var m in colliding)
                    {
                        if (ReferenceEquals(m, primaryMethod))
                        {
                            scopeCandidates[m] = baseSyncName;
                        }
                        else if (TryGetScopeSuffix(m.Scope.ScopeIdPattern) is { Length: > 0 } scopeSuffix)
                        {
                            scopeCandidates[m] = $"{baseSyncName}By{scopeSuffix}";
                        }
                        else
                        {
                            scopeCandidates[m] = null;
                        }
                    }

                    foreach (var m in colliding)
                    {
                        var candidate = scopeCandidates[m];
                        resolved[m] = candidate is not null && scopeCandidates.Values.Count(c => c == candidate) == 1
                            ? candidate
                            : null;
                    }
                    continue;
                }

                // 2. Same ScopeIdPattern: try disambiguating by a differing constant path segment
                //    (e.g. ".../bars" vs ".../locations/{location}/bars").
                var pathCandidates = new Dictionary<ResourceMethod, string?>(colliding.Count);
                foreach (var m in colliding)
                {
                    var extraSegment = TryGetExtraPathSegmentSuffix(m.OperationPath, m.Scope.ScopeIdPattern);
                    pathCandidates[m] = extraSegment is { Length: > 0 }
                        ? $"{baseSyncName}By{extraSegment}"
                        : baseSyncName;
                }

                foreach (var m in colliding)
                {
                    var candidate = pathCandidates[m];
                    resolved[m] = candidate is not null && pathCandidates.Values.Count(c => c == candidate) == 1
                        ? candidate
                        : null;
                }
            }

            return resolved;
        }

        private static string? TryGetScopeSuffix(RequestPathPattern scopeIdPattern)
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

        private static string? TryGetExtraPathSegmentSuffix(RequestPathPattern operationPath, RequestPathPattern scopeIdPattern)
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

        private protected MethodProvider BuildResourceServiceMethod(
            ResourceClientProvider resource,
            ResourceMethod resourceMethod,
            bool isAsync,
            OperationContext operationContext,
            string? syncNameOverride,
            ParameterProvider? scopeParameter = null)
        {
            var methodName = syncNameOverride is not null
                ? (isAsync ? $"{syncNameOverride}Async" : syncNameOverride)
                : _clientInfos[resourceMethod.InputClient].RestClientProvider
                    .GetConvenienceMethodByOperation(resourceMethod.InputMethod.Operation, isAsync, this).Signature.Name;
            return BuildServiceMethodWithContext(resourceMethod.InputMethod, resourceMethod.InputClient, operationContext, isAsync, methodName, resource, scopeParameter);
        }

        protected MethodProvider BuildServiceMethod(InputServiceMethod method, InputClient inputClient, bool isAsync, string? methodName = null, ResourceClientProvider? explicitResourceClient = null)
        {
            return BuildServiceMethodWithContext(method, inputClient, _operationContext, isAsync, methodName, explicitResourceClient);
        }

        protected MethodProvider BuildServiceMethodWithContext(InputServiceMethod method, InputClient inputClient, OperationContext operationContext, bool isAsync, string? methodName = null, ResourceClientProvider? explicitResourceClient = null, ParameterProvider? scopeParameter = null)
        {
            var clientInfo = _clientInfos[inputClient];
            var parameterMappings = operationContext.BuildParameterMapping(new RequestPathPattern(method.Operation.Path));
            return method switch
            {
                InputPagingServiceMethod pagingMethod => new PageableOperationMethodProvider(this, parameterMappings, clientInfo, pagingMethod, isAsync, methodName, explicitResourceClient, scopeParameter: scopeParameter),
                _ => BuildNonPagingServiceMethod(method, parameterMappings, clientInfo, isAsync, methodName, explicitResourceClient, scopeParameter)
            };
        }

        private MethodProvider BuildNonPagingServiceMethod(InputServiceMethod method, ParameterContextRegistry parameterMappings, RestClientInfo clientInfo, bool isAsync, string? methodName, ResourceClientProvider? explicitResourceClient = null, ParameterProvider? scopeParameter = null)
        {
            // Check if the response body type is a list - if so, wrap it in a single-page pageable.
            // Long-running operations are excluded: an LRO returning an array is surfaced as
            // ArmOperation<IReadOnlyList<T>> instead of a pageable.
            var responseBodyType = method.GetResponseBodyType();
            if (responseBodyType != null && responseBodyType.IsList && !method.IsLongRunningOperation())
            {
                return new ArrayResponseOperationMethodProvider(this, parameterMappings, clientInfo, method, isAsync, methodName, explicitResourceClient, scopeParameter: scopeParameter);
            }

            return new ResourceOperationMethodProvider(this, parameterMappings, clientInfo, method, ResourceOperationKind.Action, isAsync, methodName, explicitResourceClient: explicitResourceClient, scopeParameter: scopeParameter);
        }

        public static ValueExpression BuildSingletonResourceIdentifier(ScopedApi<ResourceIdentifier> resourceId, string resourceType, string resourceName)
        {
            var segments = resourceType.Split('/');
            if (segments.Length < 2)
            {
                ManagementClientGenerator.Instance.Emitter.ReportDiagnostic(
                    "general-error",
                    $"ResourceType {resourceType} is malformed.");
                return Null.CastTo(typeof(ResourceIdentifier));
            }
            if (segments.Length > 3)
            {
                // TODO -- for single resource which is not a direct child of this extension, we did not really implement it yet.
                // Leave this here for future refinement.
                ManagementClientGenerator.Instance.Emitter.ReportDiagnostic(
                    "general-warning",
                    $"Tuple singleton resource type is not implemented yet.");
                return Null.CastTo(typeof(ResourceIdentifier));
            }
            return resourceId.AppendProviderResource(Literal(segments[0]), Literal(segments[1]), Literal(resourceName));
        }
    }
}

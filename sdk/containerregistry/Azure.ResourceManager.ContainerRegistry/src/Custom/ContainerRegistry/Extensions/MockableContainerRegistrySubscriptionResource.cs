// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ContainerRegistry.Mocking
{
    // The subscription-level CheckContainerRegistryNameAvailability provider action uses the client's fixed
    // _apiVersion instead of _getApiVersion, ignoring ArmClientOptions.SetApiVersion(ContainerRegistryResource.ResourceType, ...).
    // Preserve the GA 1.4.0 API-version override lookup on RegistriesRestClient until MockableResourceProvider
    // resolves resource-type API-version overrides for mixed REST clients with non-resource provider actions
    // (see https://github.com/Azure/azure-sdk-for-net/issues/65629).
    [CodeGenSuppress(nameof(RegistriesRestClient))]
    public partial class MockableContainerRegistrySubscriptionResource
    {
        private Registries RegistriesRestClient => _registriesRestClient ??= new Registries(
            RegistriesClientDiagnostics,
            Pipeline,
            Diagnostics.ApplicationId,
            Endpoint,
            TryGetApiVersion(ContainerRegistryResource.ResourceType, out string apiVersion) ? apiVersion : "2026-11-01",
            resourceType => TryGetApiVersion(resourceType, out string version) ? version : null);
    }
}

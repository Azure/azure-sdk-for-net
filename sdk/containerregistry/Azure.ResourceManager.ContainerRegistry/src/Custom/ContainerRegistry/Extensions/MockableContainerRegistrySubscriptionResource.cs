// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ContainerRegistry.Mocking
{
    // CheckContainerRegistryNameAvailability (POST /subscriptions/{subscriptionId}/providers/Microsoft.ContainerRegistry/checkNameAvailability)
    // is an RP-level provider action (ArmProviderActionSync) whose URL path contains only the provider namespace;
    // the target resource type is specified in the request body's "type" property (ContainerRegistryNameAvailabilityContent.ResourceType),
    // which allows the same endpoint to check names for any resource type the service supports.
    //
    // Because the operation is not bound to a specific resource path, the management generator intentionally passes
    // a fixed default _apiVersion literal rather than looking up a resource-type override via ArmClientOptions.SetApiVersion(...)
    // (confirmed by design in https://github.com/Azure/azure-sdk-for-net/issues/65629).
    //
    // However, GA 1.4.0 (AutoRest) shared GetApiVersionOrNull(ContainerRegistryResource.ResourceType) across all operations
    // on RegistriesRestOperations, so CheckContainerRegistryNameAvailability historically honored
    // ArmClientOptions.SetApiVersion(ContainerRegistryResource.ResourceType, ...). Removing that lookup would be a
    // behavioral breaking change for 1.4.0 callers who pin the registry API version, so this custom override is
    // intentionally retained for backward compatibility (keep the fallback API version below aligned with the
    // generated default; verified by ApiVersionOverrideTests.CheckContainerRegistryNameAvailabilityUsesRegistryApiVersion).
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

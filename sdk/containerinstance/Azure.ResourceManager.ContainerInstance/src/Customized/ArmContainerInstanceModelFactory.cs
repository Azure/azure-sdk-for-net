// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ContainerInstance.Models
{
    // Backward compatibility: generator roll #64026 (following #63832) stripped default parameter values
    // from restored [EditorBrowsable(Never)] compatibility overloads that shipped with defaults in GA 1.4.0.
    // Suppress those four generated overloads and re-declare them with their 1.4.0 optional defaults so
    // existing callers using omitted or positional arguments continue to compile.
    // Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
    [CodeGenSuppress(
        "ContainerGroupData",
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(ManagedServiceIdentity),
        typeof(ContainerGroupProvisioningState?),
        typeof(IEnumerable<ContainerGroupSecretReference>),
        typeof(IEnumerable<ContainerInstanceContainer>),
        typeof(IEnumerable<ContainerGroupImageRegistryCredential>),
        typeof(ContainerGroupRestartPolicy?),
        typeof(ContainerGroupIPAddress),
        typeof(ContainerInstanceOperatingSystemType?),
        typeof(IEnumerable<ContainerVolume>),
        typeof(ContainerGroupInstanceView),
        typeof(ContainerGroupLogAnalytics),
        typeof(IEnumerable<ContainerGroupSubnetId>),
        typeof(ContainerGroupDnsConfiguration),
        typeof(ContainerGroupSku?),
        typeof(ContainerGroupEncryptionProperties),
        typeof(IEnumerable<InitContainerDefinitionContent>),
        typeof(IEnumerable<DeploymentExtensionSpec>),
        typeof(string),
        typeof(ContainerGroupPriority?),
        typeof(ContainerGroupIdentityAccessControlLevels),
        typeof(ContainerGroupProfileReferenceDefinition),
        typeof(StandbyPoolProfileDefinition),
        typeof(bool?),
        typeof(IEnumerable<string>))]
    [CodeGenSuppress(
        "ContainerGroupProfileData",
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(ContainerGroupSku?),
        typeof(ContainerGroupEncryptionProperties),
        typeof(IEnumerable<ContainerInstanceContainer>),
        typeof(IEnumerable<InitContainerDefinitionContent>),
        typeof(IEnumerable<DeploymentExtensionSpec>),
        typeof(IEnumerable<ContainerGroupImageRegistryCredential>),
        typeof(ContainerGroupRestartPolicy?),
        typeof(DateTimeOffset?),
        typeof(ContainerGroupIPAddress),
        typeof(DateTimeOffset?),
        typeof(ContainerInstanceOperatingSystemType?),
        typeof(IEnumerable<ContainerVolume>),
        typeof(ContainerGroupLogAnalytics),
        typeof(ContainerGroupPriority?),
        typeof(string),
        typeof(ContainerSecurityContextDefinition),
        typeof(int?),
        typeof(IEnumerable<int>),
        typeof(bool?),
        typeof(IEnumerable<string>))]
    [CodeGenSuppress(
        "NGroupData",
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(ManagedServiceIdentity),
        typeof(ContainerGroupElasticProfile),
        typeof(int?),
        typeof(IEnumerable<ContainerGroupProfileStub>),
        typeof(NGroupProvisioningState?),
        typeof(NGroupUpdateProfile),
        typeof(IEnumerable<string>))]
    [CodeGenSuppress(
        "NGroupPatch",
        typeof(SystemData),
        typeof(ManagedServiceIdentity),
        typeof(IDictionary<string, string>),
        typeof(IEnumerable<string>),
        typeof(ContainerGroupElasticProfile),
        typeof(int?),
        typeof(IEnumerable<ContainerGroupProfileStub>),
        typeof(NGroupProvisioningState?),
        typeof(NGroupUpdateProfile))]
    public static partial class ArmContainerInstanceModelFactory
    {
        // Preserves the 1.4.0 optional defaults for the compatibility overload that accepts ContainerGroupProvisioningState?.
        // Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> A container group. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="identity"> The identity of the container group, if configured. </param>
        /// <param name="containerGroupProvisioningState"> The provisioning state of the container group. </param>
        /// <param name="secretReferences"> The secret references that will be referenced within the container group. </param>
        /// <param name="containers"> The containers within the container group. </param>
        /// <param name="imageRegistryCredentials"> The image registry credentials by which the container group is created from. </param>
        /// <param name="restartPolicy">
        /// Restart policy for all containers within the container group.
        /// <list type="bullet"><item><description>`Always` Always restart</description></item><item><description>`OnFailure` Restart on failure</description></item><item><description>`Never` Never restart</description></item></list>
        /// </param>
        /// <param name="ipAddress"> The IP address type of the container group. </param>
        /// <param name="containerGroupOSType"> The operating system type required by the containers in the container group. </param>
        /// <param name="volumes"> The list of volumes that can be mounted by containers in this container group. </param>
        /// <param name="instanceView"> The instance view of the container group. Only valid in response. </param>
        /// <param name="diagnosticsLogAnalytics"> Container group log analytics information. </param>
        /// <param name="subnetIds"> The subnet resource IDs for a container group. </param>
        /// <param name="dnsConfig"> The DNS config information for a container group. </param>
        /// <param name="sku"> The SKU for a container group. </param>
        /// <param name="encryptionProperties"> The encryption properties for a container group. </param>
        /// <param name="initContainers"> The init containers for a container group. </param>
        /// <param name="extensions"> extensions used by virtual kubelet. </param>
        /// <param name="confidentialComputeCcePolicy"> The base64 encoded confidential compute enforcement policy. </param>
        /// <param name="priority"> The priority of the container group. </param>
        /// <param name="identityAcls"> The access control levels of the identities. </param>
        /// <param name="containerGroupProfile"> The reference container group profile properties. </param>
        /// <param name="standbyPoolProfile"> The reference standby pool profile properties. </param>
        /// <param name="isCreatedFromStandbyPool"> The flag to determine whether the container group is created from standby pool. </param>
        /// <param name="zones"> The availability zones. </param>
        /// <returns> A new <see cref="ContainerInstance.ContainerGroupData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ContainerGroupData ContainerGroupData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, ManagedServiceIdentity identity = default, ContainerGroupProvisioningState? containerGroupProvisioningState = default, IEnumerable<ContainerGroupSecretReference> secretReferences = default, IEnumerable<ContainerInstanceContainer> containers = default, IEnumerable<ContainerGroupImageRegistryCredential> imageRegistryCredentials = default, ContainerGroupRestartPolicy? restartPolicy = default, ContainerGroupIPAddress ipAddress = default, ContainerInstanceOperatingSystemType? containerGroupOSType = default, IEnumerable<ContainerVolume> volumes = default, ContainerGroupInstanceView instanceView = default, ContainerGroupLogAnalytics diagnosticsLogAnalytics = default, IEnumerable<ContainerGroupSubnetId> subnetIds = default, ContainerGroupDnsConfiguration dnsConfig = default, ContainerGroupSku? sku = default, ContainerGroupEncryptionProperties encryptionProperties = default, IEnumerable<InitContainerDefinitionContent> initContainers = default, IEnumerable<DeploymentExtensionSpec> extensions = default, string confidentialComputeCcePolicy = default, ContainerGroupPriority? priority = default, ContainerGroupIdentityAccessControlLevels identityAcls = default, ContainerGroupProfileReferenceDefinition containerGroupProfile = default, StandbyPoolProfileDefinition standbyPoolProfile = default, bool? isCreatedFromStandbyPool = default, IEnumerable<string> zones = default)
        {
            return ContainerGroupData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                zones,
                identity,
                containerGroupProvisioningState?.ToString(),
                secretReferences,
                containers,
                imageRegistryCredentials,
                restartPolicy,
                ipAddress,
                containerGroupOSType,
                volumes,
                instanceView,
                subnetIds,
                dnsConfig,
                sku,
                encryptionProperties,
                initContainers,
                extensions,
                priority,
                identityAcls,
                containerGroupProfile,
                standbyPoolProfile,
                isCreatedFromStandbyPool,
                diagnosticsLogAnalytics,
                confidentialComputeCcePolicy);
        }

        // Preserves the 1.4.0 optional defaults for the compatibility overload with diagnosticsLogAnalytics before priority.
        // Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> A container group profile object. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="sku"> The SKU for a container group. </param>
        /// <param name="encryptionProperties"> The encryption properties for a container group. </param>
        /// <param name="containers"> The containers within the container group. </param>
        /// <param name="initContainers"> The init containers for a container group. </param>
        /// <param name="extensions"> extensions used by virtual kubelet. </param>
        /// <param name="imageRegistryCredentials"> The image registry credentials by which the container group is created from. </param>
        /// <param name="restartPolicy">
        /// Restart policy for all containers within the container group.
        /// <list type="bullet"><item><description>`Always` Always restart</description></item><item><description>`OnFailure` Restart on failure</description></item><item><description>`Never` Never restart</description></item></list>
        /// </param>
        /// <param name="shutdownGracePeriod"> Shutdown grace period for containers in a container group. </param>
        /// <param name="ipAddress"> The IP address type of the container group. </param>
        /// <param name="timeToLive"> Post completion time to live for containers of a CG. </param>
        /// <param name="osType"> The operating system type required by the containers in the container group. </param>
        /// <param name="volumes"> The list of volumes that can be mounted by containers in this container group. </param>
        /// <param name="diagnosticsLogAnalytics"> Container group log analytics information. </param>
        /// <param name="priority"> The priority of the container group. </param>
        /// <param name="confidentialComputeCcePolicy"> The base64 encoded confidential compute enforcement policy. </param>
        /// <param name="securityContext"> The container security properties. </param>
        /// <param name="revision"> Container group profile current revision number. </param>
        /// <param name="registeredRevisions"> Registered revisions are calculated at request time based off the records in the table logs. </param>
        /// <param name="useKrypton"> Gets or sets Krypton use property. </param>
        /// <param name="zones"> The availability zones. </param>
        /// <returns> A new <see cref="ContainerInstance.ContainerGroupProfileData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ContainerGroupProfileData ContainerGroupProfileData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, ContainerGroupSku? sku = default, ContainerGroupEncryptionProperties encryptionProperties = default, IEnumerable<ContainerInstanceContainer> containers = default, IEnumerable<InitContainerDefinitionContent> initContainers = default, IEnumerable<DeploymentExtensionSpec> extensions = default, IEnumerable<ContainerGroupImageRegistryCredential> imageRegistryCredentials = default, ContainerGroupRestartPolicy? restartPolicy = default, DateTimeOffset? shutdownGracePeriod = default, ContainerGroupIPAddress ipAddress = default, DateTimeOffset? timeToLive = default, ContainerInstanceOperatingSystemType? osType = default, IEnumerable<ContainerVolume> volumes = default, ContainerGroupLogAnalytics diagnosticsLogAnalytics = default, ContainerGroupPriority? priority = default, string confidentialComputeCcePolicy = default, ContainerSecurityContextDefinition securityContext = default, int? revision = default, IEnumerable<int> registeredRevisions = default, bool? useKrypton = default, IEnumerable<string> zones = default)
        {
            return ContainerGroupProfileData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                sku,
                encryptionProperties,
                containers,
                initContainers,
                extensions,
                imageRegistryCredentials,
                restartPolicy,
                shutdownGracePeriod,
                ipAddress,
                timeToLive,
                osType,
                volumes,
                priority,
                securityContext,
                revision,
                registeredRevisions,
                useKrypton,
                diagnosticsLogAnalytics,
                confidentialComputeCcePolicy,
                zones);
        }

        // Preserves the 1.4.0 optional defaults for the compatibility overload with identity before elasticProfile.
        // Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Describes the NGroups resource. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="identity"> The identity of the NGroup, if configured. </param>
        /// <param name="elasticProfile"> The elastic profile. </param>
        /// <param name="placementFaultDomainCount"> The number of fault domains to be used to spread CGs in the NGroups resource. This can only be specified during NGroup creation and is immutable after that. </param>
        /// <param name="containerGroupProfiles"> The Container Group Profiles that could be used in the NGroups resource. </param>
        /// <param name="provisioningState"> The provisioning state, which only appears in the response. </param>
        /// <param name="updateProfile"> Used by the customer to specify the way to update the Container Groups in NGroup. </param>
        /// <param name="zones"> The availability zones. </param>
        /// <returns> A new <see cref="ContainerInstance.NGroupData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static NGroupData NGroupData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, ManagedServiceIdentity identity = default, ContainerGroupElasticProfile elasticProfile = default, int? placementFaultDomainCount = default, IEnumerable<ContainerGroupProfileStub> containerGroupProfiles = default, NGroupProvisioningState? provisioningState = default, NGroupUpdateProfile updateProfile = default, IEnumerable<string> zones = default)
        {
            return NGroupData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                elasticProfile,
                containerGroupProfiles,
                provisioningState,
                updateProfile,
                placementFaultDomainCount,
                zones,
                identity);
        }

        // Preserves the 1.4.0 optional defaults for the compatibility overload with identity before elasticProfile.
        // Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Describes the NGroups resource. </summary>
        /// <param name="systemData"> Metadata pertaining to creation and last modification of the resource. </param>
        /// <param name="identity"> The identity of the NGroup, if configured. </param>
        /// <param name="tags"> The resource tags. </param>
        /// <param name="zones"> The zones for the NGroup. </param>
        /// <param name="elasticProfile"> The elastic profile. </param>
        /// <param name="placementFaultDomainCount"> The number of fault domains to be used to spread CGs in the NGroups resource. This can only be specified during NGroup creation and is immutable after that. </param>
        /// <param name="containerGroupProfiles"> The Container Group Profiles that could be used in the NGroups resource. </param>
        /// <param name="provisioningState"> The provisioning state, which only appears in the response. </param>
        /// <param name="updateProfile"> Used by the customer to specify the way to update the Container Groups in NGroup. </param>
        /// <returns> A new <see cref="Models.NGroupPatch"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static NGroupPatch NGroupPatch(SystemData systemData = default, ManagedServiceIdentity identity = default, IDictionary<string, string> tags = default, IEnumerable<string> zones = default, ContainerGroupElasticProfile elasticProfile = default, int? placementFaultDomainCount = default, IEnumerable<ContainerGroupProfileStub> containerGroupProfiles = default, NGroupProvisioningState? provisioningState = default, NGroupUpdateProfile updateProfile = default)
        {
            return NGroupPatch(
                systemData,
                elasticProfile,
                containerGroupProfiles,
                provisioningState,
                updateProfile,
                placementFaultDomainCount,
                identity,
                tags,
                zones);
        }
    }
}

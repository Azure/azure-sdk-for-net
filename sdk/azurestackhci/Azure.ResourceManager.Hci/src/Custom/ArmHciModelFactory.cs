// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Hci.Models
{
    // The HciReportedProperties suppress is needed because the generated signature references
    // internal type ExtensionProfile (CS0051).
    // TODO: remove when https://github.com/Azure/azure-sdk-for-net/issues/57755 is resolved
    [CodeGenSuppress("HciReportedProperties", typeof(HciEdgeDeviceState?), typeof(ExtensionProfile), typeof(IDictionary<string, BinaryData>), typeof(HciNetworkProfile), typeof(HciOSProfile), typeof(SbeDeploymentPackageInfo), typeof(HciStorageProfile), typeof(HciHardwareProfile))]
    // Suppress the generated HciClusterCapacitySettingPatch factory overload whose parameter uses the
    // pre-rename flattened name capacitySettingPatchAppliedPolicy instead of appliedPolicy.
    [CodeGenSuppress("HciClusterCapacitySettingPatch", typeof(AppliedCapacityPolicy))]
    // Keep GA 1.4.0 positional and optional arguments usable until the generator preserves their order.
    // https://github.com/Azure/azure-sdk-for-net/issues/65616
    [CodeGenSuppress("HciClusterData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(HciProvisioningState?), typeof(HciClusterStatus?), typeof(HciClusterConnectivityStatus?), typeof(Guid?), typeof(string), typeof(Guid?), typeof(Guid?), typeof(Guid?), typeof(Guid?), typeof(SoftwareAssuranceProperties), typeof(bool?), typeof(LogCollectionProperties), typeof(RemoteSupportProperties), typeof(HciClusterDesiredProperties), typeof(HciClusterReportedProperties), typeof(IsolatedVmAttestationConfiguration), typeof(float?), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(string), typeof(IEnumerable<SecretsLocationDetails>), typeof(ClusterPattern?), typeof(ConfidentialVmProperties), typeof(ClusterSdnProperties), typeof(IEnumerable<LocalAvailabilityZones>), typeof(HciIdentityProvider?), typeof(HciStorageType?), typeof(bool?), typeof(NextBillingModel), typeof(ManagedServiceIdentity), typeof(string))]
    [CodeGenSuppress("HciReportedProperties", typeof(HciEdgeDeviceState?), typeof(IEnumerable<HciEdgeDeviceArcExtension>), typeof(DateTimeOffset?), typeof(ConfidentialVmProfile), typeof(HciNetworkProfile), typeof(HciOSProfile), typeof(SbeDeploymentPackageInfo), typeof(HciStorageProfile), typeof(string))]
    [CodeGenSuppress("EdgeMachineReportedProperties", typeof(DateTimeOffset?), typeof(EdgeMachineNetworkProfile), typeof(HciDeploymentOSProfile), typeof(HciDeploymentHardwareProfile), typeof(EdgeMachineStorageProfile), typeof(SbeDeploymentPackageInfo), typeof(IEnumerable<HciEdgeDeviceArcExtension>), typeof(ConfidentialVmProfile), typeof(IEnumerable<EdgeMachineWorkloadInventoryItem>), typeof(DateTimeOffset?), typeof(IEnumerable<StorageInitiator>))]
    [CodeGenSuppress("HciClusterDeploymentInfo", typeof(HciClusterDeploymentSecuritySettings), typeof(DeploymentSettingObservability), typeof(HciDeploymentCluster), typeof(HciIdentityProvider?), typeof(DeploymentSettingStorage), typeof(string), typeof(string), typeof(IEnumerable<DeploymentSettingInfrastructureNetwork>), typeof(IEnumerable<DeploymentSettingPhysicalNodes>), typeof(DeploymentSettingHostNetwork), typeof(DeploymentSettingNetworkController), typeof(bool?), typeof(string), typeof(string), typeof(IEnumerable<EceDeploymentSecrets>), typeof(OptionalServices), typeof(IEnumerable<LocalAvailabilityZones>), typeof(HciAssemblyInfo))]
    public static partial class ArmHciModelFactory
    {
        // Preserve the GA parameter prefix and append new options; see issue #65616 above.
        /// <summary> Initializes a new instance of <see cref="Hci.HciClusterData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The resource location. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="status"> Status of the cluster. </param>
        /// <param name="connectivityStatus"> Connectivity status of the cluster. </param>
        /// <param name="cloudId"> Unique cloud identifier. </param>
        /// <param name="cloudManagementEndpoint"> Cloud management endpoint. </param>
        /// <param name="aadClientId"> Microsoft Entra client identifier. </param>
        /// <param name="aadTenantId"> Microsoft Entra tenant identifier. </param>
        /// <param name="aadApplicationObjectId"> Microsoft Entra application object identifier. </param>
        /// <param name="aadServicePrincipalObjectId"> Microsoft Entra service principal object identifier. </param>
        /// <param name="softwareAssuranceProperties"> Software Assurance properties. </param>
        /// <param name="isManagementCluster"> Whether this is a management cluster. </param>
        /// <param name="logCollectionProperties"> Log collection properties. </param>
        /// <param name="remoteSupportProperties"> Remote support properties. </param>
        /// <param name="desiredProperties"> Desired cluster properties. </param>
        /// <param name="reportedProperties"> Reported cluster properties. </param>
        /// <param name="isolatedVmAttestationConfiguration"> Isolated VM attestation configuration. </param>
        /// <param name="trialDaysRemaining"> Remaining trial days. </param>
        /// <param name="billingModel"> Current billing model. </param>
        /// <param name="registrationTimestamp"> Registration timestamp. </param>
        /// <param name="lastSyncTimestamp"> Last sync timestamp. </param>
        /// <param name="lastBillingTimestamp"> Last billing timestamp. </param>
        /// <param name="serviceEndpoint"> Service endpoint. </param>
        /// <param name="resourceProviderObjectId"> Resource provider object identifier. </param>
        /// <param name="secretsLocations"> Secret locations. </param>
        /// <param name="clusterPattern"> Cluster pattern. </param>
        /// <param name="sdnProperties"> Software defined networking properties. </param>
        /// <param name="localAvailabilityZones"> Local availability zones. </param>
        /// <param name="identityProvider"> Identity provider. </param>
        /// <param name="storageType"> Storage type. </param>
        /// <param name="nextBillingModel"> Next billing model. </param>
        /// <param name="identity"> Managed service identity. </param>
        /// <param name="kind"> Purpose of the cluster deployment. </param>
        /// <param name="confidentialVmProperties"> Confidential VM properties. </param>
        /// <param name="useManagedIdentityForWitness"> Whether the cloud witness uses managed identity. </param>
        /// <returns> A new <see cref="Hci.HciClusterData"/> instance for mocking. </returns>
        public static HciClusterData HciClusterData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            IDictionary<string, string> tags = default,
            AzureLocation location = default,
            HciProvisioningState? provisioningState = default,
            HciClusterStatus? status = default,
            HciClusterConnectivityStatus? connectivityStatus = default,
            Guid? cloudId = default,
            string cloudManagementEndpoint = default,
            Guid? aadClientId = default,
            Guid? aadTenantId = default,
            Guid? aadApplicationObjectId = default,
            Guid? aadServicePrincipalObjectId = default,
            SoftwareAssuranceProperties softwareAssuranceProperties = default,
            bool? isManagementCluster = default,
            LogCollectionProperties logCollectionProperties = default,
            RemoteSupportProperties remoteSupportProperties = default,
            HciClusterDesiredProperties desiredProperties = default,
            HciClusterReportedProperties reportedProperties = default,
            IsolatedVmAttestationConfiguration isolatedVmAttestationConfiguration = default,
            float? trialDaysRemaining = default,
            string billingModel = default,
            DateTimeOffset? registrationTimestamp = default,
            DateTimeOffset? lastSyncTimestamp = default,
            DateTimeOffset? lastBillingTimestamp = default,
            string serviceEndpoint = default,
            string resourceProviderObjectId = default,
            IEnumerable<SecretsLocationDetails> secretsLocations = default,
            ClusterPattern? clusterPattern = default,
            ClusterSdnProperties sdnProperties = default,
            IEnumerable<LocalAvailabilityZones> localAvailabilityZones = default,
            HciIdentityProvider? identityProvider = default,
            HciStorageType? storageType = default,
            NextBillingModel nextBillingModel = default,
            ManagedServiceIdentity identity = default,
            string kind = default,
            ConfidentialVmProperties confidentialVmProperties = default,
            bool? useManagedIdentityForWitness = default)
        {
            return new HciClusterData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                provisioningState is null && status is null && connectivityStatus is null && cloudId is null && cloudManagementEndpoint is null && aadClientId is null && aadTenantId is null && aadApplicationObjectId is null && aadServicePrincipalObjectId is null && softwareAssuranceProperties is null && isManagementCluster is null && logCollectionProperties is null && remoteSupportProperties is null && desiredProperties is null && reportedProperties is null && isolatedVmAttestationConfiguration is null && trialDaysRemaining is null && billingModel is null && nextBillingModel is null && registrationTimestamp is null && lastSyncTimestamp is null && lastBillingTimestamp is null && serviceEndpoint is null && resourceProviderObjectId is null && secretsLocations is null && clusterPattern is null && confidentialVmProperties is null && sdnProperties is null && localAvailabilityZones is null && identityProvider is null && storageType is null && useManagedIdentityForWitness is null ? default : new ClusterProperties(
                    provisioningState,
                    status,
                    connectivityStatus,
                    cloudId,
                    cloudManagementEndpoint,
                    aadClientId,
                    aadTenantId,
                    aadApplicationObjectId,
                    aadServicePrincipalObjectId,
                    softwareAssuranceProperties,
                    isManagementCluster,
                    logCollectionProperties,
                    remoteSupportProperties,
                    desiredProperties,
                    reportedProperties,
                    isolatedVmAttestationConfiguration,
                    trialDaysRemaining,
                    billingModel,
                    nextBillingModel is null ? default : new ClusterBillingProperties(nextBillingModel, default),
                    registrationTimestamp,
                    lastSyncTimestamp,
                    lastBillingTimestamp,
                    serviceEndpoint,
                    resourceProviderObjectId,
                    secretsLocations?.ToList() ?? new List<SecretsLocationDetails>(),
                    clusterPattern,
                    confidentialVmProperties,
                    sdnProperties,
                    localAvailabilityZones?.ToList() ?? new List<LocalAvailabilityZones>(),
                    identityProvider,
                    storageType,
                    useManagedIdentityForWitness,
                    default),
                identity,
                kind,
                default);
        }

        // Preserve the GA parameter prefix and append new options; see issue #65616 above.
        /// <summary> Initializes a new instance of <see cref="Models.HciReportedProperties"/>. </summary>
        /// <param name="deviceState"> Device state. </param>
        /// <param name="extensions"> Installed Arc extensions. </param>
        /// <param name="lastSyncedOn"> Most recent device sync timestamp. </param>
        /// <param name="networkProfile"> Device network profile. </param>
        /// <param name="osProfile"> Device OS profile. </param>
        /// <param name="sbeDeploymentPackageInfo"> Solution builder extension package information. </param>
        /// <param name="storageProfile"> Device storage profile. </param>
        /// <param name="hardwareProcessorType"> Device processor type. </param>
        /// <param name="confidentialVmProfile"> Confidential VM profile. </param>
        /// <returns> A new <see cref="Models.HciReportedProperties"/> instance for mocking. </returns>
        public static HciReportedProperties HciReportedProperties(
            HciEdgeDeviceState? deviceState = default,
            IEnumerable<HciEdgeDeviceArcExtension> extensions = default,
            DateTimeOffset? lastSyncedOn = default,
            HciNetworkProfile networkProfile = default,
            HciOSProfile osProfile = default,
            SbeDeploymentPackageInfo sbeDeploymentPackageInfo = default,
            HciStorageProfile storageProfile = default,
            string hardwareProcessorType = default,
            ConfidentialVmProfile confidentialVmProfile = default)
        {
            return new HciReportedProperties(
                deviceState,
                extensions is null ? default : new ExtensionProfile(extensions.ToList(), default),
                lastSyncedOn,
                confidentialVmProfile,
                default,
                networkProfile,
                osProfile,
                sbeDeploymentPackageInfo,
                storageProfile,
                hardwareProcessorType is null ? default : new HciHardwareProfile(hardwareProcessorType, default));
        }

        // Preserve the GA flattened storage argument and parameter order; see issue #65616 above.
        /// <summary> Initializes a new instance of <see cref="Models.EdgeMachineReportedProperties"/>. </summary>
        /// <param name="lastUpdatedOn"> Last reported timestamp. </param>
        /// <param name="networkProfile"> Machine network profile. </param>
        /// <param name="osProfile"> Machine OS profile. </param>
        /// <param name="hardwareProfile"> Machine hardware profile. </param>
        /// <param name="storagePoolableDisksCount"> Poolable disk count. Used when <paramref name="storageProfile"/> is not supplied. </param>
        /// <param name="sbeDeploymentPackageInfo"> Solution builder extension package information. </param>
        /// <param name="extensions"> Installed Arc extensions. </param>
        /// <param name="workloadInventory"> Workload inventory. </param>
        /// <param name="workloadInventoryLastUpdatedOn"> Last workload inventory timestamp. </param>
        /// <param name="storageInitiators"> Storage initiators. </param>
        /// <param name="storageProfile"> Machine storage profile. Takes precedence over <paramref name="storagePoolableDisksCount"/>. </param>
        /// <param name="confidentialVmProfile"> Confidential VM profile. </param>
        /// <returns> A new <see cref="Models.EdgeMachineReportedProperties"/> instance for mocking. </returns>
        public static EdgeMachineReportedProperties EdgeMachineReportedProperties(
            DateTimeOffset? lastUpdatedOn = default,
            EdgeMachineNetworkProfile networkProfile = default,
            HciDeploymentOSProfile osProfile = default,
            HciDeploymentHardwareProfile hardwareProfile = default,
            long? storagePoolableDisksCount = default,
            SbeDeploymentPackageInfo sbeDeploymentPackageInfo = default,
            IEnumerable<HciEdgeDeviceArcExtension> extensions = default,
            IEnumerable<EdgeMachineWorkloadInventoryItem> workloadInventory = default,
            DateTimeOffset? workloadInventoryLastUpdatedOn = default,
            IEnumerable<StorageInitiator> storageInitiators = default,
            EdgeMachineStorageProfile storageProfile = default,
            ConfidentialVmProfile confidentialVmProfile = default)
        {
            storageProfile ??= storagePoolableDisksCount is null ? default : new EdgeMachineStorageProfile(storagePoolableDisksCount, default, default);
            return new EdgeMachineReportedProperties(
                lastUpdatedOn,
                networkProfile,
                osProfile,
                hardwareProfile,
                storageProfile,
                sbeDeploymentPackageInfo,
                extensions is null ? default : new ExtensionProfile(extensions.ToList(), default),
                confidentialVmProfile,
                workloadInventory?.ToList() ?? new List<EdgeMachineWorkloadInventoryItem>(),
                workloadInventoryLastUpdatedOn,
                storageInitiators?.ToList() ?? new List<StorageInitiator>(),
                default);
        }

        // Preserve the GA flattened custom-location argument and parameter order; see issue #65616 above.
        /// <summary> Initializes a new instance of <see cref="Models.HciClusterDeploymentInfo"/>. </summary>
        /// <param name="securitySettings"> Security settings. </param>
        /// <param name="observability"> Observability settings. </param>
        /// <param name="cluster"> Cluster settings. </param>
        /// <param name="identityProvider"> Identity provider. </param>
        /// <param name="storage"> Storage settings. </param>
        /// <param name="namingPrefix"> Naming prefix. </param>
        /// <param name="domainFqdn"> Fully qualified domain name. </param>
        /// <param name="infrastructureNetwork"> Infrastructure networks. </param>
        /// <param name="physicalNodes"> Physical nodes. </param>
        /// <param name="hostNetwork"> Host network. </param>
        /// <param name="sdnIntegrationNetworkController"> Network controller integration. </param>
        /// <param name="isManagementCluster"> Whether this is a management cluster. </param>
        /// <param name="adouPath"> Active Directory organizational unit path. </param>
        /// <param name="secretsLocation"> Secrets location. </param>
        /// <param name="secrets"> Deployment secrets. </param>
        /// <param name="optionalServicesCustomLocation"> Custom location name. Used when <paramref name="optionalServices"/> is not supplied. </param>
        /// <param name="localAvailabilityZones"> Local availability zones. </param>
        /// <param name="assemblyInfo"> Assembly package information. </param>
        /// <param name="optionalServices"> Optional services. Takes precedence over <paramref name="optionalServicesCustomLocation"/>. </param>
        /// <returns> A new <see cref="Models.HciClusterDeploymentInfo"/> instance for mocking. </returns>
        public static HciClusterDeploymentInfo HciClusterDeploymentInfo(
            HciClusterDeploymentSecuritySettings securitySettings = default,
            DeploymentSettingObservability observability = default,
            HciDeploymentCluster cluster = default,
            HciIdentityProvider? identityProvider = default,
            DeploymentSettingStorage storage = default,
            string namingPrefix = default,
            string domainFqdn = default,
            IEnumerable<DeploymentSettingInfrastructureNetwork> infrastructureNetwork = default,
            IEnumerable<DeploymentSettingPhysicalNodes> physicalNodes = default,
            DeploymentSettingHostNetwork hostNetwork = default,
            DeploymentSettingNetworkController sdnIntegrationNetworkController = default,
            bool? isManagementCluster = default,
            string adouPath = default,
            string secretsLocation = default,
            IEnumerable<EceDeploymentSecrets> secrets = default,
            string optionalServicesCustomLocation = default,
            IEnumerable<LocalAvailabilityZones> localAvailabilityZones = default,
            HciAssemblyInfo assemblyInfo = default,
            OptionalServices optionalServices = default)
        {
            optionalServices ??= optionalServicesCustomLocation is null ? default : new OptionalServices { CustomLocation = optionalServicesCustomLocation };
            return new HciClusterDeploymentInfo(
                securitySettings,
                observability,
                cluster,
                identityProvider,
                storage,
                namingPrefix,
                domainFqdn,
                infrastructureNetwork?.ToList() ?? new List<DeploymentSettingInfrastructureNetwork>(),
                physicalNodes?.ToList() ?? new List<DeploymentSettingPhysicalNodes>(),
                hostNetwork,
                sdnIntegrationNetworkController is null ? default : new SdnIntegration(sdnIntegrationNetworkController, default),
                isManagementCluster,
                adouPath,
                secretsLocation,
                secrets?.ToList() ?? new List<EceDeploymentSecrets>(),
                optionalServices,
                localAvailabilityZones?.ToList() ?? new List<LocalAvailabilityZones>(),
                assemblyInfo,
                default);
        }

        // Align the factory parameter name with the customized HciClusterCapacitySettingPatch.AppliedPolicy property
        // (the generator still uses the pre-rename flattened name capacitySettingPatchAppliedPolicy).
        /// <summary> Initializes a new instance of <see cref="Models.HciClusterCapacitySettingPatch"/>. </summary>
        /// <param name="appliedPolicy"> Updated placement policy to apply to capacity calculations. </param>
        /// <returns> A new <see cref="Models.HciClusterCapacitySettingPatch"/> instance for mocking. </returns>
        public static HciClusterCapacitySettingPatch HciClusterCapacitySettingPatch(AppliedCapacityPolicy appliedPolicy = default)
        {
            return new HciClusterCapacitySettingPatch(appliedPolicy is null ? default : new CapacitySettingPatchProperties(appliedPolicy, default), default);
        }

        /// <summary> Initializes a new instance of <see cref="Models.HciExtensionInstanceView"/>. </summary>
        /// <param name="name"> The extension instance view name. </param>
        /// <param name="extensionInstanceViewType"> Specifies the type of the extension. </param>
        /// <param name="typeHandlerVersion"> Specifies the version of the script handler. </param>
        /// <param name="status"> Instance view status. </param>
        /// <returns> A new <see cref="Models.HciExtensionInstanceView"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new method `ArcExtensionInstanceView` moving forward.")]
        public static HciExtensionInstanceView HciExtensionInstanceView(string name = default, string extensionInstanceViewType = default, string typeHandlerVersion = default, ExtensionInstanceViewStatus status = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new method `ArcExtensionInstanceView` moving forward.");

        /// <summary> Initializes a new instance of <see cref="Models.PerNodeExtensionState"/>. </summary>
        /// <param name="name"> Name of the node in HCI Cluster. </param>
        /// <param name="extension"> Fully qualified resource ID for the particular Arc Extension on this node. </param>
        /// <param name="typeHandlerVersion"> Specifies the version of the script handler. </param>
        /// <param name="state"> State of Arc Extension in this node. </param>
        /// <param name="instanceView"> The extension instance view. </param>
        /// <returns> A new <see cref="Models.PerNodeExtensionState"/> instance for mocking. </returns>
        [Obsolete("This method is now deprecated. Please use the new method `ArcExtensionInstanceView` moving forward.")]
        public static PerNodeExtensionState PerNodeExtensionState(string name = default, string extension = default, string typeHandlerVersion = default, NodeExtensionState? state = default, HciExtensionInstanceView instanceView = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new method `ArcExtensionInstanceView` moving forward.");

        /// <summary> Initializes a new instance of <see cref="Models.ExtensionInstanceViewStatus"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new method `ArcExtensionInstanceViewStatus` moving forward.")]
        public static ExtensionInstanceViewStatus ExtensionInstanceViewStatus(string code = default, HciStatusLevelType? level = default, string displayStatus = default, string message = default, DateTimeOffset? time = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new method `ArcExtensionInstanceViewStatus` moving forward.");

        /// <summary> Initializes a new instance of <see cref="Models.RemoteSupportNodeSettings"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new overload moving forward.")]
        public static RemoteSupportNodeSettings RemoteSupportNodeSettings(ResourceIdentifier arcResourceId = default, string state = default, DateTimeOffset? createdOn = default, DateTimeOffset? updatedOn = default, string connectionStatus = default, string connectionErrorMessage = default, string transcriptLocation = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new overload moving forward.");

        /// <summary> Initializes a new instance of <see cref="Hci.OfferData"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new method `HciClusterOfferData` moving forward.")]
        public static OfferData OfferData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string provisioningState = default, string publisherId = default, string content = default, string contentVersion = default, IEnumerable<HciSkuMappings> skuMappings = default)
        {
            return new OfferData(id, name, resourceType, systemData, additionalBinaryDataProperties: null, publisherId, content, contentVersion, provisioningState, skuMappings is null ? null : new List<HciSkuMappings>(skuMappings));
        }

        /// <summary> Initializes a new instance of <see cref="Hci.PublisherData"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new method `HciClusterPublisherData` moving forward.")]
        public static PublisherData PublisherData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string provisioningState = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new method `HciClusterPublisherData` moving forward.");

        // Publisher was removed from stable APIs starting with 2026-02-01 and is now preview-only.
        // This release targets a stable API, so its model factory is maintained as customization code.
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="provisioningState"> Provisioning State. </param>
        /// <returns> A new <see cref="Hci.HciClusterPublisherData"/> instance for mocking. </returns>
        public static HciClusterPublisherData HciClusterPublisherData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string provisioningState = default)
        {
            return new HciClusterPublisherData(
                id,
                name,
                resourceType,
                systemData,
                provisioningState is null ? default : new PublisherProperties(provisioningState, default),
                default);
        }

        /// <summary> Initializes a new instance of <see cref="Hci.ArcSettingData"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new overload with ArcConnectivityProperties moving forward.")]
        public static ArcSettingData ArcSettingData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            HciProvisioningState? provisioningState = default,
            string arcInstanceResourceGroup = default,
            Guid? arcApplicationClientId = default,
            Guid? arcApplicationTenantId = default,
            Guid? arcServicePrincipalObjectId = default,
            Guid? arcApplicationObjectId = default,
            ArcSettingAggregateState? aggregateState = default,
            IEnumerable<PerNodeArcState> perNodeDetails = default,
            BinaryData connectivityProperties = default,
            IEnumerable<ArcDefaultExtensionDetails> defaultExtensions = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new overload with ArcConnectivityProperties moving forward.");

        /// <summary> Initializes a new instance of <see cref="Hci.HciClusterDeploymentSettingData"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new overload with IEnumerable<string> arcNodeResourceIds moving forward.")]
        public static HciClusterDeploymentSettingData HciClusterDeploymentSettingData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            HciProvisioningState? provisioningState = default,
            IEnumerable<ResourceIdentifier> arcNodeResourceIds = default,
            EceDeploymentMode? deploymentMode = default,
            HciClusterOperationType? operationType = default,
            HciClusterDeploymentConfiguration deploymentConfiguration = default,
            EceReportedProperties reportedProperties = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new overload with IEnumerable<string> arcNodeResourceIds moving forward.");

        /// <summary> Initializes a new instance of <see cref="Hci.UpdateData"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new method `HciClusterUpdateData` moving forward.")]
        public static UpdateData UpdateData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            AzureLocation? location = default,
            HciProvisioningState? provisioningState = default,
            DateTimeOffset? installedOn = default,
            string description = default,
            HciUpdateState? state = default,
            IEnumerable<UpdatePrerequisite> prerequisites = default,
            IEnumerable<HciPackageVersionInfo> componentVersions = default,
            HciNodeRebootRequirement? rebootRequired = default,
            HciHealthState? healthState = default,
            IEnumerable<HciPrecheckResult> healthCheckResult = default,
            DateTimeOffset? healthCheckOn = default,
            string packagePath = default,
            float? packageSizeInMb = default,
            string displayName = default,
            string version = default,
            string publisher = default,
            string releaseLink = default,
            HciAvailabilityType? availabilityType = default,
            string packageType = default,
            string additionalProperties = default,
            float? progressPercentage = default,
            string notifyMessage = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new method `HciClusterUpdateData` moving forward.");

        /// <summary> Initializes a new instance of <see cref="Hci.UpdateRunData"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new method `HciClusterUpdateRunData` moving forward.")]
        public static UpdateRunData UpdateRunData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            AzureLocation? location = default,
            HciProvisioningState? provisioningState = default,
            DateTimeOffset? timeStarted = default,
            DateTimeOffset? lastUpdatedOn = default,
            string duration = default,
            UpdateRunPropertiesState? state = default,
            string namePropertiesProgressName = default,
            string description = default,
            string errorMessage = default,
            string status = default,
            DateTimeOffset? startTimeUtc = default,
            DateTimeOffset? endTimeUtc = default,
            DateTimeOffset? lastUpdatedTimeUtc = default,
            IEnumerable<HciUpdateStep> steps = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new method `HciClusterUpdateRunData` moving forward.");

        /// <summary> Initializes a new instance of <see cref="Hci.UpdateSummaryData"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is now deprecated. Please use the new method `HciClusterUpdateSummaryData` moving forward.")]
        public static UpdateSummaryData UpdateSummaryData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            AzureLocation? location = default,
            HciProvisioningState? provisioningState = default,
            string oemFamily = default,
            string hardwareModel = default,
            IEnumerable<HciPackageVersionInfo> packageVersions = default,
            string currentVersion = default,
            DateTimeOffset? lastUpdated = default,
            DateTimeOffset? lastChecked = default,
            HciHealthState? healthState = default,
            IEnumerable<HciPrecheckResult> healthCheckResult = default,
            DateTimeOffset? healthCheckOn = default,
            UpdateSummariesPropertiesState? state = default)
         => throw new NotSupportedException("This method is now deprecated. Please use the new method `HciClusterUpdateSummaryData` moving forward.");
    }
}

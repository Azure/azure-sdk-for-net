// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ServiceFabric.Models
{
    // Suppress generated overloads for ServiceFabricClusterData, ServiceFabricApplicationData, and
    // ServiceFabricApplicationPatch to restore GA 1.1.0 parameter ordering, parameter names (etag),
    // optional-parameter defaults, and upgradePauseStartOn/upgradePauseEndOn forwarding without CS0121
    // ambiguity. Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
    [CodeGenSuppress(
        nameof(ServiceFabricClusterData),
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(IEnumerable<ClusterAddOnFeature>),
        typeof(IEnumerable<ClusterVersionDetails>),
        typeof(ClusterAadSetting),
        typeof(ClusterCertificateDescription),
        typeof(ClusterServerCertificateCommonNames),
        typeof(IEnumerable<ClusterClientCertificateCommonName>),
        typeof(IEnumerable<ClusterClientCertificateThumbprint>),
        typeof(string),
        typeof(Uri),
        typeof(Guid?),
        typeof(ServiceFabricClusterState?),
        typeof(DiagnosticsStorageAccountConfig),
        typeof(bool?),
        typeof(IEnumerable<SettingsSectionDescription>),
        typeof(Uri),
        typeof(IEnumerable<ClusterNodeTypeDescription>),
        typeof(ServiceFabricProvisioningState?),
        typeof(ClusterReliabilityLevel?),
        typeof(ClusterCertificateDescription),
        typeof(ClusterServerCertificateCommonNames),
        typeof(ClusterUpgradePolicy),
        typeof(ClusterUpgradeMode?),
        typeof(string),
        typeof(SfZonalUpgradeMode?),
        typeof(VmssZonalUpgradeMode?),
        typeof(bool?),
        typeof(ClusterUpgradeCadence?),
        typeof(DateTimeOffset?),
        typeof(DateTimeOffset?),
        typeof(bool?),
        typeof(IEnumerable<ClusterNotification>),
        typeof(bool?),
        typeof(long?),
        typeof(ETag?))]
    [CodeGenSuppress(
        nameof(ServiceFabricClusterData),
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(IEnumerable<ClusterAddOnFeature>),
        typeof(IEnumerable<ClusterVersionDetails>),
        typeof(ClusterAadSetting),
        typeof(ClusterCertificateDescription),
        typeof(ClusterServerCertificateCommonNames),
        typeof(IEnumerable<ClusterClientCertificateCommonName>),
        typeof(IEnumerable<ClusterClientCertificateThumbprint>),
        typeof(string),
        typeof(Uri),
        typeof(Guid?),
        typeof(ServiceFabricClusterState?),
        typeof(DiagnosticsStorageAccountConfig),
        typeof(bool?),
        typeof(IEnumerable<SettingsSectionDescription>),
        typeof(Uri),
        typeof(IEnumerable<ClusterNodeTypeDescription>),
        typeof(ServiceFabricProvisioningState?),
        typeof(ClusterReliabilityLevel?),
        typeof(ClusterCertificateDescription),
        typeof(ClusterServerCertificateCommonNames),
        typeof(ClusterUpgradePolicy),
        typeof(ClusterUpgradeMode?),
        typeof(long?),
        typeof(string),
        typeof(SfZonalUpgradeMode?),
        typeof(VmssZonalUpgradeMode?),
        typeof(bool?),
        typeof(ClusterUpgradeCadence?),
        typeof(DateTimeOffset?),
        typeof(DateTimeOffset?),
        typeof(bool?),
        typeof(IEnumerable<ClusterNotification>),
        typeof(ETag?))]
    [CodeGenSuppress(
        nameof(ServiceFabricApplicationData),
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(string),
        typeof(IDictionary<string, string>),
        typeof(ApplicationUpgradePolicy),
        typeof(long?),
        typeof(long?),
        typeof(bool?),
        typeof(IEnumerable<ApplicationMetricDescription>),
        typeof(IEnumerable<ApplicationUserAssignedIdentity>),
        typeof(string),
        typeof(string),
        typeof(ETag?),
        typeof(ManagedServiceIdentity))]
    [CodeGenSuppress(
        nameof(ServiceFabricApplicationData),
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(ManagedServiceIdentity),
        typeof(string),
        typeof(IDictionary<string, string>),
        typeof(ApplicationUpgradePolicy),
        typeof(long?),
        typeof(long?),
        typeof(bool?),
        typeof(IEnumerable<ApplicationMetricDescription>),
        typeof(IEnumerable<ApplicationUserAssignedIdentity>),
        typeof(string),
        typeof(string),
        typeof(ETag?))]
    [CodeGenSuppress(
        nameof(ServiceFabricApplicationPatch),
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(string),
        typeof(IDictionary<string, string>),
        typeof(ApplicationUpgradePolicy),
        typeof(long?),
        typeof(long?),
        typeof(bool?),
        typeof(IEnumerable<ApplicationMetricDescription>),
        typeof(IEnumerable<ApplicationUserAssignedIdentity>))]
    [CodeGenSuppress(
        nameof(ServiceFabricApplicationPatch),
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(string),
        typeof(IDictionary<string, string>),
        typeof(ApplicationUpgradePolicy),
        typeof(long?),
        typeof(long?),
        typeof(bool?),
        typeof(IEnumerable<ApplicationMetricDescription>),
        typeof(IEnumerable<ApplicationUserAssignedIdentity>),
        typeof(ETag?))]
    public static partial class ArmServiceFabricModelFactory
    {
        // Preserves GA 1.1.0 parameter order (maxUnusedVersionsToKeep at index 28, etag at index 38)
        // with optional defaults and appends the preview parameter isHttpGatewayExclusiveAuthModeEnabled
        // at index 39. Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Initializes a new instance of <see cref="ServiceFabric.ServiceFabricClusterData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="addOnFeatures"> The list of add-on features to enable in the cluster. </param>
        /// <param name="availableClusterVersions"> The Service Fabric runtime versions available for this cluster. </param>
        /// <param name="azureActiveDirectory"> The AAD authentication settings of the cluster. </param>
        /// <param name="certificate"> The certificate to use for securing the cluster. The certificate provided will be used for node to node security within the cluster, SSL certificate for cluster management endpoint and default admin client. </param>
        /// <param name="certificateCommonNames"> Describes a list of server certificates referenced by common name that are used to secure the cluster. </param>
        /// <param name="clientCertificateCommonNames"> The list of client certificates referenced by common name that are allowed to manage the cluster. </param>
        /// <param name="clientCertificateThumbprints"> The list of client certificates referenced by thumbprint that are allowed to manage the cluster. </param>
        /// <param name="clusterCodeVersion"> The Service Fabric runtime version of the cluster. This property can only by set the user when <b>upgradeMode</b> is set to 'Manual'. To get list of available Service Fabric versions for new clusters use [ClusterVersion API](https://learn.microsoft.com/rest/api/servicefabric/cluster-versions/list). To get the list of available version for existing clusters use <b>availableClusterVersions</b>. </param>
        /// <param name="clusterEndpoint"> The Azure Resource Provider endpoint. A system service in the cluster connects to this  endpoint. </param>
        /// <param name="clusterId"> A service generated unique identifier for the cluster resource. </param>
        /// <param name="clusterState">
        /// The current state of the cluster.
        /// <list type="bullet"><item><description>WaitingForNodes - Indicates that the cluster resource is created and the resource provider is waiting for Service Fabric VM extension to boot up and report to it.</description></item><item><description>Deploying - Indicates that the Service Fabric runtime is being installed on the VMs. Cluster resource will be in this state until the cluster boots up and system services are up.</description></item><item><description>BaselineUpgrade - Indicates that the cluster is upgrading to establishes the cluster version. This upgrade is automatically initiated when the cluster boots up for the first time.</description></item><item><description>UpdatingUserConfiguration - Indicates that the cluster is being upgraded with the user provided configuration.</description></item><item><description>UpdatingUserCertificate - Indicates that the cluster is being upgraded with the user provided certificate.</description></item><item><description>UpdatingInfrastructure - Indicates that the cluster is being upgraded with the latest Service Fabric runtime version. This happens only when the <b>upgradeMode</b> is set to 'Automatic'.</description></item><item><description>EnforcingClusterVersion - Indicates that cluster is on a different version than expected and the cluster is being upgraded to the expected version.</description></item><item><description>UpgradeServiceUnreachable - Indicates that the system service in the cluster is no longer polling the Resource Provider. Clusters in this state cannot be managed by the Resource Provider.</description></item><item><description>AutoScale - Indicates that the ReliabilityLevel of the cluster is being adjusted.</description></item><item><description>Ready - Indicates that the cluster is in a stable state.</description></item></list>
        /// </param>
        /// <param name="diagnosticsStorageAccountConfig"> The storage account information for storing Service Fabric diagnostic logs. </param>
        /// <param name="isEventStoreServiceEnabled"> Indicates if the event store service is enabled. </param>
        /// <param name="fabricSettings"> The list of custom fabric settings to configure the cluster. </param>
        /// <param name="managementEndpoint"> The http management endpoint of the cluster. </param>
        /// <param name="nodeTypes"> The list of node types in the cluster. </param>
        /// <param name="provisioningState"> The provisioning state of the cluster resource. </param>
        /// <param name="reliabilityLevel">
        /// The reliability level sets the replica set size of system services. Learn about [ReliabilityLevel](https://docs.microsoft.com/azure/service-fabric/service-fabric-cluster-capacity).
        /// <list type="bullet"><item><description>None - Run the System services with a target replica set count of 1. This should only be used for test clusters.</description></item><item><description>Bronze - Run the System services with a target replica set count of 3. This should only be used for test clusters.</description></item><item><description>Silver - Run the System services with a target replica set count of 5.</description></item><item><description>Gold - Run the System services with a target replica set count of 7.</description></item><item><description>Platinum - Run the System services with a target replica set count of 9.</description></item></list>
        /// </param>
        /// <param name="reverseProxyCertificate"> The server certificate used by reverse proxy. </param>
        /// <param name="reverseProxyCertificateCommonNames"> Describes a list of server certificates referenced by common name that are used to secure the cluster. </param>
        /// <param name="upgradeDescription"> The policy to use when upgrading the cluster. </param>
        /// <param name="upgradeMode"> The upgrade mode of the cluster when new Service Fabric runtime version is available. </param>
        /// <param name="maxUnusedVersionsToKeep"> Number of unused versions per application type to keep. </param>
        /// <param name="vmImage"> The VM image VMSS has been configured with. Generic names such as Windows or Linux can be used. </param>
        /// <param name="serviceFabricZonalUpgradeMode"> This property controls the logical grouping of VMs in upgrade domains (UDs). This property can't be modified if a node type with multiple Availability Zones is already present in the cluster. </param>
        /// <param name="vmssZonalUpgradeMode"> This property defines the upgrade mode for the virtual machine scale set, it is mandatory if a node type with multiple Availability Zones is added. </param>
        /// <param name="isInfrastructureServiceManagerEnabled"> Indicates if infrastructure service manager is enabled. </param>
        /// <param name="upgradeWave"> Indicates when new cluster runtime version upgrades will be applied after they are released. By default is Wave0. Only applies when <b>upgradeMode</b> is set to 'Automatic'. </param>
        /// <param name="upgradePauseStartOn"> Indicates the start date and time to pause automatic runtime version upgrades on the cluster for an specific period of time on the cluster (UTC). </param>
        /// <param name="upgradePauseEndOn"> Indicates the end date and time to pause automatic runtime version upgrades on the cluster for an specific period of time on the cluster (UTC). </param>
        /// <param name="isWaveUpgradePaused"> Boolean to pause automatic runtime version upgrades to the cluster. </param>
        /// <param name="notifications"> Indicates a list of notification channels for cluster events. </param>
        /// <param name="etag"> Azure resource etag. </param>
        /// <param name="isHttpGatewayExclusiveAuthModeEnabled"> If true, token-based authentication is not allowed on the HttpGatewayEndpoint. This is required to support TLS versions 1.3 and above. If token-based authentication is used, HttpGatewayTokenAuthEndpointPort must be defined. </param>
        /// <returns> A new <see cref="ServiceFabric.ServiceFabricClusterData"/> instance for mocking. </returns>
        public static ServiceFabricClusterData ServiceFabricClusterData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            IDictionary<string, string> tags = default,
            AzureLocation location = default,
            IEnumerable<ClusterAddOnFeature> addOnFeatures = default,
            IEnumerable<ClusterVersionDetails> availableClusterVersions = default,
            ClusterAadSetting azureActiveDirectory = default,
            ClusterCertificateDescription certificate = default,
            ClusterServerCertificateCommonNames certificateCommonNames = default,
            IEnumerable<ClusterClientCertificateCommonName> clientCertificateCommonNames = default,
            IEnumerable<ClusterClientCertificateThumbprint> clientCertificateThumbprints = default,
            string clusterCodeVersion = default,
            Uri clusterEndpoint = default,
            Guid? clusterId = default,
            ServiceFabricClusterState? clusterState = default,
            DiagnosticsStorageAccountConfig diagnosticsStorageAccountConfig = default,
            bool? isEventStoreServiceEnabled = default,
            IEnumerable<SettingsSectionDescription> fabricSettings = default,
            Uri managementEndpoint = default,
            IEnumerable<ClusterNodeTypeDescription> nodeTypes = default,
            ServiceFabricProvisioningState? provisioningState = default,
            ClusterReliabilityLevel? reliabilityLevel = default,
            ClusterCertificateDescription reverseProxyCertificate = default,
            ClusterServerCertificateCommonNames reverseProxyCertificateCommonNames = default,
            ClusterUpgradePolicy upgradeDescription = default,
            ClusterUpgradeMode? upgradeMode = default,
            long? maxUnusedVersionsToKeep = default,
            string vmImage = default,
            SfZonalUpgradeMode? serviceFabricZonalUpgradeMode = default,
            VmssZonalUpgradeMode? vmssZonalUpgradeMode = default,
            bool? isInfrastructureServiceManagerEnabled = default,
            ClusterUpgradeCadence? upgradeWave = default,
            DateTimeOffset? upgradePauseStartOn = default,
            DateTimeOffset? upgradePauseEndOn = default,
            bool? isWaveUpgradePaused = default,
            IEnumerable<ClusterNotification> notifications = default,
            ETag? etag = default,
            bool? isHttpGatewayExclusiveAuthModeEnabled = default)
        {
            return new ServiceFabricClusterData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                addOnFeatures is null && availableClusterVersions is null && azureActiveDirectory is null && certificate is null && certificateCommonNames is null && clientCertificateCommonNames is null && clientCertificateThumbprints is null && clusterCodeVersion is null && clusterEndpoint is null && clusterId is null && clusterState is null && diagnosticsStorageAccountConfig is null && isEventStoreServiceEnabled is null && fabricSettings is null && managementEndpoint is null && nodeTypes is null && provisioningState is null && reliabilityLevel is null && reverseProxyCertificate is null && reverseProxyCertificateCommonNames is null && upgradeDescription is null && upgradeMode is null && maxUnusedVersionsToKeep is null && vmImage is null && serviceFabricZonalUpgradeMode is null && vmssZonalUpgradeMode is null && isInfrastructureServiceManagerEnabled is null && upgradeWave is null && upgradePauseStartOn is null && upgradePauseEndOn is null && isWaveUpgradePaused is null && notifications is null && isHttpGatewayExclusiveAuthModeEnabled is null ? default : new ClusterProperties(
                    (addOnFeatures ?? new ChangeTrackingList<ClusterAddOnFeature>()).ToList(),
                    (availableClusterVersions ?? new ChangeTrackingList<ClusterVersionDetails>()).ToList(),
                    azureActiveDirectory,
                    certificate,
                    certificateCommonNames,
                    (clientCertificateCommonNames ?? new ChangeTrackingList<ClusterClientCertificateCommonName>()).ToList(),
                    (clientCertificateThumbprints ?? new ChangeTrackingList<ClusterClientCertificateThumbprint>()).ToList(),
                    clusterCodeVersion,
                    clusterEndpoint,
                    clusterId,
                    clusterState,
                    diagnosticsStorageAccountConfig,
                    isEventStoreServiceEnabled,
                    (fabricSettings ?? new ChangeTrackingList<SettingsSectionDescription>()).ToList(),
                    managementEndpoint,
                    (nodeTypes ?? new ChangeTrackingList<ClusterNodeTypeDescription>()).ToList(),
                    provisioningState,
                    reliabilityLevel,
                    reverseProxyCertificate,
                    reverseProxyCertificateCommonNames,
                    upgradeDescription,
                    upgradeMode,
                    maxUnusedVersionsToKeep is null ? default : new ApplicationTypeVersionsCleanupPolicy(maxUnusedVersionsToKeep.GetValueOrDefault(), default),
                    vmImage,
                    serviceFabricZonalUpgradeMode,
                    vmssZonalUpgradeMode,
                    isInfrastructureServiceManagerEnabled,
                    upgradeWave,
                    upgradePauseStartOn,
                    upgradePauseEndOn,
                    isWaveUpgradePaused,
                    (notifications ?? new ChangeTrackingList<ClusterNotification>()).ToList(),
                    isHttpGatewayExclusiveAuthModeEnabled,
                    default),
                etag,
                default);
        }

        // Binary-compatibility overload matching GA 1.1.0 39-parameter signature; delegates to the
        // 40-parameter overload so upgradePauseStartOn and upgradePauseEndOn are forwarded instead of
        // dropped as in the generated back-compat method. Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Initializes a new instance of <see cref="ServiceFabric.ServiceFabricClusterData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="addOnFeatures"> The list of add-on features to enable in the cluster. </param>
        /// <param name="availableClusterVersions"> The Service Fabric runtime versions available for this cluster. </param>
        /// <param name="azureActiveDirectory"> The AAD authentication settings of the cluster. </param>
        /// <param name="certificate"> The certificate to use for securing the cluster. The certificate provided will be used for node to node security within the cluster, SSL certificate for cluster management endpoint and default admin client. </param>
        /// <param name="certificateCommonNames"> Describes a list of server certificates referenced by common name that are used to secure the cluster. </param>
        /// <param name="clientCertificateCommonNames"> The list of client certificates referenced by common name that are allowed to manage the cluster. </param>
        /// <param name="clientCertificateThumbprints"> The list of client certificates referenced by thumbprint that are allowed to manage the cluster. </param>
        /// <param name="clusterCodeVersion"> The Service Fabric runtime version of the cluster. This property can only by set the user when <b>upgradeMode</b> is set to 'Manual'. To get list of available Service Fabric versions for new clusters use [ClusterVersion API](https://learn.microsoft.com/rest/api/servicefabric/cluster-versions/list). To get the list of available version for existing clusters use <b>availableClusterVersions</b>. </param>
        /// <param name="clusterEndpoint"> The Azure Resource Provider endpoint. A system service in the cluster connects to this  endpoint. </param>
        /// <param name="clusterId"> A service generated unique identifier for the cluster resource. </param>
        /// <param name="clusterState">
        /// The current state of the cluster.
        /// <list type="bullet"><item><description>WaitingForNodes - Indicates that the cluster resource is created and the resource provider is waiting for Service Fabric VM extension to boot up and report to it.</description></item><item><description>Deploying - Indicates that the Service Fabric runtime is being installed on the VMs. Cluster resource will be in this state until the cluster boots up and system services are up.</description></item><item><description>BaselineUpgrade - Indicates that the cluster is upgrading to establishes the cluster version. This upgrade is automatically initiated when the cluster boots up for the first time.</description></item><item><description>UpdatingUserConfiguration - Indicates that the cluster is being upgraded with the user provided configuration.</description></item><item><description>UpdatingUserCertificate - Indicates that the cluster is being upgraded with the user provided certificate.</description></item><item><description>UpdatingInfrastructure - Indicates that the cluster is being upgraded with the latest Service Fabric runtime version. This happens only when the <b>upgradeMode</b> is set to 'Automatic'.</description></item><item><description>EnforcingClusterVersion - Indicates that cluster is on a different version than expected and the cluster is being upgraded to the expected version.</description></item><item><description>UpgradeServiceUnreachable - Indicates that the system service in the cluster is no longer polling the Resource Provider. Clusters in this state cannot be managed by the Resource Provider.</description></item><item><description>AutoScale - Indicates that the ReliabilityLevel of the cluster is being adjusted.</description></item><item><description>Ready - Indicates that the cluster is in a stable state.</description></item></list>
        /// </param>
        /// <param name="diagnosticsStorageAccountConfig"> The storage account information for storing Service Fabric diagnostic logs. </param>
        /// <param name="isEventStoreServiceEnabled"> Indicates if the event store service is enabled. </param>
        /// <param name="fabricSettings"> The list of custom fabric settings to configure the cluster. </param>
        /// <param name="managementEndpoint"> The http management endpoint of the cluster. </param>
        /// <param name="nodeTypes"> The list of node types in the cluster. </param>
        /// <param name="provisioningState"> The provisioning state of the cluster resource. </param>
        /// <param name="reliabilityLevel">
        /// The reliability level sets the replica set size of system services. Learn about [ReliabilityLevel](https://docs.microsoft.com/azure/service-fabric/service-fabric-cluster-capacity).
        /// <list type="bullet"><item><description>None - Run the System services with a target replica set count of 1. This should only be used for test clusters.</description></item><item><description>Bronze - Run the System services with a target replica set count of 3. This should only be used for test clusters.</description></item><item><description>Silver - Run the System services with a target replica set count of 5.</description></item><item><description>Gold - Run the System services with a target replica set count of 7.</description></item><item><description>Platinum - Run the System services with a target replica set count of 9.</description></item></list>
        /// </param>
        /// <param name="reverseProxyCertificate"> The server certificate used by reverse proxy. </param>
        /// <param name="reverseProxyCertificateCommonNames"> Describes a list of server certificates referenced by common name that are used to secure the cluster. </param>
        /// <param name="upgradeDescription"> The policy to use when upgrading the cluster. </param>
        /// <param name="upgradeMode"> The upgrade mode of the cluster when new Service Fabric runtime version is available. </param>
        /// <param name="maxUnusedVersionsToKeep"> Number of unused versions per application type to keep. </param>
        /// <param name="vmImage"> The VM image VMSS has been configured with. Generic names such as Windows or Linux can be used. </param>
        /// <param name="serviceFabricZonalUpgradeMode"> This property controls the logical grouping of VMs in upgrade domains (UDs). This property can't be modified if a node type with multiple Availability Zones is already present in the cluster. </param>
        /// <param name="vmssZonalUpgradeMode"> This property defines the upgrade mode for the virtual machine scale set, it is mandatory if a node type with multiple Availability Zones is added. </param>
        /// <param name="isInfrastructureServiceManagerEnabled"> Indicates if infrastructure service manager is enabled. </param>
        /// <param name="upgradeWave"> Indicates when new cluster runtime version upgrades will be applied after they are released. By default is Wave0. Only applies when <b>upgradeMode</b> is set to 'Automatic'. </param>
        /// <param name="upgradePauseStartOn"> Indicates the start date and time to pause automatic runtime version upgrades on the cluster for an specific period of time on the cluster (UTC). </param>
        /// <param name="upgradePauseEndOn"> Indicates the end date and time to pause automatic runtime version upgrades on the cluster for an specific period of time on the cluster (UTC). </param>
        /// <param name="isWaveUpgradePaused"> Boolean to pause automatic runtime version upgrades to the cluster. </param>
        /// <param name="notifications"> Indicates a list of notification channels for cluster events. </param>
        /// <param name="etag"> Azure resource etag. </param>
        /// <returns> A new <see cref="ServiceFabric.ServiceFabricClusterData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ServiceFabricClusterData ServiceFabricClusterData(
            ResourceIdentifier id,
            string name,
            ResourceType resourceType,
            SystemData systemData,
            IDictionary<string, string> tags,
            AzureLocation location,
            IEnumerable<ClusterAddOnFeature> addOnFeatures,
            IEnumerable<ClusterVersionDetails> availableClusterVersions,
            ClusterAadSetting azureActiveDirectory,
            ClusterCertificateDescription certificate,
            ClusterServerCertificateCommonNames certificateCommonNames,
            IEnumerable<ClusterClientCertificateCommonName> clientCertificateCommonNames,
            IEnumerable<ClusterClientCertificateThumbprint> clientCertificateThumbprints,
            string clusterCodeVersion,
            Uri clusterEndpoint,
            Guid? clusterId,
            ServiceFabricClusterState? clusterState,
            DiagnosticsStorageAccountConfig diagnosticsStorageAccountConfig,
            bool? isEventStoreServiceEnabled,
            IEnumerable<SettingsSectionDescription> fabricSettings,
            Uri managementEndpoint,
            IEnumerable<ClusterNodeTypeDescription> nodeTypes,
            ServiceFabricProvisioningState? provisioningState,
            ClusterReliabilityLevel? reliabilityLevel,
            ClusterCertificateDescription reverseProxyCertificate,
            ClusterServerCertificateCommonNames reverseProxyCertificateCommonNames,
            ClusterUpgradePolicy upgradeDescription,
            ClusterUpgradeMode? upgradeMode,
            long? maxUnusedVersionsToKeep,
            string vmImage,
            SfZonalUpgradeMode? serviceFabricZonalUpgradeMode,
            VmssZonalUpgradeMode? vmssZonalUpgradeMode,
            bool? isInfrastructureServiceManagerEnabled,
            ClusterUpgradeCadence? upgradeWave,
            DateTimeOffset? upgradePauseStartOn,
            DateTimeOffset? upgradePauseEndOn,
            bool? isWaveUpgradePaused,
            IEnumerable<ClusterNotification> notifications,
            ETag? etag)
        {
            return ServiceFabricClusterData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                addOnFeatures,
                availableClusterVersions,
                azureActiveDirectory,
                certificate,
                certificateCommonNames,
                clientCertificateCommonNames,
                clientCertificateThumbprints,
                clusterCodeVersion,
                clusterEndpoint,
                clusterId,
                clusterState,
                diagnosticsStorageAccountConfig,
                isEventStoreServiceEnabled,
                fabricSettings,
                managementEndpoint,
                nodeTypes,
                provisioningState,
                reliabilityLevel,
                reverseProxyCertificate,
                reverseProxyCertificateCommonNames,
                upgradeDescription,
                upgradeMode,
                maxUnusedVersionsToKeep,
                vmImage,
                serviceFabricZonalUpgradeMode,
                vmssZonalUpgradeMode,
                isInfrastructureServiceManagerEnabled,
                upgradeWave,
                upgradePauseStartOn,
                upgradePauseEndOn,
                isWaveUpgradePaused,
                notifications,
                etag,
                isHttpGatewayExclusiveAuthModeEnabled: default);
        }

        // Restores the single GA 1.1.0 18-parameter signature (identity at index 6, etag at index 17)
        // with optional defaults so positional and named GA callers continue to compile without CS0121.
        // Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Initializes a new instance of <see cref="ServiceFabric.ServiceFabricApplicationData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="identity"> The managed service identities assigned to this resource. </param>
        /// <param name="typeVersion"> The version of the application type as defined in the application manifest. </param>
        /// <param name="parameters"> List of application parameters with overridden values from their default values specified in the application manifest. </param>
        /// <param name="upgradePolicy"> Describes the policy for a monitored application upgrade. </param>
        /// <param name="minimumNodes"> The minimum number of nodes where Service Fabric will reserve capacity for this application. Note that this does not mean that the services of this application will be placed on all of those nodes. If this property is set to zero, no capacity will be reserved. The value of this property cannot be more than the value of the MaximumNodes property. </param>
        /// <param name="maximumNodes"> The maximum number of nodes where Service Fabric will reserve capacity for this application. Note that this does not mean that the services of this application will be placed on all of those nodes. By default, the value of this property is zero and it means that the services can be placed on any node. </param>
        /// <param name="removeApplicationCapacity"> Remove the current application capacity settings. </param>
        /// <param name="metrics"> List of application capacity metric description. </param>
        /// <param name="managedIdentities"> List of user assigned identities for the application, each mapped to a friendly name. </param>
        /// <param name="provisioningState"> The current deployment or provisioning state, which only appears in the response. </param>
        /// <param name="typeName"> The application type name as defined in the application manifest. </param>
        /// <param name="etag"> Azure resource etag. </param>
        /// <returns> A new <see cref="ServiceFabric.ServiceFabricApplicationData"/> instance for mocking. </returns>
        public static ServiceFabricApplicationData ServiceFabricApplicationData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            IDictionary<string, string> tags = default,
            AzureLocation location = default,
            ManagedServiceIdentity identity = default,
            string typeVersion = default,
            IDictionary<string, string> parameters = default,
            ApplicationUpgradePolicy upgradePolicy = default,
            long? minimumNodes = default,
            long? maximumNodes = default,
            bool? removeApplicationCapacity = default,
            IEnumerable<ApplicationMetricDescription> metrics = default,
            IEnumerable<ApplicationUserAssignedIdentity> managedIdentities = default,
            string provisioningState = default,
            string typeName = default,
            ETag? etag = default)
        {
            return new ServiceFabricApplicationData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                typeVersion is null && parameters is null && upgradePolicy is null && minimumNodes is null && maximumNodes is null && removeApplicationCapacity is null && metrics is null && managedIdentities is null && provisioningState is null && typeName is null ? default : new ApplicationResourceProperties(
                    typeVersion,
                    parameters ?? new ChangeTrackingDictionary<string, string>(),
                    upgradePolicy,
                    minimumNodes,
                    maximumNodes,
                    removeApplicationCapacity,
                    (metrics ?? new ChangeTrackingList<ApplicationMetricDescription>()).ToList(),
                    (managedIdentities ?? new ChangeTrackingList<ApplicationUserAssignedIdentity>()).ToList(),
                    default,
                    provisioningState,
                    typeName),
                etag,
                identity,
                default);
        }

        // Restores the single GA 1.1.0 15-parameter signature (including etag) with optional defaults
        // and populates ETag so positional and named GA callers continue to compile and round-trip etag.
        // Tracking issue: https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Initializes a new instance of <see cref="Models.ServiceFabricApplicationPatch"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="typeVersion"> The version of the application type as defined in the application manifest. </param>
        /// <param name="parameters"> List of application parameters with overridden values from their default values specified in the application manifest. </param>
        /// <param name="upgradePolicy"> Describes the policy for a monitored application upgrade. </param>
        /// <param name="minimumNodes"> The minimum number of nodes where Service Fabric will reserve capacity for this application. Note that this does not mean that the services of this application will be placed on all of those nodes. If this property is set to zero, no capacity will be reserved. The value of this property cannot be more than the value of the MaximumNodes property. </param>
        /// <param name="maximumNodes"> The maximum number of nodes where Service Fabric will reserve capacity for this application. Note that this does not mean that the services of this application will be placed on all of those nodes. By default, the value of this property is zero and it means that the services can be placed on any node. </param>
        /// <param name="removeApplicationCapacity"> Remove the current application capacity settings. </param>
        /// <param name="metrics"> List of application capacity metric description. </param>
        /// <param name="managedIdentities"> List of user assigned identities for the application, each mapped to a friendly name. </param>
        /// <param name="etag"> Azure resource etag. </param>
        /// <returns> A new <see cref="Models.ServiceFabricApplicationPatch"/> instance for mocking. </returns>
        public static ServiceFabricApplicationPatch ServiceFabricApplicationPatch(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            IDictionary<string, string> tags = default,
            AzureLocation location = default,
            string typeVersion = default,
            IDictionary<string, string> parameters = default,
            ApplicationUpgradePolicy upgradePolicy = default,
            long? minimumNodes = default,
            long? maximumNodes = default,
            bool? removeApplicationCapacity = default,
            IEnumerable<ApplicationMetricDescription> metrics = default,
            IEnumerable<ApplicationUserAssignedIdentity> managedIdentities = default,
            ETag? etag = default)
        {
            return new ServiceFabricApplicationPatch(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                typeVersion is null && parameters is null && upgradePolicy is null && minimumNodes is null && maximumNodes is null && removeApplicationCapacity is null && metrics is null && managedIdentities is null ? default : new ApplicationResourceUpdateProperties(
                    typeVersion,
                    parameters ?? new ChangeTrackingDictionary<string, string>(),
                    upgradePolicy,
                    minimumNodes,
                    maximumNodes,
                    removeApplicationCapacity,
                    (metrics ?? new ChangeTrackingList<ApplicationMetricDescription>()).ToList(),
                    (managedIdentities ?? new ChangeTrackingList<ApplicationUserAssignedIdentity>()).ToList(),
                    default),
                default)
            {
                ETag = etag,
            };
        }
    }
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using Azure;
using Azure.Core;
using Azure.ResourceManager.AppService;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.AppService.Models
{
    [CodeGenSuppress("AppServiceIdentifierData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string))]
    [CodeGenSuppress("PremierAddOnData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("DiagnosticCategoryData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string))]
    [CodeGenSuppress("WebSiteAnalysisDefinitionData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string))]
    [CodeGenSuppress("AppServiceVirtualNetworkGatewayData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(Uri), typeof(string))]
    [CodeGenSuppress("AppServiceVirtualNetworkGatewayData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(Uri))]
    [CodeGenSuppress("ContinuousWebJobData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ContinuousWebJobStatus?), typeof(string), typeof(Uri), typeof(string), typeof(Uri), typeof(Uri), typeof(WebJobType?), typeof(string), typeof(bool?), typeof(IDictionary<string, BinaryData>), typeof(string))]
    [CodeGenSuppress("ContinuousWebJobData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ContinuousWebJobStatus?), typeof(string), typeof(Uri), typeof(string), typeof(Uri), typeof(Uri), typeof(WebJobType?), typeof(string), typeof(bool?), typeof(IDictionary<string, BinaryData>))]
    [CodeGenSuppress("CsmPublishingCredentialsPoliciesEntityData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(bool?), typeof(string))]
    [CodeGenSuppress("CsmPublishingCredentialsPoliciesEntityData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(bool?))]
    [CodeGenSuppress("AppServiceDetectorData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(DetectorInfo), typeof(IEnumerable<DiagnosticDataset>), typeof(AppServiceStatusInfo), typeof(IEnumerable<DataProviderMetadata>), typeof(QueryUtterancesResults), typeof(string))]
    [CodeGenSuppress("AppServiceDetectorData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(DetectorInfo), typeof(IEnumerable<DiagnosticDataset>), typeof(AppServiceStatusInfo), typeof(IEnumerable<DataProviderMetadata>), typeof(QueryUtterancesResults))]
    [CodeGenSuppress("AppServiceSourceControlData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(string))]
    [CodeGenSuppress("AppServiceSourceControlData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?))]
    [CodeGenSuppress("AseV3NetworkingConfigurationData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IEnumerable<IPAddress>), typeof(IEnumerable<IPAddress>), typeof(IEnumerable<IPAddress>), typeof(IEnumerable<IPAddress>), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string), typeof(string))]
    [CodeGenSuppress("AseV3NetworkingConfigurationData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(IEnumerable<IPAddress>), typeof(IEnumerable<IPAddress>), typeof(IEnumerable<IPAddress>), typeof(IEnumerable<IPAddress>), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string))]
    [CodeGenSuppress("SiteContainerData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(bool?), typeof(string), typeof(SiteContainerAuthType?), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(IEnumerable<SiteContainerVolumeMount>), typeof(bool?), typeof(IEnumerable<WebAppEnvironmentVariable>), typeof(string))]
    [CodeGenSuppress("SiteContainerData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(string), typeof(SiteContainerAuthType?), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(IEnumerable<SiteContainerVolumeMount>), typeof(bool?), typeof(IEnumerable<WebAppEnvironmentVariable>))]
    [CodeGenSuppress("CustomDnsSuffixConfigurationData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(CustomDnsSuffixProvisioningState?), typeof(string), typeof(string), typeof(Uri), typeof(string), typeof(string))]
    [CodeGenSuppress("CustomDnsSuffixConfigurationData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(CustomDnsSuffixProvisioningState?), typeof(string), typeof(string), typeof(Uri), typeof(string))]
    [CodeGenSuppress("AppServiceEnvironmentData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(ProvisioningState?), typeof(HostingEnvironmentStatus?), typeof(AppServiceVirtualNetworkProfile), typeof(LoadBalancingMode?), typeof(string), typeof(int?), typeof(int?), typeof(string), typeof(int?), typeof(int?), typeof(bool?), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<string>), typeof(bool?), typeof(AppServiceEnvironmentUpgradePreference?), typeof(int?), typeof(bool?), typeof(CustomDnsSuffixConfigurationData), typeof(AseV3NetworkingConfigurationData), typeof(AppServiceEnvironmentUpgradeAvailability?), typeof(string))]
    [CodeGenSuppress("AppServiceEnvironmentData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(string), typeof(ProvisioningState?), typeof(HostingEnvironmentStatus?), typeof(AppServiceVirtualNetworkProfile), typeof(LoadBalancingMode?), typeof(string), typeof(int?), typeof(int?), typeof(string), typeof(int?), typeof(int?), typeof(bool?), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<string>), typeof(bool?), typeof(AppServiceEnvironmentUpgradePreference?), typeof(int?), typeof(bool?), typeof(CustomDnsSuffixConfigurationData), typeof(AseV3NetworkingConfigurationData), typeof(AppServiceEnvironmentUpgradeAvailability?))]
    [CodeGenSuppress("ApplicationStackResource", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(IEnumerable<StackMajorVersion>), typeof(IEnumerable<ApplicationStack>), typeof(IEnumerable<ApplicationStack>), typeof(string))]
    [CodeGenSuppress("SiteExtensionInfoData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(SiteExtensionType?), typeof(string), typeof(string), typeof(string), typeof(Uri), typeof(Uri), typeof(Uri), typeof(Uri), typeof(Uri), typeof(IEnumerable<string>), typeof(string), typeof(DateTimeOffset?), typeof(int?), typeof(bool?), typeof(string), typeof(DateTimeOffset?), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("AppCertificateData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(string), typeof(string), typeof(string), typeof(IEnumerable<string>), typeof(byte[]), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(byte[]), typeof(string), typeof(HostingEnvironmentProfile), typeof(ResourceIdentifier), typeof(string), typeof(KeyVaultSecretStatus?), typeof(ResourceIdentifier), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("AppCertificateData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(string), typeof(string), typeof(string), typeof(string), typeof(IEnumerable<string>), typeof(byte[]), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(byte[]), typeof(string), typeof(HostingEnvironmentProfile), typeof(ResourceIdentifier), typeof(string), typeof(KeyVaultSecretStatus?), typeof(ResourceIdentifier), typeof(string), typeof(string))]
    [CodeGenSuppress("AppCertificatePatch", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(IEnumerable<string>), typeof(byte[]), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(byte[]), typeof(string), typeof(HostingEnvironmentProfile), typeof(ResourceIdentifier), typeof(string), typeof(KeyVaultSecretStatus?), typeof(ResourceIdentifier), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("PublicCertificateData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(BinaryData), typeof(PublicCertificateLocation?), typeof(string), typeof(string))]
    [CodeGenSuppress("PublicCertificateData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(byte[]), typeof(PublicCertificateLocation?), typeof(string), typeof(string))]
    [CodeGenSuppress("PublicCertificateData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(byte[]), typeof(PublicCertificateLocation?), typeof(string))]
    [CodeGenSuppress("ResourceMetricDefinition", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IReadOnlyDictionary<string, string>), typeof(string))]
    [CodeGenSuppress("ResourceMetricDefinition", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(IEnumerable<ResourceMetricAvailability>), typeof(Uri), typeof(IReadOnlyDictionary<string, string>), typeof(string))]
    [CodeGenSuppress("SiteConfigData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(int?), typeof(IEnumerable<string>), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(DateTimeOffset?), typeof(bool?), typeof(string), typeof(bool?), typeof(bool?), typeof(string), typeof(int?), typeof(bool?), typeof(string), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<ConnStringInfo>), typeof(SiteMachineKey), typeof(IEnumerable<HttpRequestHandlerMapping>), typeof(string), typeof(ScmType?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(ManagedPipelineMode?), typeof(IEnumerable<VirtualApplication>), typeof(SiteLoadBalancing?), typeof(SiteLimits), typeof(bool?), typeof(AutoHealRules), typeof(string), typeof(string), typeof(bool?), typeof(int?), typeof(AppServiceCorsSettings), typeof(WebAppPushSettings), typeof(string), typeof(bool?), typeof(int?), typeof(int?), typeof(string), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(bool?), typeof(bool?), typeof(int?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceTlsCipherSuite?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceFtpsState?), typeof(int?), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(string), typeof(int?), typeof(IDictionary<string, AppServiceStorageAccessInfo>), typeof(string), typeof(IEnumerable<RampUpRule>), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("SiteConfigData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(int?), typeof(IEnumerable<string>), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(DateTimeOffset?), typeof(bool?), typeof(string), typeof(bool?), typeof(bool?), typeof(string), typeof(int?), typeof(bool?), typeof(string), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<ConnStringInfo>), typeof(SiteMachineKey), typeof(IEnumerable<HttpRequestHandlerMapping>), typeof(string), typeof(ScmType?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(ManagedPipelineMode?), typeof(IEnumerable<VirtualApplication>), typeof(SiteLoadBalancing?), typeof(IEnumerable<RampUpRule>), typeof(SiteLimits), typeof(bool?), typeof(AutoHealRules), typeof(string), typeof(string), typeof(bool?), typeof(int?), typeof(AppServiceCorsSettings), typeof(WebAppPushSettings), typeof(Uri), typeof(string), typeof(string), typeof(bool?), typeof(int?), typeof(int?), typeof(string), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(bool?), typeof(bool?), typeof(int?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceTlsCipherSuite?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceFtpsState?), typeof(int?), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(string), typeof(int?), typeof(IDictionary<string, AppServiceStorageAccessInfo>), typeof(string), typeof(string))]
    [CodeGenSuppress("SiteConfigData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(int?), typeof(IEnumerable<string>), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(DateTimeOffset?), typeof(bool?), typeof(string), typeof(bool?), typeof(bool?), typeof(string), typeof(int?), typeof(bool?), typeof(string), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<ConnStringInfo>), typeof(SiteMachineKey), typeof(IEnumerable<HttpRequestHandlerMapping>), typeof(string), typeof(ScmType?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(ManagedPipelineMode?), typeof(IEnumerable<VirtualApplication>), typeof(SiteLoadBalancing?), typeof(IEnumerable<RampUpRule>), typeof(SiteLimits), typeof(bool?), typeof(AutoHealRules), typeof(string), typeof(string), typeof(bool?), typeof(int?), typeof(AppServiceCorsSettings), typeof(WebAppPushSettings), typeof(Uri), typeof(string), typeof(string), typeof(bool?), typeof(int?), typeof(int?), typeof(string), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(bool?), typeof(bool?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceTlsCipherSuite?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceFtpsState?), typeof(int?), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(string), typeof(int?), typeof(IDictionary<string, AppServiceStorageAccessInfo>), typeof(string), typeof(string))]
    [CodeGenSuppress("SiteConfigProperties", typeof(int?), typeof(IEnumerable<string>), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(DateTimeOffset?), typeof(bool?), typeof(string), typeof(bool?), typeof(bool?), typeof(string), typeof(int?), typeof(bool?), typeof(string), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<ConnStringInfo>), typeof(SiteMachineKey), typeof(IEnumerable<HttpRequestHandlerMapping>), typeof(string), typeof(ScmType?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(ManagedPipelineMode?), typeof(IEnumerable<VirtualApplication>), typeof(SiteLoadBalancing?), typeof(IEnumerable<RampUpRule>), typeof(SiteLimits), typeof(bool?), typeof(AutoHealRules), typeof(string), typeof(string), typeof(bool?), typeof(int?), typeof(AppServiceCorsSettings), typeof(WebAppPushSettings), typeof(Uri), typeof(string), typeof(string), typeof(bool?), typeof(int?), typeof(int?), typeof(string), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(bool?), typeof(bool?), typeof(int?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceTlsCipherSuite?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceFtpsState?), typeof(int?), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(string), typeof(int?), typeof(IDictionary<string, AppServiceStorageAccessInfo>), typeof(string))]
    [CodeGenSuppress("SiteConfigProperties", typeof(int?), typeof(IEnumerable<string>), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(DateTimeOffset?), typeof(bool?), typeof(string), typeof(bool?), typeof(bool?), typeof(string), typeof(int?), typeof(bool?), typeof(string), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<AppServiceNameValuePair>), typeof(IEnumerable<ConnStringInfo>), typeof(SiteMachineKey), typeof(IEnumerable<HttpRequestHandlerMapping>), typeof(string), typeof(ScmType?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(ManagedPipelineMode?), typeof(IEnumerable<VirtualApplication>), typeof(SiteLoadBalancing?), typeof(IEnumerable<RampUpRule>), typeof(SiteLimits), typeof(bool?), typeof(AutoHealRules), typeof(string), typeof(string), typeof(bool?), typeof(int?), typeof(AppServiceCorsSettings), typeof(WebAppPushSettings), typeof(Uri), typeof(string), typeof(string), typeof(bool?), typeof(int?), typeof(int?), typeof(string), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(IEnumerable<AppServiceIPSecurityRestriction>), typeof(SiteDefaultAction?), typeof(bool?), typeof(bool?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceTlsCipherSuite?), typeof(AppServiceSupportedTlsVersion?), typeof(AppServiceFtpsState?), typeof(int?), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(string), typeof(int?), typeof(IDictionary<string, AppServiceStorageAccessInfo>), typeof(string))]
    public static partial class ArmAppServiceModelFactory
    {
        // Keep these wrappers until https://github.com/microsoft/typespec/issues/11667 is fixed because generated
        // compatibility overloads make every parameter required instead of preserving the GA optional trailing parameters.

        /// <summary> Creates an App Service virtual network gateway using the GA parameter optionality. </summary>
        public static AppServiceVirtualNetworkGatewayData AppServiceVirtualNetworkGatewayData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string vnetName, Uri vpnPackageUri, string kind = default)
            => AppServiceVirtualNetworkGatewayData(id, name, resourceType, systemData, kind, vnetName, vpnPackageUri);

        /// <summary> Creates a continuous web job using the GA parameter optionality. </summary>
        public static ContinuousWebJobData ContinuousWebJobData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, ContinuousWebJobStatus? status, string detailedStatus = default, Uri logUri = default, string runCommand = default, Uri uri = default, Uri extraInfoUri = default, WebJobType? webJobType = default, string error = default, bool? isUsingSdk = default, IDictionary<string, BinaryData> settings = default, string kind = default)
            => ContinuousWebJobData(id, name, resourceType, systemData, kind, status, detailedStatus, logUri, runCommand, uri, extraInfoUri, webJobType, error, isUsingSdk, settings);

        /// <summary> Creates publishing credential policy data using the GA parameter optionality. </summary>
        public static CsmPublishingCredentialsPoliciesEntityData CsmPublishingCredentialsPoliciesEntityData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, bool? allow, string kind)
            => CsmPublishingCredentialsPoliciesEntityData(id, name, resourceType, systemData, kind, allow);

        /// <summary> Creates App Service detector data using the GA parameter optionality. </summary>
        public static AppServiceDetectorData AppServiceDetectorData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, DetectorInfo metadata, IEnumerable<DiagnosticDataset> dataset = default, AppServiceStatusInfo status = default, IEnumerable<DataProviderMetadata> dataProvidersMetadata = default, QueryUtterancesResults suggestedUtterances = default, string kind = default)
            => AppServiceDetectorData(id, name, resourceType, systemData, kind, metadata, dataset, status, dataProvidersMetadata, suggestedUtterances);

        /// <summary> Creates App Service source control data using the GA parameter optionality. </summary>
        public static AppServiceSourceControlData AppServiceSourceControlData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string token, string tokenSecret, string refreshToken, DateTimeOffset? expireOn, string kind = default)
            => AppServiceSourceControlData(id, name, resourceType, systemData, kind, token, tokenSecret, refreshToken, expireOn);

        /// <summary> Creates ASE v3 networking configuration data using the GA parameter optionality. </summary>
        public static AseV3NetworkingConfigurationData AseV3NetworkingConfigurationData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IEnumerable<IPAddress> windowsOutboundIPAddresses, IEnumerable<IPAddress> linuxOutboundIPAddresses = default, IEnumerable<IPAddress> externalInboundIPAddresses = default, IEnumerable<IPAddress> internalInboundIPAddresses = default, bool? allowNewPrivateEndpointConnections = default, bool? isFtpEnabled = default, bool? isRemoteDebugEnabled = default, string inboundIPAddressOverride = default, string kind = default)
            => AseV3NetworkingConfigurationData(id, name, resourceType, systemData, kind, windowsOutboundIPAddresses, linuxOutboundIPAddresses, externalInboundIPAddresses, internalInboundIPAddresses, allowNewPrivateEndpointConnections, isFtpEnabled, isRemoteDebugEnabled, inboundIPAddressOverride);

        /// <summary> Creates site container data using the GA parameter optionality. </summary>
        public static SiteContainerData SiteContainerData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string image, string targetPort, bool? isMain, string startUpCommand = default, SiteContainerAuthType? authType = default, string userName = default, string passwordSecret = default, string userManagedIdentityClientId = default, DateTimeOffset? createdOn = default, DateTimeOffset? lastModifiedOn = default, IEnumerable<SiteContainerVolumeMount> volumeMounts = default, bool? inheritAppSettingsAndConnectionStrings = default, IEnumerable<WebAppEnvironmentVariable> environmentVariables = default, string kind = default)
            => SiteContainerData(id, name, resourceType, systemData, kind, image, targetPort, isMain, startUpCommand, authType, userName, passwordSecret, userManagedIdentityClientId, createdOn, lastModifiedOn, volumeMounts, inheritAppSettingsAndConnectionStrings, environmentVariables);

        /// <summary> Creates custom DNS suffix configuration data using the GA parameter optionality. </summary>
        public static CustomDnsSuffixConfigurationData CustomDnsSuffixConfigurationData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, CustomDnsSuffixProvisioningState? provisioningState, string provisioningDetails = default, string dnsSuffix = default, Uri certificateUri = default, string keyVaultReferenceIdentity = default, string kind = default)
            => CustomDnsSuffixConfigurationData(id, name, resourceType, systemData, kind, provisioningState, provisioningDetails, dnsSuffix, certificateUri, keyVaultReferenceIdentity);

        /// <summary> Creates App Service environment data using the GA parameter optionality. </summary>
        public static AppServiceEnvironmentData AppServiceEnvironmentData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, ProvisioningState? provisioningState, HostingEnvironmentStatus? status = default, AppServiceVirtualNetworkProfile virtualNetwork = default, LoadBalancingMode? internalLoadBalancingMode = default, string multiSize = default, int? multiRoleCount = default, int? ipSslAddressCount = default, string dnsSuffix = default, int? maximumNumberOfMachines = default, int? frontEndScaleFactor = default, bool? isSuspended = default, IEnumerable<AppServiceNameValuePair> clusterSettings = default, IEnumerable<string> userWhitelistedIPRanges = default, bool? hasLinuxWorkers = default, AppServiceEnvironmentUpgradePreference? upgradePreference = default, int? dedicatedHostCount = default, bool? isZoneRedundant = default, CustomDnsSuffixConfigurationData customDnsSuffixConfiguration = default, AseV3NetworkingConfigurationData networkingConfiguration = default, AppServiceEnvironmentUpgradeAvailability? upgradeAvailability = default, string kind = default)
            => AppServiceEnvironmentData(id, name, resourceType, systemData, tags, location, kind, provisioningState, status, virtualNetwork, internalLoadBalancingMode, multiSize, multiRoleCount, ipSslAddressCount, dnsSuffix, maximumNumberOfMachines, frontEndScaleFactor, isSuspended, clusterSettings, userWhitelistedIPRanges, hasLinuxWorkers, upgradePreference, dedicatedHostCount, isZoneRedundant, customDnsSuffixConfiguration, networkingConfiguration, upgradeAvailability);

        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="value"> String representation of the identity. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="AppService.AppServiceIdentifierData"/> instance for mocking. </returns>
        public static AppServiceIdentifierData AppServiceIdentifierData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, string value = default)
        {
            return new AppServiceIdentifierData(
                id,
                name,
                resourceType,
                systemData,
                value is null ? default : new IdentifierProperties(value, default),
                kind,
                default);
        }

        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="sku"> Premier add on SKU. </param>
        /// <param name="product"> Premier add on Product. </param>
        /// <param name="vendor"> Premier add on Vendor. </param>
        /// <param name="marketplacePublisher"> Premier add on Marketplace publisher. </param>
        /// <param name="marketplaceOffer"> Premier add on Marketplace offer. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="AppService.PremierAddOnData"/> instance for mocking. </returns>
        public static PremierAddOnData PremierAddOnData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string kind = default, string sku = default, string product = default, string vendor = default, string marketplacePublisher = default, string marketplaceOffer = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();

            return new PremierAddOnData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                sku is null && product is null && vendor is null && marketplacePublisher is null && marketplaceOffer is null ? default : new PremierAddOnProperties(
                    sku,
                    product,
                    vendor,
                    marketplacePublisher,
                    marketplaceOffer,
                    default),
                kind,
                default);
        }

        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="description"> Description of the diagnostic category. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="AppService.DiagnosticCategoryData"/> instance for mocking. </returns>
        public static DiagnosticCategoryData DiagnosticCategoryData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, string description = default)
        {
            return new DiagnosticCategoryData(
                id,
                name,
                resourceType,
                systemData,
                description is null ? default : new DiagnosticCategoryProperties(description, default),
                kind,
                default);
        }

        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="description"> Description of the Analysis. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="AppService.WebSiteAnalysisDefinitionData"/> instance for mocking. </returns>
        public static WebSiteAnalysisDefinitionData WebSiteAnalysisDefinitionData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, string description = default)
        {
            return new WebSiteAnalysisDefinitionData(
                id,
                name,
                resourceType,
                systemData,
                description is null ? default : new AnalysisDefinitionProperties(description, default),
                kind,
                default);
        }

        // Suppressing the flattened Name property on ApplicationStackResource causes the generated
        // factory method to drop stackName (passing default to ApplicationStack). Hand-write the
        // factory overload so stackName participates in the properties null check and populates
        // ApplicationStack.Name (exposed via ApplicationStackResource.StackName) as in GA 1.5.0.
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="stackName"> Application stack name. </param>
        /// <param name="display"> Application stack display name. </param>
        /// <param name="dependency"> Application stack dependency. </param>
        /// <param name="majorVersions"> List of major versions available. </param>
        /// <param name="frameworks"> List of frameworks associated with application stack. </param>
        /// <param name="isDeprecated"> &lt;code&gt;true&lt;/code&gt; if this is the stack is deprecated; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="Models.ApplicationStackResource"/> instance for mocking. </returns>
        public static ApplicationStackResource ApplicationStackResource(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string stackName = default, string display = default, string dependency = default, IEnumerable<StackMajorVersion> majorVersions = default, IEnumerable<ApplicationStack> frameworks = default, IEnumerable<ApplicationStack> isDeprecated = default, string kind = default)
        {
            return new ApplicationStackResource(
                id,
                name,
                resourceType,
                systemData,
                stackName is null && display is null && dependency is null && majorVersions is null && frameworks is null && isDeprecated is null ? default : new ApplicationStack(
                    stackName,
                    display,
                    dependency,
                    (majorVersions ?? new ChangeTrackingList<StackMajorVersion>()).ToList(),
                    (frameworks ?? new ChangeTrackingList<ApplicationStack>()).ToList(),
                    (isDeprecated ?? new ChangeTrackingList<ApplicationStack>()).ToList(),
                    default),
                kind,
                default);
        }

        // Suppressing ProvisioningState on SiteExtensionInfoData to restore its GA 1.5.0 setter
        // causes the generator to demote the kind-last factory overload to a no-defaults
        // [EditorBrowsable(Never)] shim, breaking GA optional/named-argument callers. Restore
        // the visible all-optional GA 1.5.0 overload here while keeping the generated kind-first
        // no-defaults shim for legacy positional callers.
        /// <summary> Site Extension Information. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="extensionId"> Site extension ID. </param>
        /// <param name="title"></param>
        /// <param name="extensionType"> Site extension type. </param>
        /// <param name="summary"> Summary description. </param>
        /// <param name="description"> Detailed description. </param>
        /// <param name="version"> Version information. </param>
        /// <param name="extensionUri"> Extension URL. </param>
        /// <param name="projectUri"> Project URL. </param>
        /// <param name="iconUri"> Icon URL. </param>
        /// <param name="licenseUri"> License URL. </param>
        /// <param name="feedUri"> Feed URL. </param>
        /// <param name="authors"> List of authors. </param>
        /// <param name="installerCommandLineParams"> Installer command line parameters. </param>
        /// <param name="publishedOn"> Published timestamp. </param>
        /// <param name="downloadCount"> Count of downloads. </param>
        /// <param name="localIsLatestVersion"> &lt;code&gt;true&lt;/code&gt; if the local version is the latest version; &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="localPath"> Local path. </param>
        /// <param name="installedOn"> Installed timestamp. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="comment"> Site Extension comment. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="AppService.SiteExtensionInfoData"/> instance for mocking. </returns>
        public static SiteExtensionInfoData SiteExtensionInfoData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string extensionId = default, string title = default, SiteExtensionType? extensionType = default, string summary = default, string description = default, string version = default, Uri extensionUri = default, Uri projectUri = default, Uri iconUri = default, Uri licenseUri = default, Uri feedUri = default, IEnumerable<string> authors = default, string installerCommandLineParams = default, DateTimeOffset? publishedOn = default, int? downloadCount = default, bool? localIsLatestVersion = default, string localPath = default, DateTimeOffset? installedOn = default, string provisioningState = default, string comment = default, string kind = default)
        {
            return new SiteExtensionInfoData(
                id,
                name,
                resourceType,
                systemData,
                extensionId is null && title is null && extensionType is null && summary is null && description is null && version is null && extensionUri is null && projectUri is null && iconUri is null && licenseUri is null && feedUri is null && authors is null && installerCommandLineParams is null && publishedOn is null && downloadCount is null && localIsLatestVersion is null && localPath is null && installedOn is null && provisioningState is null && comment is null ? default : new SiteExtensionInfoProperties(
                    extensionId,
                    title,
                    extensionType,
                    summary,
                    description,
                    version,
                    extensionUri,
                    projectUri,
                    iconUri,
                    licenseUri,
                    feedUri,
                    (authors ?? new ChangeTrackingList<string>()).ToList(),
                    installerCommandLineParams,
                    publishedOn,
                    downloadCount,
                    localIsLatestVersion,
                    localPath,
                    installedOn,
                    provisioningState,
                    comment,
                    default),
                kind,
                default);
        }

        // The generated kind-first overloads for the 9 resource data types below were emitted as
        // [EditorBrowsable(Never)] all-required shims, breaking GA 1.5.0 named-argument callers
        // (and AppServiceSourceControlData also silently dropped expireOn). Restore the visible
        // all-optional GA 1.5.0 kind-first overloads here; the kind-last wrappers above forward to them.

        /// <summary> Initializes a new instance of <see cref="AppService.AppServiceVirtualNetworkGatewayData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="vnetName"> The Virtual Network name. </param>
        /// <param name="vpnPackageUri"> The URI where the VPN package can be downloaded. </param>
        /// <returns> A new <see cref="AppService.AppServiceVirtualNetworkGatewayData"/> instance for mocking. </returns>
        public static AppServiceVirtualNetworkGatewayData AppServiceVirtualNetworkGatewayData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, string vnetName = default, Uri vpnPackageUri = default)
        {
            return new AppServiceVirtualNetworkGatewayData(
                id,
                name,
                resourceType,
                systemData,
                vnetName is null && vpnPackageUri is null ? default : new VnetGatewayProperties(vnetName, vpnPackageUri, default),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.ContinuousWebJobData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="status"> Job status. </param>
        /// <param name="detailedStatus"> Detailed status. </param>
        /// <param name="logUri"> Log URL. </param>
        /// <param name="runCommand"> Run command. </param>
        /// <param name="uri"> Job URL. </param>
        /// <param name="extraInfoUri"> Extra Info URL. </param>
        /// <param name="webJobType"> Job type. </param>
        /// <param name="error"> Error information. </param>
        /// <param name="isUsingSdk"> Using SDK?. </param>
        /// <param name="settings"> Job settings. </param>
        /// <returns> A new <see cref="AppService.ContinuousWebJobData"/> instance for mocking. </returns>
        public static ContinuousWebJobData ContinuousWebJobData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, ContinuousWebJobStatus? status = default, string detailedStatus = default, Uri logUri = default, string runCommand = default, Uri uri = default, Uri extraInfoUri = default, WebJobType? webJobType = default, string error = default, bool? isUsingSdk = default, IDictionary<string, BinaryData> settings = default)
        {
            return new ContinuousWebJobData(
                id,
                name,
                resourceType,
                systemData,
                status is null && detailedStatus is null && logUri is null && runCommand is null && uri is null && extraInfoUri is null && webJobType is null && error is null && isUsingSdk is null && settings is null ? default : new ContinuousWebJobProperties(
                    status,
                    detailedStatus,
                    logUri,
                    runCommand,
                    uri,
                    extraInfoUri,
                    webJobType,
                    error,
                    isUsingSdk,
                    settings ?? new ChangeTrackingDictionary<string, BinaryData>(),
                    default),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.CsmPublishingCredentialsPoliciesEntityData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="allow"> &lt;code&gt;true&lt;/code&gt; to allow access to a publishing method; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <returns> A new <see cref="AppService.CsmPublishingCredentialsPoliciesEntityData"/> instance for mocking. </returns>
        public static CsmPublishingCredentialsPoliciesEntityData CsmPublishingCredentialsPoliciesEntityData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, bool? allow = default)
        {
            return new CsmPublishingCredentialsPoliciesEntityData(
                id,
                name,
                resourceType,
                systemData,
                allow is null ? default : new CsmPublishingCredentialsPoliciesEntityProperties(allow.GetValueOrDefault(), default),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.AppServiceDetectorData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="metadata"> Metadata for the detector. </param>
        /// <param name="dataset"> Data set. </param>
        /// <param name="status"> Indicates status of the most severe insight. </param>
        /// <param name="dataProvidersMetadata"> Additional configuration for different data providers to be used by the UI. </param>
        /// <param name="suggestedUtterances"> Suggested utterances where the user might be applicable. </param>
        /// <returns> A new <see cref="AppService.AppServiceDetectorData"/> instance for mocking. </returns>
        public static AppServiceDetectorData AppServiceDetectorData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, DetectorInfo metadata = default, IEnumerable<DiagnosticDataset> dataset = default, AppServiceStatusInfo status = default, IEnumerable<DataProviderMetadata> dataProvidersMetadata = default, QueryUtterancesResults suggestedUtterances = default)
        {
            return new AppServiceDetectorData(
                id,
                name,
                resourceType,
                systemData,
                metadata is null && dataset is null && status is null && dataProvidersMetadata is null && suggestedUtterances is null ? default : new DetectorResponseProperties(
                    metadata,
                    (dataset ?? new ChangeTrackingList<DiagnosticDataset>()).ToList(),
                    status,
                    (dataProvidersMetadata ?? new ChangeTrackingList<DataProviderMetadata>()).ToList(),
                    suggestedUtterances,
                    default),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.AppServiceSourceControlData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="token"> OAuth access token. </param>
        /// <param name="tokenSecret"> OAuth access token secret. </param>
        /// <param name="refreshToken"> OAuth refresh token. </param>
        /// <param name="expireOn"> OAuth token expiration. </param>
        /// <returns> A new <see cref="AppService.AppServiceSourceControlData"/> instance for mocking. </returns>
        public static AppServiceSourceControlData AppServiceSourceControlData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, string token = default, string tokenSecret = default, string refreshToken = default, DateTimeOffset? expireOn = default)
        {
            return new AppServiceSourceControlData(
                id,
                name,
                resourceType,
                systemData,
                token is null && tokenSecret is null && refreshToken is null && expireOn is null ? default : new SourceControlProperties(token, tokenSecret, refreshToken, expireOn, default),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.AseV3NetworkingConfigurationData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="windowsOutboundIPAddresses"> Property for Windows outbound IP addresses. </param>
        /// <param name="linuxOutboundIPAddresses"> Property for Linux outbound IP addresses. </param>
        /// <param name="externalInboundIPAddresses"> Property for external inbound IP addresses. </param>
        /// <param name="internalInboundIPAddresses"> Property for internal inbound IP addresses. </param>
        /// <param name="allowNewPrivateEndpointConnections"> Property to enable and disable new private endpoint connection creation on ASE. </param>
        /// <param name="isFtpEnabled"> Property to enable and disable FTP on ASEV3. </param>
        /// <param name="isRemoteDebugEnabled"> Customer provided Inbound IP Address. Only able to be set on Ase create. </param>
        /// <param name="inboundIPAddressOverride"> Customer provided Inbound IP Address. Only able to be set on Ase create. </param>
        /// <returns> A new <see cref="AppService.AseV3NetworkingConfigurationData"/> instance for mocking. </returns>
        public static AseV3NetworkingConfigurationData AseV3NetworkingConfigurationData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, IEnumerable<IPAddress> windowsOutboundIPAddresses = default, IEnumerable<IPAddress> linuxOutboundIPAddresses = default, IEnumerable<IPAddress> externalInboundIPAddresses = default, IEnumerable<IPAddress> internalInboundIPAddresses = default, bool? allowNewPrivateEndpointConnections = default, bool? isFtpEnabled = default, bool? isRemoteDebugEnabled = default, string inboundIPAddressOverride = default)
        {
            return new AseV3NetworkingConfigurationData(
                id,
                name,
                resourceType,
                systemData,
                windowsOutboundIPAddresses is null && linuxOutboundIPAddresses is null && externalInboundIPAddresses is null && internalInboundIPAddresses is null && allowNewPrivateEndpointConnections is null && isFtpEnabled is null && isRemoteDebugEnabled is null && inboundIPAddressOverride is null ? default : new AseV3NetworkingConfigurationProperties(
                    (windowsOutboundIPAddresses ?? new ChangeTrackingList<IPAddress>()).ToList(),
                    (linuxOutboundIPAddresses ?? new ChangeTrackingList<IPAddress>()).ToList(),
                    (externalInboundIPAddresses ?? new ChangeTrackingList<IPAddress>()).ToList(),
                    (internalInboundIPAddresses ?? new ChangeTrackingList<IPAddress>()).ToList(),
                    allowNewPrivateEndpointConnections,
                    isFtpEnabled,
                    isRemoteDebugEnabled,
                    inboundIPAddressOverride,
                    default),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.SiteContainerData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="image"> Image Name. </param>
        /// <param name="targetPort"> Target Port. </param>
        /// <param name="isMain"> &lt;code&gt;true&lt;/code&gt; if the container is the main site container; &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="startUpCommand"> StartUp Command. </param>
        /// <param name="authType"> Auth Type. </param>
        /// <param name="userName"> User Name. </param>
        /// <param name="passwordSecret"> Password Secret. </param>
        /// <param name="userManagedIdentityClientId"> UserManagedIdentity ClientId. </param>
        /// <param name="createdOn"> Created Time. </param>
        /// <param name="lastModifiedOn"> Last Modified Time. </param>
        /// <param name="volumeMounts"> List of volume mounts. </param>
        /// <param name="inheritAppSettingsAndConnectionStrings"> &lt;code&gt;true&lt;/code&gt; if all AppSettings and ConnectionStrings have to be passed to the container as environment variables; &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="environmentVariables"> List of environment variables. </param>
        /// <returns> A new <see cref="AppService.SiteContainerData"/> instance for mocking. </returns>
        public static SiteContainerData SiteContainerData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, string image = default, string targetPort = default, bool? isMain = default, string startUpCommand = default, SiteContainerAuthType? authType = default, string userName = default, string passwordSecret = default, string userManagedIdentityClientId = default, DateTimeOffset? createdOn = default, DateTimeOffset? lastModifiedOn = default, IEnumerable<SiteContainerVolumeMount> volumeMounts = default, bool? inheritAppSettingsAndConnectionStrings = default, IEnumerable<WebAppEnvironmentVariable> environmentVariables = default)
        {
            return new SiteContainerData(
                id,
                name,
                resourceType,
                systemData,
                image is null && targetPort is null && isMain is null && startUpCommand is null && authType is null && userName is null && passwordSecret is null && userManagedIdentityClientId is null && createdOn is null && lastModifiedOn is null && volumeMounts is null && inheritAppSettingsAndConnectionStrings is null && environmentVariables is null ? default : new SiteContainerProperties(
                    image,
                    targetPort,
                    isMain.GetValueOrDefault(),
                    startUpCommand,
                    authType,
                    userName,
                    passwordSecret,
                    userManagedIdentityClientId,
                    createdOn,
                    lastModifiedOn,
                    (volumeMounts ?? new ChangeTrackingList<SiteContainerVolumeMount>()).ToList(),
                    inheritAppSettingsAndConnectionStrings,
                    (environmentVariables ?? new ChangeTrackingList<WebAppEnvironmentVariable>()).ToList(),
                    default),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.CustomDnsSuffixConfigurationData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="provisioningDetails"> Provisioning details. </param>
        /// <param name="dnsSuffix"> The default custom domain suffix to use for all sites deployed on the ASE. </param>
        /// <param name="certificateUri"> The URL referencing the Azure Key Vault certificate secret that should be used as the default SSL/TLS certificate for sites with the custom domain suffix. </param>
        /// <param name="keyVaultReferenceIdentity"> The user-assigned identity to use to fetch the latest metadata and security information. </param>
        /// <returns> A new <see cref="AppService.CustomDnsSuffixConfigurationData"/> instance for mocking. </returns>
        public static CustomDnsSuffixConfigurationData CustomDnsSuffixConfigurationData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, CustomDnsSuffixProvisioningState? provisioningState = default, string provisioningDetails = default, string dnsSuffix = default, Uri certificateUri = default, string keyVaultReferenceIdentity = default)
        {
            return new CustomDnsSuffixConfigurationData(
                id,
                name,
                resourceType,
                systemData,
                provisioningState is null && provisioningDetails is null && dnsSuffix is null && certificateUri is null && keyVaultReferenceIdentity is null ? default : new CustomDnsSuffixConfigurationProperties(
                    provisioningState,
                    provisioningDetails,
                    dnsSuffix,
                    certificateUri,
                    keyVaultReferenceIdentity,
                    default),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.AppServiceEnvironmentData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="provisioningState"> Provisioning state of the App Service Environment. </param>
        /// <param name="status"> Current status of the App Service Environment. </param>
        /// <param name="virtualNetwork"> Description of the Virtual Network. </param>
        /// <param name="internalLoadBalancingMode"> Specifies which endpoints to serve internally in the Virtual Network for the App Service Environment. </param>
        /// <param name="multiSize"> Front-end VM size, e.g. "Medium", "Large". </param>
        /// <param name="multiRoleCount"> Number of front-end instances. </param>
        /// <param name="ipSslAddressCount"> Number of IP SSL addresses reserved for the App Service Environment. </param>
        /// <param name="dnsSuffix"> DNS suffix of the App Service Environment. </param>
        /// <param name="maximumNumberOfMachines"> Maximum number of VMs in the App Service Environment. </param>
        /// <param name="frontEndScaleFactor"> Scale factor for front-ends. </param>
        /// <param name="isSuspended"> &lt;code&gt;true&lt;/code&gt; if the App Service Environment is suspended; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="clusterSettings"> Custom settings for changing the behavior of the App Service Environment. </param>
        /// <param name="userWhitelistedIPRanges"> User added ip ranges to whitelist on ASE db. </param>
        /// <param name="hasLinuxWorkers"> Flag that displays whether an ASE has linux workers or not. </param>
        /// <param name="upgradePreference"> Upgrade Preference. </param>
        /// <param name="dedicatedHostCount"> Dedicated Host Count. </param>
        /// <param name="isZoneRedundant"> Whether or not this App Service Environment is zone-redundant. </param>
        /// <param name="customDnsSuffixConfiguration"> Full view of the custom domain suffix configuration for ASEv3. </param>
        /// <param name="networkingConfiguration"> Full view of networking configuration for an ASE. </param>
        /// <param name="upgradeAvailability"> Whether an upgrade is available for this App Service Environment. </param>
        /// <returns> A new <see cref="AppService.AppServiceEnvironmentData"/> instance for mocking. </returns>
        public static AppServiceEnvironmentData AppServiceEnvironmentData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string kind = default, ProvisioningState? provisioningState = default, HostingEnvironmentStatus? status = default, AppServiceVirtualNetworkProfile virtualNetwork = default, LoadBalancingMode? internalLoadBalancingMode = default, string multiSize = default, int? multiRoleCount = default, int? ipSslAddressCount = default, string dnsSuffix = default, int? maximumNumberOfMachines = default, int? frontEndScaleFactor = default, bool? isSuspended = default, IEnumerable<AppServiceNameValuePair> clusterSettings = default, IEnumerable<string> userWhitelistedIPRanges = default, bool? hasLinuxWorkers = default, AppServiceEnvironmentUpgradePreference? upgradePreference = default, int? dedicatedHostCount = default, bool? isZoneRedundant = default, CustomDnsSuffixConfigurationData customDnsSuffixConfiguration = default, AseV3NetworkingConfigurationData networkingConfiguration = default, AppServiceEnvironmentUpgradeAvailability? upgradeAvailability = default)
        {
            return new AppServiceEnvironmentData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                provisioningState is null && status is null && virtualNetwork is null && internalLoadBalancingMode is null && multiSize is null && multiRoleCount is null && ipSslAddressCount is null && dnsSuffix is null && maximumNumberOfMachines is null && frontEndScaleFactor is null && isSuspended is null && clusterSettings is null && userWhitelistedIPRanges is null && hasLinuxWorkers is null && upgradePreference is null && dedicatedHostCount is null && isZoneRedundant is null && customDnsSuffixConfiguration is null && networkingConfiguration is null && upgradeAvailability is null ? default : new AppServiceEnvironmentProperties(
                    provisioningState,
                    status,
                    virtualNetwork,
                    internalLoadBalancingMode,
                    multiSize,
                    multiRoleCount,
                    ipSslAddressCount,
                    dnsSuffix,
                    maximumNumberOfMachines,
                    frontEndScaleFactor,
                    isSuspended,
                    (clusterSettings ?? new ChangeTrackingList<AppServiceNameValuePair>()).ToList(),
                    (userWhitelistedIPRanges ?? new ChangeTrackingList<string>()).ToList(),
                    hasLinuxWorkers,
                    upgradePreference,
                    dedicatedHostCount,
                    isZoneRedundant,
                    customDnsSuffixConfiguration,
                    networkingConfiguration,
                    upgradeAvailability,
                    default),
                kind,
                default);
        }

        // Custom byte[] PfxBlob/CerBlob and Password properties on AppCertificateData and
        // AppCertificatePatch cause the generator to demote their factory methods to
        // [EditorBrowsable(Never)] all-required shims that drop pfxBlob, expireOn, and cerBlob.
        // Restore the GA 1.5.0 defaulted overloads and forward all parameters faithfully.

        /// <summary> Initializes a new instance of <see cref="AppService.AppCertificateData"/> using the GA kind-last parameter optionality. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="password"> Certificate password. </param>
        /// <param name="friendlyName"> Friendly name of the certificate. </param>
        /// <param name="subjectName"> Subject name of the certificate. </param>
        /// <param name="hostNames"> Host names the certificate applies to. </param>
        /// <param name="pfxBlob"> Pfx blob. </param>
        /// <param name="siteName"> App name. </param>
        /// <param name="selfLink"> Self link. </param>
        /// <param name="issuer"> Certificate issuer. </param>
        /// <param name="issueOn"> Certificate issue Date. </param>
        /// <param name="expireOn"> Certificate expiration date. </param>
        /// <param name="thumbprintString"> Certificate thumbprint. </param>
        /// <param name="isValid"> Is the certificate valid?. </param>
        /// <param name="cerBlob"> Raw bytes of .cer file. </param>
        /// <param name="publicKeyHash"> Public key hash. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the certificate. </param>
        /// <param name="keyVaultId"> Azure Key Vault Csm resource Id. </param>
        /// <param name="keyVaultSecretName"> Azure Key Vault secret name. </param>
        /// <param name="keyVaultSecretStatus"> Status of the Key Vault secret. </param>
        /// <param name="serverFarmId"> Resource ID of the associated App Service plan. </param>
        /// <param name="canonicalName"> CNAME of the certificate to be issued via free certificate. </param>
        /// <param name="domainValidationMethod"> Method of domain validation for free cert. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="AppService.AppCertificateData"/> instance for mocking. </returns>
        public static AppCertificateData AppCertificateData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, string password, string friendlyName, string subjectName, IEnumerable<string> hostNames = default, byte[] pfxBlob = default, string siteName = default, string selfLink = default, string issuer = default, DateTimeOffset? issueOn = default, DateTimeOffset? expireOn = default, string thumbprintString = default, bool? isValid = default, byte[] cerBlob = default, string publicKeyHash = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, ResourceIdentifier keyVaultId = default, string keyVaultSecretName = default, KeyVaultSecretStatus? keyVaultSecretStatus = default, ResourceIdentifier serverFarmId = default, string canonicalName = default, string domainValidationMethod = default, string kind = default)
            => AppCertificateData(id, name, resourceType, systemData, tags, location, kind, password, friendlyName, subjectName, hostNames, pfxBlob, siteName, selfLink, issuer, issueOn, expireOn, thumbprintString, isValid, cerBlob, publicKeyHash, hostingEnvironmentProfile, keyVaultId, keyVaultSecretName, keyVaultSecretStatus, serverFarmId, canonicalName, domainValidationMethod);

        /// <summary> Initializes a new instance of <see cref="AppService.AppCertificateData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="password"> Certificate password. </param>
        /// <param name="friendlyName"> Friendly name of the certificate. </param>
        /// <param name="subjectName"> Subject name of the certificate. </param>
        /// <param name="hostNames"> Host names the certificate applies to. </param>
        /// <param name="pfxBlob"> Pfx blob. </param>
        /// <param name="siteName"> App name. </param>
        /// <param name="selfLink"> Self link. </param>
        /// <param name="issuer"> Certificate issuer. </param>
        /// <param name="issueOn"> Certificate issue Date. </param>
        /// <param name="expireOn"> Certificate expiration date. </param>
        /// <param name="thumbprintString"> Certificate thumbprint. </param>
        /// <param name="isValid"> Is the certificate valid?. </param>
        /// <param name="cerBlob"> Raw bytes of .cer file. </param>
        /// <param name="publicKeyHash"> Public key hash. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the certificate. </param>
        /// <param name="keyVaultId"> Azure Key Vault Csm resource Id. </param>
        /// <param name="keyVaultSecretName"> Azure Key Vault secret name. </param>
        /// <param name="keyVaultSecretStatus"> Status of the Key Vault secret. </param>
        /// <param name="serverFarmId"> Resource ID of the associated App Service plan. </param>
        /// <param name="canonicalName"> CNAME of the certificate to be issued via free certificate. </param>
        /// <param name="domainValidationMethod"> Method of domain validation for free cert. </param>
        /// <returns> A new <see cref="AppService.AppCertificateData"/> instance for mocking. </returns>
        public static AppCertificateData AppCertificateData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string kind = default, string password = default, string friendlyName = default, string subjectName = default, IEnumerable<string> hostNames = default, byte[] pfxBlob = default, string siteName = default, string selfLink = default, string issuer = default, DateTimeOffset? issueOn = default, DateTimeOffset? expireOn = default, string thumbprintString = default, bool? isValid = default, byte[] cerBlob = default, string publicKeyHash = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, ResourceIdentifier keyVaultId = default, string keyVaultSecretName = default, KeyVaultSecretStatus? keyVaultSecretStatus = default, ResourceIdentifier serverFarmId = default, string canonicalName = default, string domainValidationMethod = default)
        {
            return new AppCertificateData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                password is null && friendlyName is null && subjectName is null && hostNames is null && pfxBlob is null && siteName is null && selfLink is null && issuer is null && issueOn is null && expireOn is null && thumbprintString is null && isValid is null && cerBlob is null && publicKeyHash is null && hostingEnvironmentProfile is null && keyVaultId is null && keyVaultSecretName is null && keyVaultSecretStatus is null && serverFarmId is null && canonicalName is null && domainValidationMethod is null ? default : new CertificateProperties(
                    password,
                    friendlyName,
                    subjectName,
                    (hostNames ?? new ChangeTrackingList<string>()).ToList(),
                    pfxBlob is null ? null : BinaryData.FromBytes(pfxBlob),
                    siteName,
                    selfLink,
                    issuer,
                    issueOn,
                    expireOn,
                    thumbprintString,
                    isValid,
                    cerBlob is null ? null : BinaryData.FromBytes(cerBlob),
                    publicKeyHash,
                    hostingEnvironmentProfile,
                    keyVaultId,
                    keyVaultSecretName,
                    keyVaultSecretStatus,
                    serverFarmId,
                    canonicalName,
                    domainValidationMethod,
                    default),
                kind,
                default)
            {
                Password = password
            };
        }

        /// <summary> Initializes a new instance of <see cref="Models.AppCertificatePatch"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="password"> Certificate password. </param>
        /// <param name="friendlyName"> Friendly name of the certificate. </param>
        /// <param name="subjectName"> Subject name of the certificate. </param>
        /// <param name="hostNames"> Host names the certificate applies to. </param>
        /// <param name="pfxBlob"> Pfx blob. </param>
        /// <param name="siteName"> App name. </param>
        /// <param name="selfLink"> Self link. </param>
        /// <param name="issuer"> Certificate issuer. </param>
        /// <param name="issueOn"> Certificate issue Date. </param>
        /// <param name="expireOn"> Certificate expiration date. </param>
        /// <param name="thumbprintString"> Certificate thumbprint. </param>
        /// <param name="isValid"> Is the certificate valid?. </param>
        /// <param name="cerBlob"> Raw bytes of .cer file. </param>
        /// <param name="publicKeyHash"> Public key hash. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the certificate. </param>
        /// <param name="keyVaultId"> Key Vault Csm resource Id. </param>
        /// <param name="keyVaultSecretName"> Key Vault secret name. </param>
        /// <param name="keyVaultSecretStatus"> Status of the Key Vault secret. </param>
        /// <param name="serverFarmId"> Resource ID of the associated App Service plan. </param>
        /// <param name="canonicalName"> CNAME of the certificate to be issued via free certificate. </param>
        /// <param name="domainValidationMethod"> Method of domain validation for free cert. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="Models.AppCertificatePatch"/> instance for mocking. </returns>
        public static AppCertificatePatch AppCertificatePatch(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string password = default, string friendlyName = default, string subjectName = default, IEnumerable<string> hostNames = default, byte[] pfxBlob = default, string siteName = default, string selfLink = default, string issuer = default, DateTimeOffset? issueOn = default, DateTimeOffset? expireOn = default, string thumbprintString = default, bool? isValid = default, byte[] cerBlob = default, string publicKeyHash = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, ResourceIdentifier keyVaultId = default, string keyVaultSecretName = default, KeyVaultSecretStatus? keyVaultSecretStatus = default, ResourceIdentifier serverFarmId = default, string canonicalName = default, string domainValidationMethod = default, string kind = default)
        {
            return new AppCertificatePatch(
                id,
                name,
                resourceType,
                systemData,
                password is null && friendlyName is null && subjectName is null && hostNames is null && pfxBlob is null && siteName is null && selfLink is null && issuer is null && issueOn is null && expireOn is null && thumbprintString is null && isValid is null && cerBlob is null && publicKeyHash is null && hostingEnvironmentProfile is null && keyVaultId is null && keyVaultSecretName is null && keyVaultSecretStatus is null && serverFarmId is null && canonicalName is null && domainValidationMethod is null ? default : new CertificatePatchResourceProperties(
                    password,
                    friendlyName,
                    subjectName,
                    (hostNames ?? new ChangeTrackingList<string>()).ToList(),
                    pfxBlob is null ? null : BinaryData.FromBytes(pfxBlob),
                    siteName,
                    selfLink,
                    issuer,
                    issueOn,
                    expireOn,
                    thumbprintString,
                    isValid,
                    cerBlob is null ? null : BinaryData.FromBytes(cerBlob),
                    publicKeyHash,
                    hostingEnvironmentProfile,
                    keyVaultId,
                    keyVaultSecretName,
                    keyVaultSecretStatus,
                    serverFarmId,
                    canonicalName,
                    domainValidationMethod,
                    default),
                kind,
                default)
            {
                Password = password
            };
        }

        // PublicCertificateData exposes a custom byte[] Blob property, so the generated visible
        // BinaryData overload did not exist in GA 1.5.0 and the generated byte[] shims dropped blob
        // and removed defaults. Restore the visible all-optional GA 1.5.0 byte[] kind-last overload
        // and keep the legacy kind-first binary-compat shim without defaults to avoid CS0121 ambiguity.

        /// <summary> Initializes a new instance of <see cref="AppService.PublicCertificateData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="blob"> Public Certificate byte array. </param>
        /// <param name="publicCertificateLocation"> Public Certificate Location. </param>
        /// <param name="thumbprintString"> Certificate Thumbprint. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="AppService.PublicCertificateData"/> instance for mocking. </returns>
        public static PublicCertificateData PublicCertificateData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, byte[] blob = default, PublicCertificateLocation? publicCertificateLocation = default, string thumbprintString = default, string kind = default)
        {
            return new PublicCertificateData(
                id,
                name,
                resourceType,
                systemData,
                blob is null && publicCertificateLocation is null && thumbprintString is null ? default : new PublicCertificateProperties(
                    blob is null ? null : BinaryData.FromBytes(blob),
                    publicCertificateLocation,
                    thumbprintString,
                    default),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.PublicCertificateData"/> using the legacy kind-first parameter order. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="blob"> Public Certificate byte array. </param>
        /// <param name="publicCertificateLocation"> Public Certificate Location. </param>
        /// <param name="thumbprintString"> Certificate Thumbprint. </param>
        /// <returns> A new <see cref="AppService.PublicCertificateData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static PublicCertificateData PublicCertificateData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, byte[] blob, PublicCertificateLocation? publicCertificateLocation, string thumbprintString)
            => PublicCertificateData(id, name, resourceType, systemData, blob, publicCertificateLocation, thumbprintString, kind);

        // ResourceMetricDefinition is a customized model whose Unit, PrimaryAggregationType,
        // MetricAvailabilities, and ResourceUri properties are defined in custom code. The generator
        // emitted a non-GA 6-parameter overload and an all-required 10-parameter shim that dropped
        // those 4 properties. Restore the single GA 1.5.0 all-optional 10-parameter overload.

        /// <summary> Initializes a new instance of <see cref="Models.ResourceMetricDefinition"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="unit"> Unit of the metric. </param>
        /// <param name="primaryAggregationType"> Primary aggregation type. </param>
        /// <param name="metricAvailabilities"> List of time grains supported for the metric together with retention period. </param>
        /// <param name="resourceUri"> Resource URI. </param>
        /// <param name="properties"> Resource metric definition properties. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="Models.ResourceMetricDefinition"/> instance for mocking. </returns>
        public static ResourceMetricDefinition ResourceMetricDefinition(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string unit = default, string primaryAggregationType = default, IEnumerable<ResourceMetricAvailability> metricAvailabilities = default, Uri resourceUri = default, IReadOnlyDictionary<string, string> properties = default, string kind = default)
        {
            return new ResourceMetricDefinition(
                id,
                name,
                resourceType,
                systemData,
                unit,
                primaryAggregationType,
                (metricAvailabilities ?? new ChangeTrackingList<ResourceMetricAvailability>()).ToList(),
                resourceUri,
                properties ?? new ChangeTrackingDictionary<string, string>(),
                kind,
                serializedAdditionalRawData: null);
        }

        // SiteConfigData and SiteConfigProperties expose both ApiDefinitionUriStringValue and the
        // GA 1.5.0 ApiDefinitionUri property. The generator emitted a reordered non-GA SiteConfigData
        // overload with apiDefinitionUriStringValue and demoted all GA Uri-based overloads on both
        // types to [EditorBrowsable(Never)] all-required shims that dropped apiDefinitionUri.
        // Restore the GA 1.5.0 defaulted overloads and forward apiDefinitionUri on both 78/77 and 73/72 pairs.

        /// <summary> Initializes a new instance of <see cref="AppService.SiteConfigData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="numberOfWorkers"> Number of workers. </param>
        /// <param name="defaultDocuments"> Default documents. </param>
        /// <param name="netFrameworkVersion"> .NET Framework version. </param>
        /// <param name="phpVersion"> Version of PHP. </param>
        /// <param name="pythonVersion"> Version of Python. </param>
        /// <param name="nodeVersion"> Version of Node.js. </param>
        /// <param name="powerShellVersion"> Version of PowerShell. </param>
        /// <param name="linuxFxVersion"> Linux App Framework and version. </param>
        /// <param name="windowsFxVersion"> Xenon App Framework and version. </param>
        /// <param name="isRequestTracingEnabled"> &lt;code&gt;true&lt;/code&gt; if request tracing is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="requestTracingExpirationOn"> Request tracing expiration time. </param>
        /// <param name="isRemoteDebuggingEnabled"> &lt;code&gt;true&lt;/code&gt; if remote debugging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="remoteDebuggingVersion"> Remote debugging version. </param>
        /// <param name="isHttpLoggingEnabled"> &lt;code&gt;true&lt;/code&gt; if HTTP logging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="useManagedIdentityCreds"> Flag to use Managed Identity Creds for ACR pull. </param>
        /// <param name="acrUserManagedIdentityId"> If using user managed identity, the user managed identity ClientId. </param>
        /// <param name="logsDirectorySizeLimit"> HTTP logs directory size limit. </param>
        /// <param name="isDetailedErrorLoggingEnabled"> &lt;code&gt;true&lt;/code&gt; if detailed error logging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="publishingUsername"> Publishing user name. </param>
        /// <param name="appSettings"> Application settings. </param>
        /// <param name="metadata"> Application metadata. </param>
        /// <param name="connectionStrings"> Connection strings. </param>
        /// <param name="machineKey"> Site MachineKey. </param>
        /// <param name="handlerMappings"> Handler mappings. </param>
        /// <param name="documentRoot"> Document root. </param>
        /// <param name="scmType"> SCM type. </param>
        /// <param name="use32BitWorkerProcess"> &lt;code&gt;true&lt;/code&gt; to use 32-bit worker process; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isWebSocketsEnabled"> &lt;code&gt;true&lt;/code&gt; if WebSocket is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isAlwaysOn"> &lt;code&gt;true&lt;/code&gt; if Always On is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="javaVersion"> Java version. </param>
        /// <param name="javaContainer"> Java container. </param>
        /// <param name="javaContainerVersion"> Java container version. </param>
        /// <param name="appCommandLine"> App command line to launch. </param>
        /// <param name="managedPipelineMode"> Managed pipeline mode. </param>
        /// <param name="virtualApplications"> Virtual applications. </param>
        /// <param name="loadBalancing"> Site load balancing. </param>
        /// <param name="experimentsRampUpRules"> List of ramp-up rules. </param>
        /// <param name="limits"> Site limits. </param>
        /// <param name="isAutoHealEnabled"> &lt;code&gt;true&lt;/code&gt; if Auto Heal is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="autoHealRules"> Auto Heal rules. </param>
        /// <param name="tracingOptions"> Tracing options. </param>
        /// <param name="vnetName"> Virtual Network name. </param>
        /// <param name="isVnetRouteAllEnabled"> Virtual Network Route All enabled. </param>
        /// <param name="vnetPrivatePortsCount"> The number of private ports assigned to this app. </param>
        /// <param name="cors"> Cross-Origin Resource Sharing (CORS) settings. </param>
        /// <param name="push"> Push endpoint settings. </param>
        /// <param name="apiDefinitionUri"> The URL of the API definition. </param>
        /// <param name="apiManagementConfigId"> APIM-Api Identifier. </param>
        /// <param name="autoSwapSlotName"> Auto-swap slot name. </param>
        /// <param name="isLocalMySqlEnabled"> &lt;code&gt;true&lt;/code&gt; to enable local MySQL; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="managedServiceIdentityId"> Managed Service Identity Id. </param>
        /// <param name="xManagedServiceIdentityId"> Explicit Managed Service Identity Id. </param>
        /// <param name="keyVaultReferenceIdentity"> Identity to use for Key Vault Reference authentication. </param>
        /// <param name="ipSecurityRestrictions"> IP security restrictions for main. </param>
        /// <param name="ipSecurityRestrictionsDefaultAction"> Default action for main access restriction if no rules are matched. </param>
        /// <param name="scmIPSecurityRestrictions"> IP security restrictions for scm. </param>
        /// <param name="scmIPSecurityRestrictionsDefaultAction"> Default action for scm access restriction if no rules are matched. </param>
        /// <param name="allowIPSecurityRestrictionsForScmToUseMain"> IP security restrictions for scm to use main. </param>
        /// <param name="isHttp20Enabled"> Http20Enabled: configures a web site to allow clients to connect over http2.0. </param>
        /// <param name="http20ProxyFlag"> Configures a web site to allow clients to connect over http2.0. </param>
        /// <param name="minTlsVersion"> MinTlsVersion: configures the minimum version of TLS required for SSL requests. </param>
        /// <param name="minTlsCipherSuite"> The minimum strength TLS cipher suite allowed for an application. </param>
        /// <param name="scmMinTlsVersion"> ScmMinTlsVersion: configures the minimum version of TLS required for SSL requests for SCM site. </param>
        /// <param name="ftpsState"> State of FTP / FTPS service. </param>
        /// <param name="preWarmedInstanceCount"> Number of preWarmed instances. </param>
        /// <param name="functionAppScaleLimit"> Maximum number of workers that a site can scale out to. </param>
        /// <param name="elasticWebAppScaleLimit"> Maximum number of workers that a site can scale out to. </param>
        /// <param name="healthCheckPath"> Health check path. </param>
        /// <param name="isFunctionsRuntimeScaleMonitoringEnabled"> Gets or sets a value indicating whether functions runtime scale monitoring is enabled for the site. </param>
        /// <param name="websiteTimeZone"> Sets the time zone a site lives in. </param>
        /// <param name="minimumElasticInstanceCount"> Number of minimum instances. </param>
        /// <param name="azureStorageAccounts"> List of Azure Storage Accounts. </param>
        /// <param name="publicNetworkAccess"> Property to allow or block all public traffic. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="AppService.SiteConfigData"/> instance for mocking. </returns>
        public static SiteConfigData SiteConfigData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, int? numberOfWorkers = default, IEnumerable<string> defaultDocuments = default, string netFrameworkVersion = default, string phpVersion = default, string pythonVersion = default, string nodeVersion = default, string powerShellVersion = default, string linuxFxVersion = default, string windowsFxVersion = default, bool? isRequestTracingEnabled = default, DateTimeOffset? requestTracingExpirationOn = default, bool? isRemoteDebuggingEnabled = default, string remoteDebuggingVersion = default, bool? isHttpLoggingEnabled = default, bool? useManagedIdentityCreds = default, string acrUserManagedIdentityId = default, int? logsDirectorySizeLimit = default, bool? isDetailedErrorLoggingEnabled = default, string publishingUsername = default, IEnumerable<AppServiceNameValuePair> appSettings = default, IEnumerable<AppServiceNameValuePair> metadata = default, IEnumerable<ConnStringInfo> connectionStrings = default, SiteMachineKey machineKey = default, IEnumerable<HttpRequestHandlerMapping> handlerMappings = default, string documentRoot = default, ScmType? scmType = default, bool? use32BitWorkerProcess = default, bool? isWebSocketsEnabled = default, bool? isAlwaysOn = default, string javaVersion = default, string javaContainer = default, string javaContainerVersion = default, string appCommandLine = default, ManagedPipelineMode? managedPipelineMode = default, IEnumerable<VirtualApplication> virtualApplications = default, SiteLoadBalancing? loadBalancing = default, IEnumerable<RampUpRule> experimentsRampUpRules = default, SiteLimits limits = default, bool? isAutoHealEnabled = default, AutoHealRules autoHealRules = default, string tracingOptions = default, string vnetName = default, bool? isVnetRouteAllEnabled = default, int? vnetPrivatePortsCount = default, AppServiceCorsSettings cors = default, WebAppPushSettings push = default, Uri apiDefinitionUri = default, string apiManagementConfigId = default, string autoSwapSlotName = default, bool? isLocalMySqlEnabled = default, int? managedServiceIdentityId = default, int? xManagedServiceIdentityId = default, string keyVaultReferenceIdentity = default, IEnumerable<AppServiceIPSecurityRestriction> ipSecurityRestrictions = default, SiteDefaultAction? ipSecurityRestrictionsDefaultAction = default, IEnumerable<AppServiceIPSecurityRestriction> scmIPSecurityRestrictions = default, SiteDefaultAction? scmIPSecurityRestrictionsDefaultAction = default, bool? allowIPSecurityRestrictionsForScmToUseMain = default, bool? isHttp20Enabled = default, int? http20ProxyFlag = default, AppServiceSupportedTlsVersion? minTlsVersion = default, AppServiceTlsCipherSuite? minTlsCipherSuite = default, AppServiceSupportedTlsVersion? scmMinTlsVersion = default, AppServiceFtpsState? ftpsState = default, int? preWarmedInstanceCount = default, int? functionAppScaleLimit = default, int? elasticWebAppScaleLimit = default, string healthCheckPath = default, bool? isFunctionsRuntimeScaleMonitoringEnabled = default, string websiteTimeZone = default, int? minimumElasticInstanceCount = default, IDictionary<string, AppServiceStorageAccessInfo> azureStorageAccounts = default, string publicNetworkAccess = default, string kind = default)
        {
            return new SiteConfigData(
                id,
                name,
                resourceType,
                systemData,
                numberOfWorkers is null && defaultDocuments is null && netFrameworkVersion is null && phpVersion is null && pythonVersion is null && nodeVersion is null && powerShellVersion is null && linuxFxVersion is null && windowsFxVersion is null && isRequestTracingEnabled is null && requestTracingExpirationOn is null && isRemoteDebuggingEnabled is null && remoteDebuggingVersion is null && isHttpLoggingEnabled is null && useManagedIdentityCreds is null && acrUserManagedIdentityId is null && logsDirectorySizeLimit is null && isDetailedErrorLoggingEnabled is null && publishingUsername is null && appSettings is null && metadata is null && connectionStrings is null && machineKey is null && handlerMappings is null && documentRoot is null && scmType is null && use32BitWorkerProcess is null && isWebSocketsEnabled is null && isAlwaysOn is null && javaVersion is null && javaContainer is null && javaContainerVersion is null && appCommandLine is null && managedPipelineMode is null && virtualApplications is null && loadBalancing is null && experimentsRampUpRules is null && limits is null && isAutoHealEnabled is null && autoHealRules is null && tracingOptions is null && vnetName is null && isVnetRouteAllEnabled is null && vnetPrivatePortsCount is null && cors is null && push is null && apiDefinitionUri is null && apiManagementConfigId is null && autoSwapSlotName is null && isLocalMySqlEnabled is null && managedServiceIdentityId is null && xManagedServiceIdentityId is null && keyVaultReferenceIdentity is null && ipSecurityRestrictions is null && ipSecurityRestrictionsDefaultAction is null && scmIPSecurityRestrictions is null && scmIPSecurityRestrictionsDefaultAction is null && allowIPSecurityRestrictionsForScmToUseMain is null && isHttp20Enabled is null && http20ProxyFlag is null && minTlsVersion is null && minTlsCipherSuite is null && scmMinTlsVersion is null && ftpsState is null && preWarmedInstanceCount is null && functionAppScaleLimit is null && elasticWebAppScaleLimit is null && healthCheckPath is null && isFunctionsRuntimeScaleMonitoringEnabled is null && websiteTimeZone is null && minimumElasticInstanceCount is null && azureStorageAccounts is null && publicNetworkAccess is null ? default : SiteConfigProperties(
                    numberOfWorkers,
                    defaultDocuments,
                    netFrameworkVersion,
                    phpVersion,
                    pythonVersion,
                    nodeVersion,
                    powerShellVersion,
                    linuxFxVersion,
                    windowsFxVersion,
                    isRequestTracingEnabled,
                    requestTracingExpirationOn,
                    isRemoteDebuggingEnabled,
                    remoteDebuggingVersion,
                    isHttpLoggingEnabled,
                    useManagedIdentityCreds,
                    acrUserManagedIdentityId,
                    logsDirectorySizeLimit,
                    isDetailedErrorLoggingEnabled,
                    publishingUsername,
                    appSettings,
                    metadata,
                    connectionStrings,
                    machineKey,
                    handlerMappings,
                    documentRoot,
                    scmType,
                    use32BitWorkerProcess,
                    isWebSocketsEnabled,
                    isAlwaysOn,
                    javaVersion,
                    javaContainer,
                    javaContainerVersion,
                    appCommandLine,
                    managedPipelineMode,
                    virtualApplications,
                    loadBalancing,
                    experimentsRampUpRules,
                    limits,
                    isAutoHealEnabled,
                    autoHealRules,
                    tracingOptions,
                    vnetName,
                    isVnetRouteAllEnabled,
                    vnetPrivatePortsCount,
                    cors,
                    push,
                    apiDefinitionUri,
                    apiManagementConfigId,
                    autoSwapSlotName,
                    isLocalMySqlEnabled,
                    managedServiceIdentityId,
                    xManagedServiceIdentityId,
                    keyVaultReferenceIdentity,
                    ipSecurityRestrictions,
                    ipSecurityRestrictionsDefaultAction,
                    scmIPSecurityRestrictions,
                    scmIPSecurityRestrictionsDefaultAction,
                    allowIPSecurityRestrictionsForScmToUseMain,
                    isHttp20Enabled,
                    http20ProxyFlag,
                    minTlsVersion,
                    minTlsCipherSuite,
                    scmMinTlsVersion,
                    ftpsState,
                    preWarmedInstanceCount,
                    functionAppScaleLimit,
                    elasticWebAppScaleLimit,
                    healthCheckPath,
                    isFunctionsRuntimeScaleMonitoringEnabled,
                    websiteTimeZone,
                    minimumElasticInstanceCount,
                    azureStorageAccounts,
                    publicNetworkAccess),
                kind,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="AppService.SiteConfigData"/> without <c>http20ProxyFlag</c> for backward compatibility. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="numberOfWorkers"> Number of workers. </param>
        /// <param name="defaultDocuments"> Default documents. </param>
        /// <param name="netFrameworkVersion"> .NET Framework version. </param>
        /// <param name="phpVersion"> Version of PHP. </param>
        /// <param name="pythonVersion"> Version of Python. </param>
        /// <param name="nodeVersion"> Version of Node.js. </param>
        /// <param name="powerShellVersion"> Version of PowerShell. </param>
        /// <param name="linuxFxVersion"> Linux App Framework and version. </param>
        /// <param name="windowsFxVersion"> Xenon App Framework and version. </param>
        /// <param name="isRequestTracingEnabled"> &lt;code&gt;true&lt;/code&gt; if request tracing is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="requestTracingExpirationOn"> Request tracing expiration time. </param>
        /// <param name="isRemoteDebuggingEnabled"> &lt;code&gt;true&lt;/code&gt; if remote debugging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="remoteDebuggingVersion"> Remote debugging version. </param>
        /// <param name="isHttpLoggingEnabled"> &lt;code&gt;true&lt;/code&gt; if HTTP logging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="useManagedIdentityCreds"> Flag to use Managed Identity Creds for ACR pull. </param>
        /// <param name="acrUserManagedIdentityId"> If using user managed identity, the user managed identity ClientId. </param>
        /// <param name="logsDirectorySizeLimit"> HTTP logs directory size limit. </param>
        /// <param name="isDetailedErrorLoggingEnabled"> &lt;code&gt;true&lt;/code&gt; if detailed error logging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="publishingUsername"> Publishing user name. </param>
        /// <param name="appSettings"> Application settings. </param>
        /// <param name="metadata"> Application metadata. </param>
        /// <param name="connectionStrings"> Connection strings. </param>
        /// <param name="machineKey"> Site MachineKey. </param>
        /// <param name="handlerMappings"> Handler mappings. </param>
        /// <param name="documentRoot"> Document root. </param>
        /// <param name="scmType"> SCM type. </param>
        /// <param name="use32BitWorkerProcess"> &lt;code&gt;true&lt;/code&gt; to use 32-bit worker process; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isWebSocketsEnabled"> &lt;code&gt;true&lt;/code&gt; if WebSocket is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isAlwaysOn"> &lt;code&gt;true&lt;/code&gt; if Always On is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="javaVersion"> Java version. </param>
        /// <param name="javaContainer"> Java container. </param>
        /// <param name="javaContainerVersion"> Java container version. </param>
        /// <param name="appCommandLine"> App command line to launch. </param>
        /// <param name="managedPipelineMode"> Managed pipeline mode. </param>
        /// <param name="virtualApplications"> Virtual applications. </param>
        /// <param name="loadBalancing"> Site load balancing. </param>
        /// <param name="experimentsRampUpRules"> List of ramp-up rules. </param>
        /// <param name="limits"> Site limits. </param>
        /// <param name="isAutoHealEnabled"> &lt;code&gt;true&lt;/code&gt; if Auto Heal is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="autoHealRules"> Auto Heal rules. </param>
        /// <param name="tracingOptions"> Tracing options. </param>
        /// <param name="vnetName"> Virtual Network name. </param>
        /// <param name="isVnetRouteAllEnabled"> Virtual Network Route All enabled. </param>
        /// <param name="vnetPrivatePortsCount"> The number of private ports assigned to this app. </param>
        /// <param name="cors"> Cross-Origin Resource Sharing (CORS) settings. </param>
        /// <param name="push"> Push endpoint settings. </param>
        /// <param name="apiDefinitionUri"> The URL of the API definition. </param>
        /// <param name="apiManagementConfigId"> APIM-Api Identifier. </param>
        /// <param name="autoSwapSlotName"> Auto-swap slot name. </param>
        /// <param name="isLocalMySqlEnabled"> &lt;code&gt;true&lt;/code&gt; to enable local MySQL; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="managedServiceIdentityId"> Managed Service Identity Id. </param>
        /// <param name="xManagedServiceIdentityId"> Explicit Managed Service Identity Id. </param>
        /// <param name="keyVaultReferenceIdentity"> Identity to use for Key Vault Reference authentication. </param>
        /// <param name="ipSecurityRestrictions"> IP security restrictions for main. </param>
        /// <param name="ipSecurityRestrictionsDefaultAction"> Default action for main access restriction if no rules are matched. </param>
        /// <param name="scmIPSecurityRestrictions"> IP security restrictions for scm. </param>
        /// <param name="scmIPSecurityRestrictionsDefaultAction"> Default action for scm access restriction if no rules are matched. </param>
        /// <param name="allowIPSecurityRestrictionsForScmToUseMain"> IP security restrictions for scm to use main. </param>
        /// <param name="isHttp20Enabled"> Http20Enabled: configures a web site to allow clients to connect over http2.0. </param>
        /// <param name="minTlsVersion"> MinTlsVersion: configures the minimum version of TLS required for SSL requests. </param>
        /// <param name="minTlsCipherSuite"> The minimum strength TLS cipher suite allowed for an application. </param>
        /// <param name="scmMinTlsVersion"> ScmMinTlsVersion: configures the minimum version of TLS required for SSL requests for SCM site. </param>
        /// <param name="ftpsState"> State of FTP / FTPS service. </param>
        /// <param name="preWarmedInstanceCount"> Number of preWarmed instances. </param>
        /// <param name="functionAppScaleLimit"> Maximum number of workers that a site can scale out to. </param>
        /// <param name="elasticWebAppScaleLimit"> Maximum number of workers that a site can scale out to. </param>
        /// <param name="healthCheckPath"> Health check path. </param>
        /// <param name="isFunctionsRuntimeScaleMonitoringEnabled"> Gets or sets a value indicating whether functions runtime scale monitoring is enabled for the site. </param>
        /// <param name="websiteTimeZone"> Sets the time zone a site lives in. </param>
        /// <param name="minimumElasticInstanceCount"> Number of minimum instances. </param>
        /// <param name="azureStorageAccounts"> List of Azure Storage Accounts. </param>
        /// <param name="publicNetworkAccess"> Property to allow or block all public traffic. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="AppService.SiteConfigData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static SiteConfigData SiteConfigData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, int? numberOfWorkers, IEnumerable<string> defaultDocuments, string netFrameworkVersion, string phpVersion, string pythonVersion, string nodeVersion, string powerShellVersion, string linuxFxVersion, string windowsFxVersion, bool? isRequestTracingEnabled, DateTimeOffset? requestTracingExpirationOn, bool? isRemoteDebuggingEnabled, string remoteDebuggingVersion, bool? isHttpLoggingEnabled, bool? useManagedIdentityCreds, string acrUserManagedIdentityId, int? logsDirectorySizeLimit, bool? isDetailedErrorLoggingEnabled, string publishingUsername, IEnumerable<AppServiceNameValuePair> appSettings, IEnumerable<AppServiceNameValuePair> metadata, IEnumerable<ConnStringInfo> connectionStrings, SiteMachineKey machineKey, IEnumerable<HttpRequestHandlerMapping> handlerMappings, string documentRoot, ScmType? scmType, bool? use32BitWorkerProcess, bool? isWebSocketsEnabled, bool? isAlwaysOn, string javaVersion, string javaContainer, string javaContainerVersion, string appCommandLine, ManagedPipelineMode? managedPipelineMode, IEnumerable<VirtualApplication> virtualApplications, SiteLoadBalancing? loadBalancing, IEnumerable<RampUpRule> experimentsRampUpRules, SiteLimits limits, bool? isAutoHealEnabled, AutoHealRules autoHealRules, string tracingOptions, string vnetName, bool? isVnetRouteAllEnabled, int? vnetPrivatePortsCount, AppServiceCorsSettings cors, WebAppPushSettings push, Uri apiDefinitionUri, string apiManagementConfigId, string autoSwapSlotName, bool? isLocalMySqlEnabled, int? managedServiceIdentityId, int? xManagedServiceIdentityId, string keyVaultReferenceIdentity, IEnumerable<AppServiceIPSecurityRestriction> ipSecurityRestrictions, SiteDefaultAction? ipSecurityRestrictionsDefaultAction, IEnumerable<AppServiceIPSecurityRestriction> scmIPSecurityRestrictions, SiteDefaultAction? scmIPSecurityRestrictionsDefaultAction, bool? allowIPSecurityRestrictionsForScmToUseMain, bool? isHttp20Enabled, AppServiceSupportedTlsVersion? minTlsVersion, AppServiceTlsCipherSuite? minTlsCipherSuite, AppServiceSupportedTlsVersion? scmMinTlsVersion, AppServiceFtpsState? ftpsState, int? preWarmedInstanceCount, int? functionAppScaleLimit, int? elasticWebAppScaleLimit, string healthCheckPath, bool? isFunctionsRuntimeScaleMonitoringEnabled, string websiteTimeZone, int? minimumElasticInstanceCount, IDictionary<string, AppServiceStorageAccessInfo> azureStorageAccounts, string publicNetworkAccess, string kind)
            => SiteConfigData(id, name, resourceType, systemData, numberOfWorkers, defaultDocuments, netFrameworkVersion, phpVersion, pythonVersion, nodeVersion, powerShellVersion, linuxFxVersion, windowsFxVersion, isRequestTracingEnabled, requestTracingExpirationOn, isRemoteDebuggingEnabled, remoteDebuggingVersion, isHttpLoggingEnabled, useManagedIdentityCreds, acrUserManagedIdentityId, logsDirectorySizeLimit, isDetailedErrorLoggingEnabled, publishingUsername, appSettings, metadata, connectionStrings, machineKey, handlerMappings, documentRoot, scmType, use32BitWorkerProcess, isWebSocketsEnabled, isAlwaysOn, javaVersion, javaContainer, javaContainerVersion, appCommandLine, managedPipelineMode, virtualApplications, loadBalancing, experimentsRampUpRules, limits, isAutoHealEnabled, autoHealRules, tracingOptions, vnetName, isVnetRouteAllEnabled, vnetPrivatePortsCount, cors, push, apiDefinitionUri, apiManagementConfigId, autoSwapSlotName, isLocalMySqlEnabled, managedServiceIdentityId, xManagedServiceIdentityId, keyVaultReferenceIdentity, ipSecurityRestrictions, ipSecurityRestrictionsDefaultAction, scmIPSecurityRestrictions, scmIPSecurityRestrictionsDefaultAction, allowIPSecurityRestrictionsForScmToUseMain, isHttp20Enabled, http20ProxyFlag: default, minTlsVersion, minTlsCipherSuite, scmMinTlsVersion, ftpsState, preWarmedInstanceCount, functionAppScaleLimit, elasticWebAppScaleLimit, healthCheckPath, isFunctionsRuntimeScaleMonitoringEnabled, websiteTimeZone, minimumElasticInstanceCount, azureStorageAccounts, publicNetworkAccess, kind);

        /// <summary> Initializes a new instance of <see cref="Models.SiteConfigProperties"/>. </summary>
        /// <param name="numberOfWorkers"> Number of workers. </param>
        /// <param name="defaultDocuments"> Default documents. </param>
        /// <param name="netFrameworkVersion"> .NET Framework version. </param>
        /// <param name="phpVersion"> Version of PHP. </param>
        /// <param name="pythonVersion"> Version of Python. </param>
        /// <param name="nodeVersion"> Version of Node.js. </param>
        /// <param name="powerShellVersion"> Version of PowerShell. </param>
        /// <param name="linuxFxVersion"> Linux App Framework and version. </param>
        /// <param name="windowsFxVersion"> Xenon App Framework and version. </param>
        /// <param name="isRequestTracingEnabled"> &lt;code&gt;true&lt;/code&gt; if request tracing is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="requestTracingExpirationOn"> Request tracing expiration time. </param>
        /// <param name="isRemoteDebuggingEnabled"> &lt;code&gt;true&lt;/code&gt; if remote debugging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="remoteDebuggingVersion"> Remote debugging version. </param>
        /// <param name="isHttpLoggingEnabled"> &lt;code&gt;true&lt;/code&gt; if HTTP logging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="useManagedIdentityCreds"> Flag to use Managed Identity Creds for ACR pull. </param>
        /// <param name="acrUserManagedIdentityId"> If using user managed identity, the user managed identity ClientId. </param>
        /// <param name="logsDirectorySizeLimit"> HTTP logs directory size limit. </param>
        /// <param name="isDetailedErrorLoggingEnabled"> &lt;code&gt;true&lt;/code&gt; if detailed error logging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="publishingUsername"> Publishing user name. </param>
        /// <param name="appSettings"> Application settings. </param>
        /// <param name="metadata"> Application metadata. </param>
        /// <param name="connectionStrings"> Connection strings. </param>
        /// <param name="machineKey"> Site MachineKey. </param>
        /// <param name="handlerMappings"> Handler mappings. </param>
        /// <param name="documentRoot"> Document root. </param>
        /// <param name="scmType"> SCM type. </param>
        /// <param name="use32BitWorkerProcess"> &lt;code&gt;true&lt;/code&gt; to use 32-bit worker process; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isWebSocketsEnabled"> &lt;code&gt;true&lt;/code&gt; if WebSocket is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isAlwaysOn"> &lt;code&gt;true&lt;/code&gt; if Always On is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="javaVersion"> Java version. </param>
        /// <param name="javaContainer"> Java container. </param>
        /// <param name="javaContainerVersion"> Java container version. </param>
        /// <param name="appCommandLine"> App command line to launch. </param>
        /// <param name="managedPipelineMode"> Managed pipeline mode. </param>
        /// <param name="virtualApplications"> Virtual applications. </param>
        /// <param name="loadBalancing"> Site load balancing. </param>
        /// <param name="experimentsRampUpRules"> List of ramp-up rules. </param>
        /// <param name="limits"> Site limits. </param>
        /// <param name="isAutoHealEnabled"> &lt;code&gt;true&lt;/code&gt; if Auto Heal is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="autoHealRules"> Auto Heal rules. </param>
        /// <param name="tracingOptions"> Tracing options. </param>
        /// <param name="vnetName"> Virtual Network name. </param>
        /// <param name="isVnetRouteAllEnabled"> Virtual Network Route All enabled. </param>
        /// <param name="vnetPrivatePortsCount"> The number of private ports assigned to this app. </param>
        /// <param name="cors"> Cross-Origin Resource Sharing (CORS) settings. </param>
        /// <param name="push"> Push endpoint settings. </param>
        /// <param name="apiDefinitionUri"> The URL of the API definition. </param>
        /// <param name="apiManagementConfigId"> APIM-Api Identifier. </param>
        /// <param name="autoSwapSlotName"> Auto-swap slot name. </param>
        /// <param name="isLocalMySqlEnabled"> &lt;code&gt;true&lt;/code&gt; to enable local MySQL; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="managedServiceIdentityId"> Managed Service Identity Id. </param>
        /// <param name="xManagedServiceIdentityId"> Explicit Managed Service Identity Id. </param>
        /// <param name="keyVaultReferenceIdentity"> Identity to use for Key Vault Reference authentication. </param>
        /// <param name="ipSecurityRestrictions"> IP security restrictions for main. </param>
        /// <param name="ipSecurityRestrictionsDefaultAction"> Default action for main access restriction if no rules are matched. </param>
        /// <param name="scmIPSecurityRestrictions"> IP security restrictions for scm. </param>
        /// <param name="scmIPSecurityRestrictionsDefaultAction"> Default action for scm access restriction if no rules are matched. </param>
        /// <param name="allowIPSecurityRestrictionsForScmToUseMain"> IP security restrictions for scm to use main. </param>
        /// <param name="isHttp20Enabled"> Http20Enabled: configures a web site to allow clients to connect over http2.0. </param>
        /// <param name="http20ProxyFlag"> Configures a web site to allow clients to connect over http2.0. </param>
        /// <param name="minTlsVersion"> MinTlsVersion: configures the minimum version of TLS required for SSL requests. </param>
        /// <param name="minTlsCipherSuite"> The minimum strength TLS cipher suite allowed for an application. </param>
        /// <param name="scmMinTlsVersion"> ScmMinTlsVersion: configures the minimum version of TLS required for SSL requests for SCM site. </param>
        /// <param name="ftpsState"> State of FTP / FTPS service. </param>
        /// <param name="preWarmedInstanceCount"> Number of preWarmed instances. </param>
        /// <param name="functionAppScaleLimit"> Maximum number of workers that a site can scale out to. </param>
        /// <param name="elasticWebAppScaleLimit"> Maximum number of workers that a site can scale out to. </param>
        /// <param name="healthCheckPath"> Health check path. </param>
        /// <param name="isFunctionsRuntimeScaleMonitoringEnabled"> Gets or sets a value indicating whether functions runtime scale monitoring is enabled for the site. </param>
        /// <param name="websiteTimeZone"> Sets the time zone a site lives in. </param>
        /// <param name="minimumElasticInstanceCount"> Number of minimum instances. </param>
        /// <param name="azureStorageAccounts"> List of Azure Storage Accounts. </param>
        /// <param name="publicNetworkAccess"> Property to allow or block all public traffic. </param>
        /// <returns> A new <see cref="Models.SiteConfigProperties"/> instance for mocking. </returns>
        public static SiteConfigProperties SiteConfigProperties(int? numberOfWorkers = default, IEnumerable<string> defaultDocuments = default, string netFrameworkVersion = default, string phpVersion = default, string pythonVersion = default, string nodeVersion = default, string powerShellVersion = default, string linuxFxVersion = default, string windowsFxVersion = default, bool? isRequestTracingEnabled = default, DateTimeOffset? requestTracingExpirationOn = default, bool? isRemoteDebuggingEnabled = default, string remoteDebuggingVersion = default, bool? isHttpLoggingEnabled = default, bool? useManagedIdentityCreds = default, string acrUserManagedIdentityId = default, int? logsDirectorySizeLimit = default, bool? isDetailedErrorLoggingEnabled = default, string publishingUsername = default, IEnumerable<AppServiceNameValuePair> appSettings = default, IEnumerable<AppServiceNameValuePair> metadata = default, IEnumerable<ConnStringInfo> connectionStrings = default, SiteMachineKey machineKey = default, IEnumerable<HttpRequestHandlerMapping> handlerMappings = default, string documentRoot = default, ScmType? scmType = default, bool? use32BitWorkerProcess = default, bool? isWebSocketsEnabled = default, bool? isAlwaysOn = default, string javaVersion = default, string javaContainer = default, string javaContainerVersion = default, string appCommandLine = default, ManagedPipelineMode? managedPipelineMode = default, IEnumerable<VirtualApplication> virtualApplications = default, SiteLoadBalancing? loadBalancing = default, IEnumerable<RampUpRule> experimentsRampUpRules = default, SiteLimits limits = default, bool? isAutoHealEnabled = default, AutoHealRules autoHealRules = default, string tracingOptions = default, string vnetName = default, bool? isVnetRouteAllEnabled = default, int? vnetPrivatePortsCount = default, AppServiceCorsSettings cors = default, WebAppPushSettings push = default, Uri apiDefinitionUri = default, string apiManagementConfigId = default, string autoSwapSlotName = default, bool? isLocalMySqlEnabled = default, int? managedServiceIdentityId = default, int? xManagedServiceIdentityId = default, string keyVaultReferenceIdentity = default, IEnumerable<AppServiceIPSecurityRestriction> ipSecurityRestrictions = default, SiteDefaultAction? ipSecurityRestrictionsDefaultAction = default, IEnumerable<AppServiceIPSecurityRestriction> scmIPSecurityRestrictions = default, SiteDefaultAction? scmIPSecurityRestrictionsDefaultAction = default, bool? allowIPSecurityRestrictionsForScmToUseMain = default, bool? isHttp20Enabled = default, int? http20ProxyFlag = default, AppServiceSupportedTlsVersion? minTlsVersion = default, AppServiceTlsCipherSuite? minTlsCipherSuite = default, AppServiceSupportedTlsVersion? scmMinTlsVersion = default, AppServiceFtpsState? ftpsState = default, int? preWarmedInstanceCount = default, int? functionAppScaleLimit = default, int? elasticWebAppScaleLimit = default, string healthCheckPath = default, bool? isFunctionsRuntimeScaleMonitoringEnabled = default, string websiteTimeZone = default, int? minimumElasticInstanceCount = default, IDictionary<string, AppServiceStorageAccessInfo> azureStorageAccounts = default, string publicNetworkAccess = default)
        {
            return new SiteConfigProperties(
                numberOfWorkers,
                (defaultDocuments ?? new ChangeTrackingList<string>()).ToList(),
                netFrameworkVersion,
                phpVersion,
                pythonVersion,
                nodeVersion,
                powerShellVersion,
                linuxFxVersion,
                windowsFxVersion,
                isRequestTracingEnabled,
                requestTracingExpirationOn,
                isRemoteDebuggingEnabled,
                remoteDebuggingVersion,
                isHttpLoggingEnabled,
                useManagedIdentityCreds,
                acrUserManagedIdentityId,
                logsDirectorySizeLimit,
                isDetailedErrorLoggingEnabled,
                publishingUsername,
                (appSettings ?? new ChangeTrackingList<AppServiceNameValuePair>()).ToList(),
                (metadata ?? new ChangeTrackingList<AppServiceNameValuePair>()).ToList(),
                (connectionStrings ?? new ChangeTrackingList<ConnStringInfo>()).ToList(),
                machineKey,
                (handlerMappings ?? new ChangeTrackingList<HttpRequestHandlerMapping>()).ToList(),
                documentRoot,
                scmType,
                use32BitWorkerProcess,
                isWebSocketsEnabled,
                isAlwaysOn,
                javaVersion,
                javaContainer,
                javaContainerVersion,
                appCommandLine,
                managedPipelineMode,
                (virtualApplications ?? new ChangeTrackingList<VirtualApplication>()).ToList(),
                loadBalancing,
                experimentsRampUpRules is null ? default : new RoutingRuleExperiments((experimentsRampUpRules ?? new ChangeTrackingList<RampUpRule>()).ToList(), default),
                limits,
                isAutoHealEnabled,
                autoHealRules,
                tracingOptions,
                vnetName,
                isVnetRouteAllEnabled,
                vnetPrivatePortsCount,
                cors,
                push,
                apiDefinitionUri is null ? default : new AppServiceApiDefinitionInfo(apiDefinitionUri.AbsoluteUri, default),
                apiManagementConfigId is null ? default : new ApiManagementConfig(apiManagementConfigId, default),
                autoSwapSlotName,
                isLocalMySqlEnabled,
                managedServiceIdentityId,
                xManagedServiceIdentityId,
                keyVaultReferenceIdentity,
                (ipSecurityRestrictions ?? new ChangeTrackingList<AppServiceIPSecurityRestriction>()).ToList(),
                ipSecurityRestrictionsDefaultAction,
                (scmIPSecurityRestrictions ?? new ChangeTrackingList<AppServiceIPSecurityRestriction>()).ToList(),
                scmIPSecurityRestrictionsDefaultAction,
                allowIPSecurityRestrictionsForScmToUseMain,
                isHttp20Enabled,
                http20ProxyFlag,
                minTlsVersion,
                minTlsCipherSuite,
                scmMinTlsVersion,
                ftpsState,
                preWarmedInstanceCount,
                functionAppScaleLimit,
                elasticWebAppScaleLimit,
                healthCheckPath,
                isFunctionsRuntimeScaleMonitoringEnabled,
                websiteTimeZone,
                minimumElasticInstanceCount,
                azureStorageAccounts ?? new ChangeTrackingDictionary<string, AppServiceStorageAccessInfo>(),
                publicNetworkAccess,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="Models.SiteConfigProperties"/> without <c>http20ProxyFlag</c> for backward compatibility. </summary>
        /// <param name="numberOfWorkers"> Number of workers. </param>
        /// <param name="defaultDocuments"> Default documents. </param>
        /// <param name="netFrameworkVersion"> .NET Framework version. </param>
        /// <param name="phpVersion"> Version of PHP. </param>
        /// <param name="pythonVersion"> Version of Python. </param>
        /// <param name="nodeVersion"> Version of Node.js. </param>
        /// <param name="powerShellVersion"> Version of PowerShell. </param>
        /// <param name="linuxFxVersion"> Linux App Framework and version. </param>
        /// <param name="windowsFxVersion"> Xenon App Framework and version. </param>
        /// <param name="isRequestTracingEnabled"> &lt;code&gt;true&lt;/code&gt; if request tracing is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="requestTracingExpirationOn"> Request tracing expiration time. </param>
        /// <param name="isRemoteDebuggingEnabled"> &lt;code&gt;true&lt;/code&gt; if remote debugging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="remoteDebuggingVersion"> Remote debugging version. </param>
        /// <param name="isHttpLoggingEnabled"> &lt;code&gt;true&lt;/code&gt; if HTTP logging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="useManagedIdentityCreds"> Flag to use Managed Identity Creds for ACR pull. </param>
        /// <param name="acrUserManagedIdentityId"> If using user managed identity, the user managed identity ClientId. </param>
        /// <param name="logsDirectorySizeLimit"> HTTP logs directory size limit. </param>
        /// <param name="isDetailedErrorLoggingEnabled"> &lt;code&gt;true&lt;/code&gt; if detailed error logging is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="publishingUsername"> Publishing user name. </param>
        /// <param name="appSettings"> Application settings. </param>
        /// <param name="metadata"> Application metadata. </param>
        /// <param name="connectionStrings"> Connection strings. </param>
        /// <param name="machineKey"> Site MachineKey. </param>
        /// <param name="handlerMappings"> Handler mappings. </param>
        /// <param name="documentRoot"> Document root. </param>
        /// <param name="scmType"> SCM type. </param>
        /// <param name="use32BitWorkerProcess"> &lt;code&gt;true&lt;/code&gt; to use 32-bit worker process; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isWebSocketsEnabled"> &lt;code&gt;true&lt;/code&gt; if WebSocket is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isAlwaysOn"> &lt;code&gt;true&lt;/code&gt; if Always On is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="javaVersion"> Java version. </param>
        /// <param name="javaContainer"> Java container. </param>
        /// <param name="javaContainerVersion"> Java container version. </param>
        /// <param name="appCommandLine"> App command line to launch. </param>
        /// <param name="managedPipelineMode"> Managed pipeline mode. </param>
        /// <param name="virtualApplications"> Virtual applications. </param>
        /// <param name="loadBalancing"> Site load balancing. </param>
        /// <param name="experimentsRampUpRules"> List of ramp-up rules. </param>
        /// <param name="limits"> Site limits. </param>
        /// <param name="isAutoHealEnabled"> &lt;code&gt;true&lt;/code&gt; if Auto Heal is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="autoHealRules"> Auto Heal rules. </param>
        /// <param name="tracingOptions"> Tracing options. </param>
        /// <param name="vnetName"> Virtual Network name. </param>
        /// <param name="isVnetRouteAllEnabled"> Virtual Network Route All enabled. </param>
        /// <param name="vnetPrivatePortsCount"> The number of private ports assigned to this app. </param>
        /// <param name="cors"> Cross-Origin Resource Sharing (CORS) settings. </param>
        /// <param name="push"> Push endpoint settings. </param>
        /// <param name="apiDefinitionUri"> The URL of the API definition. </param>
        /// <param name="apiManagementConfigId"> APIM-Api Identifier. </param>
        /// <param name="autoSwapSlotName"> Auto-swap slot name. </param>
        /// <param name="isLocalMySqlEnabled"> &lt;code&gt;true&lt;/code&gt; to enable local MySQL; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="managedServiceIdentityId"> Managed Service Identity Id. </param>
        /// <param name="xManagedServiceIdentityId"> Explicit Managed Service Identity Id. </param>
        /// <param name="keyVaultReferenceIdentity"> Identity to use for Key Vault Reference authentication. </param>
        /// <param name="ipSecurityRestrictions"> IP security restrictions for main. </param>
        /// <param name="ipSecurityRestrictionsDefaultAction"> Default action for main access restriction if no rules are matched. </param>
        /// <param name="scmIPSecurityRestrictions"> IP security restrictions for scm. </param>
        /// <param name="scmIPSecurityRestrictionsDefaultAction"> Default action for scm access restriction if no rules are matched. </param>
        /// <param name="allowIPSecurityRestrictionsForScmToUseMain"> IP security restrictions for scm to use main. </param>
        /// <param name="isHttp20Enabled"> Http20Enabled: configures a web site to allow clients to connect over http2.0. </param>
        /// <param name="minTlsVersion"> MinTlsVersion: configures the minimum version of TLS required for SSL requests. </param>
        /// <param name="minTlsCipherSuite"> The minimum strength TLS cipher suite allowed for an application. </param>
        /// <param name="scmMinTlsVersion"> ScmMinTlsVersion: configures the minimum version of TLS required for SSL requests for SCM site. </param>
        /// <param name="ftpsState"> State of FTP / FTPS service. </param>
        /// <param name="preWarmedInstanceCount"> Number of preWarmed instances. </param>
        /// <param name="functionAppScaleLimit"> Maximum number of workers that a site can scale out to. </param>
        /// <param name="elasticWebAppScaleLimit"> Maximum number of workers that a site can scale out to. </param>
        /// <param name="healthCheckPath"> Health check path. </param>
        /// <param name="isFunctionsRuntimeScaleMonitoringEnabled"> Gets or sets a value indicating whether functions runtime scale monitoring is enabled for the site. </param>
        /// <param name="websiteTimeZone"> Sets the time zone a site lives in. </param>
        /// <param name="minimumElasticInstanceCount"> Number of minimum instances. </param>
        /// <param name="azureStorageAccounts"> List of Azure Storage Accounts. </param>
        /// <param name="publicNetworkAccess"> Property to allow or block all public traffic. </param>
        /// <returns> A new <see cref="Models.SiteConfigProperties"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static SiteConfigProperties SiteConfigProperties(int? numberOfWorkers, IEnumerable<string> defaultDocuments, string netFrameworkVersion, string phpVersion, string pythonVersion, string nodeVersion, string powerShellVersion, string linuxFxVersion, string windowsFxVersion, bool? isRequestTracingEnabled, DateTimeOffset? requestTracingExpirationOn, bool? isRemoteDebuggingEnabled, string remoteDebuggingVersion, bool? isHttpLoggingEnabled, bool? useManagedIdentityCreds, string acrUserManagedIdentityId, int? logsDirectorySizeLimit, bool? isDetailedErrorLoggingEnabled, string publishingUsername, IEnumerable<AppServiceNameValuePair> appSettings, IEnumerable<AppServiceNameValuePair> metadata, IEnumerable<ConnStringInfo> connectionStrings, SiteMachineKey machineKey, IEnumerable<HttpRequestHandlerMapping> handlerMappings, string documentRoot, ScmType? scmType, bool? use32BitWorkerProcess, bool? isWebSocketsEnabled, bool? isAlwaysOn, string javaVersion, string javaContainer, string javaContainerVersion, string appCommandLine, ManagedPipelineMode? managedPipelineMode, IEnumerable<VirtualApplication> virtualApplications, SiteLoadBalancing? loadBalancing, IEnumerable<RampUpRule> experimentsRampUpRules, SiteLimits limits, bool? isAutoHealEnabled, AutoHealRules autoHealRules, string tracingOptions, string vnetName, bool? isVnetRouteAllEnabled, int? vnetPrivatePortsCount, AppServiceCorsSettings cors, WebAppPushSettings push, Uri apiDefinitionUri, string apiManagementConfigId, string autoSwapSlotName, bool? isLocalMySqlEnabled, int? managedServiceIdentityId, int? xManagedServiceIdentityId, string keyVaultReferenceIdentity, IEnumerable<AppServiceIPSecurityRestriction> ipSecurityRestrictions, SiteDefaultAction? ipSecurityRestrictionsDefaultAction, IEnumerable<AppServiceIPSecurityRestriction> scmIPSecurityRestrictions, SiteDefaultAction? scmIPSecurityRestrictionsDefaultAction, bool? allowIPSecurityRestrictionsForScmToUseMain, bool? isHttp20Enabled, AppServiceSupportedTlsVersion? minTlsVersion, AppServiceTlsCipherSuite? minTlsCipherSuite, AppServiceSupportedTlsVersion? scmMinTlsVersion, AppServiceFtpsState? ftpsState, int? preWarmedInstanceCount, int? functionAppScaleLimit, int? elasticWebAppScaleLimit, string healthCheckPath, bool? isFunctionsRuntimeScaleMonitoringEnabled, string websiteTimeZone, int? minimumElasticInstanceCount, IDictionary<string, AppServiceStorageAccessInfo> azureStorageAccounts, string publicNetworkAccess)
            => SiteConfigProperties(numberOfWorkers, defaultDocuments, netFrameworkVersion, phpVersion, pythonVersion, nodeVersion, powerShellVersion, linuxFxVersion, windowsFxVersion, isRequestTracingEnabled, requestTracingExpirationOn, isRemoteDebuggingEnabled, remoteDebuggingVersion, isHttpLoggingEnabled, useManagedIdentityCreds, acrUserManagedIdentityId, logsDirectorySizeLimit, isDetailedErrorLoggingEnabled, publishingUsername, appSettings, metadata, connectionStrings, machineKey, handlerMappings, documentRoot, scmType, use32BitWorkerProcess, isWebSocketsEnabled, isAlwaysOn, javaVersion, javaContainer, javaContainerVersion, appCommandLine, managedPipelineMode, virtualApplications, loadBalancing, experimentsRampUpRules, limits, isAutoHealEnabled, autoHealRules, tracingOptions, vnetName, isVnetRouteAllEnabled, vnetPrivatePortsCount, cors, push, apiDefinitionUri, apiManagementConfigId, autoSwapSlotName, isLocalMySqlEnabled, managedServiceIdentityId, xManagedServiceIdentityId, keyVaultReferenceIdentity, ipSecurityRestrictions, ipSecurityRestrictionsDefaultAction, scmIPSecurityRestrictions, scmIPSecurityRestrictionsDefaultAction, allowIPSecurityRestrictionsForScmToUseMain, isHttp20Enabled, http20ProxyFlag: default, minTlsVersion, minTlsCipherSuite, scmMinTlsVersion, ftpsState, preWarmedInstanceCount, functionAppScaleLimit, elasticWebAppScaleLimit, healthCheckPath, isFunctionsRuntimeScaleMonitoringEnabled, websiteTimeZone, minimumElasticInstanceCount, azureStorageAccounts, publicNetworkAccess);
    }
}

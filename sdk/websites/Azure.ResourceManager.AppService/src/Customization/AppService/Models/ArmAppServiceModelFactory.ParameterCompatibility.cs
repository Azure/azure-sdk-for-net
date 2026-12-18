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
    [CodeGenSuppress("AppServiceWorkerPoolData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(AppServiceSkuDescription), typeof(int?), typeof(ComputeModeOption?), typeof(string), typeof(int?), typeof(IEnumerable<string>), typeof(string))]
    [CodeGenSuppress("AppServiceWorkerPoolData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(int?), typeof(ComputeModeOption?), typeof(string), typeof(int?), typeof(IEnumerable<string>), typeof(AppServiceSkuDescription), typeof(string))]
    [CodeGenSuppress("FunctionAppScaleAndConcurrency", typeof(IEnumerable<FunctionAppAlwaysReadyConfig>), typeof(int?), typeof(int?), typeof(int?))]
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
    [CodeGenSuppress("WebSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(ManagedServiceIdentity), typeof(ExtendedLocation), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(AppServiceUsageState?), typeof(bool?), typeof(IEnumerable<string>), typeof(WebSiteAvailabilityState?), typeof(IEnumerable<HostNameSslState>), typeof(ResourceIdentifier), typeof(bool?), typeof(bool?), typeof(bool?), typeof(DateTimeOffset?), typeof(SiteDnsConfig), typeof(bool?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(SiteConfigProperties), typeof(FunctionAppConfig), typeof(AppDaprConfig), typeof(string), typeof(FunctionAppResourceConfig), typeof(IEnumerable<string>), typeof(bool?), typeof(string), typeof(HostingEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(ClientCertMode?), typeof(string), typeof(AppServiceIPMode?), typeof(bool?), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(int?), typeof(DateTimeOffset?), typeof(int?), typeof(CloningInfo), typeof(string), typeof(bool?), typeof(string), typeof(SlotSwapStatus), typeof(bool?), typeof(RedundancyMode?), typeof(Guid?), typeof(string), typeof(bool?), typeof(string), typeof(AutoGeneratedDomainNameLabelScope?), typeof(ResourceIdentifier), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("WebSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(ManagedServiceIdentity), typeof(ExtendedLocation), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(AppServiceUsageState?), typeof(bool?), typeof(IEnumerable<string>), typeof(WebSiteAvailabilityState?), typeof(IEnumerable<HostNameSslState>), typeof(ResourceIdentifier), typeof(bool?), typeof(bool?), typeof(bool?), typeof(DateTimeOffset?), typeof(SiteDnsConfig), typeof(bool?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(SiteConfigProperties), typeof(FunctionAppConfig), typeof(AppDaprConfig), typeof(string), typeof(FunctionAppResourceConfig), typeof(IEnumerable<string>), typeof(bool?), typeof(string), typeof(HostingEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(ClientCertMode?), typeof(string), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(int?), typeof(DateTimeOffset?), typeof(int?), typeof(CloningInfo), typeof(string), typeof(bool?), typeof(string), typeof(SlotSwapStatus), typeof(bool?), typeof(RedundancyMode?), typeof(Guid?), typeof(string), typeof(bool?), typeof(string), typeof(ResourceIdentifier), typeof(string), typeof(string))]
    [CodeGenSuppress("AppServicePlanData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(AppServiceSkuDescription), typeof(ExtendedLocation), typeof(string), typeof(ManagedServiceIdentity), typeof(string), typeof(AppServicePlanStatus?), typeof(string), typeof(HostingEnvironmentProfile), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(bool?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(ProvisioningState?), typeof(KubeEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(DefaultIdentity), typeof(bool?), typeof(IEnumerable<RegistryAdapter>), typeof(IEnumerable<InstallScript>), typeof(string), typeof(IEnumerable<StorageMount>), typeof(bool?))]
    [CodeGenSuppress("AppServicePlanData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(AppServiceSkuDescription), typeof(ExtendedLocation), typeof(string), typeof(AppServicePlanStatus?), typeof(string), typeof(HostingEnvironmentProfile), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(bool?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(ProvisioningState?), typeof(KubeEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(string))]
    [CodeGenSuppress("AppServicePlanData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(AppServiceSkuDescription), typeof(ExtendedLocation), typeof(string), typeof(AppServicePlanStatus?), typeof(string), typeof(HostingEnvironmentProfile), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(bool?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(ProvisioningState?), typeof(KubeEnvironmentProfile), typeof(bool?), typeof(string))]
    [CodeGenSuppress("AppServicePlanPatch", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ManagedServiceIdentity), typeof(string), typeof(AppServicePlanStatus?), typeof(string), typeof(HostingEnvironmentProfile), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(bool?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(ProvisioningState?), typeof(KubeEnvironmentProfile), typeof(bool?), typeof(string))]
    [CodeGenSuppress("AppServicePlanPatch", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(AppServicePlanStatus?), typeof(string), typeof(HostingEnvironmentProfile), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(bool?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(ProvisioningState?), typeof(KubeEnvironmentProfile), typeof(bool?), typeof(string))]
    [CodeGenSuppress("WebAppDeploymentData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(bool?), typeof(string))]
    [CodeGenSuppress("MSDeployStatusData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(MSDeployProvisioningState?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(bool?))]
    [CodeGenSuppress("WorkflowRunData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(WorkflowStatus?), typeof(string), typeof(BinaryData), typeof(string), typeof(string), typeof(WorkflowResourceReference), typeof(WorkflowRunTrigger), typeof(IReadOnlyDictionary<string, WorkflowOutputContent>), typeof(WorkflowRunTrigger))]
    [CodeGenSuppress("WorkflowTriggerHistoryData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(WorkflowStatus?), typeof(string), typeof(BinaryData), typeof(string), typeof(string), typeof(WebAppContentLink), typeof(WebAppContentLink), typeof(bool?), typeof(WorkflowResourceReference))]
    [CodeGenSuppress("ProcessInfoData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(bool?), typeof(double?), typeof(string), typeof(IEnumerable<string>), typeof(IEnumerable<WebAppProcessThreadProperties>), typeof(IEnumerable<string>), typeof(IEnumerable<ProcessModuleInfoData>), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(int?), typeof(int?), typeof(DateTimeOffset?), typeof(string), typeof(string), typeof(string), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(DateTimeOffset?), typeof(IDictionary<string, string>), typeof(bool?), typeof(bool?), typeof(string))]
    [CodeGenSuppress("WebSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(AppServiceUsageState?), typeof(bool?), typeof(bool?), typeof(IEnumerable<string>), typeof(WebSiteAvailabilityState?), typeof(IEnumerable<HostNameSslState>), typeof(ResourceIdentifier), typeof(bool?), typeof(bool?), typeof(bool?), typeof(DateTimeOffset?), typeof(SiteDnsConfig), typeof(OutboundVnetRouting), typeof(SiteConfigProperties), typeof(FunctionAppConfig), typeof(AppDaprConfig), typeof(AIIntegration), typeof(string), typeof(FunctionAppResourceConfig), typeof(IEnumerable<string>), typeof(bool?), typeof(string), typeof(HostingEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(ClientCertMode?), typeof(string), typeof(AppServiceIPMode?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(int?), typeof(DateTimeOffset?), typeof(int?), typeof(CloningInfo), typeof(string), typeof(bool?), typeof(string), typeof(SlotSwapStatus), typeof(bool?), typeof(RedundancyMode?), typeof(Guid?), typeof(string), typeof(bool?), typeof(string), typeof(AutoGeneratedDomainNameLabelScope?), typeof(ResourceIdentifier), typeof(string), typeof(string), typeof(PlatformReleaseChannel?), typeof(ManagedServiceIdentity), typeof(ExtendedLocation), typeof(string))]
    [CodeGenSuppress("AppServicePlanData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(string), typeof(AppServicePlanStatus?), typeof(string), typeof(HostingEnvironmentProfile), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(bool?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(ProvisioningState?), typeof(KubeEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(DefaultIdentity), typeof(bool?), typeof(IEnumerable<RegistryAdapter>), typeof(IEnumerable<InstallScript>), typeof(IEnumerable<StorageMount>), typeof(bool?), typeof(string), typeof(AppServiceSkuDescription), typeof(ExtendedLocation), typeof(string), typeof(ManagedServiceIdentity))]
    [CodeGenSuppress("AppServicePlanPatch", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(AppServicePlanStatus?), typeof(string), typeof(HostingEnvironmentProfile), typeof(int?), typeof(int?), typeof(string), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(bool?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(bool?), typeof(bool?), typeof(bool?), typeof(int?), typeof(int?), typeof(ProvisioningState?), typeof(KubeEnvironmentProfile), typeof(bool?), typeof(ManagedServiceIdentity), typeof(string))]
    public static partial class ArmAppServiceModelFactory
    {
        // Keep these wrappers until https://github.com/microsoft/typespec/issues/11667 is fixed because generated
        // compatibility overloads make every parameter required instead of preserving the GA optional trailing parameters.

        /// <summary> Creates an App Service virtual network gateway using the GA parameter optionality. </summary>
        public static AppServiceVirtualNetworkGatewayData AppServiceVirtualNetworkGatewayData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string vnetName, Uri vpnPackageUri, string kind = default)
            => AppServiceVirtualNetworkGatewayData(id, name, resourceType, systemData, kind, vnetName, vpnPackageUri);

        /// <summary> Creates App Service worker pool data using the GA parameter optionality. </summary>
        public static AppServiceWorkerPoolData AppServiceWorkerPoolData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, AppServiceSkuDescription sku, int? workerSizeId, ComputeModeOption? computeMode, string workerSize = default, int? workerCount = default, IEnumerable<string> instanceNames = default, string kind = default)
            => AppServiceWorkerPoolData(id, name, resourceType, systemData, workerSizeId, computeMode, workerSize, workerCount, instanceNames, sku, kind);

        // Defining the GA partial-default AppServiceWorkerPoolData overload above causes the generator to strip
        // default parameter values from the primary generated overload. Suppress the generated primary overload
        // and preserve it here with all parameters optional.
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="workerSizeId"> Worker size ID for referencing this worker pool. </param>
        /// <param name="computeMode"> Shared or dedicated app hosting. </param>
        /// <param name="workerSize"> VM size of the worker pool instances. </param>
        /// <param name="workerCount"> Number of instances in the worker pool. </param>
        /// <param name="instanceNames"> Names of all instances in the worker pool (read only). </param>
        /// <param name="sku"> Description of a SKU for a scalable resource. </param>
        /// <param name="kind"> Kind of resource. If the resource is an app, you can refer to https://github.com/Azure/app-service-linux-docs/blob/master/Things_You_Should_Know/kind_property.md#app-service-resource-kind-reference for details supported values for kind. </param>
        /// <returns> A new <see cref="AppService.AppServiceWorkerPoolData"/> instance for mocking. </returns>
        public static AppServiceWorkerPoolData AppServiceWorkerPoolData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, int? workerSizeId = default, ComputeModeOption? computeMode = default, string workerSize = default, int? workerCount = default, IEnumerable<string> instanceNames = default, AppServiceSkuDescription sku = default, string kind = default)
        {
            return new AppServiceWorkerPoolData(
                id,
                name,
                resourceType,
                systemData,
                workerSizeId is null && computeMode is null && workerSize is null && workerCount is null && instanceNames is null ? default : new WorkerPool(
                    workerSizeId,
                    computeMode,
                    workerSize,
                    workerCount,
                    (instanceNames ?? new ChangeTrackingList<string>()).ToList(),
                    default),
                sku,
                kind,
                default);
        }

        // Renaming TriggersConcurrentHttpPerInstanceConcurrency on FunctionAppScaleAndConcurrency via [CodeGenMember]
        // leaves the generated factory parameter named triggersConcurrentHttpPerInstanceConcurrency. Align the new 1.6.0
        // factory parameter name with the GA 1.5.0 ConcurrentHttpPerInstanceConcurrency property.
        /// <param name="alwaysReady"> 'Always Ready' configuration for the function app. </param>
        /// <param name="functionAppMaximumInstanceCount"> The maximum number of on demand instances per function group. </param>
        /// <param name="functionAppInstanceMemoryMB"> Set the amount of memory allocated to each instance of the function app in MB. CPU and network bandwidth are allocated proportionally. </param>
        /// <param name="concurrentHttpPerInstanceConcurrency"> The maximum number of concurrent HTTP trigger invocations per instance. </param>
        /// <returns> A new <see cref="Models.FunctionAppScaleAndConcurrency"/> instance for mocking. </returns>
        public static FunctionAppScaleAndConcurrency FunctionAppScaleAndConcurrency(IEnumerable<FunctionAppAlwaysReadyConfig> alwaysReady = default, int? functionAppMaximumInstanceCount = default, int? functionAppInstanceMemoryMB = default, int? concurrentHttpPerInstanceConcurrency = default)
        {
            alwaysReady ??= new ChangeTrackingList<FunctionAppAlwaysReadyConfig>();

            return new FunctionAppScaleAndConcurrency(
                alwaysReady.ToList(),
                functionAppMaximumInstanceCount,
                functionAppInstanceMemoryMB,
                concurrentHttpPerInstanceConcurrency is null ? default : new FunctionsScaleAndConcurrencyTriggers(new FunctionsScaleAndConcurrencyTriggersHttp(concurrentHttpPerInstanceConcurrency, default), default),
                default);
        }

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

        // Renaming the flattened Name property on ApplicationStackResource via [CodeGenMember] causes the generated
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
                default);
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
                default);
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

        // Suppress and retain the visible all-optional overloads for WebSiteData, AppServicePlanData, and
        // AppServicePlanPatch so adding shorter custom compatibility shims below does not cause the generator
        // to strip `= default` parameter values from these visible overloads.

        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="state"> Current state of the app. </param>
        /// <param name="hostNames"> Hostnames associated with the app. </param>
        /// <param name="repositorySiteName"> Name of the repository site. </param>
        /// <param name="usageState"> State indicating whether the app has exceeded its quota usage. Read-only. </param>
        /// <param name="isEnabled"> &lt;code&gt;true&lt;/code&gt; if the app is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. Setting this value to false disables the app (takes the app offline). </param>
        /// <param name="isSiteScopedCertificatesEnabled"> &lt;code&gt;true&lt;/code&gt; if site scoped certificates are enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="enabledHostNames">
        /// Enabled hostnames for the app.Hostnames need to be assigned (see HostNames) AND enabled. Otherwise,
        /// the app is not served on those hostnames.
        /// </param>
        /// <param name="availabilityState"> Management information availability state for the app. </param>
        /// <param name="hostNameSslStates"> Hostname SSL states are used to manage the SSL bindings for app's hostnames. </param>
        /// <param name="appServicePlanId"> Resource ID of the associated App Service plan, formatted as: "/subscriptions/{subscriptionID}/resourceGroups/{groupName}/providers/Microsoft.Web/serverfarms/{appServicePlanName}". </param>
        /// <param name="isReserved"> &lt;code&gt;true&lt;/code&gt; if reserved; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isXenon"> Obsolete: Hyper-V sandbox. </param>
        /// <param name="isHyperV"> Hyper-V sandbox. </param>
        /// <param name="lastModifiedTimeUtc"> Last time the app was modified, in UTC. Read-only. </param>
        /// <param name="dnsConfiguration"> Property to configure various DNS related settings for a site. </param>
        /// <param name="outboundVnetRouting"> Property to configure various outbound traffic routing options over virtual network for a site. </param>
        /// <param name="siteConfig"> Configuration of an App Service app. This property is not returned in response to normal create and read requests since it may contain sensitive information. </param>
        /// <param name="functionAppConfig"> Configuration specific of the Azure Function app. </param>
        /// <param name="daprConfig"> Dapr configuration of the app. </param>
        /// <param name="aiIntegration"> AI integration configuration for the app. </param>
        /// <param name="workloadProfileName"> Workload profile name for function app to execute on. </param>
        /// <param name="resourceConfig"> Function app resource requirements. </param>
        /// <param name="trafficManagerHostNames"> Azure Traffic Manager hostnames associated with the app. Read-only. </param>
        /// <param name="isScmSiteAlsoStopped"> &lt;code&gt;true&lt;/code&gt; to stop SCM (KUDU) site when the app is stopped; otherwise, &lt;code&gt;false&lt;/code&gt;. The default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="targetSwapSlot"> Specifies which deployment slot this app will swap into. Read-only. </param>
        /// <param name="hostingEnvironmentProfile"> App Service Environment to use for the app. </param>
        /// <param name="isClientAffinityEnabled"> &lt;code&gt;true&lt;/code&gt; to enable client affinity; &lt;code&gt;false&lt;/code&gt; to stop sending session affinity cookies, which route client requests in the same session to the same instance. Default is &lt;code&gt;true&lt;/code&gt;. </param>
        /// <param name="isClientAffinityPartitioningEnabled"> &lt;code&gt;true&lt;/code&gt; to enable client affinity partitioning using CHIPS cookies, this will add the &lt;code&gt;partitioned&lt;/code&gt; property to the affinity cookies; &lt;code&gt;false&lt;/code&gt; to stop sending partitioned affinity cookies. Default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isClientAffinityProxyEnabled"> &lt;code&gt;true&lt;/code&gt; to override client affinity cookie domain with X-Forwarded-Host request header. &lt;code&gt;false&lt;/code&gt; to use default domain. Default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isClientCertEnabled"> &lt;code&gt;true&lt;/code&gt; to enable client certificate authentication (TLS mutual authentication); otherwise, &lt;code&gt;false&lt;/code&gt;. Default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="clientCertMode">
        /// This composes with ClientCertEnabled setting.
        /// <list type="bullet"><item><description>ClientCertEnabled: false means ClientCert is ignored.</description></item><item><description>ClientCertEnabled: true and ClientCertMode: Required means ClientCert is required.</description></item><item><description>ClientCertEnabled: true and ClientCertMode: Optional means ClientCert is optional or accepted.</description></item></list>
        /// </param>
        /// <param name="clientCertExclusionPaths"> client certificate authentication comma-separated exclusion paths. </param>
        /// <param name="ipMode"> Specifies the IP mode of the app. </param>
        /// <param name="isEndToEndEncryptionEnabled"> Whether to use end to end encryption between the FrontEnd and the Worker. </param>
        /// <param name="isSshEnabled"> Whether to enable ssh access. </param>
        /// <param name="isHostNameDisabled">
        /// &lt;code&gt;true&lt;/code&gt; to disable the public hostnames of the app; otherwise, &lt;code&gt;false&lt;/code&gt;.
        /// If &lt;code&gt;true&lt;/code&gt;, the app is only accessible via API management process.
        /// </param>
        /// <param name="customDomainVerificationId"> Unique identifier that verifies the custom domains assigned to the app. Customer will add this id to a txt record for verification. </param>
        /// <param name="outboundIPAddresses"> List of IP addresses that the app uses for outbound connections (e.g. database access). Includes VIPs from tenants that site can be hosted with current settings. Read-only. </param>
        /// <param name="possibleOutboundIPAddresses"> List of IP addresses that the app uses for outbound connections (e.g. database access). Includes VIPs from all tenants except dataComponent. Read-only. </param>
        /// <param name="containerSize"> Size of the function container. </param>
        /// <param name="dailyMemoryTimeQuota"> Maximum allowed daily memory-time quota (applicable on dynamic apps only). </param>
        /// <param name="suspendOn"> App suspended till in case memory-time quota is exceeded. </param>
        /// <param name="maxNumberOfWorkers">
        /// Maximum number of workers.
        /// This only applies to Functions container.
        /// </param>
        /// <param name="cloningInfo"> If specified during app creation, the app is cloned from a source app. </param>
        /// <param name="resourceGroup"> Name of the resource group the app belongs to. Read-only. </param>
        /// <param name="isDefaultContainer"> &lt;code&gt;true&lt;/code&gt; if the app is a default container; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="defaultHostName"> Default hostname of the app. Read-only. </param>
        /// <param name="slotSwapStatus"> Status of the last deployment slot swap operation. </param>
        /// <param name="isHttpsOnly">
        /// HttpsOnly: configures a web site to accept only https requests. Issues redirect for
        /// http requests
        /// </param>
        /// <param name="redundancyMode"> Site redundancy mode. </param>
        /// <param name="inProgressOperationId"> Specifies an operation id if this site has a pending operation. </param>
        /// <param name="publicNetworkAccess"> Property to allow or block all public traffic. Allowed Values: 'Enabled', 'Disabled' or an empty string. </param>
        /// <param name="isStorageAccountRequired"> Checks if Customer provided storage account is required. </param>
        /// <param name="keyVaultReferenceIdentity"> Identity to use for Key Vault Reference authentication. </param>
        /// <param name="autoGeneratedDomainNameLabelScope"> Specifies the scope of uniqueness for the default hostname during resource creation. </param>
        /// <param name="virtualNetworkSubnetId">
        /// Azure Resource Manager ID of the Virtual network and subnet to be joined by Regional VNET Integration.
        /// This must be of the form /subscriptions/{subscriptionName}/resourceGroups/{resourceGroupName}/providers/Microsoft.Network/virtualNetworks/{vnetName}/subnets/{subnetName}
        /// </param>
        /// <param name="managedEnvironmentId"> Azure Resource Manager ID of the customer's selected Managed Environment on which to host this app. This must be of the form /subscriptions/{subscriptionId}/resourceGroups/{resourceGroup}/providers/Microsoft.App/managedEnvironments/{managedEnvironmentName}. </param>
        /// <param name="sku"> Current SKU of application based on associated App Service Plan. Some valid SKU values are Free, Shared, Basic, Dynamic, FlexConsumption, Standard, Premium, PremiumV2, PremiumV3, Isolated, IsolatedV2. </param>
        /// <param name="platformReleaseChannel"> The platform release channel for the site. Latest receives updates earliest, followed by Standard, then Extended. </param>
        /// <param name="identity"> Managed service identity. </param>
        /// <param name="extendedLocation"> Extended Location. </param>
        /// <param name="kind"> Kind of resource. If the resource is an app, you can refer to https://github.com/Azure/app-service-linux-docs/blob/master/Things_You_Should_Know/kind_property.md#app-service-resource-kind-reference for details supported values for kind. </param>
        /// <returns> A new <see cref="AppService.WebSiteData"/> instance for mocking. </returns>
        public static WebSiteData WebSiteData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string state = default, IEnumerable<string> hostNames = default, string repositorySiteName = default, AppServiceUsageState? usageState = default, bool? isEnabled = default, bool? isSiteScopedCertificatesEnabled = default, IEnumerable<string> enabledHostNames = default, WebSiteAvailabilityState? availabilityState = default, IEnumerable<HostNameSslState> hostNameSslStates = default, ResourceIdentifier appServicePlanId = default, bool? isReserved = default, bool? isXenon = default, bool? isHyperV = default, DateTimeOffset? lastModifiedTimeUtc = default, SiteDnsConfig dnsConfiguration = default, OutboundVnetRouting outboundVnetRouting = default, SiteConfigProperties siteConfig = default, FunctionAppConfig functionAppConfig = default, AppDaprConfig daprConfig = default, AIIntegration aiIntegration = default, string workloadProfileName = default, FunctionAppResourceConfig resourceConfig = default, IEnumerable<string> trafficManagerHostNames = default, bool? isScmSiteAlsoStopped = default, string targetSwapSlot = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, bool? isClientAffinityEnabled = default, bool? isClientAffinityPartitioningEnabled = default, bool? isClientAffinityProxyEnabled = default, bool? isClientCertEnabled = default, ClientCertMode? clientCertMode = default, string clientCertExclusionPaths = default, AppServiceIPMode? ipMode = default, bool? isEndToEndEncryptionEnabled = default, bool? isSshEnabled = default, bool? isHostNameDisabled = default, string customDomainVerificationId = default, string outboundIPAddresses = default, string possibleOutboundIPAddresses = default, int? containerSize = default, int? dailyMemoryTimeQuota = default, DateTimeOffset? suspendOn = default, int? maxNumberOfWorkers = default, CloningInfo cloningInfo = default, string resourceGroup = default, bool? isDefaultContainer = default, string defaultHostName = default, SlotSwapStatus slotSwapStatus = default, bool? isHttpsOnly = default, RedundancyMode? redundancyMode = default, Guid? inProgressOperationId = default, string publicNetworkAccess = default, bool? isStorageAccountRequired = default, string keyVaultReferenceIdentity = default, AutoGeneratedDomainNameLabelScope? autoGeneratedDomainNameLabelScope = default, ResourceIdentifier virtualNetworkSubnetId = default, string managedEnvironmentId = default, string sku = default, PlatformReleaseChannel? platformReleaseChannel = default, ManagedServiceIdentity identity = default, ExtendedLocation extendedLocation = default, string kind = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();

            return new WebSiteData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                state is null && hostNames is null && repositorySiteName is null && usageState is null && isEnabled is null && isSiteScopedCertificatesEnabled is null && enabledHostNames is null && availabilityState is null && hostNameSslStates is null && appServicePlanId is null && isReserved is null && isXenon is null && isHyperV is null && lastModifiedTimeUtc is null && dnsConfiguration is null && outboundVnetRouting is null && siteConfig is null && functionAppConfig is null && daprConfig is null && aiIntegration is null && workloadProfileName is null && resourceConfig is null && trafficManagerHostNames is null && isScmSiteAlsoStopped is null && targetSwapSlot is null && hostingEnvironmentProfile is null && isClientAffinityEnabled is null && isClientAffinityPartitioningEnabled is null && isClientAffinityProxyEnabled is null && isClientCertEnabled is null && clientCertMode is null && clientCertExclusionPaths is null && ipMode is null && isEndToEndEncryptionEnabled is null && isSshEnabled is null && isHostNameDisabled is null && customDomainVerificationId is null && outboundIPAddresses is null && possibleOutboundIPAddresses is null && containerSize is null && dailyMemoryTimeQuota is null && suspendOn is null && maxNumberOfWorkers is null && cloningInfo is null && resourceGroup is null && isDefaultContainer is null && defaultHostName is null && slotSwapStatus is null && isHttpsOnly is null && redundancyMode is null && inProgressOperationId is null && publicNetworkAccess is null && isStorageAccountRequired is null && keyVaultReferenceIdentity is null && autoGeneratedDomainNameLabelScope is null && virtualNetworkSubnetId is null && managedEnvironmentId is null && sku is null && platformReleaseChannel is null ? default : new SiteProperties(
                    state,
                    (hostNames ?? new ChangeTrackingList<string>()).ToList(),
                    repositorySiteName,
                    usageState,
                    isEnabled,
                    isSiteScopedCertificatesEnabled,
                    (enabledHostNames ?? new ChangeTrackingList<string>()).ToList(),
                    availabilityState,
                    (hostNameSslStates ?? new ChangeTrackingList<HostNameSslState>()).ToList(),
                    appServicePlanId,
                    isReserved,
                    isXenon,
                    isHyperV,
                    lastModifiedTimeUtc,
                    dnsConfiguration,
                    outboundVnetRouting,
                    siteConfig,
                    functionAppConfig,
                    daprConfig,
                    aiIntegration,
                    workloadProfileName,
                    resourceConfig,
                    (trafficManagerHostNames ?? new ChangeTrackingList<string>()).ToList(),
                    isScmSiteAlsoStopped,
                    targetSwapSlot,
                    hostingEnvironmentProfile,
                    isClientAffinityEnabled,
                    isClientAffinityPartitioningEnabled,
                    isClientAffinityProxyEnabled,
                    isClientCertEnabled,
                    clientCertMode,
                    clientCertExclusionPaths,
                    ipMode,
                    isEndToEndEncryptionEnabled,
                    isSshEnabled,
                    isHostNameDisabled,
                    customDomainVerificationId,
                    outboundIPAddresses,
                    possibleOutboundIPAddresses,
                    containerSize,
                    dailyMemoryTimeQuota,
                    suspendOn,
                    maxNumberOfWorkers,
                    cloningInfo,
                    resourceGroup,
                    isDefaultContainer,
                    defaultHostName,
                    slotSwapStatus,
                    isHttpsOnly,
                    redundancyMode,
                    inProgressOperationId,
                    publicNetworkAccess,
                    isStorageAccountRequired,
                    keyVaultReferenceIdentity,
                    autoGeneratedDomainNameLabelScope,
                    virtualNetworkSubnetId,
                    managedEnvironmentId,
                    sku,
                    platformReleaseChannel,
                    default),
                identity,
                extendedLocation,
                kind,
                default);
        }

        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="workerTierName"> Target worker tier assigned to the App Service plan. </param>
        /// <param name="status"> App Service plan status. </param>
        /// <param name="subscription"> App Service plan subscription. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the App Service plan. </param>
        /// <param name="maximumNumberOfWorkers"> Maximum number of instances that can be assigned to this App Service plan. </param>
        /// <param name="numberOfWorkers"> The number of instances that are assigned to this App Service plan. </param>
        /// <param name="geoRegion"> Geographical location for the App Service plan. </param>
        /// <param name="isPerSiteScaling">
        /// If &lt;code&gt;true&lt;/code&gt;, apps assigned to this App Service plan can be scaled independently.
        /// If &lt;code&gt;false&lt;/code&gt;, apps assigned to this App Service plan will scale to all instances of the plan.
        /// </param>
        /// <param name="isElasticScaleEnabled"> ServerFarm supports ElasticScale. Apps in this plan will scale as if the ServerFarm was ElasticPremium sku. </param>
        /// <param name="maximumElasticWorkerCount"> Maximum number of total workers allowed for this ElasticScaleEnabled App Service Plan. </param>
        /// <param name="numberOfSites"> Number of apps assigned to this App Service plan. </param>
        /// <param name="isSpot"> If &lt;code&gt;true&lt;/code&gt;, this App Service Plan owns spot instances. </param>
        /// <param name="spotExpireOn"> The time when the server farm expires. Valid only if it is a spot server farm. </param>
        /// <param name="freeOfferExpireOn"> The time when the server farm free offer expires. </param>
        /// <param name="resourceGroup"> Resource group of the App Service plan. </param>
        /// <param name="isReserved"> If Linux app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isXenon"> Obsolete: If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isHyperV"> If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="targetWorkerCount"> Scaling worker count. </param>
        /// <param name="targetWorkerSizeId"> Scaling worker size ID. </param>
        /// <param name="provisioningState"> Provisioning state of the App Service Plan. </param>
        /// <param name="kubeEnvironmentProfile"> Specification for the Kubernetes Environment to use for the App Service plan. </param>
        /// <param name="isZoneRedundant">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will perform availability zone balancing.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will not perform availability zone balancing.
        /// </param>
        /// <param name="isAsyncScalingEnabled">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will attempt to scale asynchronously if there are insufficient workers to scale synchronously.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will only attempt sync scaling.
        /// </param>
        /// <param name="planDefaultIdentity"> Identity to use by platform for various features and integrations using managed identity. </param>
        /// <param name="isCustomMode"> Whether this server farm is in custom mode. </param>
        /// <param name="registryAdapters"> Registry adapters associated with this App Service plan. </param>
        /// <param name="installScripts"> Install scripts associated with this App Service plan. </param>
        /// <param name="storageMounts"> Storage mounts associated with this App Service plan. </param>
        /// <param name="rdpEnabled">
        /// If &lt;code&gt;true&lt;/code&gt;, RDP access is enabled for this App Service plan. Only applicable for IsCustomMode ASPs.
        /// If &lt;code&gt;false&lt;/code&gt;, RDP access is disabled.
        /// </param>
        /// <param name="virtualNetworkSubnetId"> Azure Resource Manager ID of the Virtual network and subnet to be joined by Regional VNET Integration. This must be of the form /subscriptions/{subscriptionName}/resourceGroups/{resourceGroupName}/providers/Microsoft.Network/virtualNetworks/{vnetName}/subnets/{subnetName}. </param>
        /// <param name="sku"> Description of a SKU for a scalable resource. </param>
        /// <param name="extendedLocation"> Extended Location. </param>
        /// <param name="kind"> Kind of resource. If the resource is an app, you can refer to https://github.com/Azure/app-service-linux-docs/blob/master/Things_You_Should_Know/kind_property.md#app-service-resource-kind-reference for details supported values for kind. </param>
        /// <param name="identity"> Managed service identity. </param>
        /// <returns> A new <see cref="AppService.AppServicePlanData"/> instance for mocking. </returns>
        public static AppServicePlanData AppServicePlanData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string workerTierName = default, AppServicePlanStatus? status = default, string subscription = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, int? maximumNumberOfWorkers = default, int? numberOfWorkers = default, string geoRegion = default, bool? isPerSiteScaling = default, bool? isElasticScaleEnabled = default, int? maximumElasticWorkerCount = default, int? numberOfSites = default, bool? isSpot = default, DateTimeOffset? spotExpireOn = default, DateTimeOffset? freeOfferExpireOn = default, string resourceGroup = default, bool? isReserved = default, bool? isXenon = default, bool? isHyperV = default, int? targetWorkerCount = default, int? targetWorkerSizeId = default, ProvisioningState? provisioningState = default, KubeEnvironmentProfile kubeEnvironmentProfile = default, bool? isZoneRedundant = default, bool? isAsyncScalingEnabled = default, DefaultIdentity planDefaultIdentity = default, bool? isCustomMode = default, IEnumerable<RegistryAdapter> registryAdapters = default, IEnumerable<InstallScript> installScripts = default, IEnumerable<StorageMount> storageMounts = default, bool? rdpEnabled = default, string virtualNetworkSubnetId = default, AppServiceSkuDescription sku = default, ExtendedLocation extendedLocation = default, string kind = default, ManagedServiceIdentity identity = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();

            return new AppServicePlanData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                workerTierName is null && status is null && subscription is null && hostingEnvironmentProfile is null && maximumNumberOfWorkers is null && numberOfWorkers is null && geoRegion is null && isPerSiteScaling is null && isElasticScaleEnabled is null && maximumElasticWorkerCount is null && numberOfSites is null && isSpot is null && spotExpireOn is null && freeOfferExpireOn is null && resourceGroup is null && isReserved is null && isXenon is null && isHyperV is null && targetWorkerCount is null && targetWorkerSizeId is null && provisioningState is null && kubeEnvironmentProfile is null && isZoneRedundant is null && isAsyncScalingEnabled is null && planDefaultIdentity is null && isCustomMode is null && registryAdapters is null && installScripts is null && virtualNetworkSubnetId is null && storageMounts is null && rdpEnabled is null ? default : new AppServicePlanProperties(
                    workerTierName,
                    status,
                    subscription,
                    hostingEnvironmentProfile,
                    maximumNumberOfWorkers,
                    numberOfWorkers,
                    geoRegion,
                    isPerSiteScaling,
                    isElasticScaleEnabled,
                    maximumElasticWorkerCount,
                    numberOfSites,
                    isSpot,
                    spotExpireOn,
                    freeOfferExpireOn,
                    resourceGroup,
                    isReserved,
                    isXenon,
                    isHyperV,
                    targetWorkerCount,
                    targetWorkerSizeId,
                    provisioningState,
                    kubeEnvironmentProfile,
                    isZoneRedundant,
                    isAsyncScalingEnabled,
                    planDefaultIdentity,
                    isCustomMode,
                    (registryAdapters ?? new ChangeTrackingList<RegistryAdapter>()).ToList(),
                    (installScripts ?? new ChangeTrackingList<InstallScript>()).ToList(),
                    virtualNetworkSubnetId is null ? default : new ServerFarmNetworkSettings(virtualNetworkSubnetId, default),
                    (storageMounts ?? new ChangeTrackingList<StorageMount>()).ToList(),
                    rdpEnabled,
                    default),
                sku,
                extendedLocation,
                kind,
                identity,
                default);
        }

        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="workerTierName"> Target worker tier assigned to the App Service plan. </param>
        /// <param name="status"> App Service plan status. </param>
        /// <param name="subscription"> App Service plan subscription. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the App Service plan. </param>
        /// <param name="maximumNumberOfWorkers"> Maximum number of instances that can be assigned to this App Service plan. </param>
        /// <param name="numberOfWorkers"> The number of instances that are assigned to this App Service plan. </param>
        /// <param name="geoRegion"> Geographical location for the App Service plan. </param>
        /// <param name="isPerSiteScaling">
        /// If &lt;code&gt;true&lt;/code&gt;, apps assigned to this App Service plan can be scaled independently.
        /// If &lt;code&gt;false&lt;/code&gt;, apps assigned to this App Service plan will scale to all instances of the plan.
        /// </param>
        /// <param name="isElasticScaleEnabled"> ServerFarm supports ElasticScale. Apps in this plan will scale as if the ServerFarm was ElasticPremium sku. </param>
        /// <param name="maximumElasticWorkerCount"> Maximum number of total workers allowed for this ElasticScaleEnabled App Service Plan. </param>
        /// <param name="numberOfSites"> Number of apps assigned to this App Service plan. </param>
        /// <param name="isSpot"> If &lt;code&gt;true&lt;/code&gt;, this App Service Plan owns spot instances. </param>
        /// <param name="spotExpirationOn"> The time when the server farm expires. Valid only if it is a spot server farm. </param>
        /// <param name="freeOfferExpirationOn"> The time when the server farm free offer expires. </param>
        /// <param name="resourceGroup"> Resource group of the App Service plan. </param>
        /// <param name="isReserved"> If Linux app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isXenon"> Obsolete: If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isHyperV"> If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="targetWorkerCount"> Scaling worker count. </param>
        /// <param name="targetWorkerSizeId"> Scaling worker size ID. </param>
        /// <param name="provisioningState"> Provisioning state of the App Service Plan. </param>
        /// <param name="kubeEnvironmentProfile"> Specification for the Kubernetes Environment to use for the App Service plan. </param>
        /// <param name="isZoneRedundant">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will perform availability zone balancing.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will not perform availability zone balancing.
        /// </param>
        /// <param name="identity"> Managed service identity. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="Models.AppServicePlanPatch"/> instance for mocking. </returns>
        public static AppServicePlanPatch AppServicePlanPatch(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string workerTierName = default, AppServicePlanStatus? status = default, string subscription = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, int? maximumNumberOfWorkers = default, int? numberOfWorkers = default, string geoRegion = default, bool? isPerSiteScaling = default, bool? isElasticScaleEnabled = default, int? maximumElasticWorkerCount = default, int? numberOfSites = default, bool? isSpot = default, DateTimeOffset? spotExpirationOn = default, DateTimeOffset? freeOfferExpirationOn = default, string resourceGroup = default, bool? isReserved = default, bool? isXenon = default, bool? isHyperV = default, int? targetWorkerCount = default, int? targetWorkerSizeId = default, ProvisioningState? provisioningState = default, KubeEnvironmentProfile kubeEnvironmentProfile = default, bool? isZoneRedundant = default, ManagedServiceIdentity identity = default, string kind = default)
        {
            return new AppServicePlanPatch(
                id,
                name,
                resourceType,
                systemData,
                workerTierName is null && status is null && subscription is null && hostingEnvironmentProfile is null && maximumNumberOfWorkers is null && numberOfWorkers is null && geoRegion is null && isPerSiteScaling is null && isElasticScaleEnabled is null && maximumElasticWorkerCount is null && numberOfSites is null && isSpot is null && spotExpirationOn is null && freeOfferExpirationOn is null && resourceGroup is null && isReserved is null && isXenon is null && isHyperV is null && targetWorkerCount is null && targetWorkerSizeId is null && provisioningState is null && kubeEnvironmentProfile is null && isZoneRedundant is null ? default : new AppServicePlanPatchResourceProperties(
                    workerTierName,
                    status,
                    subscription,
                    hostingEnvironmentProfile,
                    maximumNumberOfWorkers,
                    numberOfWorkers,
                    geoRegion,
                    isPerSiteScaling,
                    isElasticScaleEnabled,
                    maximumElasticWorkerCount,
                    numberOfSites,
                    isSpot,
                    spotExpirationOn,
                    freeOfferExpirationOn,
                    resourceGroup,
                    isReserved,
                    isXenon,
                    isHyperV,
                    targetWorkerCount,
                    targetWorkerSizeId,
                    provisioningState,
                    kubeEnvironmentProfile,
                    isZoneRedundant,
                    default),
                identity,
                kind,
                default);
        }

        // Generated [EditorBrowsable(EditorBrowsableState.Never)] GA 1.5.0 binary-compatibility shims for
        // WebSiteData, AppServicePlanData, AppServicePlanPatch, WebAppDeploymentData, MSDeployStatusData,
        // WorkflowRunData, WorkflowTriggerHistoryData, and ProcessInfoData drop renamed/restructured legacy
        // parameters (passing default). Suppress and forward each shim to its visible overload instead.

        /// <summary> A web app, a mobile app backend, or an API app. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="identity"> Managed service identity. </param>
        /// <param name="extendedLocation"> Extended Location. </param>
        /// <param name="state"> Current state of the app. </param>
        /// <param name="hostNames"> Hostnames associated with the app. </param>
        /// <param name="repositorySiteName"> Name of the repository site. </param>
        /// <param name="usageState"> State indicating whether the app has exceeded its quota usage. Read-only. </param>
        /// <param name="isEnabled"> &lt;code&gt;true&lt;/code&gt; if the app is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. Setting this value to false disables the app (takes the app offline). </param>
        /// <param name="enabledHostNames">
        /// Enabled hostnames for the app.Hostnames need to be assigned (see HostNames) AND enabled. Otherwise,
        /// the app is not served on those hostnames.
        /// </param>
        /// <param name="availabilityState"> Management information availability state for the app. </param>
        /// <param name="hostNameSslStates"> Hostname SSL states are used to manage the SSL bindings for app's hostnames. </param>
        /// <param name="appServicePlanId"> Resource ID of the associated App Service plan, formatted as: "/subscriptions/{subscriptionID}/resourceGroups/{groupName}/providers/Microsoft.Web/serverfarms/{appServicePlanName}". </param>
        /// <param name="isReserved"> &lt;code&gt;true&lt;/code&gt; if reserved; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isXenon"> Obsolete: Hyper-V sandbox. </param>
        /// <param name="isHyperV"> Hyper-V sandbox. </param>
        /// <param name="lastModifiedTimeUtc"> Last time the app was modified, in UTC. Read-only. </param>
        /// <param name="dnsConfiguration"> Property to configure various DNS related settings for a site. </param>
        /// <param name="isVnetRouteAllEnabled"> Virtual Network Route All enabled. </param>
        /// <param name="isVnetImagePullEnabled"> To enable pulling image over Virtual Network. </param>
        /// <param name="isVnetContentShareEnabled"> To enable accessing content over virtual network. </param>
        /// <param name="isVnetBackupRestoreEnabled"> To enable Backup and Restore operations over virtual network. </param>
        /// <param name="siteConfig"> Configuration of an App Service app. This property is not returned in response to normal create and read requests since it may contain sensitive information. </param>
        /// <param name="functionAppConfig"> Configuration specific of the Azure Function app. </param>
        /// <param name="daprConfig"> Dapr configuration of the app. </param>
        /// <param name="workloadProfileName"> Workload profile name for function app to execute on. </param>
        /// <param name="resourceConfig"> Function app resource requirements. </param>
        /// <param name="trafficManagerHostNames"> Azure Traffic Manager hostnames associated with the app. Read-only. </param>
        /// <param name="isScmSiteAlsoStopped"> &lt;code&gt;true&lt;/code&gt; to stop SCM (KUDU) site when the app is stopped; otherwise, &lt;code&gt;false&lt;/code&gt;. The default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="targetSwapSlot"> Specifies which deployment slot this app will swap into. Read-only. </param>
        /// <param name="hostingEnvironmentProfile"> App Service Environment to use for the app. </param>
        /// <param name="isClientAffinityEnabled"> &lt;code&gt;true&lt;/code&gt; to enable client affinity; &lt;code&gt;false&lt;/code&gt; to stop sending session affinity cookies, which route client requests in the same session to the same instance. Default is &lt;code&gt;true&lt;/code&gt;. </param>
        /// <param name="isClientCertEnabled"> &lt;code&gt;true&lt;/code&gt; to enable client certificate authentication (TLS mutual authentication); otherwise, &lt;code&gt;false&lt;/code&gt;. Default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="clientCertMode">
        /// This composes with ClientCertEnabled setting.
        /// <list type="bullet"><item><description>ClientCertEnabled: false means ClientCert is ignored.</description></item><item><description>ClientCertEnabled: true and ClientCertMode: Required means ClientCert is required.</description></item><item><description>ClientCertEnabled: true and ClientCertMode: Optional means ClientCert is optional or accepted.</description></item></list>
        /// </param>
        /// <param name="clientCertExclusionPaths"> client certificate authentication comma-separated exclusion paths. </param>
        /// <param name="ipMode"> Specifies the IP mode of the app. </param>
        /// <param name="isEndToEndEncryptionEnabled"> Whether to use end to end encryption between the FrontEnd and the Worker. </param>
        /// <param name="isHostNameDisabled">
        /// &lt;code&gt;true&lt;/code&gt; to disable the public hostnames of the app; otherwise, &lt;code&gt;false&lt;/code&gt;.
        /// If &lt;code&gt;true&lt;/code&gt;, the app is only accessible via API management process.
        /// </param>
        /// <param name="customDomainVerificationId"> Unique identifier that verifies the custom domains assigned to the app. Customer will add this id to a txt record for verification. </param>
        /// <param name="outboundIPAddresses"> List of IP addresses that the app uses for outbound connections (e.g. database access). Includes VIPs from tenants that site can be hosted with current settings. Read-only. </param>
        /// <param name="possibleOutboundIPAddresses"> List of IP addresses that the app uses for outbound connections (e.g. database access). Includes VIPs from all tenants except dataComponent. Read-only. </param>
        /// <param name="containerSize"> Size of the function container. </param>
        /// <param name="dailyMemoryTimeQuota"> Maximum allowed daily memory-time quota (applicable on dynamic apps only). </param>
        /// <param name="suspendOn"> App suspended till in case memory-time quota is exceeded. </param>
        /// <param name="maxNumberOfWorkers">
        /// Maximum number of workers.
        /// This only applies to Functions container.
        /// </param>
        /// <param name="cloningInfo"> If specified during app creation, the app is cloned from a source app. </param>
        /// <param name="resourceGroup"> Name of the resource group the app belongs to. Read-only. </param>
        /// <param name="isDefaultContainer"> &lt;code&gt;true&lt;/code&gt; if the app is a default container; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="defaultHostName"> Default hostname of the app. Read-only. </param>
        /// <param name="slotSwapStatus"> Status of the last deployment slot swap operation. </param>
        /// <param name="isHttpsOnly">
        /// HttpsOnly: configures a web site to accept only https requests. Issues redirect for
        /// http requests
        /// </param>
        /// <param name="redundancyMode"> Site redundancy mode. </param>
        /// <param name="inProgressOperationId"> Specifies an operation id if this site has a pending operation. </param>
        /// <param name="publicNetworkAccess"> Property to allow or block all public traffic. Allowed Values: 'Enabled', 'Disabled' or an empty string. </param>
        /// <param name="isStorageAccountRequired"> Checks if Customer provided storage account is required. </param>
        /// <param name="keyVaultReferenceIdentity"> Identity to use for Key Vault Reference authentication. </param>
        /// <param name="autoGeneratedDomainNameLabelScope"> Specifies the scope of uniqueness for the default hostname during resource creation. </param>
        /// <param name="virtualNetworkSubnetId">
        /// Azure Resource Manager ID of the Virtual network and subnet to be joined by Regional VNET Integration.
        /// This must be of the form /subscriptions/{subscriptionName}/resourceGroups/{resourceGroupName}/providers/Microsoft.Network/virtualNetworks/{vnetName}/subnets/{subnetName}
        /// </param>
        /// <param name="managedEnvironmentId"> Azure Resource Manager ID of the customer's selected Managed Environment on which to host this app. This must be of the form /subscriptions/{subscriptionId}/resourceGroups/{resourceGroup}/providers/Microsoft.App/managedEnvironments/{managedEnvironmentName}. </param>
        /// <param name="sku"> Current SKU of application based on associated App Service Plan. Some valid SKU values are Free, Shared, Basic, Dynamic, FlexConsumption, Standard, Premium, PremiumV2, PremiumV3, Isolated, IsolatedV2. </param>
        /// <param name="kind"> Kind of resource. If the resource is an app, you can refer to https://github.com/Azure/app-service-linux-docs/blob/master/Things_You_Should_Know/kind_property.md#app-service-resource-kind-reference for details supported values for kind. </param>
        /// <returns> A new <see cref="AppService.WebSiteData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static WebSiteData WebSiteData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, ManagedServiceIdentity identity, ExtendedLocation extendedLocation, string state, IEnumerable<string> hostNames, string repositorySiteName, AppServiceUsageState? usageState, bool? isEnabled, IEnumerable<string> enabledHostNames, WebSiteAvailabilityState? availabilityState, IEnumerable<HostNameSslState> hostNameSslStates, ResourceIdentifier appServicePlanId, bool? isReserved, bool? isXenon, bool? isHyperV, DateTimeOffset? lastModifiedTimeUtc, SiteDnsConfig dnsConfiguration, bool? isVnetRouteAllEnabled, bool? isVnetImagePullEnabled, bool? isVnetContentShareEnabled, bool? isVnetBackupRestoreEnabled, SiteConfigProperties siteConfig, FunctionAppConfig functionAppConfig, AppDaprConfig daprConfig, string workloadProfileName, FunctionAppResourceConfig resourceConfig, IEnumerable<string> trafficManagerHostNames, bool? isScmSiteAlsoStopped, string targetSwapSlot, HostingEnvironmentProfile hostingEnvironmentProfile, bool? isClientAffinityEnabled, bool? isClientCertEnabled, ClientCertMode? clientCertMode, string clientCertExclusionPaths, AppServiceIPMode? ipMode, bool? isEndToEndEncryptionEnabled, bool? isHostNameDisabled, string customDomainVerificationId, string outboundIPAddresses, string possibleOutboundIPAddresses, int? containerSize, int? dailyMemoryTimeQuota, DateTimeOffset? suspendOn, int? maxNumberOfWorkers, CloningInfo cloningInfo, string resourceGroup, bool? isDefaultContainer, string defaultHostName, SlotSwapStatus slotSwapStatus, bool? isHttpsOnly, RedundancyMode? redundancyMode, Guid? inProgressOperationId, string publicNetworkAccess, bool? isStorageAccountRequired, string keyVaultReferenceIdentity, AutoGeneratedDomainNameLabelScope? autoGeneratedDomainNameLabelScope, ResourceIdentifier virtualNetworkSubnetId, string managedEnvironmentId, string sku, string kind)
        {
            return WebSiteData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                state,
                hostNames,
                repositorySiteName,
                usageState,
                isEnabled,
                default,
                enabledHostNames,
                availabilityState,
                hostNameSslStates,
                appServicePlanId,
                isReserved,
                isXenon,
                isHyperV,
                lastModifiedTimeUtc,
                dnsConfiguration,
                isVnetRouteAllEnabled is null && isVnetImagePullEnabled is null && isVnetContentShareEnabled is null && isVnetBackupRestoreEnabled is null
                    ? default
                    : new OutboundVnetRouting(
                        isAllTrafficEnabled: isVnetRouteAllEnabled,
                        isApplicationTrafficEnabled: default,
                        isContentShareTrafficEnabled: isVnetContentShareEnabled,
                        isImagePullTrafficEnabled: isVnetImagePullEnabled,
                        isBackupRestoreTrafficEnabled: isVnetBackupRestoreEnabled,
                        isManagedIdentityTrafficEnabled: default,
                        additionalBinaryDataProperties: default),
                siteConfig,
                functionAppConfig,
                daprConfig,
                default,
                workloadProfileName,
                resourceConfig,
                trafficManagerHostNames,
                isScmSiteAlsoStopped,
                targetSwapSlot,
                hostingEnvironmentProfile,
                isClientAffinityEnabled,
                default,
                default,
                isClientCertEnabled,
                clientCertMode,
                clientCertExclusionPaths,
                ipMode,
                isEndToEndEncryptionEnabled,
                default,
                isHostNameDisabled,
                customDomainVerificationId,
                outboundIPAddresses,
                possibleOutboundIPAddresses,
                containerSize,
                dailyMemoryTimeQuota,
                suspendOn,
                maxNumberOfWorkers,
                cloningInfo,
                resourceGroup,
                isDefaultContainer,
                defaultHostName,
                slotSwapStatus,
                isHttpsOnly,
                redundancyMode,
                inProgressOperationId,
                publicNetworkAccess,
                isStorageAccountRequired,
                keyVaultReferenceIdentity,
                autoGeneratedDomainNameLabelScope,
                virtualNetworkSubnetId,
                managedEnvironmentId,
                sku,
                default,
                identity,
                extendedLocation,
                kind);
        }

        /// <summary> A web app, a mobile app backend, or an API app. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="identity"> Managed service identity. </param>
        /// <param name="extendedLocation"> Extended Location. </param>
        /// <param name="state"> Current state of the app. </param>
        /// <param name="hostNames"> Hostnames associated with the app. </param>
        /// <param name="repositorySiteName"> Name of the repository site. </param>
        /// <param name="usageState"> State indicating whether the app has exceeded its quota usage. Read-only. </param>
        /// <param name="isEnabled"> &lt;code&gt;true&lt;/code&gt; if the app is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. Setting this value to false disables the app (takes the app offline). </param>
        /// <param name="enabledHostNames">
        /// Enabled hostnames for the app.Hostnames need to be assigned (see HostNames) AND enabled. Otherwise,
        /// the app is not served on those hostnames.
        /// </param>
        /// <param name="availabilityState"> Management information availability state for the app. </param>
        /// <param name="hostNameSslStates"> Hostname SSL states are used to manage the SSL bindings for app's hostnames. </param>
        /// <param name="appServicePlanId"> Resource ID of the associated App Service plan, formatted as: "/subscriptions/{subscriptionID}/resourceGroups/{groupName}/providers/Microsoft.Web/serverfarms/{appServicePlanName}". </param>
        /// <param name="isReserved"> &lt;code&gt;true&lt;/code&gt; if reserved; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="isXenon"> Obsolete: Hyper-V sandbox. </param>
        /// <param name="isHyperV"> Hyper-V sandbox. </param>
        /// <param name="lastModifiedTimeUtc"> Last time the app was modified, in UTC. Read-only. </param>
        /// <param name="dnsConfiguration"> Property to configure various DNS related settings for a site. </param>
        /// <param name="isVnetRouteAllEnabled"> Virtual Network Route All enabled. </param>
        /// <param name="isVnetImagePullEnabled"> To enable pulling image over Virtual Network. </param>
        /// <param name="isVnetContentShareEnabled"> To enable accessing content over virtual network. </param>
        /// <param name="isVnetBackupRestoreEnabled"> To enable Backup and Restore operations over virtual network. </param>
        /// <param name="siteConfig"> Configuration of an App Service app. This property is not returned in response to normal create and read requests since it may contain sensitive information. </param>
        /// <param name="functionAppConfig"> Configuration specific of the Azure Function app. </param>
        /// <param name="daprConfig"> Dapr configuration of the app. </param>
        /// <param name="workloadProfileName"> Workload profile name for function app to execute on. </param>
        /// <param name="resourceConfig"> Function app resource requirements. </param>
        /// <param name="trafficManagerHostNames"> Azure Traffic Manager hostnames associated with the app. Read-only. </param>
        /// <param name="isScmSiteAlsoStopped"> &lt;code&gt;true&lt;/code&gt; to stop SCM (KUDU) site when the app is stopped; otherwise, &lt;code&gt;false&lt;/code&gt;. The default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="targetSwapSlot"> Specifies which deployment slot this app will swap into. Read-only. </param>
        /// <param name="hostingEnvironmentProfile"> App Service Environment to use for the app. </param>
        /// <param name="isClientAffinityEnabled"> &lt;code&gt;true&lt;/code&gt; to enable client affinity; &lt;code&gt;false&lt;/code&gt; to stop sending session affinity cookies, which route client requests in the same session to the same instance. Default is &lt;code&gt;true&lt;/code&gt;. </param>
        /// <param name="isClientCertEnabled"> &lt;code&gt;true&lt;/code&gt; to enable client certificate authentication (TLS mutual authentication); otherwise, &lt;code&gt;false&lt;/code&gt;. Default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="clientCertMode">
        /// This composes with ClientCertEnabled setting.
        /// <list type="bullet"><item><description>ClientCertEnabled: false means ClientCert is ignored.</description></item><item><description>ClientCertEnabled: true and ClientCertMode: Required means ClientCert is required.</description></item><item><description>ClientCertEnabled: true and ClientCertMode: Optional means ClientCert is optional or accepted.</description></item></list>
        /// </param>
        /// <param name="clientCertExclusionPaths"> client certificate authentication comma-separated exclusion paths. </param>
        /// <param name="isHostNameDisabled">
        /// &lt;code&gt;true&lt;/code&gt; to disable the public hostnames of the app; otherwise, &lt;code&gt;false&lt;/code&gt;.
        /// If &lt;code&gt;true&lt;/code&gt;, the app is only accessible via API management process.
        /// </param>
        /// <param name="customDomainVerificationId"> Unique identifier that verifies the custom domains assigned to the app. Customer will add this id to a txt record for verification. </param>
        /// <param name="outboundIPAddresses"> List of IP addresses that the app uses for outbound connections (e.g. database access). Includes VIPs from tenants that site can be hosted with current settings. Read-only. </param>
        /// <param name="possibleOutboundIPAddresses"> List of IP addresses that the app uses for outbound connections (e.g. database access). Includes VIPs from all tenants except dataComponent. Read-only. </param>
        /// <param name="containerSize"> Size of the function container. </param>
        /// <param name="dailyMemoryTimeQuota"> Maximum allowed daily memory-time quota (applicable on dynamic apps only). </param>
        /// <param name="suspendOn"> App suspended till in case memory-time quota is exceeded. </param>
        /// <param name="maxNumberOfWorkers">
        /// Maximum number of workers.
        /// This only applies to Functions container.
        /// </param>
        /// <param name="cloningInfo"> If specified during app creation, the app is cloned from a source app. </param>
        /// <param name="resourceGroup"> Name of the resource group the app belongs to. Read-only. </param>
        /// <param name="isDefaultContainer"> &lt;code&gt;true&lt;/code&gt; if the app is a default container; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name="defaultHostName"> Default hostname of the app. Read-only. </param>
        /// <param name="slotSwapStatus"> Status of the last deployment slot swap operation. </param>
        /// <param name="isHttpsOnly">
        /// HttpsOnly: configures a web site to accept only https requests. Issues redirect for
        /// http requests
        /// </param>
        /// <param name="redundancyMode"> Site redundancy mode. </param>
        /// <param name="inProgressOperationId"> Specifies an operation id if this site has a pending operation. </param>
        /// <param name="publicNetworkAccess"> Property to allow or block all public traffic. Allowed Values: 'Enabled', 'Disabled' or an empty string. </param>
        /// <param name="isStorageAccountRequired"> Checks if Customer provided storage account is required. </param>
        /// <param name="keyVaultReferenceIdentity"> Identity to use for Key Vault Reference authentication. </param>
        /// <param name="virtualNetworkSubnetId">
        /// Azure Resource Manager ID of the Virtual network and subnet to be joined by Regional VNET Integration.
        /// This must be of the form /subscriptions/{subscriptionName}/resourceGroups/{resourceGroupName}/providers/Microsoft.Network/virtualNetworks/{vnetName}/subnets/{subnetName}
        /// </param>
        /// <param name="managedEnvironmentId"> Azure Resource Manager ID of the customer's selected Managed Environment on which to host this app. This must be of the form /subscriptions/{subscriptionId}/resourceGroups/{resourceGroup}/providers/Microsoft.App/managedEnvironments/{managedEnvironmentName}. </param>
        /// <param name="kind"> Kind of resource. If the resource is an app, you can refer to https://github.com/Azure/app-service-linux-docs/blob/master/Things_You_Should_Know/kind_property.md#app-service-resource-kind-reference for details supported values for kind. </param>
        /// <returns> A new <see cref="AppService.WebSiteData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static WebSiteData WebSiteData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, ManagedServiceIdentity identity, ExtendedLocation extendedLocation, string state, IEnumerable<string> hostNames, string repositorySiteName, AppServiceUsageState? usageState, bool? isEnabled, IEnumerable<string> enabledHostNames, WebSiteAvailabilityState? availabilityState, IEnumerable<HostNameSslState> hostNameSslStates, ResourceIdentifier appServicePlanId, bool? isReserved, bool? isXenon, bool? isHyperV, DateTimeOffset? lastModifiedTimeUtc, SiteDnsConfig dnsConfiguration, bool? isVnetRouteAllEnabled, bool? isVnetImagePullEnabled, bool? isVnetContentShareEnabled, bool? isVnetBackupRestoreEnabled, SiteConfigProperties siteConfig, FunctionAppConfig functionAppConfig, AppDaprConfig daprConfig, string workloadProfileName, FunctionAppResourceConfig resourceConfig, IEnumerable<string> trafficManagerHostNames, bool? isScmSiteAlsoStopped, string targetSwapSlot, HostingEnvironmentProfile hostingEnvironmentProfile, bool? isClientAffinityEnabled, bool? isClientCertEnabled, ClientCertMode? clientCertMode, string clientCertExclusionPaths, bool? isHostNameDisabled, string customDomainVerificationId, string outboundIPAddresses, string possibleOutboundIPAddresses, int? containerSize, int? dailyMemoryTimeQuota, DateTimeOffset? suspendOn, int? maxNumberOfWorkers, CloningInfo cloningInfo, string resourceGroup, bool? isDefaultContainer, string defaultHostName, SlotSwapStatus slotSwapStatus, bool? isHttpsOnly, RedundancyMode? redundancyMode, Guid? inProgressOperationId, string publicNetworkAccess, bool? isStorageAccountRequired, string keyVaultReferenceIdentity, ResourceIdentifier virtualNetworkSubnetId, string managedEnvironmentId, string kind)
        {
            return WebSiteData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                state,
                hostNames,
                repositorySiteName,
                usageState,
                isEnabled,
                default,
                enabledHostNames,
                availabilityState,
                hostNameSslStates,
                appServicePlanId,
                isReserved,
                isXenon,
                isHyperV,
                lastModifiedTimeUtc,
                dnsConfiguration,
                isVnetRouteAllEnabled is null && isVnetImagePullEnabled is null && isVnetContentShareEnabled is null && isVnetBackupRestoreEnabled is null
                    ? default
                    : new OutboundVnetRouting(
                        isAllTrafficEnabled: isVnetRouteAllEnabled,
                        isApplicationTrafficEnabled: default,
                        isContentShareTrafficEnabled: isVnetContentShareEnabled,
                        isImagePullTrafficEnabled: isVnetImagePullEnabled,
                        isBackupRestoreTrafficEnabled: isVnetBackupRestoreEnabled,
                        isManagedIdentityTrafficEnabled: default,
                        additionalBinaryDataProperties: default),
                siteConfig,
                functionAppConfig,
                daprConfig,
                default,
                workloadProfileName,
                resourceConfig,
                trafficManagerHostNames,
                isScmSiteAlsoStopped,
                targetSwapSlot,
                hostingEnvironmentProfile,
                isClientAffinityEnabled,
                default,
                default,
                isClientCertEnabled,
                clientCertMode,
                clientCertExclusionPaths,
                default,
                default,
                default,
                isHostNameDisabled,
                customDomainVerificationId,
                outboundIPAddresses,
                possibleOutboundIPAddresses,
                containerSize,
                dailyMemoryTimeQuota,
                suspendOn,
                maxNumberOfWorkers,
                cloningInfo,
                resourceGroup,
                isDefaultContainer,
                defaultHostName,
                slotSwapStatus,
                isHttpsOnly,
                redundancyMode,
                inProgressOperationId,
                publicNetworkAccess,
                isStorageAccountRequired,
                keyVaultReferenceIdentity,
                default,
                virtualNetworkSubnetId,
                managedEnvironmentId,
                default,
                default,
                identity,
                extendedLocation,
                kind);
        }

        /// <summary> App Service plan. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="sku"> Description of a SKU for a scalable resource. </param>
        /// <param name="extendedLocation"> Extended Location. </param>
        /// <param name="kind"> Kind of resource. If the resource is an app, you can refer to https://github.com/Azure/app-service-linux-docs/blob/master/Things_You_Should_Know/kind_property.md#app-service-resource-kind-reference for details supported values for kind. </param>
        /// <param name="identity"> Managed service identity. </param>
        /// <param name="workerTierName"> Target worker tier assigned to the App Service plan. </param>
        /// <param name="status"> App Service plan status. </param>
        /// <param name="subscription"> App Service plan subscription. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the App Service plan. </param>
        /// <param name="maximumNumberOfWorkers"> Maximum number of instances that can be assigned to this App Service plan. </param>
        /// <param name="numberOfWorkers"> The number of instances that are assigned to this App Service plan. </param>
        /// <param name="geoRegion"> Geographical location for the App Service plan. </param>
        /// <param name="isPerSiteScaling">
        /// If &lt;code&gt;true&lt;/code&gt;, apps assigned to this App Service plan can be scaled independently.
        /// If &lt;code&gt;false&lt;/code&gt;, apps assigned to this App Service plan will scale to all instances of the plan.
        /// </param>
        /// <param name="isElasticScaleEnabled"> ServerFarm supports ElasticScale. Apps in this plan will scale as if the ServerFarm was ElasticPremium sku. </param>
        /// <param name="maximumElasticWorkerCount"> Maximum number of total workers allowed for this ElasticScaleEnabled App Service Plan. </param>
        /// <param name="numberOfSites"> Number of apps assigned to this App Service plan. </param>
        /// <param name="isSpot"> If &lt;code&gt;true&lt;/code&gt;, this App Service Plan owns spot instances. </param>
        /// <param name="spotExpireOn"> The time when the server farm expires. Valid only if it is a spot server farm. </param>
        /// <param name="freeOfferExpireOn"> The time when the server farm free offer expires. </param>
        /// <param name="resourceGroup"> Resource group of the App Service plan. </param>
        /// <param name="isReserved"> If Linux app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isXenon"> Obsolete: If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isHyperV"> If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="targetWorkerCount"> Scaling worker count. </param>
        /// <param name="targetWorkerSizeId"> Scaling worker size ID. </param>
        /// <param name="provisioningState"> Provisioning state of the App Service Plan. </param>
        /// <param name="kubeEnvironmentProfile"> Specification for the Kubernetes Environment to use for the App Service plan. </param>
        /// <param name="isZoneRedundant">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will perform availability zone balancing.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will not perform availability zone balancing.
        /// </param>
        /// <param name="isAsyncScalingEnabled">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will attempt to scale asynchronously if there are insufficient workers to scale synchronously.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will only attempt sync scaling.
        /// </param>
        /// <param name="planDefaultIdentity"> Identity to use by platform for various features and integrations using managed identity. </param>
        /// <param name="isCustomMode"> Whether this server farm is in custom mode. </param>
        /// <param name="registryAdapters"> Registry adapters associated with this App Service plan. </param>
        /// <param name="installScripts"> Install scripts associated with this App Service plan. </param>
        /// <param name="virtualNetworkSubnetId"> Azure Resource Manager ID of the Virtual network and subnet to be joined by Regional VNET Integration. This must be of the form /subscriptions/{subscriptionName}/resourceGroups/{resourceGroupName}/providers/Microsoft.Network/virtualNetworks/{vnetName}/subnets/{subnetName}. </param>
        /// <param name="storageMounts"> Storage mounts associated with this App Service plan. </param>
        /// <param name="rdpEnabled">
        /// If &lt;code&gt;true&lt;/code&gt;, RDP access is enabled for this App Service plan. Only applicable for IsCustomMode ASPs.
        /// If &lt;code&gt;false&lt;/code&gt;, RDP access is disabled.
        /// </param>
        /// <returns> A new <see cref="AppService.AppServicePlanData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static AppServicePlanData AppServicePlanData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, AppServiceSkuDescription sku, ExtendedLocation extendedLocation, string kind, ManagedServiceIdentity identity, string workerTierName, AppServicePlanStatus? status, string subscription, HostingEnvironmentProfile hostingEnvironmentProfile, int? maximumNumberOfWorkers, int? numberOfWorkers, string geoRegion, bool? isPerSiteScaling, bool? isElasticScaleEnabled, int? maximumElasticWorkerCount, int? numberOfSites, bool? isSpot, DateTimeOffset? spotExpireOn, DateTimeOffset? freeOfferExpireOn, string resourceGroup, bool? isReserved, bool? isXenon, bool? isHyperV, int? targetWorkerCount, int? targetWorkerSizeId, ProvisioningState? provisioningState, KubeEnvironmentProfile kubeEnvironmentProfile, bool? isZoneRedundant, bool? isAsyncScalingEnabled, DefaultIdentity planDefaultIdentity, bool? isCustomMode, IEnumerable<RegistryAdapter> registryAdapters, IEnumerable<InstallScript> installScripts, string virtualNetworkSubnetId, IEnumerable<StorageMount> storageMounts, bool? rdpEnabled)
        {
            return AppServicePlanData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                workerTierName,
                status,
                subscription,
                hostingEnvironmentProfile,
                maximumNumberOfWorkers,
                numberOfWorkers,
                geoRegion,
                isPerSiteScaling,
                isElasticScaleEnabled,
                maximumElasticWorkerCount,
                numberOfSites,
                isSpot,
                spotExpireOn,
                freeOfferExpireOn,
                resourceGroup,
                isReserved,
                isXenon,
                isHyperV,
                targetWorkerCount,
                targetWorkerSizeId,
                provisioningState,
                kubeEnvironmentProfile,
                isZoneRedundant,
                isAsyncScalingEnabled,
                planDefaultIdentity,
                isCustomMode,
                registryAdapters,
                installScripts,
                storageMounts,
                rdpEnabled,
                virtualNetworkSubnetId,
                sku,
                extendedLocation,
                kind,
                identity);
        }

        /// <summary> App Service plan. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="sku"> Description of a SKU for a scalable resource. </param>
        /// <param name="extendedLocation"> Extended Location. </param>
        /// <param name="workerTierName"> Target worker tier assigned to the App Service plan. </param>
        /// <param name="status"> App Service plan status. </param>
        /// <param name="subscription"> App Service plan subscription. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the App Service plan. </param>
        /// <param name="maximumNumberOfWorkers"> Maximum number of instances that can be assigned to this App Service plan. </param>
        /// <param name="numberOfWorkers"> The number of instances that are assigned to this App Service plan. </param>
        /// <param name="geoRegion"> Geographical location for the App Service plan. </param>
        /// <param name="isPerSiteScaling">
        /// If &lt;code&gt;true&lt;/code&gt;, apps assigned to this App Service plan can be scaled independently.
        /// If &lt;code&gt;false&lt;/code&gt;, apps assigned to this App Service plan will scale to all instances of the plan.
        /// </param>
        /// <param name="isElasticScaleEnabled"> ServerFarm supports ElasticScale. Apps in this plan will scale as if the ServerFarm was ElasticPremium sku. </param>
        /// <param name="maximumElasticWorkerCount"> Maximum number of total workers allowed for this ElasticScaleEnabled App Service Plan. </param>
        /// <param name="numberOfSites"> Number of apps assigned to this App Service plan. </param>
        /// <param name="isSpot"> If &lt;code&gt;true&lt;/code&gt;, this App Service Plan owns spot instances. </param>
        /// <param name="spotExpireOn"> The time when the server farm expires. Valid only if it is a spot server farm. </param>
        /// <param name="freeOfferExpireOn"> The time when the server farm free offer expires. </param>
        /// <param name="resourceGroup"> Resource group of the App Service plan. </param>
        /// <param name="isReserved"> If Linux app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isXenon"> Obsolete: If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isHyperV"> If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="targetWorkerCount"> Scaling worker count. </param>
        /// <param name="targetWorkerSizeId"> Scaling worker size ID. </param>
        /// <param name="provisioningState"> Provisioning state of the App Service Plan. </param>
        /// <param name="kubeEnvironmentProfile"> Specification for the Kubernetes Environment to use for the App Service plan. </param>
        /// <param name="isZoneRedundant">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will perform availability zone balancing.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will not perform availability zone balancing.
        /// </param>
        /// <param name="isAsyncScalingEnabled">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will attempt to scale asynchronously if there are insufficient workers to scale synchronously.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will only attempt sync scaling.
        /// </param>
        /// <param name="kind"> Kind of resource. If the resource is an app, you can refer to https://github.com/Azure/app-service-linux-docs/blob/master/Things_You_Should_Know/kind_property.md#app-service-resource-kind-reference for details supported values for kind. </param>
        /// <returns> A new <see cref="AppService.AppServicePlanData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static AppServicePlanData AppServicePlanData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, AppServiceSkuDescription sku, ExtendedLocation extendedLocation, string workerTierName, AppServicePlanStatus? status, string subscription, HostingEnvironmentProfile hostingEnvironmentProfile, int? maximumNumberOfWorkers, int? numberOfWorkers, string geoRegion, bool? isPerSiteScaling, bool? isElasticScaleEnabled, int? maximumElasticWorkerCount, int? numberOfSites, bool? isSpot, DateTimeOffset? spotExpireOn, DateTimeOffset? freeOfferExpireOn, string resourceGroup, bool? isReserved, bool? isXenon, bool? isHyperV, int? targetWorkerCount, int? targetWorkerSizeId, ProvisioningState? provisioningState, KubeEnvironmentProfile kubeEnvironmentProfile, bool? isZoneRedundant, bool? isAsyncScalingEnabled, string kind)
        {
            return AppServicePlanData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                workerTierName,
                status,
                subscription,
                hostingEnvironmentProfile,
                maximumNumberOfWorkers,
                numberOfWorkers,
                geoRegion,
                isPerSiteScaling,
                isElasticScaleEnabled,
                maximumElasticWorkerCount,
                numberOfSites,
                isSpot,
                spotExpireOn,
                freeOfferExpireOn,
                resourceGroup,
                isReserved,
                isXenon,
                isHyperV,
                targetWorkerCount,
                targetWorkerSizeId,
                provisioningState,
                kubeEnvironmentProfile,
                isZoneRedundant,
                isAsyncScalingEnabled,
                default,
                default,
                default,
                default,
                default,
                default,
                default,
                sku,
                extendedLocation,
                kind,
                default);
        }

        /// <summary> App Service plan. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="sku"> Description of a SKU for a scalable resource. </param>
        /// <param name="extendedLocation"> Extended Location. </param>
        /// <param name="workerTierName"> Target worker tier assigned to the App Service plan. </param>
        /// <param name="status"> App Service plan status. </param>
        /// <param name="subscription"> App Service plan subscription. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the App Service plan. </param>
        /// <param name="maximumNumberOfWorkers"> Maximum number of instances that can be assigned to this App Service plan. </param>
        /// <param name="numberOfWorkers"> The number of instances that are assigned to this App Service plan. </param>
        /// <param name="geoRegion"> Geographical location for the App Service plan. </param>
        /// <param name="isPerSiteScaling">
        /// If &lt;code&gt;true&lt;/code&gt;, apps assigned to this App Service plan can be scaled independently.
        /// If &lt;code&gt;false&lt;/code&gt;, apps assigned to this App Service plan will scale to all instances of the plan.
        /// </param>
        /// <param name="isElasticScaleEnabled"> ServerFarm supports ElasticScale. Apps in this plan will scale as if the ServerFarm was ElasticPremium sku. </param>
        /// <param name="maximumElasticWorkerCount"> Maximum number of total workers allowed for this ElasticScaleEnabled App Service Plan. </param>
        /// <param name="numberOfSites"> Number of apps assigned to this App Service plan. </param>
        /// <param name="isSpot"> If &lt;code&gt;true&lt;/code&gt;, this App Service Plan owns spot instances. </param>
        /// <param name="spotExpireOn"> The time when the server farm expires. Valid only if it is a spot server farm. </param>
        /// <param name="freeOfferExpireOn"> The time when the server farm free offer expires. </param>
        /// <param name="resourceGroup"> Resource group of the App Service plan. </param>
        /// <param name="isReserved"> If Linux app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isXenon"> Obsolete: If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isHyperV"> If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="targetWorkerCount"> Scaling worker count. </param>
        /// <param name="targetWorkerSizeId"> Scaling worker size ID. </param>
        /// <param name="provisioningState"> Provisioning state of the App Service Plan. </param>
        /// <param name="kubeEnvironmentProfile"> Specification for the Kubernetes Environment to use for the App Service plan. </param>
        /// <param name="isZoneRedundant">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will perform availability zone balancing.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will not perform availability zone balancing.
        /// </param>
        /// <param name="kind"> Kind of resource. If the resource is an app, you can refer to https://github.com/Azure/app-service-linux-docs/blob/master/Things_You_Should_Know/kind_property.md#app-service-resource-kind-reference for details supported values for kind. </param>
        /// <returns> A new <see cref="AppService.AppServicePlanData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static AppServicePlanData AppServicePlanData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, AppServiceSkuDescription sku, ExtendedLocation extendedLocation, string workerTierName, AppServicePlanStatus? status, string subscription, HostingEnvironmentProfile hostingEnvironmentProfile, int? maximumNumberOfWorkers, int? numberOfWorkers, string geoRegion, bool? isPerSiteScaling, bool? isElasticScaleEnabled, int? maximumElasticWorkerCount, int? numberOfSites, bool? isSpot, DateTimeOffset? spotExpireOn, DateTimeOffset? freeOfferExpireOn, string resourceGroup, bool? isReserved, bool? isXenon, bool? isHyperV, int? targetWorkerCount, int? targetWorkerSizeId, ProvisioningState? provisioningState, KubeEnvironmentProfile kubeEnvironmentProfile, bool? isZoneRedundant, string kind)
        {
            return AppServicePlanData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                workerTierName,
                status,
                subscription,
                hostingEnvironmentProfile,
                maximumNumberOfWorkers,
                numberOfWorkers,
                geoRegion,
                isPerSiteScaling,
                isElasticScaleEnabled,
                maximumElasticWorkerCount,
                numberOfSites,
                isSpot,
                spotExpireOn,
                freeOfferExpireOn,
                resourceGroup,
                isReserved,
                isXenon,
                isHyperV,
                targetWorkerCount,
                targetWorkerSizeId,
                provisioningState,
                kubeEnvironmentProfile,
                isZoneRedundant,
                default,
                default,
                default,
                default,
                default,
                default,
                default,
                default,
                sku,
                extendedLocation,
                kind,
                default);
        }

        /// <summary> ARM resource for a app service plan. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="identity"> Managed service identity. </param>
        /// <param name="workerTierName"> Target worker tier assigned to the App Service plan. </param>
        /// <param name="status"> App Service plan status. </param>
        /// <param name="subscription"> App Service plan subscription. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the App Service plan. </param>
        /// <param name="maximumNumberOfWorkers"> Maximum number of instances that can be assigned to this App Service plan. </param>
        /// <param name="numberOfWorkers"> The number of instances that are assigned to this App Service plan. </param>
        /// <param name="geoRegion"> Geographical location for the App Service plan. </param>
        /// <param name="isPerSiteScaling">
        /// If &lt;code&gt;true&lt;/code&gt;, apps assigned to this App Service plan can be scaled independently.
        /// If &lt;code&gt;false&lt;/code&gt;, apps assigned to this App Service plan will scale to all instances of the plan.
        /// </param>
        /// <param name="isElasticScaleEnabled"> ServerFarm supports ElasticScale. Apps in this plan will scale as if the ServerFarm was ElasticPremium sku. </param>
        /// <param name="maximumElasticWorkerCount"> Maximum number of total workers allowed for this ElasticScaleEnabled App Service Plan. </param>
        /// <param name="numberOfSites"> Number of apps assigned to this App Service plan. </param>
        /// <param name="isSpot"> If &lt;code&gt;true&lt;/code&gt;, this App Service Plan owns spot instances. </param>
        /// <param name="spotExpirationOn"> The time when the server farm expires. Valid only if it is a spot server farm. </param>
        /// <param name="freeOfferExpirationOn"> The time when the server farm free offer expires. </param>
        /// <param name="resourceGroup"> Resource group of the App Service plan. </param>
        /// <param name="isReserved"> If Linux app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isXenon"> Obsolete: If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isHyperV"> If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="targetWorkerCount"> Scaling worker count. </param>
        /// <param name="targetWorkerSizeId"> Scaling worker size ID. </param>
        /// <param name="provisioningState"> Provisioning state of the App Service Plan. </param>
        /// <param name="kubeEnvironmentProfile"> Specification for the Kubernetes Environment to use for the App Service plan. </param>
        /// <param name="isZoneRedundant">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will perform availability zone balancing.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will not perform availability zone balancing.
        /// </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="Models.AppServicePlanPatch"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static AppServicePlanPatch AppServicePlanPatch(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, ManagedServiceIdentity identity, string workerTierName, AppServicePlanStatus? status, string subscription, HostingEnvironmentProfile hostingEnvironmentProfile, int? maximumNumberOfWorkers, int? numberOfWorkers, string geoRegion, bool? isPerSiteScaling, bool? isElasticScaleEnabled, int? maximumElasticWorkerCount, int? numberOfSites, bool? isSpot, DateTimeOffset? spotExpirationOn, DateTimeOffset? freeOfferExpirationOn, string resourceGroup, bool? isReserved, bool? isXenon, bool? isHyperV, int? targetWorkerCount, int? targetWorkerSizeId, ProvisioningState? provisioningState, KubeEnvironmentProfile kubeEnvironmentProfile, bool? isZoneRedundant, string kind)
        {
            return AppServicePlanPatch(
                id,
                name,
                resourceType,
                systemData,
                workerTierName,
                status,
                subscription,
                hostingEnvironmentProfile,
                maximumNumberOfWorkers,
                numberOfWorkers,
                geoRegion,
                isPerSiteScaling,
                isElasticScaleEnabled,
                maximumElasticWorkerCount,
                numberOfSites,
                isSpot,
                spotExpirationOn,
                freeOfferExpirationOn,
                resourceGroup,
                isReserved,
                isXenon,
                isHyperV,
                targetWorkerCount,
                targetWorkerSizeId,
                provisioningState,
                kubeEnvironmentProfile,
                isZoneRedundant,
                identity,
                kind);
        }

        /// <summary> ARM resource for a app service plan. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="workerTierName"> Target worker tier assigned to the App Service plan. </param>
        /// <param name="status"> App Service plan status. </param>
        /// <param name="subscription"> App Service plan subscription. </param>
        /// <param name="hostingEnvironmentProfile"> Specification for the App Service Environment to use for the App Service plan. </param>
        /// <param name="maximumNumberOfWorkers"> Maximum number of instances that can be assigned to this App Service plan. </param>
        /// <param name="numberOfWorkers"> The number of instances that are assigned to this App Service plan. </param>
        /// <param name="geoRegion"> Geographical location for the App Service plan. </param>
        /// <param name="isPerSiteScaling">
        /// If &lt;code&gt;true&lt;/code&gt;, apps assigned to this App Service plan can be scaled independently.
        /// If &lt;code&gt;false&lt;/code&gt;, apps assigned to this App Service plan will scale to all instances of the plan.
        /// </param>
        /// <param name="isElasticScaleEnabled"> ServerFarm supports ElasticScale. Apps in this plan will scale as if the ServerFarm was ElasticPremium sku. </param>
        /// <param name="maximumElasticWorkerCount"> Maximum number of total workers allowed for this ElasticScaleEnabled App Service Plan. </param>
        /// <param name="numberOfSites"> Number of apps assigned to this App Service plan. </param>
        /// <param name="isSpot"> If &lt;code&gt;true&lt;/code&gt;, this App Service Plan owns spot instances. </param>
        /// <param name="spotExpirationOn"> The time when the server farm expires. Valid only if it is a spot server farm. </param>
        /// <param name="freeOfferExpirationOn"> The time when the server farm free offer expires. </param>
        /// <param name="resourceGroup"> Resource group of the App Service plan. </param>
        /// <param name="isReserved"> If Linux app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isXenon"> Obsolete: If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="isHyperV"> If Hyper-V container app service plan &lt;code&gt;true&lt;/code&gt;, &lt;code&gt;false&lt;/code&gt; otherwise. </param>
        /// <param name="targetWorkerCount"> Scaling worker count. </param>
        /// <param name="targetWorkerSizeId"> Scaling worker size ID. </param>
        /// <param name="provisioningState"> Provisioning state of the App Service Plan. </param>
        /// <param name="kubeEnvironmentProfile"> Specification for the Kubernetes Environment to use for the App Service plan. </param>
        /// <param name="isZoneRedundant">
        /// If &lt;code&gt;true&lt;/code&gt;, this App Service Plan will perform availability zone balancing.
        /// If &lt;code&gt;false&lt;/code&gt;, this App Service Plan will not perform availability zone balancing.
        /// </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <returns> A new <see cref="Models.AppServicePlanPatch"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static AppServicePlanPatch AppServicePlanPatch(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string workerTierName, AppServicePlanStatus? status, string subscription, HostingEnvironmentProfile hostingEnvironmentProfile, int? maximumNumberOfWorkers, int? numberOfWorkers, string geoRegion, bool? isPerSiteScaling, bool? isElasticScaleEnabled, int? maximumElasticWorkerCount, int? numberOfSites, bool? isSpot, DateTimeOffset? spotExpirationOn, DateTimeOffset? freeOfferExpirationOn, string resourceGroup, bool? isReserved, bool? isXenon, bool? isHyperV, int? targetWorkerCount, int? targetWorkerSizeId, ProvisioningState? provisioningState, KubeEnvironmentProfile kubeEnvironmentProfile, bool? isZoneRedundant, string kind)
        {
            return AppServicePlanPatch(
                id,
                name,
                resourceType,
                systemData,
                workerTierName,
                status,
                subscription,
                hostingEnvironmentProfile,
                maximumNumberOfWorkers,
                numberOfWorkers,
                geoRegion,
                isPerSiteScaling,
                isElasticScaleEnabled,
                maximumElasticWorkerCount,
                numberOfSites,
                isSpot,
                spotExpirationOn,
                freeOfferExpirationOn,
                resourceGroup,
                isReserved,
                isXenon,
                isHyperV,
                targetWorkerCount,
                targetWorkerSizeId,
                provisioningState,
                kubeEnvironmentProfile,
                isZoneRedundant,
                default,
                kind);
        }

        /// <summary> User credentials used for publishing activity. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="status"> Deployment status. </param>
        /// <param name="message"> Details about deployment status. </param>
        /// <param name="author"> Who authored the deployment. </param>
        /// <param name="deployer"> Who performed the deployment. </param>
        /// <param name="authorEmail"> Author email. </param>
        /// <param name="startOn"> Gets the start time. </param>
        /// <param name="endOn"> Gets the end time. </param>
        /// <param name="isActive"> True if deployment is currently active, false if completed and null if not started. </param>
        /// <param name="details"> Details on deployment. </param>
        /// <returns> A new <see cref="AppService.WebAppDeploymentData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static WebAppDeploymentData WebAppDeploymentData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, int? status, string message, string author, string deployer, string authorEmail, DateTimeOffset? startOn, DateTimeOffset? endOn, bool? isActive, string details)
        {
            return WebAppDeploymentData(
                id,
                name,
                resourceType,
                systemData,
                status,
                message,
                author,
                deployer,
                authorEmail,
                startOn,
                endOn,
                isActive,
                details,
                kind);
        }

        /// <summary> MSDeploy ARM response. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="deployer"> Username of deployer. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="startOn"> Gets the start time. </param>
        /// <param name="endOn"> Gets the end time. </param>
        /// <param name="isComplete"> Whether the deployment operation has completed. </param>
        /// <returns> A new <see cref="AppService.MSDeployStatusData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static MSDeployStatusData MSDeployStatusData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string deployer, MSDeployProvisioningState? provisioningState, DateTimeOffset? startOn, DateTimeOffset? endOn, bool? isComplete)
        {
            return MSDeployStatusData(
                id,
                name,
                resourceType,
                systemData,
                deployer,
                provisioningState,
                startOn,
                endOn,
                isComplete,
                kind);
        }

        /// <summary> The workflow run. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="waitEndOn"> Gets the wait end time. </param>
        /// <param name="startOn"> Gets the start time. </param>
        /// <param name="endOn"> Gets the end time. </param>
        /// <param name="status"> Gets the status. </param>
        /// <param name="code"> Gets the code. </param>
        /// <param name="error"> Gets the error. </param>
        /// <param name="correlationId"> Gets the correlation id. </param>
        /// <param name="correlationClientTrackingId"> The client tracking id. </param>
        /// <param name="workflow"> Gets the reference to workflow version. </param>
        /// <param name="trigger"> Gets the fired trigger. </param>
        /// <param name="outputs"> Gets the outputs. </param>
        /// <param name="response"> Gets the response of the flow run. </param>
        /// <returns> A new <see cref="AppService.WorkflowRunData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static WorkflowRunData WorkflowRunData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, DateTimeOffset? waitEndOn, DateTimeOffset? startOn, DateTimeOffset? endOn, WorkflowStatus? status, string code, BinaryData error, string correlationId, string correlationClientTrackingId, WorkflowResourceReference workflow, WorkflowRunTrigger trigger, IReadOnlyDictionary<string, WorkflowOutputContent> outputs, WorkflowRunTrigger response)
        {
            return WorkflowRunData(
                id,
                name,
                resourceType,
                systemData,
                waitEndOn,
                startOn,
                endOn,
                status,
                code,
                error,
                correlationId,
                workflow,
                trigger,
                outputs,
                response,
                correlationClientTrackingId);
        }

        /// <summary> The workflow trigger history. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="startOn"> Gets the start time. </param>
        /// <param name="endOn"> Gets the end time. </param>
        /// <param name="scheduledOn"> The scheduled time. </param>
        /// <param name="status"> Gets the status. </param>
        /// <param name="code"> Gets the code. </param>
        /// <param name="error"> Gets the error. </param>
        /// <param name="trackingId"> Gets the tracking id. </param>
        /// <param name="correlationClientTrackingId"> The client tracking id. </param>
        /// <param name="inputsLink"> Gets the link to input parameters. </param>
        /// <param name="outputsLink"> Gets the link to output parameters. </param>
        /// <param name="isFired"> The value indicating whether trigger was fired. </param>
        /// <param name="run"> Gets the reference to workflow run. </param>
        /// <returns> A new <see cref="AppService.WorkflowTriggerHistoryData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static WorkflowTriggerHistoryData WorkflowTriggerHistoryData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, DateTimeOffset? startOn, DateTimeOffset? endOn, DateTimeOffset? scheduledOn, WorkflowStatus? status, string code, BinaryData error, string trackingId, string correlationClientTrackingId, WebAppContentLink inputsLink, WebAppContentLink outputsLink, bool? isFired, WorkflowResourceReference run)
        {
            return WorkflowTriggerHistoryData(
                id,
                name,
                resourceType,
                systemData,
                startOn,
                endOn,
                scheduledOn,
                status,
                code,
                error,
                trackingId,
                inputsLink,
                outputsLink,
                isFired,
                run,
                correlationClientTrackingId);
        }

        /// <summary> Process Information. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="kind"> Kind of resource. </param>
        /// <param name="identifier"> ARM Identifier for deployment. </param>
        /// <param name="deploymentName"> Deployment name. </param>
        /// <param name="href"> HRef URI. </param>
        /// <param name="minidump"> Minidump URI. </param>
        /// <param name="isProfileRunning"> Is profile running?. </param>
        /// <param name="isIisProfileRunning"> Is the IIS Profile running?. </param>
        /// <param name="iisProfileTimeoutInSeconds"> IIS Profile timeout (seconds). </param>
        /// <param name="parent"> Parent process. </param>
        /// <param name="children"> Child process list. </param>
        /// <param name="processThreads"> Thread list. </param>
        /// <param name="openFileHandles"> List of open files. </param>
        /// <param name="modules"> List of modules. </param>
        /// <param name="fileName"> File name of this process. </param>
        /// <param name="commandLine"> Command line. </param>
        /// <param name="userName"> User name. </param>
        /// <param name="handleCount"> Handle count. </param>
        /// <param name="moduleCount"> Module count. </param>
        /// <param name="threadCount"> Thread count. </param>
        /// <param name="startOn"> Gets the start time. </param>
        /// <param name="totalCpuTime"> Total CPU time. </param>
        /// <param name="userCpuTime"> User CPU time. </param>
        /// <param name="privilegedCpuTime"> Privileged CPU time. </param>
        /// <param name="workingSet"> Working set. </param>
        /// <param name="peakWorkingSet"> Peak working set. </param>
        /// <param name="privateMemory"> Private memory size. </param>
        /// <param name="virtualMemory"> Virtual memory size. </param>
        /// <param name="peakVirtualMemory"> Peak virtual memory usage. </param>
        /// <param name="pagedSystemMemory"> Paged system memory. </param>
        /// <param name="nonPagedSystemMemory"> Non-paged system memory. </param>
        /// <param name="pagedMemory"> Paged memory. </param>
        /// <param name="peakPagedMemory"> Peak paged memory. </param>
        /// <param name="timeStamp"> Time stamp. </param>
        /// <param name="environmentVariables"> List of environment variables. </param>
        /// <param name="isScmSite"> Is this the SCM site?. </param>
        /// <param name="isWebjob"> Is this a Web Job?. </param>
        /// <param name="description"> Description of process. </param>
        /// <returns> A new <see cref="AppService.ProcessInfoData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ProcessInfoData ProcessInfoData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, int? identifier, string deploymentName, string href, string minidump, bool? isProfileRunning, bool? isIisProfileRunning, double? iisProfileTimeoutInSeconds, string parent, IEnumerable<string> children, IEnumerable<WebAppProcessThreadProperties> processThreads, IEnumerable<string> openFileHandles, IEnumerable<ProcessModuleInfoData> modules, string fileName, string commandLine, string userName, int? handleCount, int? moduleCount, int? threadCount, DateTimeOffset? startOn, string totalCpuTime, string userCpuTime, string privilegedCpuTime, long? workingSet, long? peakWorkingSet, long? privateMemory, long? virtualMemory, long? peakVirtualMemory, long? pagedSystemMemory, long? nonPagedSystemMemory, long? pagedMemory, long? peakPagedMemory, DateTimeOffset? timeStamp, IDictionary<string, string> environmentVariables, bool? isScmSite, bool? isWebjob, string description)
        {
            return ProcessInfoData(
                id,
                name,
                resourceType,
                systemData,
                identifier,
                deploymentName,
                href,
                minidump,
                isProfileRunning,
                isIisProfileRunning,
                iisProfileTimeoutInSeconds,
                parent,
                children,
                processThreads,
                openFileHandles,
                modules,
                fileName,
                commandLine,
                userName,
                handleCount,
                moduleCount,
                threadCount,
                startOn,
                totalCpuTime,
                userCpuTime,
                privilegedCpuTime,
                workingSet,
                peakWorkingSet,
                privateMemory,
                virtualMemory,
                peakVirtualMemory,
                pagedSystemMemory,
                nonPagedSystemMemory,
                pagedMemory,
                peakPagedMemory,
                timeStamp,
                environmentVariables,
                isScmSite,
                isWebjob,
                description,
                kind);
        }
    }
}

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
    [CodeGenSuppress("ApiKeyVaultReferenceData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(ResolveStatus?), typeof(string), typeof(string), typeof(string), typeof(ManagedServiceIdentity), typeof(string), typeof(ConfigReferenceSource?), typeof(string))]
    [CodeGenSuppress("AppServiceVirtualNetworkData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ResourceIdentifier), typeof(string), typeof(string), typeof(IEnumerable<AppServiceVirtualNetworkRoute>), typeof(bool?), typeof(string), typeof(bool?))]
    [CodeGenSuppress("AppServiceWorkerPoolData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(AppServiceSkuDescription), typeof(string), typeof(int?), typeof(ComputeModeOption?), typeof(string), typeof(int?), typeof(IEnumerable<string>))]
    [CodeGenSuppress("DeletedSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("DetectorDefinitionResourceData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(double?), typeof(bool?))]
    [CodeGenSuppress("FunctionEnvelopeData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(BinaryData), typeof(IDictionary<string, string>), typeof(string), typeof(string), typeof(string), typeof(bool?))]
    [CodeGenSuppress("HostNameBindingData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(AppServiceResourceType?), typeof(CustomHostNameDnsRecordType?), typeof(AppServiceHostNameType?), typeof(HostNameBindingSslState?), typeof(string), typeof(string))]
    [CodeGenSuppress("HybridConnectionData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("HybridConnectionLimitData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(int?), typeof(int?))]
    [CodeGenSuppress("KubeEnvironmentData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(ExtendedLocation), typeof(KubeEnvironmentProvisioningState?), typeof(string), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(ArcConfiguration), typeof(AppLogsConfiguration), typeof(ContainerAppsConfiguration), typeof(ResourceIdentifier), typeof(string))]
    [CodeGenSuppress("KubeEnvironmentData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(ExtendedLocation), typeof(string), typeof(KubeEnvironmentProvisioningState?), typeof(string), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(ArcConfiguration), typeof(AppLogsConfiguration), typeof(ContainerAppsConfiguration), typeof(ResourceIdentifier))]
    [CodeGenSuppress("MigrateMySqlStatusData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(AppServiceOperationStatus?), typeof(string), typeof(bool?))]
    [CodeGenSuppress("NetworkFeatureData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(AppServiceVirtualNetworkProperties), typeof(IEnumerable<RelayServiceConnectionEntityData>), typeof(IEnumerable<HybridConnectionData>))]
    [CodeGenSuppress("PrivateAccessData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(bool?), typeof(IEnumerable<PrivateAccessVirtualNetwork>))]
    [CodeGenSuppress("ProcessModuleInfoData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(string))]
    [CodeGenSuppress("PublishingUserData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(Uri))]
    [CodeGenSuppress("RecommendationRuleData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(Guid?), typeof(string), typeof(string), typeof(NotificationLevel?), typeof(RecommendationChannel?), typeof(IEnumerable<string>), typeof(bool?), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("RelayServiceConnectionEntityData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(Uri))]
    [CodeGenSuppress("RemotePrivateEndpointConnection", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ResourceIdentifier), typeof(PrivateLinkConnectionState), typeof(IEnumerable<IPAddress>), typeof(string))]
    [CodeGenSuppress("RemotePrivateEndpointConnectionARMResourceData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ResourceIdentifier), typeof(PrivateLinkConnectionState), typeof(IEnumerable<IPAddress>), typeof(string))]
    [CodeGenSuppress("RemotePrivateEndpointConnectionARMResourceData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(PrivateLinkConnectionState), typeof(IEnumerable<IPAddress>))]
    [CodeGenSuppress("ResourceHealthMetadataData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(bool?))]
    [CodeGenSuppress("SiteExtensionInfoData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(SiteExtensionType?), typeof(string), typeof(string), typeof(string), typeof(Uri), typeof(Uri), typeof(Uri), typeof(Uri), typeof(Uri), typeof(IEnumerable<string>), typeof(string), typeof(DateTimeOffset?), typeof(int?), typeof(bool?), typeof(string), typeof(DateTimeOffset?), typeof(string), typeof(string))]
    [CodeGenSuppress("SiteLogsConfigData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ApplicationLogsConfig), typeof(AppServiceHttpLogsConfig), typeof(bool?), typeof(bool?))]
    [CodeGenSuppress("SitePatchInfo", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ManagedServiceIdentity), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(AppServiceUsageState?), typeof(bool?), typeof(IEnumerable<string>), typeof(WebSiteAvailabilityState?), typeof(IEnumerable<HostNameSslState>), typeof(ResourceIdentifier), typeof(bool?), typeof(bool?), typeof(bool?), typeof(DateTimeOffset?), typeof(SiteDnsConfig), typeof(SiteConfigProperties), typeof(IEnumerable<string>), typeof(bool?), typeof(string), typeof(HostingEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(bool?), typeof(ClientCertMode?), typeof(string), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(int?), typeof(DateTimeOffset?), typeof(int?), typeof(CloningInfo), typeof(string), typeof(bool?), typeof(string), typeof(SlotSwapStatus), typeof(bool?), typeof(RedundancyMode?), typeof(Guid?), typeof(string), typeof(bool?), typeof(string), typeof(ResourceIdentifier), typeof(string))]
    [CodeGenSuppress("SiteSourceControlData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(Uri), typeof(string), typeof(bool?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(GitHubActionConfiguration))]
    [CodeGenSuppress("SlotConfigNamesResourceData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(IEnumerable<string>))]
    [CodeGenSuppress("StaticSiteBasicAuthPropertyData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(Uri), typeof(string), typeof(IEnumerable<string>), typeof(string))]
    [CodeGenSuppress("StaticSiteBuildData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(StaticSiteBuildStatus?), typeof(IEnumerable<StaticSiteUserProvidedFunctionAppData>), typeof(IEnumerable<StaticSiteLinkedBackendInfo>), typeof(IEnumerable<StaticSiteDatabaseConnectionOverview>))]
    [CodeGenSuppress("StaticSiteCustomDomainOverviewData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(CustomDomainStatus?), typeof(string), typeof(string))]
    [CodeGenSuppress("StaticSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(AppServiceSkuDescription), typeof(ManagedServiceIdentity), typeof(string), typeof(Uri), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(StaticSiteBuildProperties), typeof(IEnumerable<ResponseMessageEnvelopeRemotePrivateEndpointConnection>), typeof(StagingEnvironmentPolicy?), typeof(bool?), typeof(StaticSiteTemplate), typeof(string), typeof(string), typeof(IEnumerable<StaticSiteUserProvidedFunctionAppData>), typeof(IEnumerable<StaticSiteLinkedBackendInfo>), typeof(string), typeof(EnterpriseGradeCdnStatus?), typeof(string), typeof(IEnumerable<StaticSiteDatabaseConnectionOverview>), typeof(string))]
    [CodeGenSuppress("StaticSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(string), typeof(AppServiceSkuDescription), typeof(ManagedServiceIdentity), typeof(string), typeof(Uri), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(StaticSiteBuildProperties), typeof(IEnumerable<ResponseMessageEnvelopeRemotePrivateEndpointConnection>), typeof(StagingEnvironmentPolicy?), typeof(bool?), typeof(StaticSiteTemplate), typeof(string), typeof(string), typeof(IEnumerable<StaticSiteUserProvidedFunctionAppData>), typeof(IEnumerable<StaticSiteLinkedBackendInfo>), typeof(string), typeof(EnterpriseGradeCdnStatus?), typeof(string), typeof(IEnumerable<StaticSiteDatabaseConnectionOverview>))]
    [CodeGenSuppress("StaticSiteDatabaseConnectionData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ResourceIdentifier), typeof(string), typeof(string), typeof(string), typeof(IEnumerable<StaticSiteDatabaseConnectionConfigurationFileOverview>))]
    [CodeGenSuppress("StaticSiteLinkedBackendData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ResourceIdentifier), typeof(string), typeof(DateTimeOffset?), typeof(string))]
    [CodeGenSuppress("StaticSiteUserProvidedFunctionAppData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ResourceIdentifier), typeof(string), typeof(DateTimeOffset?))]
    [CodeGenSuppress("SwiftVirtualNetworkData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ResourceIdentifier), typeof(bool?))]
    [CodeGenSuppress("TriggeredJobHistoryData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(IEnumerable<TriggeredJobRun>))]
    [CodeGenSuppress("TriggeredWebJobData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(TriggeredJobRun), typeof(Uri), typeof(Uri), typeof(string), typeof(Uri), typeof(Uri), typeof(WebJobType?), typeof(string), typeof(bool?), typeof(string), typeof(bool?), typeof(IDictionary<string, BinaryData>))]
    [CodeGenSuppress("WebAppBackupData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(int?), typeof(Uri), typeof(string), typeof(string), typeof(WebAppBackupStatus?), typeof(long?), typeof(DateTimeOffset?), typeof(string), typeof(IEnumerable<AppServiceDatabaseBackupSetting>), typeof(bool?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(long?))]
    [CodeGenSuppress("WebJobData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(Uri), typeof(Uri), typeof(WebJobType?), typeof(string), typeof(bool?), typeof(IDictionary<string, BinaryData>))]
    [CodeGenSuppress("WebSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(ManagedServiceIdentity), typeof(ExtendedLocation), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(AppServiceUsageState?), typeof(bool?), typeof(IEnumerable<string>), typeof(WebSiteAvailabilityState?), typeof(IEnumerable<HostNameSslState>), typeof(ResourceIdentifier), typeof(bool?), typeof(bool?), typeof(bool?), typeof(DateTimeOffset?), typeof(SiteDnsConfig), typeof(OutboundVnetRouting), typeof(SiteConfigProperties), typeof(FunctionAppConfig), typeof(AppDaprConfig), typeof(string), typeof(FunctionAppResourceConfig), typeof(IEnumerable<string>), typeof(bool?), typeof(string), typeof(HostingEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(ClientCertMode?), typeof(string), typeof(AppServiceIPMode?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(int?), typeof(DateTimeOffset?), typeof(int?), typeof(CloningInfo), typeof(string), typeof(bool?), typeof(string), typeof(SlotSwapStatus), typeof(bool?), typeof(RedundancyMode?), typeof(Guid?), typeof(string), typeof(bool?), typeof(string), typeof(AutoGeneratedDomainNameLabelScope?), typeof(ResourceIdentifier), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("WebSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(ManagedServiceIdentity), typeof(ExtendedLocation), typeof(string), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(AppServiceUsageState?), typeof(bool?), typeof(IEnumerable<string>), typeof(WebSiteAvailabilityState?), typeof(IEnumerable<HostNameSslState>), typeof(ResourceIdentifier), typeof(bool?), typeof(bool?), typeof(bool?), typeof(DateTimeOffset?), typeof(SiteDnsConfig), typeof(OutboundVnetRouting), typeof(SiteConfigProperties), typeof(FunctionAppConfig), typeof(AppDaprConfig), typeof(string), typeof(FunctionAppResourceConfig), typeof(IEnumerable<string>), typeof(bool?), typeof(string), typeof(HostingEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(ClientCertMode?), typeof(string), typeof(AppServiceIPMode?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(int?), typeof(DateTimeOffset?), typeof(int?), typeof(CloningInfo), typeof(string), typeof(bool?), typeof(string), typeof(SlotSwapStatus), typeof(bool?), typeof(RedundancyMode?), typeof(Guid?), typeof(string), typeof(bool?), typeof(string), typeof(AutoGeneratedDomainNameLabelScope?), typeof(ResourceIdentifier), typeof(string), typeof(string))]
    [CodeGenSuppress("WebSiteInstanceStatusData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(SiteRuntimeState?), typeof(Uri), typeof(Uri), typeof(Uri), typeof(string), typeof(IDictionary<string, ContainerInfo>), typeof(string))]
    [CodeGenSuppress("WorkflowData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(ManagedServiceIdentity), typeof(WorkflowProvisioningState?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(WorkflowState?), typeof(string), typeof(string), typeof(FlowEndpointsConfiguration), typeof(FlowAccessControlConfiguration), typeof(WorkflowSku), typeof(WorkflowResourceReference), typeof(WorkflowResourceReference), typeof(BinaryData), typeof(IDictionary<string, WorkflowContent>), typeof(AppServiceKind?))]
    [CodeGenSuppress("WorkflowEnvelopeData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(AzureLocation?), typeof(WorkflowEnvelopeProperties))]
    [CodeGenSuppress("AppServiceVirtualNetworkRoute", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(AppServiceVirtualNetworkRouteType?))]
    [CodeGenSuppress("RecommendationRuleData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(Guid?), typeof(string), typeof(string), typeof(NotificationLevel?), typeof(RecommendationChannel?), typeof(IEnumerable<string>), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("RemotePrivateEndpointConnectionARMResourceData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(PrivateLinkConnectionState), typeof(IEnumerable<IPAddress>), typeof(ResourceIdentifier), typeof(string))]
    [CodeGenSuppress("SitePatchInfo", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(AppServiceUsageState?), typeof(bool?), typeof(bool?), typeof(IEnumerable<string>), typeof(WebSiteAvailabilityState?), typeof(IEnumerable<HostNameSslState>), typeof(ResourceIdentifier), typeof(bool?), typeof(bool?), typeof(bool?), typeof(DateTimeOffset?), typeof(SiteDnsConfig), typeof(SiteConfigProperties), typeof(AIIntegration), typeof(IEnumerable<string>), typeof(bool?), typeof(string), typeof(HostingEnvironmentProfile), typeof(bool?), typeof(bool?), typeof(bool?), typeof(ClientCertMode?), typeof(string), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(int?), typeof(DateTimeOffset?), typeof(int?), typeof(CloningInfo), typeof(string), typeof(bool?), typeof(string), typeof(SlotSwapStatus), typeof(bool?), typeof(RedundancyMode?), typeof(Guid?), typeof(string), typeof(bool?), typeof(string), typeof(ResourceIdentifier), typeof(ManagedServiceIdentity), typeof(string))]
    [CodeGenSuppress("WebAppBackupData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(int?), typeof(Uri), typeof(string), typeof(string), typeof(WebAppBackupStatus?), typeof(long?), typeof(DateTimeOffset?), typeof(string), typeof(IEnumerable<AppServiceDatabaseBackupSetting>), typeof(bool?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(long?), typeof(string))]
    [CodeGenSuppress("PublishingUserData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(Uri), typeof(string))]
    [CodeGenSuppress("HybridConnectionData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("RelayServiceConnectionEntityData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(Uri), typeof(string))]
    [CodeGenSuppress("WorkflowEnvelopeData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(WorkflowEnvelopeProperties), typeof(string), typeof(AzureLocation?))]
    [CodeGenSuppress("HybridConnectionLimitData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(int?), typeof(int?), typeof(string))]
    [CodeGenSuppress("AppServiceVirtualNetworkData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ResourceIdentifier), typeof(string), typeof(string), typeof(IEnumerable<AppServiceVirtualNetworkRoute>), typeof(bool?), typeof(string), typeof(bool?), typeof(string))]
    [CodeGenSuppress("AppServiceVirtualNetworkRoute", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(AppServiceVirtualNetworkRouteType?), typeof(string))]
    [CodeGenSuppress("DeletedSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("DetectorDefinitionResourceData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(double?), typeof(bool?), typeof(string))]
    [CodeGenSuppress("KubeEnvironmentData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(KubeEnvironmentProvisioningState?), typeof(string), typeof(bool?), typeof(string), typeof(string), typeof(string), typeof(ArcConfiguration), typeof(AppLogsConfiguration), typeof(ContainerAppsConfiguration), typeof(ResourceIdentifier), typeof(ExtendedLocation), typeof(string))]
    [CodeGenSuppress("ResourceHealthMetadataData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(bool?), typeof(string))]
    [CodeGenSuppress("WorkflowData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(WorkflowProvisioningState?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(WorkflowState?), typeof(string), typeof(string), typeof(FlowEndpointsConfiguration), typeof(FlowAccessControlConfiguration), typeof(WorkflowSku), typeof(WorkflowResourceReference), typeof(WorkflowResourceReference), typeof(BinaryData), typeof(IDictionary<string, WorkflowContent>), typeof(AppServiceKind?), typeof(ManagedServiceIdentity))]
    [CodeGenSuppress("StaticSiteData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(string), typeof(Uri), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(StaticSiteBuildProperties), typeof(IEnumerable<ResponseMessageEnvelopeRemotePrivateEndpointConnection>), typeof(StagingEnvironmentPolicy?), typeof(bool?), typeof(StaticSiteTemplate), typeof(string), typeof(string), typeof(IEnumerable<StaticSiteUserProvidedFunctionAppData>), typeof(IEnumerable<StaticSiteLinkedBackendInfo>), typeof(string), typeof(EnterpriseGradeCdnStatus?), typeof(string), typeof(IEnumerable<StaticSiteDatabaseConnectionOverview>), typeof(string), typeof(AppServiceSkuDescription), typeof(ManagedServiceIdentity))]
    [CodeGenSuppress("RemotePrivateEndpointConnection", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(PrivateLinkConnectionState), typeof(IEnumerable<IPAddress>), typeof(ResourceIdentifier), typeof(string))]
    [CodeGenSuppress("StaticSiteUserProvidedFunctionAppData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ResourceIdentifier), typeof(string), typeof(DateTimeOffset?), typeof(string))]
    [CodeGenSuppress("StaticSiteDatabaseConnectionData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ResourceIdentifier), typeof(string), typeof(string), typeof(string), typeof(IEnumerable<StaticSiteDatabaseConnectionConfigurationFileOverview>), typeof(string))]
    [CodeGenSuppress("StaticSiteBuildData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(StaticSiteBuildStatus?), typeof(IEnumerable<StaticSiteUserProvidedFunctionAppData>), typeof(IEnumerable<StaticSiteLinkedBackendInfo>), typeof(IEnumerable<StaticSiteDatabaseConnectionOverview>), typeof(string))]
    [CodeGenSuppress("StaticSiteBasicAuthPropertyData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(Uri), typeof(string), typeof(IEnumerable<string>), typeof(string), typeof(string))]
    [CodeGenSuppress("StaticSiteCustomDomainOverviewData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(DateTimeOffset?), typeof(CustomDomainStatus?), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("StaticSiteLinkedBackendData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ResourceIdentifier), typeof(string), typeof(DateTimeOffset?), typeof(string), typeof(string))]
    [CodeGenSuppress("ApiKeyVaultReferenceData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(ResolveStatus?), typeof(string), typeof(string), typeof(string), typeof(ManagedServiceIdentity), typeof(string), typeof(ConfigReferenceSource?), typeof(string), typeof(string))]
    [CodeGenSuppress("SiteLogsConfigData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ApplicationLogsConfig), typeof(AppServiceHttpLogsConfig), typeof(bool?), typeof(bool?), typeof(string))]
    [CodeGenSuppress("SlotConfigNamesResourceData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(string))]
    [CodeGenSuppress("WebAppDeploymentData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(bool?), typeof(string), typeof(string))]
    [CodeGenSuppress("MSDeployStatusData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(MSDeployProvisioningState?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(bool?), typeof(string))]
    [CodeGenSuppress("FunctionEnvelopeData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(BinaryData), typeof(IDictionary<string, string>), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(string))]
    [CodeGenSuppress("HostNameBindingData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(AppServiceResourceType?), typeof(CustomHostNameDnsRecordType?), typeof(AppServiceHostNameType?), typeof(HostNameBindingSslState?), typeof(string), typeof(string), typeof(string))]
    [CodeGenSuppress("WebSiteInstanceStatusData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(SiteRuntimeState?), typeof(Uri), typeof(Uri), typeof(Uri), typeof(string), typeof(IDictionary<string, ContainerInfo>), typeof(string), typeof(string))]
    [CodeGenSuppress("ProcessInfoData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(bool?), typeof(double?), typeof(string), typeof(IEnumerable<string>), typeof(IEnumerable<WebAppProcessThreadProperties>), typeof(IEnumerable<string>), typeof(IEnumerable<ProcessModuleInfoData>), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(int?), typeof(int?), typeof(DateTimeOffset?), typeof(string), typeof(string), typeof(string), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(long?), typeof(DateTimeOffset?), typeof(IDictionary<string, string>), typeof(bool?), typeof(bool?), typeof(string), typeof(string))]
    [CodeGenSuppress("ProcessModuleInfoData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(string), typeof(string), typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(string), typeof(string))]
    [CodeGenSuppress("MigrateMySqlStatusData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(AppServiceOperationStatus?), typeof(string), typeof(bool?), typeof(string))]
    [CodeGenSuppress("SwiftVirtualNetworkData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ResourceIdentifier), typeof(bool?), typeof(string))]
    [CodeGenSuppress("NetworkFeatureData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(AppServiceVirtualNetworkProperties), typeof(IEnumerable<RelayServiceConnectionEntityData>), typeof(IEnumerable<HybridConnectionData>), typeof(string))]
    [CodeGenSuppress("PrivateAccessData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(bool?), typeof(IEnumerable<PrivateAccessVirtualNetwork>), typeof(string))]
    [CodeGenSuppress("SiteSourceControlData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(Uri), typeof(string), typeof(bool?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(GitHubActionConfiguration), typeof(string))]
    [CodeGenSuppress("TriggeredWebJobData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(TriggeredJobRun), typeof(Uri), typeof(Uri), typeof(string), typeof(Uri), typeof(Uri), typeof(WebJobType?), typeof(string), typeof(bool?), typeof(string), typeof(bool?), typeof(IDictionary<string, BinaryData>), typeof(string))]
    [CodeGenSuppress("TriggeredJobHistoryData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IEnumerable<TriggeredJobRun>), typeof(string))]
    [CodeGenSuppress("WebJobData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(string), typeof(Uri), typeof(Uri), typeof(WebJobType?), typeof(string), typeof(bool?), typeof(IDictionary<string, BinaryData>), typeof(string))]
    [CodeGenSuppress("WorkflowRunData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(WorkflowStatus?), typeof(string), typeof(BinaryData), typeof(string), typeof(WorkflowResourceReference), typeof(WorkflowRunTrigger), typeof(IReadOnlyDictionary<string, WorkflowOutputContent>), typeof(WorkflowRunTrigger), typeof(string))]
    [CodeGenSuppress("WorkflowTriggerHistoryData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(WorkflowStatus?), typeof(string), typeof(BinaryData), typeof(string), typeof(WebAppContentLink), typeof(WebAppContentLink), typeof(bool?), typeof(WorkflowResourceReference), typeof(string))]
    public static partial class ArmAppServiceModelFactory
    {
        // Keep these wrappers until https://github.com/microsoft/typespec/issues/11667 is fixed because generated
        // compatibility overloads make every parameter required instead of preserving the GA optional trailing parameters.
        // Keep the canonical optional overload in GA order and append new parameters; an additional reordered optional
        // overload would make previously valid named calls ambiguous.

        // GA also shipped this kind-last overload with five required arguments.
        /// <summary> Creates App Service virtual network data using the GA optional suffix. </summary>
        public static AppServiceVirtualNetworkData AppServiceVirtualNetworkData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, ResourceIdentifier vnetResourceId, string certThumbprintString = default, string certBlob = default, IEnumerable<AppServiceVirtualNetworkRoute> routes = default, bool? isResyncRequired = default, string dnsServers = default, bool? isSwift = default, string kind = default)
            => AppServiceVirtualNetworkData(id, name, resourceType, systemData, kind, vnetResourceId, certThumbprintString, certBlob, routes, isResyncRequired, dnsServers, isSwift);
        // Keep these wrappers until https://github.com/microsoft/typespec/issues/11667 is fixed because generated
        // compatibility overloads make every parameter required instead of preserving the GA optional trailing parameters.

        /// <summary> Creates an App Service virtual network gateway using the GA parameter optionality. </summary>
        public static AppServiceVirtualNetworkGatewayData AppServiceVirtualNetworkGatewayData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string vnetName, Uri vpnPackageUri, string kind = default)
            => AppServiceVirtualNetworkGatewayData(id, name, resourceType, systemData, kind, vnetName, vpnPackageUri);

        /// <summary> Creates App Service worker pool data using the GA parameter optionality. </summary>
        public static AppServiceWorkerPoolData AppServiceWorkerPoolData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, AppServiceSkuDescription sku, int? workerSizeId, ComputeModeOption? computeMode, string workerSize = default, int? workerCount = default, IEnumerable<string> instanceNames = default, string kind = default) => AppServiceWorkerPoolData(id, name, resourceType, systemData, sku, kind, workerSizeId, computeMode, workerSize, workerCount, instanceNames);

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
            // A missing collection must remain undefined rather than serialize as an explicitly empty array.
            return new FunctionAppScaleAndConcurrency(
                alwaysReady is null ? new ChangeTrackingList<FunctionAppAlwaysReadyConfig>() : alwaysReady.ToList(),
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
                    isMain,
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

        public static PublicCertificateData PublicCertificateData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, byte[] blob = default, PublicCertificateLocation? publicCertificateLocation = default, string thumbprintString = default) => PublicCertificateData(id, name, resourceType, systemData, blob, publicCertificateLocation, thumbprintString, kind);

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
                // This SDK's URI forwarding added AbsoluteUri validation that the shipped SiteConfigData factories
                // never performed. Preserve relative text instead of newly rejecting accepted GA factory input.
                // https://github.com/Azure/azure-sdk-for-net/pull/63545#discussion_r5028965297
                apiDefinitionUri is null ? default : new AppServiceApiDefinitionInfo(apiDefinitionUri.IsAbsoluteUri ? apiDefinitionUri.AbsoluteUri : apiDefinitionUri.OriginalString, default),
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
        public static WebSiteData WebSiteData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, ManagedServiceIdentity identity = default, ExtendedLocation extendedLocation = default, string state = default, IEnumerable<string> hostNames = default, string repositorySiteName = default, AppServiceUsageState? usageState = default, bool? isEnabled = default, IEnumerable<string> enabledHostNames = default, WebSiteAvailabilityState? availabilityState = default, IEnumerable<HostNameSslState> hostNameSslStates = default, ResourceIdentifier appServicePlanId = default, bool? isReserved = default, bool? isXenon = default, bool? isHyperV = default, DateTimeOffset? lastModifiedTimeUtc = default, SiteDnsConfig dnsConfiguration = default, OutboundVnetRouting outboundVnetRouting = default, SiteConfigProperties siteConfig = default, FunctionAppConfig functionAppConfig = default, AppDaprConfig daprConfig = default, string workloadProfileName = default, FunctionAppResourceConfig resourceConfig = default, IEnumerable<string> trafficManagerHostNames = default, bool? isScmSiteAlsoStopped = default, string targetSwapSlot = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, bool? isClientAffinityEnabled = default, bool? isClientAffinityPartitioningEnabled = default, bool? isClientAffinityProxyEnabled = default, bool? isClientCertEnabled = default, ClientCertMode? clientCertMode = default, string clientCertExclusionPaths = default, AppServiceIPMode? ipMode = default, bool? isEndToEndEncryptionEnabled = default, bool? isSshEnabled = default, bool? isHostNameDisabled = default, string customDomainVerificationId = default, string outboundIPAddresses = default, string possibleOutboundIPAddresses = default, int? containerSize = default, int? dailyMemoryTimeQuota = default, DateTimeOffset? suspendOn = default, int? maxNumberOfWorkers = default, CloningInfo cloningInfo = default, string resourceGroup = default, bool? isDefaultContainer = default, string defaultHostName = default, SlotSwapStatus slotSwapStatus = default, bool? isHttpsOnly = default, RedundancyMode? redundancyMode = default, Guid? inProgressOperationId = default, string publicNetworkAccess = default, bool? isStorageAccountRequired = default, string keyVaultReferenceIdentity = default, AutoGeneratedDomainNameLabelScope? autoGeneratedDomainNameLabelScope = default, ResourceIdentifier virtualNetworkSubnetId = default, string managedEnvironmentId = default, string sku = default, string kind = default, bool? isSiteScopedCertificatesEnabled = default, AIIntegration aiIntegration = default, PlatformReleaseChannel? platformReleaseChannel = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();
            return new WebSiteData(id, name, resourceType, systemData, tags ?? new ChangeTrackingDictionary<string, string>(), location, state is null && hostNames is null && repositorySiteName is null && usageState is null && isEnabled is null && isSiteScopedCertificatesEnabled is null && enabledHostNames is null && availabilityState is null && hostNameSslStates is null && appServicePlanId is null && isReserved is null && isXenon is null && isHyperV is null && lastModifiedTimeUtc is null && dnsConfiguration is null && outboundVnetRouting is null && siteConfig is null && functionAppConfig is null && daprConfig is null && aiIntegration is null && workloadProfileName is null && resourceConfig is null && trafficManagerHostNames is null && isScmSiteAlsoStopped is null && targetSwapSlot is null && hostingEnvironmentProfile is null && isClientAffinityEnabled is null && isClientAffinityPartitioningEnabled is null && isClientAffinityProxyEnabled is null && isClientCertEnabled is null && clientCertMode is null && clientCertExclusionPaths is null && ipMode is null && isEndToEndEncryptionEnabled is null && isSshEnabled is null && isHostNameDisabled is null && customDomainVerificationId is null && outboundIPAddresses is null && possibleOutboundIPAddresses is null && containerSize is null && dailyMemoryTimeQuota is null && suspendOn is null && maxNumberOfWorkers is null && cloningInfo is null && resourceGroup is null && isDefaultContainer is null && defaultHostName is null && slotSwapStatus is null && isHttpsOnly is null && redundancyMode is null && inProgressOperationId is null && publicNetworkAccess is null && isStorageAccountRequired is null && keyVaultReferenceIdentity is null && autoGeneratedDomainNameLabelScope is null && virtualNetworkSubnetId is null && managedEnvironmentId is null && sku is null && platformReleaseChannel is null ? default : new SiteProperties(state, (hostNames ?? new ChangeTrackingList<string>()).ToList(), repositorySiteName, usageState, isEnabled, isSiteScopedCertificatesEnabled, (enabledHostNames ?? new ChangeTrackingList<string>()).ToList(), availabilityState, (hostNameSslStates ?? new ChangeTrackingList<HostNameSslState>()).ToList(), appServicePlanId, isReserved, isXenon, isHyperV, lastModifiedTimeUtc, dnsConfiguration, outboundVnetRouting, siteConfig, functionAppConfig, daprConfig, aiIntegration, workloadProfileName, resourceConfig, (trafficManagerHostNames ?? new ChangeTrackingList<string>()).ToList(), isScmSiteAlsoStopped, targetSwapSlot, hostingEnvironmentProfile, isClientAffinityEnabled, isClientAffinityPartitioningEnabled, isClientAffinityProxyEnabled, isClientCertEnabled, clientCertMode, clientCertExclusionPaths, ipMode, isEndToEndEncryptionEnabled, isSshEnabled, isHostNameDisabled, customDomainVerificationId, outboundIPAddresses, possibleOutboundIPAddresses, containerSize, dailyMemoryTimeQuota, suspendOn, maxNumberOfWorkers, cloningInfo, resourceGroup, isDefaultContainer, defaultHostName, slotSwapStatus, isHttpsOnly, redundancyMode, inProgressOperationId, publicNetworkAccess, isStorageAccountRequired, keyVaultReferenceIdentity, autoGeneratedDomainNameLabelScope, virtualNetworkSubnetId, managedEnvironmentId, sku, platformReleaseChannel, default), identity, extendedLocation, kind, default);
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
            return WebSiteData(id: id, name: name, resourceType: resourceType, systemData: systemData, tags: tags, location: location, state: state, hostNames: hostNames, repositorySiteName: repositorySiteName, usageState: usageState, isEnabled: isEnabled, isSiteScopedCertificatesEnabled: default, enabledHostNames: enabledHostNames, availabilityState: availabilityState, hostNameSslStates: hostNameSslStates, appServicePlanId: appServicePlanId, isReserved: isReserved, isXenon: isXenon, isHyperV: isHyperV, lastModifiedTimeUtc: lastModifiedTimeUtc, dnsConfiguration: dnsConfiguration, outboundVnetRouting: isVnetRouteAllEnabled is null && isVnetImagePullEnabled is null && isVnetContentShareEnabled is null && isVnetBackupRestoreEnabled is null ? default : new OutboundVnetRouting(isAllTrafficEnabled: isVnetRouteAllEnabled, isApplicationTrafficEnabled: default, isContentShareTrafficEnabled: isVnetContentShareEnabled, isImagePullTrafficEnabled: isVnetImagePullEnabled, isBackupRestoreTrafficEnabled: isVnetBackupRestoreEnabled, isManagedIdentityTrafficEnabled: default, additionalBinaryDataProperties: default), siteConfig: siteConfig, functionAppConfig: functionAppConfig, daprConfig: daprConfig, aiIntegration: default, workloadProfileName: workloadProfileName, resourceConfig: resourceConfig, trafficManagerHostNames: trafficManagerHostNames, isScmSiteAlsoStopped: isScmSiteAlsoStopped, targetSwapSlot: targetSwapSlot, hostingEnvironmentProfile: hostingEnvironmentProfile, isClientAffinityEnabled: isClientAffinityEnabled, isClientAffinityPartitioningEnabled: default, isClientAffinityProxyEnabled: default, isClientCertEnabled: isClientCertEnabled, clientCertMode: clientCertMode, clientCertExclusionPaths: clientCertExclusionPaths, ipMode: ipMode, isEndToEndEncryptionEnabled: isEndToEndEncryptionEnabled, isSshEnabled: default, isHostNameDisabled: isHostNameDisabled, customDomainVerificationId: customDomainVerificationId, outboundIPAddresses: outboundIPAddresses, possibleOutboundIPAddresses: possibleOutboundIPAddresses, containerSize: containerSize, dailyMemoryTimeQuota: dailyMemoryTimeQuota, suspendOn: suspendOn, maxNumberOfWorkers: maxNumberOfWorkers, cloningInfo: cloningInfo, resourceGroup: resourceGroup, isDefaultContainer: isDefaultContainer, defaultHostName: defaultHostName, slotSwapStatus: slotSwapStatus, isHttpsOnly: isHttpsOnly, redundancyMode: redundancyMode, inProgressOperationId: inProgressOperationId, publicNetworkAccess: publicNetworkAccess, isStorageAccountRequired: isStorageAccountRequired, keyVaultReferenceIdentity: keyVaultReferenceIdentity, autoGeneratedDomainNameLabelScope: autoGeneratedDomainNameLabelScope, virtualNetworkSubnetId: virtualNetworkSubnetId, managedEnvironmentId: managedEnvironmentId, sku: sku, platformReleaseChannel: default, identity: identity, extendedLocation: extendedLocation, kind: kind);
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
            return WebSiteData(id: id, name: name, resourceType: resourceType, systemData: systemData, tags: tags, location: location, state: state, hostNames: hostNames, repositorySiteName: repositorySiteName, usageState: usageState, isEnabled: isEnabled, isSiteScopedCertificatesEnabled: default, enabledHostNames: enabledHostNames, availabilityState: availabilityState, hostNameSslStates: hostNameSslStates, appServicePlanId: appServicePlanId, isReserved: isReserved, isXenon: isXenon, isHyperV: isHyperV, lastModifiedTimeUtc: lastModifiedTimeUtc, dnsConfiguration: dnsConfiguration, outboundVnetRouting: isVnetRouteAllEnabled is null && isVnetImagePullEnabled is null && isVnetContentShareEnabled is null && isVnetBackupRestoreEnabled is null ? default : new OutboundVnetRouting(isAllTrafficEnabled: isVnetRouteAllEnabled, isApplicationTrafficEnabled: default, isContentShareTrafficEnabled: isVnetContentShareEnabled, isImagePullTrafficEnabled: isVnetImagePullEnabled, isBackupRestoreTrafficEnabled: isVnetBackupRestoreEnabled, isManagedIdentityTrafficEnabled: default, additionalBinaryDataProperties: default), siteConfig: siteConfig, functionAppConfig: functionAppConfig, daprConfig: daprConfig, aiIntegration: default, workloadProfileName: workloadProfileName, resourceConfig: resourceConfig, trafficManagerHostNames: trafficManagerHostNames, isScmSiteAlsoStopped: isScmSiteAlsoStopped, targetSwapSlot: targetSwapSlot, hostingEnvironmentProfile: hostingEnvironmentProfile, isClientAffinityEnabled: isClientAffinityEnabled, isClientAffinityPartitioningEnabled: default, isClientAffinityProxyEnabled: default, isClientCertEnabled: isClientCertEnabled, clientCertMode: clientCertMode, clientCertExclusionPaths: clientCertExclusionPaths, ipMode: default, isEndToEndEncryptionEnabled: default, isSshEnabled: default, isHostNameDisabled: isHostNameDisabled, customDomainVerificationId: customDomainVerificationId, outboundIPAddresses: outboundIPAddresses, possibleOutboundIPAddresses: possibleOutboundIPAddresses, containerSize: containerSize, dailyMemoryTimeQuota: dailyMemoryTimeQuota, suspendOn: suspendOn, maxNumberOfWorkers: maxNumberOfWorkers, cloningInfo: cloningInfo, resourceGroup: resourceGroup, isDefaultContainer: isDefaultContainer, defaultHostName: defaultHostName, slotSwapStatus: slotSwapStatus, isHttpsOnly: isHttpsOnly, redundancyMode: redundancyMode, inProgressOperationId: inProgressOperationId, publicNetworkAccess: publicNetworkAccess, isStorageAccountRequired: isStorageAccountRequired, keyVaultReferenceIdentity: keyVaultReferenceIdentity, autoGeneratedDomainNameLabelScope: default, virtualNetworkSubnetId: virtualNetworkSubnetId, managedEnvironmentId: managedEnvironmentId, sku: default, platformReleaseChannel: default, identity: identity, extendedLocation: extendedLocation, kind: kind);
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

        public static AppServicePlanData AppServicePlanData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, AppServiceSkuDescription sku = default, ExtendedLocation extendedLocation = default, string kind = default, ManagedServiceIdentity identity = default, string workerTierName = default, AppServicePlanStatus? status = default, string subscription = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, int? maximumNumberOfWorkers = default, int? numberOfWorkers = default, string geoRegion = default, bool? isPerSiteScaling = default, bool? isElasticScaleEnabled = default, int? maximumElasticWorkerCount = default, int? numberOfSites = default, bool? isSpot = default, DateTimeOffset? spotExpireOn = default, DateTimeOffset? freeOfferExpireOn = default, string resourceGroup = default, bool? isReserved = default, bool? isXenon = default, bool? isHyperV = default, int? targetWorkerCount = default, int? targetWorkerSizeId = default, ProvisioningState? provisioningState = default, KubeEnvironmentProfile kubeEnvironmentProfile = default, bool? isZoneRedundant = default, bool? isAsyncScalingEnabled = default, DefaultIdentity planDefaultIdentity = default, bool? isCustomMode = default, IEnumerable<RegistryAdapter> registryAdapters = default, IEnumerable<InstallScript> installScripts = default, string virtualNetworkSubnetId = default, IEnumerable<StorageMount> storageMounts = default, bool? rdpEnabled = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();
            return new AppServicePlanData(id, name, resourceType, systemData, tags ?? new ChangeTrackingDictionary<string, string>(), location, workerTierName is null && status is null && subscription is null && hostingEnvironmentProfile is null && maximumNumberOfWorkers is null && numberOfWorkers is null && geoRegion is null && isPerSiteScaling is null && isElasticScaleEnabled is null && maximumElasticWorkerCount is null && numberOfSites is null && isSpot is null && spotExpireOn is null && freeOfferExpireOn is null && resourceGroup is null && isReserved is null && isXenon is null && isHyperV is null && targetWorkerCount is null && targetWorkerSizeId is null && provisioningState is null && kubeEnvironmentProfile is null && isZoneRedundant is null && isAsyncScalingEnabled is null && planDefaultIdentity is null && isCustomMode is null && registryAdapters is null && installScripts is null && virtualNetworkSubnetId is null && storageMounts is null && rdpEnabled is null ? default : new AppServicePlanProperties(workerTierName, status, subscription, hostingEnvironmentProfile, maximumNumberOfWorkers, numberOfWorkers, geoRegion, isPerSiteScaling, isElasticScaleEnabled, maximumElasticWorkerCount, numberOfSites, isSpot, spotExpireOn, freeOfferExpireOn, resourceGroup, isReserved, isXenon, isHyperV, targetWorkerCount, targetWorkerSizeId, provisioningState, kubeEnvironmentProfile, isZoneRedundant, isAsyncScalingEnabled, planDefaultIdentity, isCustomMode, (registryAdapters ?? new ChangeTrackingList<RegistryAdapter>()).ToList(), (installScripts ?? new ChangeTrackingList<InstallScript>()).ToList(), virtualNetworkSubnetId is null ? default : new ServerFarmNetworkSettings(virtualNetworkSubnetId, default), (storageMounts ?? new ChangeTrackingList<StorageMount>()).ToList(), rdpEnabled, default), sku, extendedLocation, kind, identity, default);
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
            return AppServicePlanData(id: id, name: name, resourceType: resourceType, systemData: systemData, tags: tags, location: location, workerTierName: workerTierName, status: status, subscription: subscription, hostingEnvironmentProfile: hostingEnvironmentProfile, maximumNumberOfWorkers: maximumNumberOfWorkers, numberOfWorkers: numberOfWorkers, geoRegion: geoRegion, isPerSiteScaling: isPerSiteScaling, isElasticScaleEnabled: isElasticScaleEnabled, maximumElasticWorkerCount: maximumElasticWorkerCount, numberOfSites: numberOfSites, isSpot: isSpot, spotExpireOn: spotExpireOn, freeOfferExpireOn: freeOfferExpireOn, resourceGroup: resourceGroup, isReserved: isReserved, isXenon: isXenon, isHyperV: isHyperV, targetWorkerCount: targetWorkerCount, targetWorkerSizeId: targetWorkerSizeId, provisioningState: provisioningState, kubeEnvironmentProfile: kubeEnvironmentProfile, isZoneRedundant: isZoneRedundant, isAsyncScalingEnabled: isAsyncScalingEnabled, planDefaultIdentity: default, isCustomMode: default, registryAdapters: default, installScripts: default, storageMounts: default, rdpEnabled: default, virtualNetworkSubnetId: default, sku: sku, extendedLocation: extendedLocation, kind: kind, identity: default);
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
            return AppServicePlanData(id: id, name: name, resourceType: resourceType, systemData: systemData, tags: tags, location: location, workerTierName: workerTierName, status: status, subscription: subscription, hostingEnvironmentProfile: hostingEnvironmentProfile, maximumNumberOfWorkers: maximumNumberOfWorkers, numberOfWorkers: numberOfWorkers, geoRegion: geoRegion, isPerSiteScaling: isPerSiteScaling, isElasticScaleEnabled: isElasticScaleEnabled, maximumElasticWorkerCount: maximumElasticWorkerCount, numberOfSites: numberOfSites, isSpot: isSpot, spotExpireOn: spotExpireOn, freeOfferExpireOn: freeOfferExpireOn, resourceGroup: resourceGroup, isReserved: isReserved, isXenon: isXenon, isHyperV: isHyperV, targetWorkerCount: targetWorkerCount, targetWorkerSizeId: targetWorkerSizeId, provisioningState: provisioningState, kubeEnvironmentProfile: kubeEnvironmentProfile, isZoneRedundant: isZoneRedundant, isAsyncScalingEnabled: default, planDefaultIdentity: default, isCustomMode: default, registryAdapters: default, installScripts: default, storageMounts: default, rdpEnabled: default, virtualNetworkSubnetId: default, sku: sku, extendedLocation: extendedLocation, kind: kind, identity: default);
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

        public static AppServicePlanPatch AppServicePlanPatch(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ManagedServiceIdentity identity = default, string workerTierName = default, AppServicePlanStatus? status = default, string subscription = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, int? maximumNumberOfWorkers = default, int? numberOfWorkers = default, string geoRegion = default, bool? isPerSiteScaling = default, bool? isElasticScaleEnabled = default, int? maximumElasticWorkerCount = default, int? numberOfSites = default, bool? isSpot = default, DateTimeOffset? spotExpirationOn = default, DateTimeOffset? freeOfferExpirationOn = default, string resourceGroup = default, bool? isReserved = default, bool? isXenon = default, bool? isHyperV = default, int? targetWorkerCount = default, int? targetWorkerSizeId = default, ProvisioningState? provisioningState = default, KubeEnvironmentProfile kubeEnvironmentProfile = default, bool? isZoneRedundant = default, string kind = default)
        {
            return new AppServicePlanPatch(id, name, resourceType, systemData, workerTierName is null && status is null && subscription is null && hostingEnvironmentProfile is null && maximumNumberOfWorkers is null && numberOfWorkers is null && geoRegion is null && isPerSiteScaling is null && isElasticScaleEnabled is null && maximumElasticWorkerCount is null && numberOfSites is null && isSpot is null && spotExpirationOn is null && freeOfferExpirationOn is null && resourceGroup is null && isReserved is null && isXenon is null && isHyperV is null && targetWorkerCount is null && targetWorkerSizeId is null && provisioningState is null && kubeEnvironmentProfile is null && isZoneRedundant is null ? default : new AppServicePlanPatchResourceProperties(workerTierName, status, subscription, hostingEnvironmentProfile, maximumNumberOfWorkers, numberOfWorkers, geoRegion, isPerSiteScaling, isElasticScaleEnabled, maximumElasticWorkerCount, numberOfSites, isSpot, spotExpirationOn, freeOfferExpirationOn, resourceGroup, isReserved, isXenon, isHyperV, targetWorkerCount, targetWorkerSizeId, provisioningState, kubeEnvironmentProfile, isZoneRedundant, default), identity, kind, default);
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
            return AppServicePlanPatch(id: id, name: name, resourceType: resourceType, systemData: systemData, workerTierName: workerTierName, status: status, subscription: subscription, hostingEnvironmentProfile: hostingEnvironmentProfile, maximumNumberOfWorkers: maximumNumberOfWorkers, numberOfWorkers: numberOfWorkers, geoRegion: geoRegion, isPerSiteScaling: isPerSiteScaling, isElasticScaleEnabled: isElasticScaleEnabled, maximumElasticWorkerCount: maximumElasticWorkerCount, numberOfSites: numberOfSites, isSpot: isSpot, spotExpirationOn: spotExpirationOn, freeOfferExpirationOn: freeOfferExpirationOn, resourceGroup: resourceGroup, isReserved: isReserved, isXenon: isXenon, isHyperV: isHyperV, targetWorkerCount: targetWorkerCount, targetWorkerSizeId: targetWorkerSizeId, provisioningState: provisioningState, kubeEnvironmentProfile: kubeEnvironmentProfile, isZoneRedundant: isZoneRedundant, identity: default, kind: kind);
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

        public static WebAppDeploymentData WebAppDeploymentData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, int? status = default, string message = default, string author = default, string deployer = default, string authorEmail = default, DateTimeOffset? startOn = default, DateTimeOffset? endOn = default, bool? isActive = default, string details = default)
        {
            return WebAppDeploymentData(id, name, resourceType, systemData, status, message, author, deployer, authorEmail, startOn, endOn, isActive, details, kind);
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

        public static MSDeployStatusData MSDeployStatusData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string deployer, MSDeployProvisioningState? provisioningState = default, DateTimeOffset? startOn = default, DateTimeOffset? endOn = default, bool? isComplete = default)
        {
            return MSDeployStatusData(id, name, resourceType, systemData, deployer, provisioningState, startOn, endOn, isComplete, kind);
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

        public static WorkflowRunData WorkflowRunData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, DateTimeOffset? waitEndOn = default, DateTimeOffset? startOn = default, DateTimeOffset? endOn = default, WorkflowStatus? status = default, string code = default, BinaryData error = default, string correlationId = default, string correlationClientTrackingId = default, WorkflowResourceReference workflow = default, WorkflowRunTrigger trigger = default, IReadOnlyDictionary<string, WorkflowOutputContent> outputs = default, WorkflowRunTrigger response = default)
        {
            return new WorkflowRunData(id, name, resourceType, systemData, waitEndOn is null && startOn is null && endOn is null && status is null && code is null && error is null && correlationId is null && correlationClientTrackingId is null && workflow is null && trigger is null && outputs is null && response is null ? default : new WorkflowRunProperties(waitEndOn, startOn, endOn, status, code, error, correlationId, correlationClientTrackingId is null ? default : new Correlation(correlationClientTrackingId, default), workflow, trigger, outputs ?? new ChangeTrackingDictionary<string, WorkflowOutputContent>(), response, default), default);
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

        public static WorkflowTriggerHistoryData WorkflowTriggerHistoryData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, DateTimeOffset? startOn = default, DateTimeOffset? endOn = default, DateTimeOffset? scheduledOn = default, WorkflowStatus? status = default, string code = default, BinaryData error = default, string trackingId = default, string correlationClientTrackingId = default, WebAppContentLink inputsLink = default, WebAppContentLink outputsLink = default, bool? isFired = default, WorkflowResourceReference run = default)
        {
            return new WorkflowTriggerHistoryData(id, name, resourceType, systemData, startOn is null && endOn is null && scheduledOn is null && status is null && code is null && error is null && trackingId is null && correlationClientTrackingId is null && inputsLink is null && outputsLink is null && isFired is null && run is null ? default : new WorkflowTriggerHistoryProperties(startOn, endOn, scheduledOn, status, code, error, trackingId, correlationClientTrackingId is null ? default : new Correlation(correlationClientTrackingId, default), inputsLink, outputsLink, isFired, run, default), default);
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

        public static ProcessInfoData ProcessInfoData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, int? identifier = default, string deploymentName = default, string href = default, string minidump = default, bool? isProfileRunning = default, bool? isIisProfileRunning = default, double? iisProfileTimeoutInSeconds = default, string parent = default, IEnumerable<string> children = default, IEnumerable<WebAppProcessThreadProperties> processThreads = default, IEnumerable<string> openFileHandles = default, IEnumerable<ProcessModuleInfoData> modules = default, string fileName = default, string commandLine = default, string userName = default, int? handleCount = default, int? moduleCount = default, int? threadCount = default, DateTimeOffset? startOn = default, string totalCpuTime = default, string userCpuTime = default, string privilegedCpuTime = default, long? workingSet = default, long? peakWorkingSet = default, long? privateMemory = default, long? virtualMemory = default, long? peakVirtualMemory = default, long? pagedSystemMemory = default, long? nonPagedSystemMemory = default, long? pagedMemory = default, long? peakPagedMemory = default, DateTimeOffset? timeStamp = default, IDictionary<string, string> environmentVariables = default, bool? isScmSite = default, bool? isWebjob = default, string description = default)
        {
            return ProcessInfoData(id, name, resourceType, systemData, identifier, deploymentName, href, minidump, isProfileRunning, isIisProfileRunning, iisProfileTimeoutInSeconds, parent, children, processThreads, openFileHandles, modules, fileName, commandLine, userName, handleCount, moduleCount, threadCount, startOn, totalCpuTime, userCpuTime, privilegedCpuTime, workingSet, peakWorkingSet, privateMemory, virtualMemory, peakVirtualMemory, pagedSystemMemory, nonPagedSystemMemory, pagedMemory, peakPagedMemory, timeStamp, environmentVariables, isScmSite, isWebjob, description, kind);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of ApiKeyVaultReferenceData for mocking. </summary>
        public static ApiKeyVaultReferenceData ApiKeyVaultReferenceData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string reference, ResolveStatus? status = default, string vaultName = default, string secretName = default, string secretVersion = default, ManagedServiceIdentity identity = default, string details = default, ConfigReferenceSource? source = default, string activeVersion = default)
        {
            return new ApiKeyVaultReferenceData(id, name, resourceType, systemData, reference is null && status is null && vaultName is null && secretName is null && secretVersion is null && identity is null && details is null && source is null && activeVersion is null ? default : new ApiKeyVaultReferenceProperties(reference, status, vaultName, secretName, secretVersion, identity, details, source, activeVersion, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of AppServiceVirtualNetworkData for mocking. </summary>
        public static AppServiceVirtualNetworkData AppServiceVirtualNetworkData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, ResourceIdentifier vnetResourceId = default, string certThumbprintString = default, string certBlob = default, IEnumerable<AppServiceVirtualNetworkRoute> routes = default, bool? isResyncRequired = default, string dnsServers = default, bool? isSwift = default)
        {
            return new AppServiceVirtualNetworkData(id, name, resourceType, systemData, vnetResourceId is null && certThumbprintString is null && certBlob is null && routes is null && isResyncRequired is null && dnsServers is null && isSwift is null ? default : new AppServiceVirtualNetworkProperties(vnetResourceId, certThumbprintString, certBlob, (routes ?? new ChangeTrackingList<AppServiceVirtualNetworkRoute>()).ToList(), isResyncRequired, dnsServers, isSwift, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of AppServiceWorkerPoolData for mocking. </summary>
        public static AppServiceWorkerPoolData AppServiceWorkerPoolData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, AppServiceSkuDescription sku = default, string kind = default, int? workerSizeId = default, ComputeModeOption? computeMode = default, string workerSize = default, int? workerCount = default, IEnumerable<string> instanceNames = default)
        {
            return new AppServiceWorkerPoolData(id, name, resourceType, systemData, workerSizeId is null && computeMode is null && workerSize is null && workerCount is null && instanceNames is null ? default : new WorkerPool(workerSizeId, computeMode, workerSize, workerCount, (instanceNames ?? new ChangeTrackingList<string>()).ToList(), default), sku, kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of DeletedSiteData for mocking. </summary>
        public static DeletedSiteData DeletedSiteData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, int? deletedSiteId = default, string deletedTimestamp = default, string subscription = default, string resourceGroup = default, string deletedSiteName = default, string slot = default, string kindPropertiesKind = default, string geoRegionName = default)
        {
            return new DeletedSiteData(id, name, resourceType, systemData, deletedSiteId is null && deletedTimestamp is null && subscription is null && resourceGroup is null && deletedSiteName is null && slot is null && kindPropertiesKind is null && geoRegionName is null ? default : new DeletedSiteProperties(deletedSiteId, deletedTimestamp, subscription, resourceGroup, deletedSiteName, slot, kindPropertiesKind, geoRegionName, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of DetectorDefinitionResourceData for mocking. </summary>
        public static DetectorDefinitionResourceData DetectorDefinitionResourceData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string displayName, string description, double? rank = default, bool? isEnabled = default)
        {
            return new DetectorDefinitionResourceData(id, name, resourceType, systemData, displayName is null && description is null && rank is null && isEnabled is null ? default : new DetectorDefinition(displayName, description, rank, isEnabled, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of FunctionEnvelopeData for mocking. </summary>
        public static FunctionEnvelopeData FunctionEnvelopeData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string functionAppId, string scriptRootPathHref, string scriptHref, string configHref, string testDataHref, string secretsFileHref, string href, BinaryData config = default, IDictionary<string, string> files = default, string testData = default, string invokeUrlTemplate = default, string language = default, bool? isDisabled = default)
        {
            return new FunctionEnvelopeData(id, name, resourceType, systemData, functionAppId is null && scriptRootPathHref is null && scriptHref is null && configHref is null && testDataHref is null && secretsFileHref is null && href is null && config is null && files is null && testData is null && invokeUrlTemplate is null && language is null && isDisabled is null ? default : new FunctionEnvelopeProperties(functionAppId, scriptRootPathHref, scriptHref, configHref, testDataHref, secretsFileHref, href, config, files ?? new ChangeTrackingDictionary<string, string>(), testData, invokeUrlTemplate, language, isDisabled, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of HostNameBindingData for mocking. </summary>
        public static HostNameBindingData HostNameBindingData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string siteName, string domainId, string azureResourceName, AppServiceResourceType? azureResourceType = default, CustomHostNameDnsRecordType? customHostNameDnsRecordType = default, AppServiceHostNameType? hostNameType = default, HostNameBindingSslState? sslState = default, string thumbprintString = default, string virtualIP = default)
        {
            return new HostNameBindingData(id, name, resourceType, systemData, siteName is null && domainId is null && azureResourceName is null && azureResourceType is null && customHostNameDnsRecordType is null && hostNameType is null && sslState is null && thumbprintString is null && virtualIP is null ? default : new HostNameBindingProperties(siteName, domainId, azureResourceName, azureResourceType, customHostNameDnsRecordType, hostNameType, sslState, thumbprintString, virtualIP, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of HybridConnectionData for mocking. </summary>
        public static HybridConnectionData HybridConnectionData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string serviceBusNamespace, string relayName, ResourceIdentifier relayArmId = default, string hostname = default, int? port = default, string sendKeyName = default, string sendKeyValue = default, string serviceBusSuffix = default)
        {
            return new HybridConnectionData(id, name, resourceType, systemData, serviceBusNamespace is null && relayName is null && relayArmId is null && hostname is null && port is null && sendKeyName is null && sendKeyValue is null && serviceBusSuffix is null ? default : new HybridConnectionProperties(serviceBusNamespace, relayName, relayArmId, hostname, port, sendKeyName, sendKeyValue, serviceBusSuffix, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of HybridConnectionLimitData for mocking. </summary>
        public static HybridConnectionLimitData HybridConnectionLimitData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, int? current = default, int? maximum = default)
        {
            return new HybridConnectionLimitData(id, name, resourceType, systemData, current is null && maximum is null ? default : new HybridConnectionLimitProperties(current, maximum, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of KubeEnvironmentData for mocking. </summary>
        public static KubeEnvironmentData KubeEnvironmentData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, ExtendedLocation extendedLocation = default, KubeEnvironmentProvisioningState? provisioningState = default, string deploymentErrors = default, bool? isInternalLoadBalancerEnabled = default, string defaultDomain = default, string staticIP = default, string environmentType = default, ArcConfiguration arcConfiguration = default, AppLogsConfiguration appLogsConfiguration = default, ContainerAppsConfiguration containerAppsConfiguration = default, ResourceIdentifier aksResourceId = default, string kind = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();
            return new KubeEnvironmentData(id, name, resourceType, systemData, tags ?? new ChangeTrackingDictionary<string, string>(), location, provisioningState is null && deploymentErrors is null && isInternalLoadBalancerEnabled is null && defaultDomain is null && staticIP is null && environmentType is null && arcConfiguration is null && appLogsConfiguration is null && containerAppsConfiguration is null && aksResourceId is null ? default : new KubeEnvironmentProperties(provisioningState, deploymentErrors, isInternalLoadBalancerEnabled, defaultDomain, staticIP, environmentType, arcConfiguration, appLogsConfiguration, containerAppsConfiguration, aksResourceId, default), extendedLocation, kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of KubeEnvironmentData for mocking. </summary>
        public static KubeEnvironmentData KubeEnvironmentData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, ExtendedLocation extendedLocation, string kind, KubeEnvironmentProvisioningState? provisioningState = default, string deploymentErrors = default, bool? isInternalLoadBalancerEnabled = default, string defaultDomain = default, string staticIP = default, string environmentType = default, ArcConfiguration arcConfiguration = default, AppLogsConfiguration appLogsConfiguration = default, ContainerAppsConfiguration containerAppsConfiguration = default, ResourceIdentifier aksResourceId = default)
        {
            return new KubeEnvironmentData(id, name, resourceType, systemData, tags ?? new ChangeTrackingDictionary<string, string>(), location, provisioningState is null && deploymentErrors is null && isInternalLoadBalancerEnabled is null && defaultDomain is null && staticIP is null && environmentType is null && arcConfiguration is null && appLogsConfiguration is null && containerAppsConfiguration is null && aksResourceId is null ? default : new KubeEnvironmentProperties(provisioningState, deploymentErrors, isInternalLoadBalancerEnabled, defaultDomain, staticIP, environmentType, arcConfiguration, appLogsConfiguration, containerAppsConfiguration, aksResourceId, default), extendedLocation, kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of MigrateMySqlStatusData for mocking. </summary>
        public static MigrateMySqlStatusData MigrateMySqlStatusData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, AppServiceOperationStatus? migrationOperationStatus = default, string operationId = default, bool? isLocalMySqlEnabled = default)
        {
            return new MigrateMySqlStatusData(id, name, resourceType, systemData, migrationOperationStatus is null && operationId is null && isLocalMySqlEnabled is null ? default : new MigrateMySqlStatusProperties(migrationOperationStatus, operationId, isLocalMySqlEnabled, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of NetworkFeatureData for mocking. </summary>
        public static NetworkFeatureData NetworkFeatureData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string virtualNetworkName, AppServiceVirtualNetworkProperties virtualNetworkConnection = default, IEnumerable<RelayServiceConnectionEntityData> hybridConnections = default, IEnumerable<HybridConnectionData> hybridConnectionsV2 = default)
        {
            return new NetworkFeatureData(id, name, resourceType, systemData, virtualNetworkName is null && virtualNetworkConnection is null && hybridConnections is null && hybridConnectionsV2 is null ? default : new NetworkFeatureProperties(virtualNetworkName, virtualNetworkConnection, (hybridConnections ?? new ChangeTrackingList<RelayServiceConnectionEntityData>()).ToList(), (hybridConnectionsV2 ?? new ChangeTrackingList<HybridConnectionData>()).ToList(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of PrivateAccessData for mocking. </summary>
        public static PrivateAccessData PrivateAccessData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, bool? isEnabled = default, IEnumerable<PrivateAccessVirtualNetwork> virtualNetworks = default)
        {
            return new PrivateAccessData(id, name, resourceType, systemData, isEnabled is null && virtualNetworks is null ? default : new PrivateAccessProperties(isEnabled, (virtualNetworks ?? new ChangeTrackingList<PrivateAccessVirtualNetwork>()).ToList(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of ProcessModuleInfoData for mocking. </summary>
        public static ProcessModuleInfoData ProcessModuleInfoData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string baseAddress, string fileName, string href, string filePath, int? moduleMemorySize = default, string fileVersion = default, string fileDescription = default, string product = default, string productVersion = default, bool? isDebug = default, string language = default)
        {
            return new ProcessModuleInfoData(id, name, resourceType, systemData, baseAddress is null && fileName is null && href is null && filePath is null && moduleMemorySize is null && fileVersion is null && fileDescription is null && product is null && productVersion is null && isDebug is null && language is null ? default : new ProcessModuleInfoProperties(baseAddress, fileName, href, filePath, moduleMemorySize, fileVersion, fileDescription, product, productVersion, isDebug, language, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of PublishingUserData for mocking. </summary>
        public static PublishingUserData PublishingUserData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string publishingUserName, string publishingPassword, string publishingPasswordHash, string publishingPasswordHashSalt, Uri scmUri = default)
        {
            return new PublishingUserData(id, name, resourceType, systemData, publishingUserName is null && publishingPassword is null && publishingPasswordHash is null && publishingPasswordHashSalt is null && scmUri is null ? default : new UserProperties(publishingUserName, publishingPassword, publishingPasswordHash, publishingPasswordHashSalt, scmUri, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of RecommendationRuleData for mocking. </summary>
        public static RecommendationRuleData RecommendationRuleData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string recommendationName, string displayName, string message, Guid? recommendationId = default, string description = default, string actionName = default, NotificationLevel? level = default, RecommendationChannel? channels = default, IEnumerable<string> categoryTags = default, bool? isDynamic = default, string extensionName = default, string bladeName = default, string forwardLink = default)
        {
            return new RecommendationRuleData(id, name, resourceType, systemData, recommendationName is null && displayName is null && message is null && recommendationId is null && description is null && actionName is null && level is null && channels is null && categoryTags is null && isDynamic is null && extensionName is null && bladeName is null && forwardLink is null ? default : new RecommendationRuleProperties(recommendationName, displayName, message, recommendationId, description, actionName, level, channels, (categoryTags ?? new ChangeTrackingList<string>()).ToList(), isDynamic, extensionName, bladeName, forwardLink, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of RelayServiceConnectionEntityData for mocking. </summary>
        public static RelayServiceConnectionEntityData RelayServiceConnectionEntityData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string entityName, string entityConnectionString, string resourceConnectionString, string hostname, int? port = default, Uri biztalkUri = default)
        {
            return new RelayServiceConnectionEntityData(id, name, resourceType, systemData, entityName is null && entityConnectionString is null && resourceConnectionString is null && hostname is null && port is null && biztalkUri is null ? default : new RelayServiceConnectionEntityProperties(entityName, entityConnectionString, resourceConnectionString, hostname, port, biztalkUri, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of RemotePrivateEndpointConnection for mocking. </summary>
        public static RemotePrivateEndpointConnection RemotePrivateEndpointConnection(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string provisioningState = default, ResourceIdentifier privateEndpointId = default, PrivateLinkConnectionState privateLinkServiceConnectionState = default, IEnumerable<IPAddress> ipAddresses = default, string kind = default)
        {
            return new RemotePrivateEndpointConnection(id, name, resourceType, systemData, provisioningState is null && privateEndpointId is null && privateLinkServiceConnectionState is null && ipAddresses is null ? default : new RemotePrivateEndpointConnectionProperties(provisioningState, privateEndpointId is null ? default : new ArmIdWrapper(privateEndpointId, default), privateLinkServiceConnectionState, (ipAddresses ?? new ChangeTrackingList<IPAddress>()).ToList(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of RemotePrivateEndpointConnectionARMResourceData for mocking. </summary>
        public static RemotePrivateEndpointConnectionARMResourceData RemotePrivateEndpointConnectionARMResourceData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string provisioningState = default, ResourceIdentifier privateEndpointId = default, PrivateLinkConnectionState privateLinkServiceConnectionState = default, IEnumerable<IPAddress> ipAddresses = default, string kind = default)
        {
            return new RemotePrivateEndpointConnectionARMResourceData(id, name, resourceType, systemData, provisioningState is null && privateEndpointId is null && privateLinkServiceConnectionState is null && ipAddresses is null ? default : new RemotePrivateEndpointConnectionARMResourceProperties(provisioningState, privateEndpointId is null ? default : new ArmIdWrapper(privateEndpointId, default), privateLinkServiceConnectionState, (ipAddresses ?? new ChangeTrackingList<IPAddress>()).ToList(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of RemotePrivateEndpointConnectionARMResourceData for mocking. </summary>
        public static RemotePrivateEndpointConnectionARMResourceData RemotePrivateEndpointConnectionARMResourceData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string provisioningState, ResourceIdentifier privateEndpointId = default, PrivateLinkConnectionState privateLinkServiceConnectionState = default, IEnumerable<IPAddress> ipAddresses = default)
        {
            return new RemotePrivateEndpointConnectionARMResourceData(id, name, resourceType, systemData, provisioningState is null && privateEndpointId is null && privateLinkServiceConnectionState is null && ipAddresses is null ? default : new RemotePrivateEndpointConnectionARMResourceProperties(provisioningState, privateEndpointId is null ? default : new ArmIdWrapper(privateEndpointId, default), privateLinkServiceConnectionState, (ipAddresses ?? new ChangeTrackingList<IPAddress>()).ToList(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of ResourceHealthMetadataData for mocking. </summary>
        public static ResourceHealthMetadataData ResourceHealthMetadataData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string category, bool? isSignalAvailable = default)
        {
            return new ResourceHealthMetadataData(id, name, resourceType, systemData, category is null && isSignalAvailable is null ? default : new ResourceHealthMetadataProperties(category, isSignalAvailable, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of SiteExtensionInfoData for mocking. </summary>
        public static SiteExtensionInfoData SiteExtensionInfoData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string extensionId, string title, SiteExtensionType? extensionType = default, string summary = default, string description = default, string version = default, Uri extensionUri = default, Uri projectUri = default, Uri iconUri = default, Uri licenseUri = default, Uri feedUri = default, IEnumerable<string> authors = default, string installerCommandLineParams = default, DateTimeOffset? publishedOn = default, int? downloadCount = default, bool? localIsLatestVersion = default, string localPath = default, DateTimeOffset? installedOn = default, string provisioningState = default, string comment = default)
        {
            return new SiteExtensionInfoData(id, name, resourceType, systemData, extensionId is null && title is null && extensionType is null && summary is null && description is null && version is null && extensionUri is null && projectUri is null && iconUri is null && licenseUri is null && feedUri is null && authors is null && installerCommandLineParams is null && publishedOn is null && downloadCount is null && localIsLatestVersion is null && localPath is null && installedOn is null && provisioningState is null && comment is null ? default : new SiteExtensionInfoProperties(extensionId, title, extensionType, summary, description, version, extensionUri, projectUri, iconUri, licenseUri, feedUri, (authors ?? new ChangeTrackingList<string>()).ToList(), installerCommandLineParams, publishedOn, downloadCount, localIsLatestVersion, localPath, installedOn, provisioningState, comment, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of SiteLogsConfigData for mocking. </summary>
        public static SiteLogsConfigData SiteLogsConfigData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, ApplicationLogsConfig applicationLogs = default, AppServiceHttpLogsConfig httpLogs = default, bool? isFailedRequestsTracingEnabled = default, bool? isDetailedErrorMessagesEnabled = default)
        {
            return new SiteLogsConfigData(id, name, resourceType, systemData, applicationLogs is null && httpLogs is null && isFailedRequestsTracingEnabled is null && isDetailedErrorMessagesEnabled is null ? default : new SiteLogsConfigProperties(applicationLogs, httpLogs, isFailedRequestsTracingEnabled is null ? default : new WebAppEnabledConfig(isFailedRequestsTracingEnabled, default), isDetailedErrorMessagesEnabled is null ? default : new WebAppEnabledConfig(isDetailedErrorMessagesEnabled, default), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of SitePatchInfo for mocking. </summary>
        public static SitePatchInfo SitePatchInfo(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, ManagedServiceIdentity identity, string state, IEnumerable<string> hostNames, string repositorySiteName, AppServiceUsageState? usageState, bool? isEnabled, IEnumerable<string> enabledHostNames, WebSiteAvailabilityState? availabilityState, IEnumerable<HostNameSslState> hostNameSslStates, ResourceIdentifier serverFarmId, bool? isReserved, bool? isXenon, bool? isHyperV, DateTimeOffset? lastModifiedOn, SiteDnsConfig dnsConfiguration, SiteConfigProperties siteConfig, IEnumerable<string> trafficManagerHostNames, bool? isScmSiteAlsoStopped, string targetSwapSlot, HostingEnvironmentProfile hostingEnvironmentProfile, bool? isClientAffinityEnabled, bool? isClientAffinityProxyEnabled, bool? isClientCertEnabled, ClientCertMode? clientCertMode, string clientCertExclusionPaths, bool? isHostNameDisabled, string customDomainVerificationId, string outboundIPAddresses, string possibleOutboundIPAddresses, int? containerSize, int? dailyMemoryTimeQuota, DateTimeOffset? suspendOn, int? maxNumberOfWorkers, CloningInfo cloningInfo, string resourceGroup, bool? isDefaultContainer, string defaultHostName, SlotSwapStatus slotSwapStatus, bool? isHttpsOnly, RedundancyMode? redundancyMode, Guid? inProgressOperationId, string publicNetworkAccess, bool? isStorageAccountRequired, string keyVaultReferenceIdentity, ResourceIdentifier virtualNetworkSubnetId, string kind) => SitePatchInfo(id, name, resourceType, systemData, identity, state, hostNames, repositorySiteName, usageState, isEnabled, enabledHostNames, availabilityState, hostNameSslStates, serverFarmId, isReserved, isXenon, isHyperV, lastModifiedOn, dnsConfiguration, siteConfig, trafficManagerHostNames, isScmSiteAlsoStopped, targetSwapSlot, hostingEnvironmentProfile, isClientAffinityEnabled, isClientAffinityProxyEnabled, isClientCertEnabled, clientCertMode, clientCertExclusionPaths, isHostNameDisabled, customDomainVerificationId, outboundIPAddresses, possibleOutboundIPAddresses, containerSize, dailyMemoryTimeQuota, suspendOn, maxNumberOfWorkers, cloningInfo, resourceGroup, isDefaultContainer, defaultHostName, slotSwapStatus, isHttpsOnly, redundancyMode, inProgressOperationId, publicNetworkAccess, isStorageAccountRequired, keyVaultReferenceIdentity, virtualNetworkSubnetId, kind, default(bool?), default(AIIntegration));

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of SiteSourceControlData for mocking. </summary>
        public static SiteSourceControlData SiteSourceControlData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, Uri repoUri = default, string branch = default, bool? isManualIntegration = default, bool? isGitHubAction = default, bool? isDeploymentRollbackEnabled = default, bool? isMercurial = default, GitHubActionConfiguration gitHubActionConfiguration = default)
        {
            return new SiteSourceControlData(id, name, resourceType, systemData, repoUri is null && branch is null && isManualIntegration is null && isGitHubAction is null && isDeploymentRollbackEnabled is null && isMercurial is null && gitHubActionConfiguration is null ? default : new SiteSourceControlProperties(repoUri, branch, isManualIntegration, isGitHubAction, isDeploymentRollbackEnabled, isMercurial, gitHubActionConfiguration, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of SlotConfigNamesResourceData for mocking. </summary>
        public static SlotConfigNamesResourceData SlotConfigNamesResourceData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, IEnumerable<string> connectionStringNames = default, IEnumerable<string> appSettingNames = default, IEnumerable<string> azureStorageConfigNames = default)
        {
            return new SlotConfigNamesResourceData(id, name, resourceType, systemData, connectionStringNames is null && appSettingNames is null && azureStorageConfigNames is null ? default : new SlotConfigNamesProperties((connectionStringNames ?? new ChangeTrackingList<string>()).ToList(), (appSettingNames ?? new ChangeTrackingList<string>()).ToList(), (azureStorageConfigNames ?? new ChangeTrackingList<string>()).ToList(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of StaticSiteBasicAuthPropertyData for mocking. </summary>
        public static StaticSiteBasicAuthPropertyData StaticSiteBasicAuthPropertyData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string password, Uri secretUri = default, string applicableEnvironmentsMode = default, IEnumerable<string> environments = default, string secretState = default)
        {
            return new StaticSiteBasicAuthPropertyData(id, name, resourceType, systemData, password is null && secretUri is null && applicableEnvironmentsMode is null && environments is null && secretState is null ? default : new StaticSiteBasicAuthPropertyProperties(password, secretUri, applicableEnvironmentsMode, (environments ?? new ChangeTrackingList<string>()).ToList(), secretState, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of StaticSiteBuildData for mocking. </summary>
        public static StaticSiteBuildData StaticSiteBuildData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string buildId, string sourceBranch, string pullRequestTitle, string hostname, DateTimeOffset? createdOn = default, DateTimeOffset? lastUpdatedOn = default, StaticSiteBuildStatus? status = default, IEnumerable<StaticSiteUserProvidedFunctionAppData> userProvidedFunctionApps = default, IEnumerable<StaticSiteLinkedBackendInfo> linkedBackends = default, IEnumerable<StaticSiteDatabaseConnectionOverview> databaseConnections = default)
        {
            return new StaticSiteBuildData(id, name, resourceType, systemData, buildId is null && sourceBranch is null && pullRequestTitle is null && hostname is null && createdOn is null && lastUpdatedOn is null && status is null && userProvidedFunctionApps is null && linkedBackends is null && databaseConnections is null ? default : new StaticSiteBuildARMResourceProperties(buildId, sourceBranch, pullRequestTitle, hostname, createdOn, lastUpdatedOn, status, (userProvidedFunctionApps ?? new ChangeTrackingList<StaticSiteUserProvidedFunctionAppData>()).ToList(), (linkedBackends ?? new ChangeTrackingList<StaticSiteLinkedBackendInfo>()).ToList(), (databaseConnections ?? new ChangeTrackingList<StaticSiteDatabaseConnectionOverview>()).ToList(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of StaticSiteCustomDomainOverviewData for mocking. </summary>
        public static StaticSiteCustomDomainOverviewData StaticSiteCustomDomainOverviewData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string domainName, DateTimeOffset? createdOn = default, CustomDomainStatus? status = default, string validationToken = default, string errorMessage = default)
        {
            return new StaticSiteCustomDomainOverviewData(id, name, resourceType, systemData, domainName is null && createdOn is null && status is null && validationToken is null && errorMessage is null ? default : new StaticSiteCustomDomainOverviewARMResourceProperties(domainName, createdOn, status, validationToken, errorMessage, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of StaticSiteData for mocking. </summary>
        public static StaticSiteData StaticSiteData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, AppServiceSkuDescription sku = default, ManagedServiceIdentity identity = default, string defaultHostname = default, Uri repositoryUri = default, string branch = default, IEnumerable<string> customDomains = default, string repositoryToken = default, StaticSiteBuildProperties buildProperties = default, IEnumerable<ResponseMessageEnvelopeRemotePrivateEndpointConnection> privateEndpointConnections = default, StagingEnvironmentPolicy? stagingEnvironmentPolicy = default, bool? allowConfigFileUpdates = default, StaticSiteTemplate templateProperties = default, string contentDistributionEndpoint = default, string keyVaultReferenceIdentity = default, IEnumerable<StaticSiteUserProvidedFunctionAppData> userProvidedFunctionApps = default, IEnumerable<StaticSiteLinkedBackendInfo> linkedBackends = default, string provider = default, EnterpriseGradeCdnStatus? enterpriseGradeCdnStatus = default, string publicNetworkAccess = default, IEnumerable<StaticSiteDatabaseConnectionOverview> databaseConnections = default, string kind = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();
            return new StaticSiteData(id, name, resourceType, systemData, tags ?? new ChangeTrackingDictionary<string, string>(), location, defaultHostname is null && repositoryUri is null && branch is null && customDomains is null && repositoryToken is null && buildProperties is null && privateEndpointConnections is null && stagingEnvironmentPolicy is null && allowConfigFileUpdates is null && templateProperties is null && contentDistributionEndpoint is null && keyVaultReferenceIdentity is null && userProvidedFunctionApps is null && linkedBackends is null && provider is null && enterpriseGradeCdnStatus is null && publicNetworkAccess is null && databaseConnections is null ? default : new StaticSiteProperties(defaultHostname, repositoryUri, branch, (customDomains ?? new ChangeTrackingList<string>()).ToList(), repositoryToken, buildProperties, (privateEndpointConnections ?? new ChangeTrackingList<ResponseMessageEnvelopeRemotePrivateEndpointConnection>()).ToList(), stagingEnvironmentPolicy, allowConfigFileUpdates, templateProperties, contentDistributionEndpoint, keyVaultReferenceIdentity, (userProvidedFunctionApps ?? new ChangeTrackingList<StaticSiteUserProvidedFunctionAppData>()).ToList(), (linkedBackends ?? new ChangeTrackingList<StaticSiteLinkedBackendInfo>()).ToList(), provider, enterpriseGradeCdnStatus, publicNetworkAccess, (databaseConnections ?? new ChangeTrackingList<StaticSiteDatabaseConnectionOverview>()).ToList(), default), kind, sku, identity, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of StaticSiteData for mocking. </summary>
        public static StaticSiteData StaticSiteData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, string kind, AppServiceSkuDescription sku = default, ManagedServiceIdentity identity = default, string defaultHostname = default, Uri repositoryUri = default, string branch = default, IEnumerable<string> customDomains = default, string repositoryToken = default, StaticSiteBuildProperties buildProperties = default, IEnumerable<ResponseMessageEnvelopeRemotePrivateEndpointConnection> privateEndpointConnections = default, StagingEnvironmentPolicy? stagingEnvironmentPolicy = default, bool? allowConfigFileUpdates = default, StaticSiteTemplate templateProperties = default, string contentDistributionEndpoint = default, string keyVaultReferenceIdentity = default, IEnumerable<StaticSiteUserProvidedFunctionAppData> userProvidedFunctionApps = default, IEnumerable<StaticSiteLinkedBackendInfo> linkedBackends = default, string provider = default, EnterpriseGradeCdnStatus? enterpriseGradeCdnStatus = default, string publicNetworkAccess = default, IEnumerable<StaticSiteDatabaseConnectionOverview> databaseConnections = default)
        {
            return new StaticSiteData(id, name, resourceType, systemData, tags ?? new ChangeTrackingDictionary<string, string>(), location, defaultHostname is null && repositoryUri is null && branch is null && customDomains is null && repositoryToken is null && buildProperties is null && privateEndpointConnections is null && stagingEnvironmentPolicy is null && allowConfigFileUpdates is null && templateProperties is null && contentDistributionEndpoint is null && keyVaultReferenceIdentity is null && userProvidedFunctionApps is null && linkedBackends is null && provider is null && enterpriseGradeCdnStatus is null && publicNetworkAccess is null && databaseConnections is null ? default : new StaticSiteProperties(defaultHostname, repositoryUri, branch, (customDomains ?? new ChangeTrackingList<string>()).ToList(), repositoryToken, buildProperties, (privateEndpointConnections ?? new ChangeTrackingList<ResponseMessageEnvelopeRemotePrivateEndpointConnection>()).ToList(), stagingEnvironmentPolicy, allowConfigFileUpdates, templateProperties, contentDistributionEndpoint, keyVaultReferenceIdentity, (userProvidedFunctionApps ?? new ChangeTrackingList<StaticSiteUserProvidedFunctionAppData>()).ToList(), (linkedBackends ?? new ChangeTrackingList<StaticSiteLinkedBackendInfo>()).ToList(), provider, enterpriseGradeCdnStatus, publicNetworkAccess, (databaseConnections ?? new ChangeTrackingList<StaticSiteDatabaseConnectionOverview>()).ToList(), default), kind, sku, identity, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of StaticSiteDatabaseConnectionData for mocking. </summary>
        public static StaticSiteDatabaseConnectionData StaticSiteDatabaseConnectionData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, ResourceIdentifier resourceId = default, string connectionIdentity = default, string connectionString = default, string region = default, IEnumerable<StaticSiteDatabaseConnectionConfigurationFileOverview> configurationFiles = default)
        {
            return new StaticSiteDatabaseConnectionData(id, name, resourceType, systemData, resourceId is null && connectionIdentity is null && connectionString is null && region is null && configurationFiles is null ? default : new DatabaseConnectionProperties(resourceId, connectionIdentity, connectionString, region, (configurationFiles ?? new ChangeTrackingList<StaticSiteDatabaseConnectionConfigurationFileOverview>()).ToList(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of StaticSiteLinkedBackendData for mocking. </summary>
        public static StaticSiteLinkedBackendData StaticSiteLinkedBackendData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, ResourceIdentifier backendResourceId = default, string region = default, DateTimeOffset? createdOn = default, string provisioningState = default)
        {
            return new StaticSiteLinkedBackendData(id, name, resourceType, systemData, backendResourceId is null && region is null && createdOn is null && provisioningState is null ? default : new StaticSiteLinkedBackendARMResourceProperties(backendResourceId, region, createdOn, provisioningState, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of StaticSiteUserProvidedFunctionAppData for mocking. </summary>
        public static StaticSiteUserProvidedFunctionAppData StaticSiteUserProvidedFunctionAppData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, ResourceIdentifier functionAppResourceId = default, string functionAppRegion = default, DateTimeOffset? createdOn = default)
        {
            return new StaticSiteUserProvidedFunctionAppData(id, name, resourceType, systemData, functionAppResourceId is null && functionAppRegion is null && createdOn is null ? default : new StaticSiteUserProvidedFunctionAppProperties(functionAppResourceId, functionAppRegion, createdOn, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of SwiftVirtualNetworkData for mocking. </summary>
        public static SwiftVirtualNetworkData SwiftVirtualNetworkData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, ResourceIdentifier subnetResourceId = default, bool? isSwiftSupported = default)
        {
            return new SwiftVirtualNetworkData(id, name, resourceType, systemData, subnetResourceId is null && isSwiftSupported is null ? default : new SwiftVirtualNetworkProperties(subnetResourceId, isSwiftSupported, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of TriggeredJobHistoryData for mocking. </summary>
        public static TriggeredJobHistoryData TriggeredJobHistoryData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, IEnumerable<TriggeredJobRun> runs = default)
        {
            return new TriggeredJobHistoryData(id, name, resourceType, systemData, runs is null ? default : new TriggeredJobHistoryProperties((runs ?? new ChangeTrackingList<TriggeredJobRun>()).ToList(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of TriggeredWebJobData for mocking. </summary>
        public static TriggeredWebJobData TriggeredWebJobData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, TriggeredJobRun latestRun = default, Uri historyUri = default, Uri schedulerLogsUri = default, string runCommand = default, Uri uri = default, Uri extraInfoUri = default, WebJobType? webJobType = default, string error = default, bool? isUsingSdk = default, string publicNetworkAccess = default, bool? isStorageAccountRequired = default, IDictionary<string, BinaryData> settings = default)
        {
            return new TriggeredWebJobData(id, name, resourceType, systemData, latestRun is null && historyUri is null && schedulerLogsUri is null && runCommand is null && uri is null && extraInfoUri is null && webJobType is null && error is null && isUsingSdk is null && publicNetworkAccess is null && isStorageAccountRequired is null && settings is null ? default : new TriggeredWebJobProperties(latestRun, historyUri, schedulerLogsUri, runCommand, uri, extraInfoUri, webJobType, error, isUsingSdk, publicNetworkAccess, isStorageAccountRequired, settings ?? new ChangeTrackingDictionary<string, BinaryData>(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of WebAppBackupData for mocking. </summary>
        public static WebAppBackupData WebAppBackupData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, int? backupId = default, Uri storageAccountUri = default, string blobName = default, string backupName = default, WebAppBackupStatus? status = default, long? sizeInBytes = default, DateTimeOffset? createdOn = default, string log = default, IEnumerable<AppServiceDatabaseBackupSetting> databases = default, bool? isScheduled = default, DateTimeOffset? lastRestoreOn = default, DateTimeOffset? finishedOn = default, string correlationId = default, long? websiteSizeInBytes = default)
        {
            return new WebAppBackupData(id, name, resourceType, systemData, backupId is null && storageAccountUri is null && blobName is null && backupName is null && status is null && sizeInBytes is null && createdOn is null && log is null && databases is null && isScheduled is null && lastRestoreOn is null && finishedOn is null && correlationId is null && websiteSizeInBytes is null ? default : new BackupItemProperties(backupId, storageAccountUri, blobName, backupName, status, sizeInBytes, createdOn, log, (databases ?? new ChangeTrackingList<AppServiceDatabaseBackupSetting>()).ToList(), isScheduled, lastRestoreOn, finishedOn, correlationId, websiteSizeInBytes, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of WebJobData for mocking. </summary>
        public static WebJobData WebJobData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string runCommand, Uri uri = default, Uri extraInfoUri = default, WebJobType? webJobType = default, string error = default, bool? isUsingSdk = default, IDictionary<string, BinaryData> settings = default)
        {
            return new WebJobData(id, name, resourceType, systemData, runCommand is null && uri is null && extraInfoUri is null && webJobType is null && error is null && isUsingSdk is null && settings is null ? default : new WebJobProperties(runCommand, uri, extraInfoUri, webJobType, error, isUsingSdk, settings ?? new ChangeTrackingDictionary<string, BinaryData>(), default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of WebSiteData for mocking. </summary>
        public static WebSiteData WebSiteData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, ManagedServiceIdentity identity, ExtendedLocation extendedLocation, string state, IEnumerable<string> hostNames, string repositorySiteName, AppServiceUsageState? usageState, bool? isEnabled, IEnumerable<string> enabledHostNames, WebSiteAvailabilityState? availabilityState, IEnumerable<HostNameSslState> hostNameSslStates, ResourceIdentifier appServicePlanId, bool? isReserved, bool? isXenon, bool? isHyperV, DateTimeOffset? lastModifiedTimeUtc, SiteDnsConfig dnsConfiguration, OutboundVnetRouting outboundVnetRouting, SiteConfigProperties siteConfig, FunctionAppConfig functionAppConfig, AppDaprConfig daprConfig, string workloadProfileName, FunctionAppResourceConfig resourceConfig, IEnumerable<string> trafficManagerHostNames, bool? isScmSiteAlsoStopped, string targetSwapSlot, HostingEnvironmentProfile hostingEnvironmentProfile, bool? isClientAffinityEnabled, bool? isClientAffinityPartitioningEnabled, bool? isClientAffinityProxyEnabled, bool? isClientCertEnabled, ClientCertMode? clientCertMode, string clientCertExclusionPaths, AppServiceIPMode? ipMode, bool? isEndToEndEncryptionEnabled, bool? isSshEnabled, bool? isHostNameDisabled, string customDomainVerificationId, string outboundIPAddresses, string possibleOutboundIPAddresses, int? containerSize, int? dailyMemoryTimeQuota, DateTimeOffset? suspendOn, int? maxNumberOfWorkers, CloningInfo cloningInfo, string resourceGroup, bool? isDefaultContainer, string defaultHostName, SlotSwapStatus slotSwapStatus, bool? isHttpsOnly, RedundancyMode? redundancyMode, Guid? inProgressOperationId, string publicNetworkAccess, bool? isStorageAccountRequired, string keyVaultReferenceIdentity, AutoGeneratedDomainNameLabelScope? autoGeneratedDomainNameLabelScope, ResourceIdentifier virtualNetworkSubnetId, string managedEnvironmentId, string sku, string kind) => WebSiteData(id, name, resourceType, systemData, tags, location, identity, extendedLocation, state, hostNames, repositorySiteName, usageState, isEnabled, enabledHostNames, availabilityState, hostNameSslStates, appServicePlanId, isReserved, isXenon, isHyperV, lastModifiedTimeUtc, dnsConfiguration, outboundVnetRouting, siteConfig, functionAppConfig, daprConfig, workloadProfileName, resourceConfig, trafficManagerHostNames, isScmSiteAlsoStopped, targetSwapSlot, hostingEnvironmentProfile, isClientAffinityEnabled, isClientAffinityPartitioningEnabled, isClientAffinityProxyEnabled, isClientCertEnabled, clientCertMode, clientCertExclusionPaths, ipMode, isEndToEndEncryptionEnabled, isSshEnabled, isHostNameDisabled, customDomainVerificationId, outboundIPAddresses, possibleOutboundIPAddresses, containerSize, dailyMemoryTimeQuota, suspendOn, maxNumberOfWorkers, cloningInfo, resourceGroup, isDefaultContainer, defaultHostName, slotSwapStatus, isHttpsOnly, redundancyMode, inProgressOperationId, publicNetworkAccess, isStorageAccountRequired, keyVaultReferenceIdentity, autoGeneratedDomainNameLabelScope, virtualNetworkSubnetId, managedEnvironmentId, sku, kind, default(bool?), default(AIIntegration), default(PlatformReleaseChannel?));

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of WebSiteData for mocking. </summary>
        public static WebSiteData WebSiteData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, ManagedServiceIdentity identity, ExtendedLocation extendedLocation, string kind, string state, IEnumerable<string> hostNames = default, string repositorySiteName = default, AppServiceUsageState? usageState = default, bool? isEnabled = default, IEnumerable<string> enabledHostNames = default, WebSiteAvailabilityState? availabilityState = default, IEnumerable<HostNameSslState> hostNameSslStates = default, ResourceIdentifier appServicePlanId = default, bool? isReserved = default, bool? isXenon = default, bool? isHyperV = default, DateTimeOffset? lastModifiedTimeUtc = default, SiteDnsConfig dnsConfiguration = default, OutboundVnetRouting outboundVnetRouting = default, SiteConfigProperties siteConfig = default, FunctionAppConfig functionAppConfig = default, AppDaprConfig daprConfig = default, string workloadProfileName = default, FunctionAppResourceConfig resourceConfig = default, IEnumerable<string> trafficManagerHostNames = default, bool? isScmSiteAlsoStopped = default, string targetSwapSlot = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, bool? isClientAffinityEnabled = default, bool? isClientAffinityPartitioningEnabled = default, bool? isClientAffinityProxyEnabled = default, bool? isClientCertEnabled = default, ClientCertMode? clientCertMode = default, string clientCertExclusionPaths = default, AppServiceIPMode? ipMode = default, bool? isEndToEndEncryptionEnabled = default, bool? isSshEnabled = default, bool? isHostNameDisabled = default, string customDomainVerificationId = default, string outboundIPAddresses = default, string possibleOutboundIPAddresses = default, int? containerSize = default, int? dailyMemoryTimeQuota = default, DateTimeOffset? suspendOn = default, int? maxNumberOfWorkers = default, CloningInfo cloningInfo = default, string resourceGroup = default, bool? isDefaultContainer = default, string defaultHostName = default, SlotSwapStatus slotSwapStatus = default, bool? isHttpsOnly = default, RedundancyMode? redundancyMode = default, Guid? inProgressOperationId = default, string publicNetworkAccess = default, bool? isStorageAccountRequired = default, string keyVaultReferenceIdentity = default, AutoGeneratedDomainNameLabelScope? autoGeneratedDomainNameLabelScope = default, ResourceIdentifier virtualNetworkSubnetId = default, string managedEnvironmentId = default, string sku = default)
        {
            return new WebSiteData(id, name, resourceType, systemData, tags ?? new ChangeTrackingDictionary<string, string>(), location, state is null && hostNames is null && repositorySiteName is null && usageState is null && isEnabled is null && enabledHostNames is null && availabilityState is null && hostNameSslStates is null && appServicePlanId is null && isReserved is null && isXenon is null && isHyperV is null && lastModifiedTimeUtc is null && dnsConfiguration is null && outboundVnetRouting is null && siteConfig is null && functionAppConfig is null && daprConfig is null && workloadProfileName is null && resourceConfig is null && trafficManagerHostNames is null && isScmSiteAlsoStopped is null && targetSwapSlot is null && hostingEnvironmentProfile is null && isClientAffinityEnabled is null && isClientAffinityPartitioningEnabled is null && isClientAffinityProxyEnabled is null && isClientCertEnabled is null && clientCertMode is null && clientCertExclusionPaths is null && ipMode is null && isEndToEndEncryptionEnabled is null && isSshEnabled is null && isHostNameDisabled is null && customDomainVerificationId is null && outboundIPAddresses is null && possibleOutboundIPAddresses is null && containerSize is null && dailyMemoryTimeQuota is null && suspendOn is null && maxNumberOfWorkers is null && cloningInfo is null && resourceGroup is null && isDefaultContainer is null && defaultHostName is null && slotSwapStatus is null && isHttpsOnly is null && redundancyMode is null && inProgressOperationId is null && publicNetworkAccess is null && isStorageAccountRequired is null && keyVaultReferenceIdentity is null && autoGeneratedDomainNameLabelScope is null && virtualNetworkSubnetId is null && managedEnvironmentId is null && sku is null ? default : new SiteProperties(state, (hostNames ?? new ChangeTrackingList<string>()).ToList(), repositorySiteName, usageState, isEnabled, default, (enabledHostNames ?? new ChangeTrackingList<string>()).ToList(), availabilityState, (hostNameSslStates ?? new ChangeTrackingList<HostNameSslState>()).ToList(), appServicePlanId, isReserved, isXenon, isHyperV, lastModifiedTimeUtc, dnsConfiguration, outboundVnetRouting, siteConfig, functionAppConfig, daprConfig, default, workloadProfileName, resourceConfig, (trafficManagerHostNames ?? new ChangeTrackingList<string>()).ToList(), isScmSiteAlsoStopped, targetSwapSlot, hostingEnvironmentProfile, isClientAffinityEnabled, isClientAffinityPartitioningEnabled, isClientAffinityProxyEnabled, isClientCertEnabled, clientCertMode, clientCertExclusionPaths, ipMode, isEndToEndEncryptionEnabled, isSshEnabled, isHostNameDisabled, customDomainVerificationId, outboundIPAddresses, possibleOutboundIPAddresses, containerSize, dailyMemoryTimeQuota, suspendOn, maxNumberOfWorkers, cloningInfo, resourceGroup, isDefaultContainer, defaultHostName, slotSwapStatus, isHttpsOnly, redundancyMode, inProgressOperationId, publicNetworkAccess, isStorageAccountRequired, keyVaultReferenceIdentity, autoGeneratedDomainNameLabelScope, virtualNetworkSubnetId, managedEnvironmentId, sku, default, default), identity, extendedLocation, kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of WebSiteInstanceStatusData for mocking. </summary>
        public static WebSiteInstanceStatusData WebSiteInstanceStatusData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, SiteRuntimeState? state = default, Uri statusUri = default, Uri detectorUri = default, Uri consoleUri = default, string healthCheckUrlString = default, IDictionary<string, ContainerInfo> containers = default, string physicalZone = default)
        {
            return new WebSiteInstanceStatusData(id, name, resourceType, systemData, state is null && statusUri is null && detectorUri is null && consoleUri is null && healthCheckUrlString is null && containers is null && physicalZone is null ? default : new WebSiteInstanceStatusProperties(state, statusUri, detectorUri, consoleUri, healthCheckUrlString, containers ?? new ChangeTrackingDictionary<string, ContainerInfo>(), physicalZone, default), kind, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of WorkflowData for mocking. </summary>
        public static WorkflowData WorkflowData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, ManagedServiceIdentity identity = default, WorkflowProvisioningState? provisioningState = default, DateTimeOffset? createdOn = default, DateTimeOffset? changedOn = default, WorkflowState? state = default, string version = default, string accessEndpoint = default, FlowEndpointsConfiguration endpointsConfiguration = default, FlowAccessControlConfiguration accessControl = default, WorkflowSku sku = default, WorkflowResourceReference integrationAccount = default, WorkflowResourceReference integrationServiceEnvironment = default, BinaryData definition = default, IDictionary<string, WorkflowContent> parameters = default, AppServiceKind? kind = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();
            return new WorkflowData(id, name, resourceType, systemData, tags ?? new ChangeTrackingDictionary<string, string>(), location, provisioningState is null && createdOn is null && changedOn is null && state is null && version is null && accessEndpoint is null && endpointsConfiguration is null && accessControl is null && sku is null && integrationAccount is null && integrationServiceEnvironment is null && definition is null && parameters is null && kind is null ? default : new WorkflowProperties(provisioningState, createdOn, changedOn, state, version, accessEndpoint, endpointsConfiguration, accessControl, sku, integrationAccount, integrationServiceEnvironment, definition, parameters ?? new ChangeTrackingDictionary<string, WorkflowContent>(), kind, default), identity, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of WorkflowEnvelopeData for mocking. </summary>
        public static WorkflowEnvelopeData WorkflowEnvelopeData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string kind = default, AzureLocation? location = default, WorkflowEnvelopeProperties properties = default)
        {
            return new WorkflowEnvelopeData(id, name, resourceType, systemData, properties, kind, location, default);
        }

        // Preserve the GA positional overload's optional suffix without making the primary overload ambiguous.
        /// <summary> Initializes a new instance of AppServiceVirtualNetworkRoute for mocking. </summary>
        public static AppServiceVirtualNetworkRoute AppServiceVirtualNetworkRoute(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string kind, string startAddress, string endAddress, AppServiceVirtualNetworkRouteType? routeType = default)
        {
            return new AppServiceVirtualNetworkRoute(id, name, resourceType, systemData, startAddress is null && endAddress is null && routeType is null ? default : new VnetRouteProperties(startAddress, endAddress, routeType, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "recommendationName"> Unique name of the rule. </param>
        /// <param name = "displayName"> UI friendly name of the rule. </param>
        /// <param name = "message"> Localized name of the rule (Good for UI). </param>
        /// <param name = "recommendationId">
        /// Recommendation ID of an associated recommendation object tied to the rule, if exists.
        /// If such an object doesn't exist, it is set to null.
        /// </param>
        /// <param name = "description"> Localized detailed description of the rule. </param>
        /// <param name = "actionName"> Name of action that is recommended by this rule in string. </param>
        /// <param name = "level"> Level of impact indicating how critical this rule is. </param>
        /// <param name = "channels"> List of available channels that this rule applies. </param>
        /// <param name = "categoryTags"> The list of category tags that this recommendation rule belongs to. </param>
        /// <param name = "isDynamic"> True if this is associated with a dynamically added rule. </param>
        /// <param name = "extensionName"> Extension name of the portal if exists. Applicable to dynamic rule only. </param>
        /// <param name = "bladeName"> Deep link to a blade on the portal. Applicable to dynamic rule only. </param>
        /// <param name = "forwardLink"> Forward link to an external document associated with the rule. Applicable to dynamic rule only. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.RecommendationRuleData"/> instance for mocking. </returns>
        public static RecommendationRuleData RecommendationRuleData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string recommendationName = default, string displayName = default, string message = default, Guid? recommendationId = default, string description = default, string actionName = default, NotificationLevel? level = default, RecommendationChannel? channels = default, IEnumerable<string> categoryTags = default, bool? isDynamic = default, string extensionName = default, string bladeName = default, string forwardLink = default, string kind = default)
        {
            return new RecommendationRuleData(id, name, resourceType, systemData, recommendationName is null && displayName is null && message is null && recommendationId is null && description is null && actionName is null && level is null && channels is null && categoryTags is null && isDynamic is null && extensionName is null && bladeName is null && forwardLink is null ? default : new RecommendationRuleProperties(recommendationName, displayName, message, recommendationId, description, actionName, level, channels, (categoryTags ?? new ChangeTrackingList<string>()).ToList(), isDynamic, extensionName, bladeName, forwardLink, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "state"> Current state of the app. </param>
        /// <param name = "hostNames"> Hostnames associated with the app. </param>
        /// <param name = "repositorySiteName"> Name of the repository site. </param>
        /// <param name = "usageState"> State indicating whether the app has exceeded its quota usage. Read-only. </param>
        /// <param name = "isEnabled"> &lt;code&gt;true&lt;/code&gt; if the app is enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. Setting this value to false disables the app (takes the app offline). </param>
        /// <param name = "isSiteScopedCertificatesEnabled"> &lt;code&gt;true&lt;/code&gt; if site scoped certificates are enabled; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name = "enabledHostNames">
        /// Enabled hostnames for the app.Hostnames need to be assigned (see HostNames) AND enabled. Otherwise,
        /// the app is not served on those hostnames.
        /// </param>
        /// <param name = "availabilityState"> Management information availability state for the app. </param>
        /// <param name = "hostNameSslStates"> Hostname SSL states are used to manage the SSL bindings for app's hostnames. </param>
        /// <param name = "serverFarmId"> Resource ID of the associated App Service plan, formatted as: "/subscriptions/{subscriptionID}/resourceGroups/{groupName}/providers/Microsoft.Web/serverfarms/{appServicePlanName}". </param>
        /// <param name = "isReserved"> &lt;code&gt;true&lt;/code&gt; if reserved; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name = "isXenon"> Obsolete: Hyper-V sandbox. </param>
        /// <param name = "isHyperV"> Hyper-V sandbox. </param>
        /// <param name = "lastModifiedOn"> Last time the app was modified, in UTC. Read-only. </param>
        /// <param name = "dnsConfiguration"> Property to configure various DNS related settings for a site. </param>
        /// <param name = "siteConfig"> Configuration of the app. </param>
        /// <param name = "aiIntegration"> AI integration configuration for the app. </param>
        /// <param name = "trafficManagerHostNames"> Azure Traffic Manager hostnames associated with the app. Read-only. </param>
        /// <param name = "isScmSiteAlsoStopped"> &lt;code&gt;true&lt;/code&gt; to stop SCM (KUDU) site when the app is stopped; otherwise, &lt;code&gt;false&lt;/code&gt;. The default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name = "targetSwapSlot"> Specifies which deployment slot this app will swap into. Read-only. </param>
        /// <param name = "hostingEnvironmentProfile"> App Service Environment to use for the app. </param>
        /// <param name = "isClientAffinityEnabled"> &lt;code&gt;true&lt;/code&gt; to enable client affinity; &lt;code&gt;false&lt;/code&gt; to stop sending session affinity cookies, which route client requests in the same session to the same instance. Default is &lt;code&gt;true&lt;/code&gt;. </param>
        /// <param name = "isClientAffinityProxyEnabled"> &lt;code&gt;true&lt;/code&gt; to override client affinity cookie domain with X-Forwarded-Host request header. &lt;code&gt;false&lt;/code&gt; to use default domain. Default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name = "isClientCertEnabled"> &lt;code&gt;true&lt;/code&gt; to enable client certificate authentication (TLS mutual authentication); otherwise, &lt;code&gt;false&lt;/code&gt;. Default is &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name = "clientCertMode">
        /// This composes with ClientCertEnabled setting.
        /// <list type="bullet"><item><description>ClientCertEnabled: false means ClientCert is ignored.</description></item><item><description>ClientCertEnabled: true and ClientCertMode: Required means ClientCert is required.</description></item><item><description>ClientCertEnabled: true and ClientCertMode: Optional means ClientCert is optional or accepted.</description></item></list>
        /// </param>
        /// <param name = "clientCertExclusionPaths"> client certificate authentication comma-separated exclusion paths. </param>
        /// <param name = "isHostNameDisabled"> &lt;code&gt;true&lt;/code&gt; to disable the public hostnames of the app; otherwise, &lt;code&gt;false&lt;/code&gt;.\n If &lt;code&gt;true&lt;/code&gt;, the app is only accessible via API management process. </param>
        /// <param name = "customDomainVerificationId"> Unique identifier that verifies the custom domains assigned to the app. Customer will add this id to a txt record for verification. </param>
        /// <param name = "outboundIPAddresses"> List of IP addresses that the app uses for outbound connections (e.g. database access). Includes VIPs from tenants that site can be hosted with current settings. Read-only. </param>
        /// <param name = "possibleOutboundIPAddresses"> List of IP addresses that the app uses for outbound connections (e.g. database access). Includes VIPs from all tenants except dataComponent. Read-only. </param>
        /// <param name = "containerSize"> Size of the function container. </param>
        /// <param name = "dailyMemoryTimeQuota"> Maximum allowed daily memory-time quota (applicable on dynamic apps only). </param>
        /// <param name = "suspendOn"> App suspended till in case memory-time quota is exceeded. </param>
        /// <param name = "maxNumberOfWorkers">
        /// Maximum number of workers.
        /// This only applies to Functions container.
        /// </param>
        /// <param name = "cloningInfo"> If specified during app creation, the app is cloned from a source app. </param>
        /// <param name = "resourceGroup"> Name of the resource group the app belongs to. Read-only. </param>
        /// <param name = "isDefaultContainer"> &lt;code&gt;true&lt;/code&gt; if the app is a default container; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name = "defaultHostName"> Default hostname of the app. Read-only. </param>
        /// <param name = "slotSwapStatus"> Status of the last deployment slot swap operation. </param>
        /// <param name = "isHttpsOnly">
        /// HttpsOnly: configures a web site to accept only https requests. Issues redirect for
        /// http requests
        /// </param>
        /// <param name = "redundancyMode"> Site redundancy mode. </param>
        /// <param name = "inProgressOperationId"> Specifies an operation id if this site has a pending operation. </param>
        /// <param name = "publicNetworkAccess"> Property to allow or block all public traffic. Allowed Values: 'Enabled', 'Disabled' or an empty string. </param>
        /// <param name = "isStorageAccountRequired"> Checks if Customer provided storage account is required. </param>
        /// <param name = "keyVaultReferenceIdentity"> Identity to use for Key Vault Reference authentication. </param>
        /// <param name = "virtualNetworkSubnetId">
        /// Azure Resource Manager ID of the Virtual network and subnet to be joined by Regional VNET Integration.
        /// This must be of the form /subscriptions/{subscriptionName}/resourceGroups/{resourceGroupName}/providers/Microsoft.Network/virtualNetworks/{vnetName}/subnets/{subnetName}
        /// </param>
        /// <param name = "identity"> Managed service identity. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "Models.SitePatchInfo"/> instance for mocking. </returns>
        public static SitePatchInfo SitePatchInfo(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ManagedServiceIdentity identity = default, string state = default, IEnumerable<string> hostNames = default, string repositorySiteName = default, AppServiceUsageState? usageState = default, bool? isEnabled = default, IEnumerable<string> enabledHostNames = default, WebSiteAvailabilityState? availabilityState = default, IEnumerable<HostNameSslState> hostNameSslStates = default, ResourceIdentifier serverFarmId = default, bool? isReserved = default, bool? isXenon = default, bool? isHyperV = default, DateTimeOffset? lastModifiedOn = default, SiteDnsConfig dnsConfiguration = default, SiteConfigProperties siteConfig = default, IEnumerable<string> trafficManagerHostNames = default, bool? isScmSiteAlsoStopped = default, string targetSwapSlot = default, HostingEnvironmentProfile hostingEnvironmentProfile = default, bool? isClientAffinityEnabled = default, bool? isClientAffinityProxyEnabled = default, bool? isClientCertEnabled = default, ClientCertMode? clientCertMode = default, string clientCertExclusionPaths = default, bool? isHostNameDisabled = default, string customDomainVerificationId = default, string outboundIPAddresses = default, string possibleOutboundIPAddresses = default, int? containerSize = default, int? dailyMemoryTimeQuota = default, DateTimeOffset? suspendOn = default, int? maxNumberOfWorkers = default, CloningInfo cloningInfo = default, string resourceGroup = default, bool? isDefaultContainer = default, string defaultHostName = default, SlotSwapStatus slotSwapStatus = default, bool? isHttpsOnly = default, RedundancyMode? redundancyMode = default, Guid? inProgressOperationId = default, string publicNetworkAccess = default, bool? isStorageAccountRequired = default, string keyVaultReferenceIdentity = default, ResourceIdentifier virtualNetworkSubnetId = default, string kind = default, bool? isSiteScopedCertificatesEnabled = default, AIIntegration aiIntegration = default)
        {
            return new SitePatchInfo(id, name, resourceType, systemData, state is null && hostNames is null && repositorySiteName is null && usageState is null && isEnabled is null && isSiteScopedCertificatesEnabled is null && enabledHostNames is null && availabilityState is null && hostNameSslStates is null && serverFarmId is null && isReserved is null && isXenon is null && isHyperV is null && lastModifiedOn is null && dnsConfiguration is null && siteConfig is null && aiIntegration is null && trafficManagerHostNames is null && isScmSiteAlsoStopped is null && targetSwapSlot is null && hostingEnvironmentProfile is null && isClientAffinityEnabled is null && isClientAffinityProxyEnabled is null && isClientCertEnabled is null && clientCertMode is null && clientCertExclusionPaths is null && isHostNameDisabled is null && customDomainVerificationId is null && outboundIPAddresses is null && possibleOutboundIPAddresses is null && containerSize is null && dailyMemoryTimeQuota is null && suspendOn is null && maxNumberOfWorkers is null && cloningInfo is null && resourceGroup is null && isDefaultContainer is null && defaultHostName is null && slotSwapStatus is null && isHttpsOnly is null && redundancyMode is null && inProgressOperationId is null && publicNetworkAccess is null && isStorageAccountRequired is null && keyVaultReferenceIdentity is null && virtualNetworkSubnetId is null ? default : new SitePatchResourceProperties(state, (hostNames ?? new ChangeTrackingList<string>()).ToList(), repositorySiteName, usageState, isEnabled, isSiteScopedCertificatesEnabled, (enabledHostNames ?? new ChangeTrackingList<string>()).ToList(), availabilityState, (hostNameSslStates ?? new ChangeTrackingList<HostNameSslState>()).ToList(), serverFarmId, isReserved, isXenon, isHyperV, lastModifiedOn, dnsConfiguration, siteConfig, aiIntegration, (trafficManagerHostNames ?? new ChangeTrackingList<string>()).ToList(), isScmSiteAlsoStopped, targetSwapSlot, hostingEnvironmentProfile, isClientAffinityEnabled, isClientAffinityProxyEnabled, isClientCertEnabled, clientCertMode, clientCertExclusionPaths, isHostNameDisabled, customDomainVerificationId, outboundIPAddresses, possibleOutboundIPAddresses, containerSize, dailyMemoryTimeQuota, suspendOn, maxNumberOfWorkers, cloningInfo, resourceGroup, isDefaultContainer, defaultHostName, slotSwapStatus, isHttpsOnly, redundancyMode, inProgressOperationId, publicNetworkAccess, isStorageAccountRequired, keyVaultReferenceIdentity, virtualNetworkSubnetId, default), identity, kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "backupId"> Id of the backup. </param>
        /// <param name = "storageAccountUri"> SAS URL for the storage account container which contains this backup. </param>
        /// <param name = "blobName"> Name of the blob which contains data for this backup. </param>
        /// <param name = "backupName"> Name of this backup. </param>
        /// <param name = "status"> Backup status. </param>
        /// <param name = "sizeInBytes"> Size of the backup in bytes. </param>
        /// <param name = "createdOn"> Timestamp of the backup creation. </param>
        /// <param name = "log"> Details regarding this backup. Might contain an error message. </param>
        /// <param name = "databases"> List of databases included in the backup. </param>
        /// <param name = "isScheduled"> True if this backup has been created due to a schedule being triggered. </param>
        /// <param name = "lastRestoreOn"> Timestamp of a last restore operation which used this backup. </param>
        /// <param name = "finishedOn"> Timestamp when this backup finished. </param>
        /// <param name = "correlationId"> Unique correlation identifier. Please use this along with the timestamp while communicating with Azure support. </param>
        /// <param name = "websiteSizeInBytes"> Size of the original web app which has been backed up. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.WebAppBackupData"/> instance for mocking. </returns>
        public static WebAppBackupData WebAppBackupData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, int? backupId = default, Uri storageAccountUri = default, string blobName = default, string backupName = default, WebAppBackupStatus? status = default, long? sizeInBytes = default, DateTimeOffset? createdOn = default, string log = default, IEnumerable<AppServiceDatabaseBackupSetting> databases = default, bool? isScheduled = default, DateTimeOffset? lastRestoreOn = default, DateTimeOffset? finishedOn = default, string correlationId = default, long? websiteSizeInBytes = default, string kind = default)
        {
            return new WebAppBackupData(id, name, resourceType, systemData, backupId is null && storageAccountUri is null && blobName is null && backupName is null && status is null && sizeInBytes is null && createdOn is null && log is null && databases is null && isScheduled is null && lastRestoreOn is null && finishedOn is null && correlationId is null && websiteSizeInBytes is null ? default : new BackupItemProperties(backupId, storageAccountUri, blobName, backupName, status, sizeInBytes, createdOn, log, (databases ?? new ChangeTrackingList<AppServiceDatabaseBackupSetting>()).ToList(), isScheduled, lastRestoreOn, finishedOn, correlationId, websiteSizeInBytes, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "publishingUserName"> Username used for publishing. </param>
        /// <param name = "publishingPassword"> Password used for publishing. </param>
        /// <param name = "publishingPasswordHash"> Password hash used for publishing. </param>
        /// <param name = "publishingPasswordHashSalt"> Password hash salt used for publishing. </param>
        /// <param name = "scmUri"> Url of SCM site. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.PublishingUserData"/> instance for mocking. </returns>
        public static PublishingUserData PublishingUserData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string publishingUserName = default, string publishingPassword = default, string publishingPasswordHash = default, string publishingPasswordHashSalt = default, Uri scmUri = default, string kind = default)
        {
            return new PublishingUserData(id, name, resourceType, systemData, publishingUserName is null && publishingPassword is null && publishingPasswordHash is null && publishingPasswordHashSalt is null && scmUri is null ? default : new UserProperties(publishingUserName, publishingPassword, publishingPasswordHash, publishingPasswordHashSalt, scmUri, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "serviceBusNamespace"> The name of the Service Bus namespace. </param>
        /// <param name = "relayName"> The name of the Service Bus relay. </param>
        /// <param name = "relayArmId"> The ARM URI to the Service Bus relay. </param>
        /// <param name = "hostname"> The hostname of the endpoint. </param>
        /// <param name = "port"> The port of the endpoint. </param>
        /// <param name = "sendKeyName"> The name of the Service Bus key which has Send permissions. This is used to authenticate to Service Bus. </param>
        /// <param name = "sendKeyValue">
        /// The value of the Service Bus key. This is used to authenticate to Service Bus. In ARM this key will not be returned
        /// normally, use the POST /listKeys API instead.
        /// </param>
        /// <param name = "serviceBusSuffix"> The suffix for the service bus endpoint. By default this is .servicebus.windows.net. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.HybridConnectionData"/> instance for mocking. </returns>
        public static HybridConnectionData HybridConnectionData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string serviceBusNamespace = default, string relayName = default, ResourceIdentifier relayArmId = default, string hostname = default, int? port = default, string sendKeyName = default, string sendKeyValue = default, string serviceBusSuffix = default, string kind = default)
        {
            return new HybridConnectionData(id, name, resourceType, systemData, serviceBusNamespace is null && relayName is null && relayArmId is null && hostname is null && port is null && sendKeyName is null && sendKeyValue is null && serviceBusSuffix is null ? default : new HybridConnectionProperties(serviceBusNamespace, relayName, relayArmId, hostname, port, sendKeyName, sendKeyValue, serviceBusSuffix, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "entityName"> Gets or sets the EntityName. </param>
        /// <param name = "entityConnectionString"> Gets or sets the EntityConnectionString. </param>
        /// <param name = "resourceConnectionString"> Gets or sets the ResourceConnectionString. </param>
        /// <param name = "hostname"> Gets or sets the Hostname. </param>
        /// <param name = "port"> Gets or sets the Port. </param>
        /// <param name = "biztalkUri"> Gets or sets the BiztalkUri. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.RelayServiceConnectionEntityData"/> instance for mocking. </returns>
        public static RelayServiceConnectionEntityData RelayServiceConnectionEntityData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string entityName = default, string entityConnectionString = default, string resourceConnectionString = default, string hostname = default, int? port = default, Uri biztalkUri = default, string kind = default)
        {
            return new RelayServiceConnectionEntityData(id, name, resourceType, systemData, entityName is null && entityConnectionString is null && resourceConnectionString is null && hostname is null && port is null && biztalkUri is null ? default : new RelayServiceConnectionEntityProperties(entityName, entityConnectionString, resourceConnectionString, hostname, port, biztalkUri, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <summary> Workflow properties definition. </summary>
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "properties"> Additional workflow properties. </param>
        /// <param name = "kind"> The resource kind. </param>
        /// <param name = "location"> The resource location. </param>
        /// <returns> A new <see cref = "AppService.WorkflowEnvelopeData"/> instance for mocking. </returns>
        public static WorkflowEnvelopeData WorkflowEnvelopeData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, WorkflowEnvelopeProperties properties, string kind = default, AzureLocation? location = default)
        {
            return new WorkflowEnvelopeData(id, name, resourceType, systemData, properties, kind, location, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "current"> The current number of Hybrid Connections. </param>
        /// <param name = "maximum"> The maximum number of Hybrid Connections allowed. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.HybridConnectionLimitData"/> instance for mocking. </returns>
        public static HybridConnectionLimitData HybridConnectionLimitData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, int? current = default, int? maximum = default, string kind = default)
        {
            return new HybridConnectionLimitData(id, name, resourceType, systemData, current is null && maximum is null ? default : new HybridConnectionLimitProperties(current, maximum, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "startAddress"> The starting address for this route. This may also include a CIDR notation, in which case the end address must not be specified. </param>
        /// <param name = "endAddress"> The ending address for this route. If the start address is specified in CIDR notation, this must be omitted. </param>
        /// <param name = "routeType">
        /// The type of route this is:
        /// DEFAULT - By default, every app has routes to the local address ranges specified by RFC1918
        /// INHERITED - Routes inherited from the real Virtual Network routes
        /// STATIC - Static route set on the app only
        /// These values will be used for syncing an app's routes with those from a Virtual Network.
        /// </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "Models.AppServiceVirtualNetworkRoute"/> instance for mocking. </returns>
        public static AppServiceVirtualNetworkRoute AppServiceVirtualNetworkRoute(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string startAddress = default, string endAddress = default, AppServiceVirtualNetworkRouteType? routeType = default, string kind = default)
        {
            return new AppServiceVirtualNetworkRoute(id, name, resourceType, systemData, startAddress is null && endAddress is null && routeType is null ? default : new VnetRouteProperties(startAddress, endAddress, routeType, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "deletedSiteId"> Numeric id for the deleted site. </param>
        /// <param name = "deletedTimestamp"> Time in UTC when the app was deleted. </param>
        /// <param name = "subscription"> Subscription containing the deleted site. </param>
        /// <param name = "resourceGroup"> ResourceGroup that contained the deleted site. </param>
        /// <param name = "deletedSiteName"> Name of the deleted site. </param>
        /// <param name = "slot"> Slot of the deleted site. </param>
        /// <param name = "kindPropertiesKind"> Kind of site that was deleted. </param>
        /// <param name = "geoRegionName"> Geo Region of the deleted site. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.DeletedSiteData"/> instance for mocking. </returns>
        public static DeletedSiteData DeletedSiteData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, int? deletedSiteId = default, string deletedTimestamp = default, string subscription = default, string resourceGroup = default, string deletedSiteName = default, string slot = default, string kindPropertiesKind = default, string geoRegionName = default, string kind = default)
        {
            return new DeletedSiteData(id, name, resourceType, systemData, deletedSiteId is null && deletedTimestamp is null && subscription is null && resourceGroup is null && deletedSiteName is null && slot is null && kindPropertiesKind is null && geoRegionName is null ? default : new DeletedSiteProperties(deletedSiteId, deletedTimestamp, subscription, resourceGroup, deletedSiteName, slot, kindPropertiesKind, geoRegionName, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "displayName"> Display name of the detector. </param>
        /// <param name = "description"> Description of the detector. </param>
        /// <param name = "rank"> Detector Rank. </param>
        /// <param name = "isEnabled"> Flag representing whether detector is enabled or not. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.DetectorDefinitionResourceData"/> instance for mocking. </returns>
        public static DetectorDefinitionResourceData DetectorDefinitionResourceData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string displayName = default, string description = default, double? rank = default, bool? isEnabled = default, string kind = default)
        {
            return new DetectorDefinitionResourceData(id, name, resourceType, systemData, displayName is null && description is null && rank is null && isEnabled is null ? default : new DetectorDefinition(displayName, description, rank, isEnabled, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "category"> The category that the resource matches in the RHC Policy File. </param>
        /// <param name = "isSignalAvailable"> Is there a health signal for the resource. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.ResourceHealthMetadataData"/> instance for mocking. </returns>
        public static ResourceHealthMetadataData ResourceHealthMetadataData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string category = default, bool? isSignalAvailable = default, string kind = default)
        {
            return new ResourceHealthMetadataData(id, name, resourceType, systemData, category is null && isSignalAvailable is null ? default : new ResourceHealthMetadataProperties(category, isSignalAvailable, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "functionAppResourceId"> The resource id of the function app registered with the static site. </param>
        /// <param name = "functionAppRegion"> The region of the function app registered with the static site. </param>
        /// <param name = "createdOn"> The date and time on which the function app was registered with the static site. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.StaticSiteUserProvidedFunctionAppData"/> instance for mocking. </returns>
        public static StaticSiteUserProvidedFunctionAppData StaticSiteUserProvidedFunctionAppData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ResourceIdentifier functionAppResourceId = default, string functionAppRegion = default, DateTimeOffset? createdOn = default, string kind = default)
        {
            return new StaticSiteUserProvidedFunctionAppData(id, name, resourceType, systemData, functionAppResourceId is null && functionAppRegion is null && createdOn is null ? default : new StaticSiteUserProvidedFunctionAppProperties(functionAppResourceId, functionAppRegion, createdOn, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "resourceId"> The resource id of the database. </param>
        /// <param name = "connectionIdentity"> If present, the identity is used in conjunction with connection string to connect to the database. Use of the system-assigned managed identity is indicated with the string 'SystemAssigned', while use of a user-assigned managed identity is indicated with the resource id of the managed identity resource. </param>
        /// <param name = "connectionString"> The connection string to use to connect to the database. </param>
        /// <param name = "region"> The region of the database resource. </param>
        /// <param name = "configurationFiles"> A list of configuration files associated with this database connection. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.StaticSiteDatabaseConnectionData"/> instance for mocking. </returns>
        public static StaticSiteDatabaseConnectionData StaticSiteDatabaseConnectionData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ResourceIdentifier resourceId = default, string connectionIdentity = default, string connectionString = default, string region = default, IEnumerable<StaticSiteDatabaseConnectionConfigurationFileOverview> configurationFiles = default, string kind = default)
        {
            return new StaticSiteDatabaseConnectionData(id, name, resourceType, systemData, resourceId is null && connectionIdentity is null && connectionString is null && region is null && configurationFiles is null ? default : new DatabaseConnectionProperties(resourceId, connectionIdentity, connectionString, region, (configurationFiles ?? new ChangeTrackingList<StaticSiteDatabaseConnectionConfigurationFileOverview>()).ToList(), default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "buildId"> An identifier for the static site build. </param>
        /// <param name = "sourceBranch"> The source branch. </param>
        /// <param name = "pullRequestTitle"> The title of a pull request that a static site build is related to. </param>
        /// <param name = "hostname"> The hostname for a static site build. </param>
        /// <param name = "createdOn"> When this build was created. </param>
        /// <param name = "lastUpdatedOn"> When this build was updated. </param>
        /// <param name = "status"> The status of the static site build. </param>
        /// <param name = "userProvidedFunctionApps"> User provided function apps registered with the static site build. </param>
        /// <param name = "linkedBackends"> Backends linked to the static side build. </param>
        /// <param name = "databaseConnections"> Database connections for the static site build. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.StaticSiteBuildData"/> instance for mocking. </returns>
        public static StaticSiteBuildData StaticSiteBuildData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string buildId = default, string sourceBranch = default, string pullRequestTitle = default, string hostname = default, DateTimeOffset? createdOn = default, DateTimeOffset? lastUpdatedOn = default, StaticSiteBuildStatus? status = default, IEnumerable<StaticSiteUserProvidedFunctionAppData> userProvidedFunctionApps = default, IEnumerable<StaticSiteLinkedBackendInfo> linkedBackends = default, IEnumerable<StaticSiteDatabaseConnectionOverview> databaseConnections = default, string kind = default)
        {
            return new StaticSiteBuildData(id, name, resourceType, systemData, buildId is null && sourceBranch is null && pullRequestTitle is null && hostname is null && createdOn is null && lastUpdatedOn is null && status is null && userProvidedFunctionApps is null && linkedBackends is null && databaseConnections is null ? default : new StaticSiteBuildARMResourceProperties(buildId, sourceBranch, pullRequestTitle, hostname, createdOn, lastUpdatedOn, status, (userProvidedFunctionApps ?? new ChangeTrackingList<StaticSiteUserProvidedFunctionAppData>()).ToList(), (linkedBackends ?? new ChangeTrackingList<StaticSiteLinkedBackendInfo>()).ToList(), (databaseConnections ?? new ChangeTrackingList<StaticSiteDatabaseConnectionOverview>()).ToList(), default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "password"> The password for basic auth. </param>
        /// <param name = "secretUri"> Url to the secret in Key Vault. </param>
        /// <param name = "applicableEnvironmentsMode"> State indicating if basic auth is enabled and for what environments it is active. </param>
        /// <param name = "environments"> The list of enabled environments for Basic Auth if ApplicableEnvironmentsMode is set to SpecifiedEnvironments. </param>
        /// <param name = "secretState"> State indicating if basic auth has a secret and what type it is. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.StaticSiteBasicAuthPropertyData"/> instance for mocking. </returns>
        public static StaticSiteBasicAuthPropertyData StaticSiteBasicAuthPropertyData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string password = default, Uri secretUri = default, string applicableEnvironmentsMode = default, IEnumerable<string> environments = default, string secretState = default, string kind = default)
        {
            return new StaticSiteBasicAuthPropertyData(id, name, resourceType, systemData, password is null && secretUri is null && applicableEnvironmentsMode is null && environments is null && secretState is null ? default : new StaticSiteBasicAuthPropertyProperties(password, secretUri, applicableEnvironmentsMode, (environments ?? new ChangeTrackingList<string>()).ToList(), secretState, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "domainName"> The domain name for the static site custom domain. </param>
        /// <param name = "createdOn"> The date and time on which the custom domain was created for the static site. </param>
        /// <param name = "status"> The status of the custom domain. </param>
        /// <param name = "validationToken"> The TXT record validation token. </param>
        /// <param name = "errorMessage"> Gets the ErrorMessage. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.StaticSiteCustomDomainOverviewData"/> instance for mocking. </returns>
        public static StaticSiteCustomDomainOverviewData StaticSiteCustomDomainOverviewData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string domainName = default, DateTimeOffset? createdOn = default, CustomDomainStatus? status = default, string validationToken = default, string errorMessage = default, string kind = default)
        {
            return new StaticSiteCustomDomainOverviewData(id, name, resourceType, systemData, domainName is null && createdOn is null && status is null && validationToken is null && errorMessage is null ? default : new StaticSiteCustomDomainOverviewARMResourceProperties(domainName, createdOn, status, validationToken, errorMessage, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "backendResourceId"> The resource id of the backend linked to the static site. </param>
        /// <param name = "region"> The region of the backend linked to the static site. </param>
        /// <param name = "createdOn"> The date and time on which the backend was linked to the static site. </param>
        /// <param name = "provisioningState"> The provisioning state of the linking process. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.StaticSiteLinkedBackendData"/> instance for mocking. </returns>
        public static StaticSiteLinkedBackendData StaticSiteLinkedBackendData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ResourceIdentifier backendResourceId = default, string region = default, DateTimeOffset? createdOn = default, string provisioningState = default, string kind = default)
        {
            return new StaticSiteLinkedBackendData(id, name, resourceType, systemData, backendResourceId is null && region is null && createdOn is null && provisioningState is null ? default : new StaticSiteLinkedBackendARMResourceProperties(backendResourceId, region, createdOn, provisioningState, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "reference"> Gets or sets the Reference. </param>
        /// <param name = "status"> Gets or sets the Status. </param>
        /// <param name = "vaultName"> Gets or sets the VaultName. </param>
        /// <param name = "secretName"> Gets or sets the SecretName. </param>
        /// <param name = "secretVersion"> Gets or sets the SecretVersion. </param>
        /// <param name = "identity"> Managed service identity. </param>
        /// <param name = "details"> Gets or sets the Details. </param>
        /// <param name = "source"> Gets or sets the Source. </param>
        /// <param name = "activeVersion"> Gets or sets the ActiveVersion. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.ApiKeyVaultReferenceData"/> instance for mocking. </returns>
        public static ApiKeyVaultReferenceData ApiKeyVaultReferenceData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string reference = default, ResolveStatus? status = default, string vaultName = default, string secretName = default, string secretVersion = default, ManagedServiceIdentity identity = default, string details = default, ConfigReferenceSource? source = default, string activeVersion = default, string kind = default)
        {
            return new ApiKeyVaultReferenceData(id, name, resourceType, systemData, reference is null && status is null && vaultName is null && secretName is null && secretVersion is null && identity is null && details is null && source is null && activeVersion is null ? default : new ApiKeyVaultReferenceProperties(reference, status, vaultName, secretName, secretVersion, identity, details, source, activeVersion, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "applicationLogs"> Application logs configuration. </param>
        /// <param name = "httpLogs"> HTTP logs configuration. </param>
        /// <param name = "isFailedRequestsTracingEnabled"> True if configuration is enabled, false if it is disabled and null if configuration is not set. </param>
        /// <param name = "isDetailedErrorMessagesEnabled"> True if configuration is enabled, false if it is disabled and null if configuration is not set. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.SiteLogsConfigData"/> instance for mocking. </returns>
        public static SiteLogsConfigData SiteLogsConfigData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ApplicationLogsConfig applicationLogs = default, AppServiceHttpLogsConfig httpLogs = default, bool? isFailedRequestsTracingEnabled = default, bool? isDetailedErrorMessagesEnabled = default, string kind = default)
        {
            return new SiteLogsConfigData(id, name, resourceType, systemData, applicationLogs is null && httpLogs is null && isFailedRequestsTracingEnabled is null && isDetailedErrorMessagesEnabled is null ? default : new SiteLogsConfigProperties(applicationLogs, httpLogs, isFailedRequestsTracingEnabled is null ? default : new WebAppEnabledConfig(isFailedRequestsTracingEnabled, default), isDetailedErrorMessagesEnabled is null ? default : new WebAppEnabledConfig(isDetailedErrorMessagesEnabled, default), default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "connectionStringNames"> List of connection string names. </param>
        /// <param name = "appSettingNames"> List of application settings names. </param>
        /// <param name = "azureStorageConfigNames"> List of external Azure storage account identifiers. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.SlotConfigNamesResourceData"/> instance for mocking. </returns>
        public static SlotConfigNamesResourceData SlotConfigNamesResourceData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IEnumerable<string> connectionStringNames = default, IEnumerable<string> appSettingNames = default, IEnumerable<string> azureStorageConfigNames = default, string kind = default)
        {
            return new SlotConfigNamesResourceData(id, name, resourceType, systemData, connectionStringNames is null && appSettingNames is null && azureStorageConfigNames is null ? default : new SlotConfigNamesProperties((connectionStringNames ?? new ChangeTrackingList<string>()).ToList(), (appSettingNames ?? new ChangeTrackingList<string>()).ToList(), (azureStorageConfigNames ?? new ChangeTrackingList<string>()).ToList(), default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "status"> Deployment status. </param>
        /// <param name = "message"> Details about deployment status. </param>
        /// <param name = "author"> Who authored the deployment. </param>
        /// <param name = "deployer"> Who performed the deployment. </param>
        /// <param name = "authorEmail"> Author email. </param>
        /// <param name = "startOn"> Start time. </param>
        /// <param name = "endOn"> End time. </param>
        /// <param name = "isActive"> True if deployment is currently active, false if completed and null if not started. </param>
        /// <param name = "details"> Details on deployment. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.WebAppDeploymentData"/> instance for mocking. </returns>
        public static WebAppDeploymentData WebAppDeploymentData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, int? status = default, string message = default, string author = default, string deployer = default, string authorEmail = default, DateTimeOffset? startOn = default, DateTimeOffset? endOn = default, bool? isActive = default, string details = default, string kind = default)
        {
            return new WebAppDeploymentData(id, name, resourceType, systemData, status is null && message is null && author is null && deployer is null && authorEmail is null && startOn is null && endOn is null && isActive is null && details is null ? default : new DeploymentProperties(status, message, author, deployer, authorEmail, startOn, endOn, isActive, details, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "deployer"> Username of deployer. </param>
        /// <param name = "provisioningState"> Provisioning state. </param>
        /// <param name = "startOn"> Start time of deploy operation. </param>
        /// <param name = "endOn"> End time of deploy operation. </param>
        /// <param name = "isComplete"> Whether the deployment operation has completed. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.MSDeployStatusData"/> instance for mocking. </returns>
        public static MSDeployStatusData MSDeployStatusData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string deployer = default, MSDeployProvisioningState? provisioningState = default, DateTimeOffset? startOn = default, DateTimeOffset? endOn = default, bool? isComplete = default, string kind = default)
        {
            return new MSDeployStatusData(id, name, resourceType, systemData, deployer is null && provisioningState is null && startOn is null && endOn is null && isComplete is null ? default : new MSDeployStatusProperties(deployer, provisioningState, startOn, endOn, isComplete, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "functionAppId"> Function App ID. </param>
        /// <param name = "scriptRootPathHref"> Script root path URI. </param>
        /// <param name = "scriptHref"> Script URI. </param>
        /// <param name = "configHref"> Config URI. </param>
        /// <param name = "testDataHref"> Test data URI. </param>
        /// <param name = "secretsFileHref"> Secrets file URI. </param>
        /// <param name = "href"> Function URI. </param>
        /// <param name = "config"> Config information. </param>
        /// <param name = "files"> File list. </param>
        /// <param name = "testData"> Test data used when testing via the Azure Portal. </param>
        /// <param name = "invokeUrlTemplate"> The invocation URL. </param>
        /// <param name = "language"> The function language. </param>
        /// <param name = "isDisabled"> Gets or sets a value indicating whether the function is disabled. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.FunctionEnvelopeData"/> instance for mocking. </returns>
        public static FunctionEnvelopeData FunctionEnvelopeData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string functionAppId = default, string scriptRootPathHref = default, string scriptHref = default, string configHref = default, string testDataHref = default, string secretsFileHref = default, string href = default, BinaryData config = default, IDictionary<string, string> files = default, string testData = default, string invokeUrlTemplate = default, string language = default, bool? isDisabled = default, string kind = default)
        {
            return new FunctionEnvelopeData(id, name, resourceType, systemData, functionAppId is null && scriptRootPathHref is null && scriptHref is null && configHref is null && testDataHref is null && secretsFileHref is null && href is null && config is null && files is null && testData is null && invokeUrlTemplate is null && language is null && isDisabled is null ? default : new FunctionEnvelopeProperties(functionAppId, scriptRootPathHref, scriptHref, configHref, testDataHref, secretsFileHref, href, config, files ?? new ChangeTrackingDictionary<string, string>(), testData, invokeUrlTemplate, language, isDisabled, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "siteName"> App Service app name. </param>
        /// <param name = "domainId"> Fully qualified ARM domain resource URI. </param>
        /// <param name = "azureResourceName"> Azure resource name. </param>
        /// <param name = "azureResourceType"> Azure resource type. </param>
        /// <param name = "customHostNameDnsRecordType"> Custom DNS record type. </param>
        /// <param name = "hostNameType"> Hostname type. </param>
        /// <param name = "sslState"> SSL type. </param>
        /// <param name = "thumbprintString"> SSL certificate thumbprint. </param>
        /// <param name = "virtualIP"> Virtual IP address assigned to the hostname if IP based SSL is enabled. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.HostNameBindingData"/> instance for mocking. </returns>
        public static HostNameBindingData HostNameBindingData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string siteName = default, string domainId = default, string azureResourceName = default, AppServiceResourceType? azureResourceType = default, CustomHostNameDnsRecordType? customHostNameDnsRecordType = default, AppServiceHostNameType? hostNameType = default, HostNameBindingSslState? sslState = default, string thumbprintString = default, string virtualIP = default, string kind = default)
        {
            return new HostNameBindingData(id, name, resourceType, systemData, siteName is null && domainId is null && azureResourceName is null && azureResourceType is null && customHostNameDnsRecordType is null && hostNameType is null && sslState is null && thumbprintString is null && virtualIP is null ? default : new HostNameBindingProperties(siteName, domainId, azureResourceName, azureResourceType, customHostNameDnsRecordType, hostNameType, sslState, thumbprintString, virtualIP, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "state"> Gets or sets the State. </param>
        /// <param name = "statusUri"> Link to the GetStatusApi in Kudu. </param>
        /// <param name = "detectorUri"> Link to the Diagnose and Solve Portal. </param>
        /// <param name = "consoleUri"> Link to the console to web app instance. </param>
        /// <param name = "healthCheckUrlString"> Link to the console to web app instance. </param>
        /// <param name = "containers"> Dictionary of &lt;ContainerInfo&gt;. </param>
        /// <param name = "physicalZone"> The physical zone that the instance is in. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.WebSiteInstanceStatusData"/> instance for mocking. </returns>
        public static WebSiteInstanceStatusData WebSiteInstanceStatusData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, SiteRuntimeState? state = default, Uri statusUri = default, Uri detectorUri = default, Uri consoleUri = default, string healthCheckUrlString = default, IDictionary<string, ContainerInfo> containers = default, string physicalZone = default, string kind = default)
        {
            return new WebSiteInstanceStatusData(id, name, resourceType, systemData, state is null && statusUri is null && detectorUri is null && consoleUri is null && healthCheckUrlString is null && containers is null && physicalZone is null ? default : new WebSiteInstanceStatusProperties(state, statusUri, detectorUri, consoleUri, healthCheckUrlString, containers ?? new ChangeTrackingDictionary<string, ContainerInfo>(), physicalZone, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "identifier"> ARM Identifier for deployment. </param>
        /// <param name = "deploymentName"> Deployment name. </param>
        /// <param name = "href"> HRef URI. </param>
        /// <param name = "minidump"> Minidump URI. </param>
        /// <param name = "isProfileRunning"> Is profile running?. </param>
        /// <param name = "isIisProfileRunning"> Is the IIS Profile running?. </param>
        /// <param name = "iisProfileTimeoutInSeconds"> IIS Profile timeout (seconds). </param>
        /// <param name = "parent"> Parent process. </param>
        /// <param name = "children"> Child process list. </param>
        /// <param name = "processThreads"> Thread list. </param>
        /// <param name = "openFileHandles"> List of open files. </param>
        /// <param name = "modules"> List of modules. </param>
        /// <param name = "fileName"> File name of this process. </param>
        /// <param name = "commandLine"> Command line. </param>
        /// <param name = "userName"> User name. </param>
        /// <param name = "handleCount"> Handle count. </param>
        /// <param name = "moduleCount"> Module count. </param>
        /// <param name = "threadCount"> Thread count. </param>
        /// <param name = "startOn"> Start time. </param>
        /// <param name = "totalCpuTime"> Total CPU time. </param>
        /// <param name = "userCpuTime"> User CPU time. </param>
        /// <param name = "privilegedCpuTime"> Privileged CPU time. </param>
        /// <param name = "workingSet"> Working set. </param>
        /// <param name = "peakWorkingSet"> Peak working set. </param>
        /// <param name = "privateMemory"> Private memory size. </param>
        /// <param name = "virtualMemory"> Virtual memory size. </param>
        /// <param name = "peakVirtualMemory"> Peak virtual memory usage. </param>
        /// <param name = "pagedSystemMemory"> Paged system memory. </param>
        /// <param name = "nonPagedSystemMemory"> Non-paged system memory. </param>
        /// <param name = "pagedMemory"> Paged memory. </param>
        /// <param name = "peakPagedMemory"> Peak paged memory. </param>
        /// <param name = "timeStamp"> Time stamp. </param>
        /// <param name = "environmentVariables"> List of environment variables. </param>
        /// <param name = "isScmSite"> Is this the SCM site?. </param>
        /// <param name = "isWebjob"> Is this a Web Job?. </param>
        /// <param name = "description"> Description of process. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.ProcessInfoData"/> instance for mocking. </returns>
        public static ProcessInfoData ProcessInfoData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, int? identifier = default, string deploymentName = default, string href = default, string minidump = default, bool? isProfileRunning = default, bool? isIisProfileRunning = default, double? iisProfileTimeoutInSeconds = default, string parent = default, IEnumerable<string> children = default, IEnumerable<WebAppProcessThreadProperties> processThreads = default, IEnumerable<string> openFileHandles = default, IEnumerable<ProcessModuleInfoData> modules = default, string fileName = default, string commandLine = default, string userName = default, int? handleCount = default, int? moduleCount = default, int? threadCount = default, DateTimeOffset? startOn = default, string totalCpuTime = default, string userCpuTime = default, string privilegedCpuTime = default, long? workingSet = default, long? peakWorkingSet = default, long? privateMemory = default, long? virtualMemory = default, long? peakVirtualMemory = default, long? pagedSystemMemory = default, long? nonPagedSystemMemory = default, long? pagedMemory = default, long? peakPagedMemory = default, DateTimeOffset? timeStamp = default, IDictionary<string, string> environmentVariables = default, bool? isScmSite = default, bool? isWebjob = default, string description = default, string kind = default)
        {
            return new ProcessInfoData(id, name, resourceType, systemData, identifier is null && deploymentName is null && href is null && minidump is null && isProfileRunning is null && isIisProfileRunning is null && iisProfileTimeoutInSeconds is null && parent is null && children is null && processThreads is null && openFileHandles is null && modules is null && fileName is null && commandLine is null && userName is null && handleCount is null && moduleCount is null && threadCount is null && startOn is null && totalCpuTime is null && userCpuTime is null && privilegedCpuTime is null && workingSet is null && peakWorkingSet is null && privateMemory is null && virtualMemory is null && peakVirtualMemory is null && pagedSystemMemory is null && nonPagedSystemMemory is null && pagedMemory is null && peakPagedMemory is null && timeStamp is null && environmentVariables is null && isScmSite is null && isWebjob is null && description is null ? default : new ProcessInfoProperties(identifier, deploymentName, href, minidump, isProfileRunning, isIisProfileRunning, iisProfileTimeoutInSeconds, parent, (children ?? new ChangeTrackingList<string>()).ToList(), (processThreads ?? new ChangeTrackingList<WebAppProcessThreadProperties>()).ToList(), (openFileHandles ?? new ChangeTrackingList<string>()).ToList(), (modules ?? new ChangeTrackingList<ProcessModuleInfoData>()).ToList(), fileName, commandLine, userName, handleCount, moduleCount, threadCount, startOn, totalCpuTime, userCpuTime, privilegedCpuTime, workingSet, peakWorkingSet, privateMemory, virtualMemory, peakVirtualMemory, pagedSystemMemory, nonPagedSystemMemory, pagedMemory, peakPagedMemory, timeStamp, environmentVariables ?? new ChangeTrackingDictionary<string, string>(), isScmSite, isWebjob, description, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "baseAddress"> Base address. Used as module identifier in ARM resource URI. </param>
        /// <param name = "fileName"> File name. </param>
        /// <param name = "href"> HRef URI. </param>
        /// <param name = "filePath"> File path. </param>
        /// <param name = "moduleMemorySize"> Module memory size. </param>
        /// <param name = "fileVersion"> File version. </param>
        /// <param name = "fileDescription"> File description. </param>
        /// <param name = "product"> Product name. </param>
        /// <param name = "productVersion"> Product version. </param>
        /// <param name = "isDebug"> Is debug?. </param>
        /// <param name = "language"> Module language (locale). </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.ProcessModuleInfoData"/> instance for mocking. </returns>
        public static ProcessModuleInfoData ProcessModuleInfoData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string baseAddress = default, string fileName = default, string href = default, string filePath = default, int? moduleMemorySize = default, string fileVersion = default, string fileDescription = default, string product = default, string productVersion = default, bool? isDebug = default, string language = default, string kind = default)
        {
            return new ProcessModuleInfoData(id, name, resourceType, systemData, baseAddress is null && fileName is null && href is null && filePath is null && moduleMemorySize is null && fileVersion is null && fileDescription is null && product is null && productVersion is null && isDebug is null && language is null ? default : new ProcessModuleInfoProperties(baseAddress, fileName, href, filePath, moduleMemorySize, fileVersion, fileDescription, product, productVersion, isDebug, language, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "migrationOperationStatus"> Status of the migration task. </param>
        /// <param name = "operationId"> Operation ID for the migration task. </param>
        /// <param name = "isLocalMySqlEnabled"> True if the web app has in app MySql enabled. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.MigrateMySqlStatusData"/> instance for mocking. </returns>
        public static MigrateMySqlStatusData MigrateMySqlStatusData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, AppServiceOperationStatus? migrationOperationStatus = default, string operationId = default, bool? isLocalMySqlEnabled = default, string kind = default)
        {
            return new MigrateMySqlStatusData(id, name, resourceType, systemData, migrationOperationStatus is null && operationId is null && isLocalMySqlEnabled is null ? default : new MigrateMySqlStatusProperties(migrationOperationStatus, operationId, isLocalMySqlEnabled, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "subnetResourceId"> The Virtual Network subnet's resource ID. This is the subnet that this Web App will join. This subnet must have a delegation to Microsoft.Web/serverFarms defined first. </param>
        /// <param name = "isSwiftSupported"> A flag that specifies if the scale unit this Web App is on supports Swift integration. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.SwiftVirtualNetworkData"/> instance for mocking. </returns>
        public static SwiftVirtualNetworkData SwiftVirtualNetworkData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ResourceIdentifier subnetResourceId = default, bool? isSwiftSupported = default, string kind = default)
        {
            return new SwiftVirtualNetworkData(id, name, resourceType, systemData, subnetResourceId is null && isSwiftSupported is null ? default : new SwiftVirtualNetworkProperties(subnetResourceId, isSwiftSupported, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "virtualNetworkName"> The Virtual Network name. </param>
        /// <param name = "virtualNetworkConnection"> The Virtual Network summary view. </param>
        /// <param name = "hybridConnections"> The Hybrid Connections summary view. </param>
        /// <param name = "hybridConnectionsV2"> The Hybrid Connection V2 (Service Bus) view. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.NetworkFeatureData"/> instance for mocking. </returns>
        public static NetworkFeatureData NetworkFeatureData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string virtualNetworkName = default, AppServiceVirtualNetworkProperties virtualNetworkConnection = default, IEnumerable<RelayServiceConnectionEntityData> hybridConnections = default, IEnumerable<HybridConnectionData> hybridConnectionsV2 = default, string kind = default)
        {
            return new NetworkFeatureData(id, name, resourceType, systemData, virtualNetworkName is null && virtualNetworkConnection is null && hybridConnections is null && hybridConnectionsV2 is null ? default : new NetworkFeatureProperties(virtualNetworkName, virtualNetworkConnection, (hybridConnections ?? new ChangeTrackingList<RelayServiceConnectionEntityData>()).ToList(), (hybridConnectionsV2 ?? new ChangeTrackingList<HybridConnectionData>()).ToList(), default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "isEnabled"> Whether private access is enabled or not. </param>
        /// <param name = "virtualNetworks"> The Virtual Networks (and subnets) allowed to access the site privately. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.PrivateAccessData"/> instance for mocking. </returns>
        public static PrivateAccessData PrivateAccessData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, bool? isEnabled = default, IEnumerable<PrivateAccessVirtualNetwork> virtualNetworks = default, string kind = default)
        {
            return new PrivateAccessData(id, name, resourceType, systemData, isEnabled is null && virtualNetworks is null ? default : new PrivateAccessProperties(isEnabled, (virtualNetworks ?? new ChangeTrackingList<PrivateAccessVirtualNetwork>()).ToList(), default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "repoUri"> Repository or source control URL. </param>
        /// <param name = "branch"> Name of branch to use for deployment. </param>
        /// <param name = "isManualIntegration"> &lt;code&gt;true&lt;/code&gt; to limit to manual integration; &lt;code&gt;false&lt;/code&gt; to enable continuous integration (which configures webhooks into online repos like GitHub). </param>
        /// <param name = "isGitHubAction"> &lt;code&gt;true&lt;/code&gt; if this is deployed via GitHub action. </param>
        /// <param name = "isDeploymentRollbackEnabled"> &lt;code&gt;true&lt;/code&gt; to enable deployment rollback; otherwise, &lt;code&gt;false&lt;/code&gt;. </param>
        /// <param name = "isMercurial"> &lt;code&gt;true&lt;/code&gt; for a Mercurial repository; &lt;code&gt;false&lt;/code&gt; for a Git repository. </param>
        /// <param name = "gitHubActionConfiguration"> If GitHub Action is selected, than the associated configuration. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.SiteSourceControlData"/> instance for mocking. </returns>
        public static SiteSourceControlData SiteSourceControlData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, Uri repoUri = default, string branch = default, bool? isManualIntegration = default, bool? isGitHubAction = default, bool? isDeploymentRollbackEnabled = default, bool? isMercurial = default, GitHubActionConfiguration gitHubActionConfiguration = default, string kind = default)
        {
            return new SiteSourceControlData(id, name, resourceType, systemData, repoUri is null && branch is null && isManualIntegration is null && isGitHubAction is null && isDeploymentRollbackEnabled is null && isMercurial is null && gitHubActionConfiguration is null ? default : new SiteSourceControlProperties(repoUri, branch, isManualIntegration, isGitHubAction, isDeploymentRollbackEnabled, isMercurial, gitHubActionConfiguration, default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "latestRun"> Latest job run information. </param>
        /// <param name = "historyUri"> History URL. </param>
        /// <param name = "schedulerLogsUri"> Scheduler Logs URL. </param>
        /// <param name = "runCommand"> Run command. </param>
        /// <param name = "uri"> Job URL. </param>
        /// <param name = "extraInfoUri"> Extra Info URL. </param>
        /// <param name = "webJobType"> Job type. </param>
        /// <param name = "error"> Error information. </param>
        /// <param name = "isUsingSdk"> Using SDK?. </param>
        /// <param name = "publicNetworkAccess"> Property to allow or block all public traffic. Allowed Values: 'Enabled', 'Disabled' or an empty string. </param>
        /// <param name = "isStorageAccountRequired"> Checks if Customer provided storage account is required. </param>
        /// <param name = "settings"> Job settings. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.TriggeredWebJobData"/> instance for mocking. </returns>
        public static TriggeredWebJobData TriggeredWebJobData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, TriggeredJobRun latestRun = default, Uri historyUri = default, Uri schedulerLogsUri = default, string runCommand = default, Uri uri = default, Uri extraInfoUri = default, WebJobType? webJobType = default, string error = default, bool? isUsingSdk = default, string publicNetworkAccess = default, bool? isStorageAccountRequired = default, IDictionary<string, BinaryData> settings = default, string kind = default)
        {
            return new TriggeredWebJobData(id, name, resourceType, systemData, latestRun is null && historyUri is null && schedulerLogsUri is null && runCommand is null && uri is null && extraInfoUri is null && webJobType is null && error is null && isUsingSdk is null && publicNetworkAccess is null && isStorageAccountRequired is null && settings is null ? default : new TriggeredWebJobProperties(latestRun, historyUri, schedulerLogsUri, runCommand, uri, extraInfoUri, webJobType, error, isUsingSdk, publicNetworkAccess, isStorageAccountRequired, settings ?? new ChangeTrackingDictionary<string, BinaryData>(), default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "runs"> List of triggered web job runs. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.TriggeredJobHistoryData"/> instance for mocking. </returns>
        public static TriggeredJobHistoryData TriggeredJobHistoryData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IEnumerable<TriggeredJobRun> runs = default, string kind = default)
        {
            return new TriggeredJobHistoryData(id, name, resourceType, systemData, runs is null ? default : new TriggeredJobHistoryProperties((runs ?? new ChangeTrackingList<TriggeredJobRun>()).ToList(), default), kind, default);
        }

        // Preserve the primary optional overload alongside the GA compatibility overload.
        /// <param name = "id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name = "name"> The name of the resource. </param>
        /// <param name = "resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name = "systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name = "runCommand"> Run command. </param>
        /// <param name = "uri"> Job URL. </param>
        /// <param name = "extraInfoUri"> Extra Info URL. </param>
        /// <param name = "webJobType"> Job type. </param>
        /// <param name = "error"> Error information. </param>
        /// <param name = "isUsingSdk"> Using SDK?. </param>
        /// <param name = "settings"> Job settings. </param>
        /// <param name = "kind"> Kind of resource. </param>
        /// <returns> A new <see cref = "AppService.WebJobData"/> instance for mocking. </returns>
        public static WebJobData WebJobData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string runCommand = default, Uri uri = default, Uri extraInfoUri = default, WebJobType? webJobType = default, string error = default, bool? isUsingSdk = default, IDictionary<string, BinaryData> settings = default, string kind = default)
        {
            return new WebJobData(id, name, resourceType, systemData, runCommand is null && uri is null && extraInfoUri is null && webJobType is null && error is null && isUsingSdk is null && settings is null ? default : new WebJobProperties(runCommand, uri, extraInfoUri, webJobType, error, isUsingSdk, settings ?? new ChangeTrackingDictionary<string, BinaryData>(), default), kind, default);
        }
    }
}

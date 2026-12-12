// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;

namespace Azure.ResourceManager.PaloAltoNetworks.Ngfw.Models
{
    // Suppresses the generated 23-parameter PaloAltoNetworksFirewallData and 12-parameter
    // FirewallUpdateProperties overloads so the custom all-optional overloads below can add a
    // trailing `cloudManagerName = default` parameter for GA 1.2.1 named-argument compatibility.
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress(
        nameof(PaloAltoNetworksFirewallData),
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ResourceType),
        typeof(SystemData),
        typeof(IDictionary<string, string>),
        typeof(AzureLocation),
        typeof(ETag?),
        typeof(string),
        typeof(int?),
        typeof(FirewallNetworkProfile),
        typeof(FirewallBooleanType?),
        typeof(FirewallBooleanType?),
        typeof(FirewallPanoramaConfiguration),
        typeof(StrataCloudManagerConfiguration),
        typeof(FirewallMode?),
        typeof(AIGatewayConfiguration),
        typeof(RulestackDetails),
        typeof(FirewallDnsSettings),
        typeof(IEnumerable<FirewallFrontendSetting>),
        typeof(FirewallProvisioningState?),
        typeof(FirewallBillingPlanInfo),
        typeof(PanFirewallMarketplaceDetails),
        typeof(ManagedServiceIdentity))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress(
        nameof(FirewallUpdateProperties),
        typeof(ETag?),
        typeof(FirewallNetworkProfile),
        typeof(FirewallBooleanType?),
        typeof(FirewallBooleanType?),
        typeof(FirewallPanoramaConfiguration),
        typeof(StrataCloudManagerConfiguration),
        typeof(RulestackDetails),
        typeof(FirewallDnsSettings),
        typeof(IEnumerable<FirewallFrontendSetting>),
        typeof(FirewallBillingPlanInfo),
        typeof(PanFirewallMarketplaceDetails),
        typeof(AIGatewayConfigurationPatch))]
    public static partial class ArmPaloAltoNetworksNgfwModelFactory
    {
        /// <summary> Initializes a new instance of <see cref="Ngfw.PaloAltoNetworksFirewallStatusData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="isPanoramaManaged"> Panorama Managed: Default is False. Default will be CloudSec managed. </param>
        /// <param name="healthStatus"> Current status of the Firewall. </param>
        /// <param name="healthReason"> Detail description of current health of the Firewall. </param>
        /// <param name="panoramaStatus"> Panorama Status. </param>
        /// <param name="provisioningState"> Provisioning state of the resource. </param>
        /// <returns> A new <see cref="Ngfw.PaloAltoNetworksFirewallStatusData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static PaloAltoNetworksFirewallStatusData PaloAltoNetworksFirewallStatusData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, FirewallBooleanType? isPanoramaManaged, FirewallHealthStatus? healthStatus, string healthReason, FirewallPanoramaStatus panoramaStatus, FirewallProvisioningStateType? provisioningState)
            => PaloAltoNetworksFirewallStatusData(id, name, resourceType, systemData, isPanoramaManaged, healthStatus, healthReason, panoramaStatus, provisioningState, default, default);

        // Restores `= default` on all parameters of the primary factory overload (the generator drops
        // defaults on the first 18 parameters) and adds a trailing `cloudManagerName = default`
        // parameter so GA 1.2.1 callers omitting optional arguments or naming `cloudManagerName`
        // continue to compile.
        /// <summary> Initializes a new instance of <see cref="Ngfw.PaloAltoNetworksFirewallData"/>. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> The geo-location where the resource lives. </param>
        /// <param name="panETag"> panEtag info. </param>
        /// <param name="firewallSku"> Firewall SKU type, Default will be STANDARD. </param>
        /// <param name="sessionDrainTimeoutInMinutes"> Time in minutes to keep serving existing traffic during scale-in or upgrade events before removing a firewall instance. Can only be set on PUT, not updatable via PATCH, Default will be 15. </param>
        /// <param name="networkProfile"> Network settings. </param>
        /// <param name="isPanoramaManaged"> Panorama Managed: Default is False. Default will be CloudSec managed. </param>
        /// <param name="isStrataCloudManaged"> Strata Cloud Managed: Default is False. Default will be CloudSec managed. </param>
        /// <param name="panoramaConfig"> Panorama Configuration. </param>
        /// <param name="strataCloudManagerConfiguration"> Strata Cloud Manager Configuration, only applicable if Strata Cloud Manager is selected. </param>
        /// <param name="firewallMode">
        /// The firewall mode this resource provisions, derived by the service from the Marketplace plan.
        /// This property is read-only: any caller-supplied value is discarded and replaced with the mode
        /// derived from the plan. It is absent on firewalls stored before this property was introduced,
        /// and a reader must treat an absent value as CNGFW.
        /// </param>
        /// <param name="aiGatewayConfiguration"> AI Gateway configuration. Required when firewallMode is AIRSM; must be absent for CNGFW firewalls. </param>
        /// <param name="associatedRulestack"> Associated Rulestack. </param>
        /// <param name="dnsSettings"> DNS settings for Firewall. </param>
        /// <param name="frontEndSettings"> Frontend settings for Firewall. </param>
        /// <param name="provisioningState"> Provisioning state of the resource. </param>
        /// <param name="planData"> Billing plan information. </param>
        /// <param name="marketplaceDetails"> Marketplace details. </param>
        /// <param name="identity"> The managed service identities assigned to this resource. </param>
        /// <param name="cloudManagerName"> Strata Cloud Manager name which is intended to manage the policy for this firewall. </param>
        /// <returns> A new <see cref="Ngfw.PaloAltoNetworksFirewallData"/> instance for mocking. </returns>
        public static PaloAltoNetworksFirewallData PaloAltoNetworksFirewallData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, ETag? panETag = default, string firewallSku = default, int? sessionDrainTimeoutInMinutes = default, FirewallNetworkProfile networkProfile = default, FirewallBooleanType? isPanoramaManaged = default, FirewallBooleanType? isStrataCloudManaged = default, FirewallPanoramaConfiguration panoramaConfig = default, StrataCloudManagerConfiguration strataCloudManagerConfiguration = default, FirewallMode? firewallMode = default, AIGatewayConfiguration aiGatewayConfiguration = default, RulestackDetails associatedRulestack = default, FirewallDnsSettings dnsSettings = default, IEnumerable<FirewallFrontendSetting> frontEndSettings = default, FirewallProvisioningState? provisioningState = default, FirewallBillingPlanInfo planData = default, PanFirewallMarketplaceDetails marketplaceDetails = default, ManagedServiceIdentity identity = default, string cloudManagerName = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();
            strataCloudManagerConfiguration ??= cloudManagerName is null ? null : new StrataCloudManagerConfiguration(cloudManagerName);

            return new PaloAltoNetworksFirewallData(
                id,
                name,
                resourceType,
                systemData,
                tags,
                location,
                panETag is null && firewallSku is null && sessionDrainTimeoutInMinutes is null && networkProfile is null && isPanoramaManaged is null && isStrataCloudManaged is null && panoramaConfig is null && strataCloudManagerConfiguration is null && firewallMode is null && aiGatewayConfiguration is null && associatedRulestack is null && dnsSettings is null && frontEndSettings is null && provisioningState is null && planData is null && marketplaceDetails is null ? default : new FirewallDeploymentProperties(
                    panETag,
                    firewallSku,
                    sessionDrainTimeoutInMinutes,
                    networkProfile,
                    isPanoramaManaged,
                    isStrataCloudManaged,
                    panoramaConfig,
                    strataCloudManagerConfiguration,
                    firewallMode,
                    aiGatewayConfiguration,
                    associatedRulestack,
                    dnsSettings,
                    (frontEndSettings ?? new ChangeTrackingList<FirewallFrontendSetting>()).ToList(),
                    provisioningState,
                    planData,
                    marketplaceDetails,
                    default),
                identity,
                default);
        }

        // Adds a trailing `cloudManagerName = default` parameter to the primary FirewallUpdateProperties
        // factory overload so GA 1.2.1 callers naming `cloudManagerName` with omitted optional arguments
        // continue to compile.
        /// <summary> The updatable properties of the FirewallResource. </summary>
        /// <param name="panETag"> panEtag info. </param>
        /// <param name="networkProfile"> Network settings. </param>
        /// <param name="isPanoramaManaged"> Panorama Managed: Default is False. Default will be CloudSec managed. </param>
        /// <param name="isStrataCloudManaged"> Strata Cloud Managed: Default is False. Default will be CloudSec managed. </param>
        /// <param name="panoramaConfig"> Panorama Configuration. </param>
        /// <param name="strataCloudManagerConfiguration"> Strata Cloud Manager Configuration, only applicable if Strata Cloud Manager is selected. </param>
        /// <param name="associatedRulestack"> Associated Rulestack. </param>
        /// <param name="dnsSettings"> DNS settings for Firewall. </param>
        /// <param name="frontEndSettings"> Frontend settings for Firewall. </param>
        /// <param name="planData"> Billing plan information. </param>
        /// <param name="marketplaceDetails"> Marketplace details. </param>
        /// <param name="aiGatewayConfiguration"> AI Gateway configuration updates for an AIRSM firewall. </param>
        /// <param name="cloudManagerName"> Strata Cloud Manager name which is intended to manage the policy for this firewall. </param>
        /// <returns> A new <see cref="Models.FirewallUpdateProperties"/> instance for mocking. </returns>
        public static FirewallUpdateProperties FirewallUpdateProperties(ETag? panETag = default, FirewallNetworkProfile networkProfile = default, FirewallBooleanType? isPanoramaManaged = default, FirewallBooleanType? isStrataCloudManaged = default, FirewallPanoramaConfiguration panoramaConfig = default, StrataCloudManagerConfiguration strataCloudManagerConfiguration = default, RulestackDetails associatedRulestack = default, FirewallDnsSettings dnsSettings = default, IEnumerable<FirewallFrontendSetting> frontEndSettings = default, FirewallBillingPlanInfo planData = default, PanFirewallMarketplaceDetails marketplaceDetails = default, AIGatewayConfigurationPatch aiGatewayConfiguration = default, string cloudManagerName = default)
        {
            frontEndSettings ??= new ChangeTrackingList<FirewallFrontendSetting>();
            strataCloudManagerConfiguration ??= cloudManagerName is null ? null : new StrataCloudManagerConfiguration(cloudManagerName);

            return new FirewallUpdateProperties(
                panETag,
                networkProfile,
                isPanoramaManaged,
                isStrataCloudManaged,
                panoramaConfig,
                strataCloudManagerConfiguration,
                associatedRulestack,
                dnsSettings,
                (frontEndSettings ?? new ChangeTrackingList<FirewallFrontendSetting>()).ToList(),
                planData,
                marketplaceDetails,
                aiGatewayConfiguration,
                default);
        }

        /// <summary> Initializes a new instance of <see cref="Ngfw.PaloAltoNetworksFirewallData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="identity"> The managed service identities assigned to this resource. </param>
        /// <param name="panETag"> panEtag info. </param>
        /// <param name="networkProfile"> Network settings. </param>
        /// <param name="isPanoramaManaged"> Panorama Managed: Default is False. Default will be CloudSec managed. </param>
        /// <param name="panoramaConfig"> Panorama Configuration. </param>
        /// <param name="associatedRulestack"> Associated Rulestack. </param>
        /// <param name="dnsSettings"> DNS settings for Firewall. </param>
        /// <param name="frontEndSettings"> Frontend settings for Firewall. </param>
        /// <param name="provisioningState"> Provisioning state of the resource. </param>
        /// <param name="planData"> Billing plan information. </param>
        /// <param name="marketplaceDetails"> Marketplace details. </param>
        /// <returns> A new <see cref="Ngfw.PaloAltoNetworksFirewallData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static PaloAltoNetworksFirewallData PaloAltoNetworksFirewallData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, ManagedServiceIdentity identity, ETag? panETag = null, FirewallNetworkProfile networkProfile = null, FirewallBooleanType? isPanoramaManaged = null, FirewallPanoramaConfiguration panoramaConfig = null, RulestackDetails associatedRulestack = null, FirewallDnsSettings dnsSettings = null, IEnumerable<FirewallFrontendSetting> frontEndSettings = null, FirewallProvisioningState? provisioningState = null, FirewallBillingPlanInfo planData = null, PanFirewallMarketplaceDetails marketplaceDetails = null)
            => PaloAltoNetworksFirewallData(id, name, resourceType, systemData, tags, location, panETag, networkProfile, isPanoramaManaged, default, panoramaConfig, associatedRulestack, dnsSettings, frontEndSettings, provisioningState, planData, marketplaceDetails, default, identity);

        /// <summary> Initializes a new instance of <see cref="Ngfw.LocalRulestackData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="identity"> The managed service identities assigned to this resource. </param>
        /// <param name="panETag"> PanEtag info. </param>
        /// <param name="panLocation"> Rulestack Location, Required for GlobalRulestacks, Not for LocalRulestacks. </param>
        /// <param name="scope"> Rulestack Type. </param>
        /// <param name="associatedSubscriptions"> subscription scope of global rulestack. </param>
        /// <param name="description"> rulestack description. </param>
        /// <param name="defaultMode"> Mode for default rules creation. </param>
        /// <param name="minAppIdVersion"> minimum version. </param>
        /// <param name="provisioningState"> Provisioning state of the resource. </param>
        /// <param name="securityServices"> Security Profile. </param>
        /// <returns> A new <see cref="Ngfw.LocalRulestackData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static LocalRulestackData LocalRulestackData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, ManagedServiceIdentity identity, ETag? panETag = null, AzureLocation? panLocation = null, RulestackScopeType? scope = null, IEnumerable<string> associatedSubscriptions = null, string description = null, RuleCreationDefaultMode? defaultMode = null, string minAppIdVersion = null, FirewallProvisioningState? provisioningState = null, RulestackSecurityServices securityServices = null)
            => LocalRulestackData(id, name, resourceType, systemData, tags, location, panETag, panLocation, scope, associatedSubscriptions, description, defaultMode, minAppIdVersion, provisioningState, securityServices = default, identity = default);

        /// <summary> Initializes a new instance of <see cref="Ngfw.LocalRulestackCertificateObjectData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="certificateSignerResourceId"> Resource Id of certificate signer, to be populated only when certificateSelfSigned is false. </param>
        /// <param name="certificateSelfSigned"> use certificate self signed. </param>
        /// <param name="auditComment"> comment for this object. </param>
        /// <param name="description"> user description for this object. </param>
        /// <param name="etag"> read only string representing last create or update. </param>
        /// <param name="provisioningState"> Provisioning state of the resource. </param>
        /// <returns> A new <see cref="Ngfw.LocalRulestackCertificateObjectData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static LocalRulestackCertificateObjectData LocalRulestackCertificateObjectData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string certificateSignerResourceId, FirewallBooleanType certificateSelfSigned, string auditComment = null, string description = null, ETag? etag = null, FirewallProvisioningState? provisioningState = null)
            => LocalRulestackCertificateObjectData(id, name, resourceType, systemData, certificateSignerResourceId, certificateSelfSigned, auditComment, description, etag, provisioningState);

        /// <summary> Initializes a new instance of <see cref="Ngfw.LocalRulestackCertificateObjectData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="certificateSignerResourceId"> Resource Id of certificate signer, to be populated only when certificateSelfSigned is false. </param>
        /// <param name="certificateSelfSigned"> use certificate self signed. </param>
        /// <param name="auditComment"> comment for this object. </param>
        /// <param name="description"> user description for this object. </param>
        /// <param name="etag"> read only string representing last create or update. </param>
        /// <param name="provisioningState"> Provisioning state of the resource. </param>
        /// <returns> A new <see cref="Ngfw.LocalRulestackCertificateObjectData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static LocalRulestackCertificateObjectData LocalRulestackCertificateObjectData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string certificateSignerResourceId, FirewallBooleanType? certificateSelfSigned = null, string auditComment = null, string description = null, ETag? etag = null, FirewallProvisioningState? provisioningState = null)
            => LocalRulestackCertificateObjectData(id, name, resourceType, systemData, certificateSignerResourceId, certificateSelfSigned, auditComment, description, etag, provisioningState);

        /// <summary> Initializes a new instance of <see cref="Ngfw.GlobalRulestackData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="location"> Global Location. </param>
        /// <param name="identity"> The managed service identities assigned to this resource. </param>
        /// <param name="panETag"> PanEtag info. </param>
        /// <param name="panLocation"> Rulestack Location, Required for GlobalRulestacks, Not for LocalRulestacks. </param>
        /// <param name="scope"> Rulestack Type. </param>
        /// <param name="associatedSubscriptions"> subscription scope of global rulestack. </param>
        /// <param name="description"> rulestack description. </param>
        /// <param name="defaultMode"> Mode for default rules creation. </param>
        /// <param name="minAppIdVersion"> minimum version. </param>
        /// <param name="provisioningState"> Provisioning state of the resource. </param>
        /// <param name="securityServices"> Security Profile. </param>
        /// <returns> A new <see cref="Ngfw.GlobalRulestackData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static GlobalRulestackData GlobalRulestackData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, AzureLocation location, ManagedServiceIdentity identity = null, ETag? panETag = null, AzureLocation? panLocation = null, RulestackScopeType? scope = null, IEnumerable<string> associatedSubscriptions = null, string description = null, RuleCreationDefaultMode? defaultMode = null, string minAppIdVersion = null, FirewallProvisioningState? provisioningState = null, RulestackSecurityServices securityServices = null)
            => GlobalRulestackData(id, name, resourceType, systemData, panETag, panLocation, scope, associatedSubscriptions, description, defaultMode, minAppIdVersion, provisioningState, securityServices, location, identity);

        /// <summary> Initializes a new instance of <see cref="Ngfw.GlobalRulestackCertificateObjectData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="certificateSignerResourceId"> Resource Id of certificate signer, to be populated only when certificateSelfSigned is false. </param>
        /// <param name="certificateSelfSigned"> use certificate self signed. </param>
        /// <param name="auditComment"> comment for this object. </param>
        /// <param name="description"> user description for this object. </param>
        /// <param name="etag"> read only string representing last create or update. </param>
        /// <param name="provisioningState"> Provisioning state of the resource. </param>
        /// <returns> A new <see cref="Ngfw.GlobalRulestackCertificateObjectData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static GlobalRulestackCertificateObjectData GlobalRulestackCertificateObjectData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string certificateSignerResourceId, FirewallBooleanType? certificateSelfSigned = null, string auditComment = null, string description = null, ETag? etag = null, FirewallProvisioningState? provisioningState = null)
            => GlobalRulestackCertificateObjectData(id, name, resourceType, systemData, certificateSignerResourceId, certificateSelfSigned, auditComment, description, etag, provisioningState);

        /// <summary> Initializes a new instance of <see cref="Ngfw.GlobalRulestackCertificateObjectData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="certificateSignerResourceId"> Resource Id of certificate signer, to be populated only when certificateSelfSigned is false. </param>
        /// <param name="certificateSelfSigned"> use certificate self signed. </param>
        /// <param name="auditComment"> comment for this object. </param>
        /// <param name="description"> user description for this object. </param>
        /// <param name="etag"> read only string representing last create or update. </param>
        /// <param name="provisioningState"> Provisioning state of the resource. </param>
        /// <returns> A new <see cref="Ngfw.GlobalRulestackCertificateObjectData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static GlobalRulestackCertificateObjectData GlobalRulestackCertificateObjectData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, string certificateSignerResourceId, FirewallBooleanType certificateSelfSigned, string auditComment = null, string description = null, ETag? etag = null, FirewallProvisioningState? provisioningState = null)
            => GlobalRulestackCertificateObjectData(id, name, resourceType, systemData, certificateSignerResourceId, certificateSelfSigned, auditComment, description, etag, provisioningState);
    }
}

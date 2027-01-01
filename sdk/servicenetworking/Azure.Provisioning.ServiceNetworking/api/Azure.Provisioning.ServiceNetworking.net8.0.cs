namespace Azure.Provisioning.ServiceNetworking
{
    public partial class ApplicationGatewayForContainersSecurityPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ApplicationGatewayForContainersSecurityPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.ServiceNetworking.TrafficController Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.ApplicationGatewayForContainersSecurityPolicyType> PolicyType { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.ServiceNetworkingProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.ServiceNetworking.ServiceNetworkingIPAccessRule> Rules { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> WafPolicyId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.ServiceNetworking.ApplicationGatewayForContainersSecurityPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            public static readonly string V2026_03_01;
        }
    }
    public enum ApplicationGatewayForContainersSecurityPolicyType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="waf")]
        WAF = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="ipAccessRules")]
        IPAccessRules = 1,
    }
    public partial class SecurityPolicyConfigurations : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SecurityPolicyConfigurations() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> IPAccessRulesSecurityPolicyId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> WafSecurityPolicyId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ServiceNetworkingIPAccessRule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceNetworkingIPAccessRule() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.ServiceNetworkingIPAccessRuleAction> Action { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> Priority { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> SourceAddressPrefixes { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ServiceNetworkingIPAccessRuleAction
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="allow")]
        Allow = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="deny")]
        Deny = 1,
    }
    public partial class ServiceNetworkingPrivateEndpointConnection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ServiceNetworkingPrivateEndpointConnection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.ServiceNetworking.TrafficController Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrivateEndpointId { get { throw null; } }
        public Azure.Provisioning.ServiceNetworking.ServiceNetworkingPrivateLinkServiceConnectionState PrivateLinkServiceConnectionState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.ServiceNetworkingProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.ServiceNetworking.ServiceNetworkingPrivateEndpointConnection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2026_03_01;
        }
    }
    public partial class ServiceNetworkingPrivateLinkResource : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ServiceNetworkingPrivateLinkResource() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> GroupId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.ServiceNetworking.TrafficController Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.ServiceNetworkingProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepList<string> RequiredMembers { get { throw null; } }
        public Azure.Provisioning.BicepList<string> RequiredZoneNames { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.ServiceNetworking.ServiceNetworkingPrivateLinkResource FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2026_03_01;
        }
    }
    public partial class ServiceNetworkingPrivateLinkServiceConnectionState : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceNetworkingPrivateLinkServiceConnectionState() { }
        public Azure.Provisioning.BicepValue<string> ActionsRequired { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.ServiceNetworkingPrivateLinkServiceConnectionStatus> Status { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ServiceNetworkingPrivateLinkServiceConnectionStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Disconnected = 3,
    }
    public enum ServiceNetworkingProvisioningState
    {
        Provisioning = 0,
        Updating = 1,
        Deleting = 2,
        Accepted = 3,
        Succeeded = 4,
        Failed = 5,
        Canceled = 6,
    }
    public partial class TrafficController : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public TrafficController(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Resources.SubResource> Associations { get { throw null; } }
        public Azure.Provisioning.BicepList<string> ConfigurationEndpoints { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Resources.SubResource> Frontends { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Resources.SubResource> PrivateEndpointConnections { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Resources.SubResource> SecurityPolicies { get { throw null; } }
        public Azure.Provisioning.ServiceNetworking.SecurityPolicyConfigurations SecurityPolicyConfigurations { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.ServiceNetworkingProvisioningState> TrafficControllerProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.ServiceNetworking.TrafficController FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2023_11_01;
            public static readonly string V2025_01_01;
            public static readonly string V2026_03_01;
        }
    }
    public partial class TrafficControllerAssociation : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public TrafficControllerAssociation(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.TrafficControllerAssociationType> AssociationType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.ServiceNetworking.TrafficController Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.ServiceNetworkingProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SubnetId { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.ServiceNetworking.TrafficControllerAssociation FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2023_11_01;
            public static readonly string V2025_01_01;
            public static readonly string V2026_03_01;
        }
    }
    public enum TrafficControllerAssociationType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="subnets")]
        Subnets = 0,
    }
    public partial class TrafficControllerFrontend : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public TrafficControllerFrontend(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> AssociationId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Fqdn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.ServiceNetworking.TrafficController Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.ServiceNetworkingProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.ServiceNetworking.TrafficControllerPublicNetworkAccess> PublicNetworkAccess { get { throw null; } set { } }
        public Azure.Provisioning.ServiceNetworking.SecurityPolicyConfigurations SecurityPolicyConfigurations { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.ServiceNetworking.TrafficControllerFrontend FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2023_11_01;
            public static readonly string V2025_01_01;
            public static readonly string V2026_03_01;
        }
    }
    public enum TrafficControllerPublicNetworkAccess
    {
        Enabled = 0,
        Disabled = 1,
    }
}

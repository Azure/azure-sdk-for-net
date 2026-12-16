namespace Azure.Provisioning.CognitiveServices
{
    public partial class AadAuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public AadAuthTypeConnectionProperties() { }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AbusePenalty : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AbusePenalty() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.AbusePenaltyAction> Action { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> Expiration { get { throw null; } }
        public Azure.Provisioning.BicepValue<float> RateLimitPercentage { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum AbusePenaltyAction
    {
        Throttle = 0,
        Block = 1,
    }
    public partial class AccessKeyAuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public AccessKeyAuthTypeConnectionProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionAccessKey Credentials { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AccountKeyAuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public AccountKeyAuthTypeConnectionProperties() { }
        public Azure.Provisioning.BicepValue<string> CredentialsKey { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AdapterDeployment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public AdapterDeployment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.AdapterDeploymentProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.AdapterDeployment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public enum AdapterDeploymentOperationState
    {
        Accepted = 0,
        Running = 1,
        Succeeded = 2,
        Failed = 3,
    }
    public enum AdapterDeploymentOperationType
    {
        Create = 0,
        Update = 1,
        Delete = 2,
    }
    public partial class AdapterDeploymentProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AdapterDeploymentProperties() { }
        public Azure.Provisioning.BicepValue<string> ActiveTargetDeploymentName { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAdapterDeploymentLastOperationInfo LastOperation { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ServiceAccountProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> SourceModelId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> TargetDeploymentName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AIFoundryNetworkInjection : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AIFoundryNetworkInjection() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.AIFoundryNetworkInjectionScenarioType> Scenario { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SubnetArmId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> UseMicrosoftManagedNetwork { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum AIFoundryNetworkInjectionScenarioType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="none")]
        None = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="agent")]
        Agent = 1,
    }
    public partial class ApiKeyAuthConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public ApiKeyAuthConnectionProperties() { }
        public Azure.Provisioning.BicepValue<string> CredentialsKey { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ArcDeployment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ArcDeployment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.ArcDeploymentProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ArcDeploymentSkuName> SkuName { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.ArcDeployment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public enum ArcDeploymentComputeType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="gpu")]
        Gpu = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="cpu")]
        Cpu = 1,
    }
    public partial class ArcDeploymentCpuMemoryResourceRequirements : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ArcDeploymentCpuMemoryResourceRequirements() { }
        public Azure.Provisioning.BicepValue<string> Cpu { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Memory { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ArcDeploymentKubernetesResources : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ArcDeploymentKubernetesResources() { }
        public Azure.Provisioning.CognitiveServices.ArcDeploymentResourceRequirements Limits { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.ArcDeploymentCpuMemoryResourceRequirements Requests { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ArcDeploymentModel : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ArcDeploymentModel() { }
        public Azure.Provisioning.BicepValue<System.Uri> AssetId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Format { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Version { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ArcDeploymentProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ArcDeploymentProperties() { }
        public Azure.Provisioning.BicepDictionary<string> Capabilities { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ArcDeploymentComputeType> Compute { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesDeploymentState> DeploymentState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DeploymentTemplate { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ExtensionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> InferenceEndpoint { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.ArcDeploymentModel Model { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<string> NodeSelector { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.ArcDeploymentProvisioningDetails ProvisioningDetails { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ServiceAccountProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> RaiPolicyName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> Replicas { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.ArcDeploymentKubernetesResources Resources { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ArcDeploymentRuntime> Runtime { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesArcDeploymentVllmProperties VllmParameters { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ArcDeploymentProvisioningDetails : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ArcDeploymentProvisioningDetails() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastOperationOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ArcDeploymentResourceRequirements : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ArcDeploymentResourceRequirements() { }
        public Azure.Provisioning.BicepValue<string> Cpu { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> Gpu { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Memory { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ArcDeploymentRuntime
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="vllm")]
        Vllm = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="onnx-genai")]
        Onnx = 1,
    }
    public enum ArcDeploymentSkuName
    {
        Arc = 0,
    }
    public partial class AttachedAksCluster : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public AttachedAksCluster(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.AttachedAksCluster FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class AttachedAksClusterAccountIdentityStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterAccountIdentityStatus() { }
        public Azure.Provisioning.BicepValue<string> PrincipalId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ResourceId { get { throw null; } }
        public Azure.Provisioning.BicepValue<long> Revision { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TenantId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AttachedAksClusterAiManagerStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterAiManagerStatus() { }
        public Azure.Provisioning.BicepValue<string> AttachmentIncarnation { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ClusterResourceId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ConsumerState { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DeletePolicy { get { throw null; } }
        public Azure.Provisioning.BicepValue<long> DependencyEpoch { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> DependentDeploymentCount { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterAccountIdentityStatus EffectiveAccountIdentity { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> OwnerAccountId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ReferenceAdmission { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ResourceId { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterRoleAssignmentStatus RoleAssignments { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum AttachedAksClusterCapability
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="foundryNative")]
        FoundryNative = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="kuberay")]
        Kuberay = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="aiManager")]
        AiManager = 2,
    }
    public partial class AttachedAksClusterCapabilityStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterCapabilityStatus() { }
        public Azure.Provisioning.BicepValue<bool> IsReady { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AttachedAksClusterConnectorRegistration : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterConnectorRegistration() { }
        public Azure.Provisioning.BicepValue<string> AttachmentName { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ConnectorClientId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ConnectorIdentityResourceId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ConnectorTenantId { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Uri> Endpoint { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ProjectId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ProjectLocation { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> RegistrationId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TokenAudience { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum AttachedAksClusterExtensionInstallationMode
    {
        Managed = 0,
        Manual = 1,
    }
    public partial class AttachedAksClusterExtensionProfile : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterExtensionProfile() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.AttachedAksClusterExtensionInstallationMode> InstallationMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RayVersion { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ReleaseTrain { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> UseExistingKubeRayOperator { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Version { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AttachedAksClusterHealthComponent : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterHealthComponent() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastObservedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.AttachedAksClusterHealthState> State { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AttachedAksClusterHealthReason : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterHealthReason() { }
        public Azure.Provisioning.BicepValue<string> Code { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Component { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> RecommendedAction { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum AttachedAksClusterHealthState
    {
        Unknown = 0,
        Healthy = 1,
        Degraded = 2,
        Unhealthy = 3,
    }
    public partial class AttachedAksClusterHealthStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterHealthStatus() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.AttachedAksClusterHealthComponent> Components { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsNewWorkAdmissionAllowed { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastObservedOn { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.AttachedAksClusterHealthReason> Reasons { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.AttachedAksClusterHealthState> State { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Summary { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AttachedAksClusterIdentityStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterIdentityStatus() { }
        public Azure.Provisioning.BicepValue<string> ClientId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> FederatedIdentityCredentialResourceId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> KubernetesServiceAccountName { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> PrincipalId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ResourceId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TenantId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AttachedAksClusterIntegrationResourceStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterIntegrationResourceStatus() { }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ResourceId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AttachedAksClusterProjectBinding : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterProjectBinding() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.AttachedAksClusterCapability> AllowedCapabilities { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsFoundryNativeReady { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsKubeRayReady { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Namespace { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ProjectId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ProjectName { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ServiceAccountName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.AttachedAksClusterProjectBindingStage> Stage { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> WorkloadIdentityClientId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum AttachedAksClusterProjectBindingStage
    {
        Reconciling = 0,
        Ready = 1,
        Degraded = 2,
        Blocked = 3,
    }
    public partial class AttachedAksClusterProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterProperties() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.AttachedAksClusterCapability> Capabilities { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ClusterResourceId { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterExtensionProfile ExtensionProfile { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.AttachedAksClusterProjectBinding> ProjectBindings { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterStatus Status { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum AttachedAksClusterProvisioningStage
    {
        Accepted = 0,
        Validating = 1,
        ProvisioningCluster = 2,
        ProvisioningIdentity = 3,
        PendingBootstrap = 4,
        ClusterReady = 5,
        Ready = 6,
        Degraded = 7,
        Failed = 8,
        Deleting = 9,
        Blocked = 10,
    }
    public partial class AttachedAksClusterReadinessStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterReadinessStatus() { }
        public Azure.Provisioning.BicepList<string> Blockers { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.AttachedAksClusterCapabilityStatus> Capabilities { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsConnectorReady { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AttachedAksClusterRoleAssignmentStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterRoleAssignmentStatus() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ContributorId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> InferenceOperatorId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Status { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class AttachedAksClusterStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AttachedAksClusterStatus() { }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterAiManagerStatus AiManager { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ClusterResourceId { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ConnectorObservedOn { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterConnectorRegistration ConnectorRegistration { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterIntegrationResourceStatus Extension { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterHealthStatus Health { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterIdentityStatus Identity { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastUpdatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        public Azure.Provisioning.BicepValue<long> ObservedGeneration { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ProviderOperationId { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.AttachedAksClusterReadinessStatus Readiness { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.AttachedAksClusterProvisioningStage> Stage { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release.")]
    public partial class BillingMeterInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public BillingMeterInfo() { }
        public Azure.Provisioning.BicepValue<string> MeterId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Unit { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CapabilityHostKind
    {
        Agents = 0,
    }
    public enum CapabilityHostProvisioningState
    {
        Succeeded = 0,
        Failed = 1,
        Canceled = 2,
        Creating = 3,
        Updating = 4,
        Deleting = 5,
    }
    public partial class ChannelsBuiltInAuthorizationPolicy : Azure.Provisioning.CognitiveServices.CognitiveServicesApplicationAuthorizationPolicy
    {
        public ChannelsBuiltInAuthorizationPolicy() { }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesAccount : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesAccount(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Resources.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccountProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        public Azure.Provisioning.Authorization.RoleAssignment CreateRoleAssignment(Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole role, Azure.Provisioning.BicepValue<Azure.Provisioning.Authorization.RoleManagementPrincipalType> principalType, Azure.Provisioning.BicepValue<System.Guid> principalId, string bicepIdentifierSuffix = null) { throw null; }
        public Azure.Provisioning.Authorization.RoleAssignment CreateRoleAssignment(Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole role, Azure.Provisioning.Roles.UserAssignedIdentity identity) { throw null; }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesAccount FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public Azure.Provisioning.CognitiveServices.ServiceAccountApiKeys GetKeys() { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2017_04_18;
            public static readonly string V2021_04_30;
            public static readonly string V2021_10_01;
            public static readonly string V2022_03_01;
            public static readonly string V2022_10_01;
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesAccountCostControl : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesAccountCostControl(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CostControlProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesAccountCostControl FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesAccountDeployment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesAccountDeployment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeploymentProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeployment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2017_04_18;
            public static readonly string V2021_04_30;
            public static readonly string V2021_10_01;
            public static readonly string V2022_03_01;
            public static readonly string V2022_10_01;
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesAccountDeploymentModel : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesAccountDeploymentModel() { }
        public Azure.Provisioning.CognitiveServices.ServiceAccountCallRateLimit CallRateLimit { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Format { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Publisher { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Source { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SourceAccount { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Version { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesAccountDeploymentProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesAccountDeploymentProperties() { }
        public Azure.Provisioning.CognitiveServices.ServiceAccountCallRateLimit CallRateLimit { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Capabilities { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.DeploymentCapacitySettings CapacitySettings { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ContextCacheContainerId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> CurrentCapacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesDeploymentState> DeploymentState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsDynamicThrottlingEnabled { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeploymentModel Model { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ParentDeploymentName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeploymentProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> RaiPolicyName { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.ServiceAccountThrottlingRule> RateLimits { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesDeploymentRouting Routing { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeploymentScaleSettings ScaleSettings { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesDeploymentServiceTier> ServiceTier { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.DeploymentSpeculativeDecoding SpeculativeDecoding { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SpilloverDeploymentName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.DeploymentModelVersionUpgradeOption> VersionUpgradeOption { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesAccountDeploymentProvisioningState
    {
        Accepted = 0,
        Creating = 1,
        Deleting = 2,
        Moving = 3,
        Failed = 4,
        Succeeded = 5,
        Disabled = 6,
        Canceled = 7,
    }
    public partial class CognitiveServicesAccountDeploymentScaleSettings : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesAccountDeploymentScaleSettings() { }
        public Azure.Provisioning.BicepValue<int> ActiveCapacity { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> Capacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeploymentScaleType> ScaleType { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesAccountDeploymentScaleType
    {
        Standard = 0,
        Manual = 1,
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release.")]
    public partial class CognitiveServicesAccountModel : Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeploymentModel
    {
        public CognitiveServicesAccountModel() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeploymentModel BaseModel { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<string> Capabilities { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.ServiceAccountModelDeprecationInfo Deprecation { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<string> FinetuneCapabilities { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsDefaultVersion { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ModelLifecycleStatus> LifecycleStatus { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> MaxCapacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesModelSku> Skus { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesAccountProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesAccountProperties() { }
        public Azure.Provisioning.CognitiveServices.AbusePenalty AbusePenalty { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.FoundryAgentHostingConfiguration> AgentHostingConfigurations { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.AIFoundryNetworkInjection> AIFoundryNetworkInjections { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> AllowedFqdnList { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> AllowProjectManagement { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.UserOwnedAmlWorkspace AmlWorkspace { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.ServiceAccountApiProperties ApiProperties { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> AssociatedProjects { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.ServiceAccountCallRateLimit CallRateLimit { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesSkuCapability> Capabilities { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAgentCapabilitySettings CapabilitySettings { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CommitmentPlanAssociation> CommitmentPlanAssociations { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> CostControlConnectionsAppInsightsConnectionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> CustomSubDomainName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DefaultProject { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> DeletedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> DisableLocalAuth { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> EnableDynamicThrottling { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.ServiceAccountEncryptionProperties Encryption { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Endpoint { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Endpoints { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.FoundryAutoUpgrade FoundryAutoUpgrade { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsA365LoggingEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsMigrated { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsStoredCompletionsDisabled { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesMultiRegionSettings Locations { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> MigrationToken { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesNetworkRuleSet NetworkAcls { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesPrivateEndpointConnection> PrivateEndpointConnectionResources { get { throw null; } }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Use PrivateEndpointConnectionResources instead.")]
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesPrivateEndpointConnectionData> PrivateEndpointConnections { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ServiceAccountProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ServiceAccountPublicNetworkAccess> PublicNetworkAccess { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.ServiceAccountQuotaLimit QuotaLimit { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.RaiMonitorConfig RaiMonitorConfig { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> Restore { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> RestrictOutboundNetworkAccess { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ScheduledPurgeDate { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesSkuChangeInfo SkuChangeInfo { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesTrustedCertificateSource> TrustedCertificateSources { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.ServiceAccountUserOwnedStorage> UserOwnedStorage { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesAdapterDeploymentLastOperationInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesAdapterDeploymentLastOperationInfo() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CompletedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> RequestedTargetDeploymentName { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.AdapterDeploymentOperationState> Status { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.AdapterDeploymentOperationType> Type { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesAgentApplication : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesAgentApplication(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesProject Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAgenticApplicationProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesAgentApplication FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesAgentCapabilitySettings : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesAgentCapabilitySettings() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> BlobStore { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> DocumentStore { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> VectorStore { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesAgentDeployment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesAgentDeployment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAgentApplication Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAgentDeploymentProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesAgentDeployment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesAgentDeploymentProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesResourceBase
    {
        public CognitiveServicesAgentDeploymentProperties() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesVersionedAgentReference> Agents { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DeploymentId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DisplayName { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesAgentProtocolVersion> Protocols { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesAgentDeploymentProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesAgentDeploymentState> State { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesAgentDeploymentProvisioningState
    {
        Succeeded = 0,
        Failed = 1,
        Canceled = 2,
        Creating = 3,
        Updating = 4,
        Deleting = 5,
    }
    public enum CognitiveServicesAgentDeploymentState
    {
        Starting = 0,
        Running = 1,
        Stopping = 2,
        Stopped = 3,
        Failed = 4,
        Deleting = 5,
        Deleted = 6,
        Updating = 7,
    }
    public partial class CognitiveServicesAgenticApplicationProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesResourceBase
    {
        public CognitiveServicesAgenticApplicationProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAssignedIdentity AgentIdentityBlueprint { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesAgentReferenceProperties> Agents { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesApplicationAuthorizationPolicy AuthorizationPolicy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> BaseUri { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAssignedIdentity DefaultInstanceIdentity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DisplayName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsEnabled { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesAgenticApplicationProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesApplicationTrafficRoutingPolicy TrafficRoutingPolicy { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesAgenticApplicationProvisioningState
    {
        Succeeded = 0,
        Failed = 1,
        Canceled = 2,
        Creating = 3,
        Updating = 4,
        Deleting = 5,
    }
    public enum CognitiveServicesAgentProtocol
    {
        Agent = 0,
        A2A = 1,
        Responses = 2,
    }
    public partial class CognitiveServicesAgentProtocolVersion : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesAgentProtocolVersion() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesAgentProtocol> Protocol { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Version { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesAgentReferenceProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesAgentReferenceProperties() { }
        public Azure.Provisioning.BicepValue<string> AgentId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> AgentName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesApplicationAuthorizationPolicy : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesApplicationAuthorizationPolicy() { }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesApplicationTrafficRoutingPolicy : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesApplicationTrafficRoutingPolicy() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesTrafficRoutingProtocol> Protocol { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesTrafficRoutingRule> Rules { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesArcDeploymentVllmProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesArcDeploymentVllmProperties() { }
        public Azure.Provisioning.BicepValue<float> GpuMemoryUtilization { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsEagerExecutionEnforced { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> MaxModelLen { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> TensorParallelSize { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesAssignedIdentity : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesAssignedIdentity() { }
        public Azure.Provisioning.BicepValue<string> ClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesIdentityKind> Kind { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PrincipalId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesIdentityProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Subject { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> TenantId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesIdentityManagementType> Type { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CognitiveServicesBuiltInRole : System.IEquatable<Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CognitiveServicesBuiltInRole(string value) { throw null; }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole AzureAIDeveloper { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole AzureAIEnterpriseNetworkConnectionApprover { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole AzureAIInferenceDeploymentOperator { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesContributor { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesCustomVisionContributor { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesCustomVisionDeployment { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesCustomVisionLabeler { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesCustomVisionReader { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesCustomVisionTrainer { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesDataReader { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesFaceRecognizer { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesMetricsAdvisorAdministrator { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesOpenAIContributor { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesOpenAIUser { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesQnAMakerEditor { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesQnAMakerReader { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesUsagesReader { get { throw null; } }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole CognitiveServicesUser { get { throw null; } }
        public bool Equals(Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public static string GetBuiltInRoleName(Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole value) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole left, Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole right) { throw null; }
        public static implicit operator Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole (string value) { throw null; }
        public static bool operator !=(Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole left, Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CognitiveServicesCapabilityHost : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesCapabilityHost(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesCapabilityHostProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesCapabilityHost FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesCapabilityHostProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesResourceBase
    {
        public CognitiveServicesCapabilityHostProperties() { }
        public Azure.Provisioning.BicepList<string> AiServicesConnections { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CapabilityHostKind> CapabilityHostKind { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> CustomerSubnet { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> EnablePublicHostingEnvironment { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CapabilityHostProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepList<string> StorageConnections { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> ThreadStorageConnections { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> VectorStoreConnections { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release.")]
    public partial class CognitiveServicesCapacityConfig : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesCapacityConfig() { }
        public Azure.Provisioning.BicepList<int> AllowedValues { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> Default { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> Maximum { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> Minimum { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> Step { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesCertificateBundleReference : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesCertificateBundleReference() { }
        public Azure.Provisioning.BicepValue<string> SecretName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SecretVersion { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesClusterComputeProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesComputeProperties
    {
        public CognitiveServicesClusterComputeProperties() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesComputePool> Pools { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SubnetArmId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesCommitmentPlan : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesCommitmentPlan(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CommitmentPlanProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesCommitmentPlan FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesCompute : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesCompute(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Resources.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesComputeProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesCompute FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesComputeConnectivityEndpoints : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesComputeConnectivityEndpoints() { }
        public Azure.Provisioning.BicepValue<string> PublicIPAddress { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> SshPort { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesComputePool : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesComputePool() { }
        public Azure.Provisioning.BicepValue<string> InstanceType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> NodeCount { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesVmPriority> VmPriority { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesComputeProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesComputeProperties() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.ResponseError> Errors { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesComputeProvisioningState> ProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesComputeProvisioningState
    {
        Accepted = 0,
        Succeeded = 1,
        Failed = 2,
        Canceled = 3,
        Deleting = 4,
        Scaling = 5,
        Disabled = 6,
        Starting = 7,
        Stopping = 8,
        Restarting = 9,
        Stopped = 10,
    }
    public partial class CognitiveServicesComputeSshSettings : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesComputeSshSettings() { }
        public Azure.Provisioning.BicepValue<bool> IsAdminEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SshPublicKey { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesConnection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesConnection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesConnection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesConnectionAccessKey : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesConnectionAccessKey() { }
        public Azure.Provisioning.BicepValue<string> AccessKeyId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SecretAccessKey { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesConnectionCategory
    {
        PythonFeed = 0,
        ContainerRegistry = 1,
        Git = 2,
        S3 = 3,
        Snowflake = 4,
        [System.Runtime.Serialization.DataMemberAttribute(Name="AzureSqlDb")]
        AzureSqlDB = 5,
        AzureSynapseAnalytics = 6,
        [System.Runtime.Serialization.DataMemberAttribute(Name="AzureMySqlDb")]
        AzureMySqlDB = 7,
        [System.Runtime.Serialization.DataMemberAttribute(Name="AzurePostgresDb")]
        AzurePostgresDB = 8,
        [System.Runtime.Serialization.DataMemberAttribute(Name="ADLSGen2")]
        AdlsGen2 = 9,
        Redis = 10,
        ApiKey = 11,
        AzureOpenAI = 12,
        AIServices = 13,
        CognitiveSearch = 14,
        CognitiveService = 15,
        CustomKeys = 16,
        AzureBlob = 17,
        AzureOneLake = 18,
        [System.Runtime.Serialization.DataMemberAttribute(Name="CosmosDb")]
        CosmosDB = 19,
        [System.Runtime.Serialization.DataMemberAttribute(Name="CosmosDbMongoDbApi")]
        CosmosDBMongoDBApi = 20,
        AzureDataExplorer = 21,
        [System.Runtime.Serialization.DataMemberAttribute(Name="AzureMariaDb")]
        AzureMariaDB = 22,
        AzureDatabricksDeltaLake = 23,
        [System.Runtime.Serialization.DataMemberAttribute(Name="AzureSqlMi")]
        AzureSqlMI = 24,
        AzureTableStorage = 25,
        AmazonRdsForOracle = 26,
        AmazonRdsForSqlServer = 27,
        AmazonRedshift = 28,
        Db2 = 29,
        Drill = 30,
        GoogleBigQuery = 31,
        Greenplum = 32,
        Hbase = 33,
        Hive = 34,
        Impala = 35,
        Informix = 36,
        [System.Runtime.Serialization.DataMemberAttribute(Name="MariaDb")]
        MariaDB = 37,
        MicrosoftAccess = 38,
        MySql = 39,
        Netezza = 40,
        Oracle = 41,
        Phoenix = 42,
        PostgreSql = 43,
        Presto = 44,
        SapOpenHub = 45,
        SapBw = 46,
        SapHana = 47,
        SapTable = 48,
        Spark = 49,
        SqlServer = 50,
        Sybase = 51,
        Teradata = 52,
        Vertica = 53,
        Pinecone = 54,
        Cassandra = 55,
        Couchbase = 56,
        [System.Runtime.Serialization.DataMemberAttribute(Name="MongoDbV2")]
        MongoDBV2 = 57,
        [System.Runtime.Serialization.DataMemberAttribute(Name="MongoDbAtlas")]
        MongoDBAtlas = 58,
        AmazonS3Compatible = 59,
        FileServer = 60,
        FtpServer = 61,
        GoogleCloudStorage = 62,
        Hdfs = 63,
        OracleCloudStorage = 64,
        Sftp = 65,
        GenericHttp = 66,
        ODataRest = 67,
        Odbc = 68,
        GenericRest = 69,
        AmazonMws = 70,
        Concur = 71,
        Dynamics = 72,
        DynamicsAx = 73,
        DynamicsCrm = 74,
        GoogleAdWords = 75,
        Hubspot = 76,
        Jira = 77,
        Magento = 78,
        Marketo = 79,
        Office365 = 80,
        Eloqua = 81,
        Responsys = 82,
        OracleServiceCloud = 83,
        PayPal = 84,
        QuickBooks = 85,
        Salesforce = 86,
        SalesforceServiceCloud = 87,
        SalesforceMarketingCloud = 88,
        SapCloudForCustomer = 89,
        SapEcc = 90,
        ServiceNow = 91,
        SharePointOnlineList = 92,
        Shopify = 93,
        Square = 94,
        WebTable = 95,
        Xero = 96,
        Zoho = 97,
        GenericContainerRegistry = 98,
        Elasticsearch = 99,
        OpenAI = 100,
        Serp = 101,
        BingLLMSearch = 102,
        Serverless = 103,
        ManagedOnlineEndpoint = 104,
        AzureKeyVault = 105,
        AzureContainerAppEnvironment = 106,
        AzureStorageAccount = 107,
        Databricks = 108,
        RemoteTool = 109,
        AppInsights = 110,
        AppConfig = 111,
        ApiManagement = 112,
        ModelGateway = 113,
        GroundingWithBingSearch = 114,
        GroundingWithCustomSearch = 115,
        Sharepoint = 116,
        MicrosoftFabric = 117,
        PowerPlatformEnvironment = 118,
        RemoteA2A = 119,
        [System.Runtime.Serialization.DataMemberAttribute(Name="OpenAPI")]
        OpenApi = 120,
    }
    public enum CognitiveServicesConnectionGroup
    {
        Azure = 0,
        AzureAI = 1,
        Database = 2,
        NoSQL = 3,
        File = 4,
        GenericProtocol = 5,
        ServicesAndApps = 6,
    }
    public partial class CognitiveServicesConnectionManagedIdentity : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesConnectionManagedIdentity() { }
        public Azure.Provisioning.BicepValue<string> ClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ResourceId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesConnectionOAuth2 : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesConnectionOAuth2() { }
        public Azure.Provisioning.BicepValue<System.Uri> AuthUri { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> ClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ClientSecret { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DeveloperToken { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Password { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RefreshToken { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Username { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesConnectionProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesConnectionProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionCategory> Category { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> CreatedByWorkspaceArmId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Error { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ExpiryOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionGroup> Group { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsSharedToAll { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<string> Metadata { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ManagedPERequirement> PeRequirement { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ManagedPEStatus> PeStatus { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> SharedUserList { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Target { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> UseWorkspaceManagedIdentity { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesConnectionServicePrincipal : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesConnectionServicePrincipal() { }
        public Azure.Provisioning.BicepValue<string> ClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ClientSecret { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesConnectionUsernamePassword : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesConnectionUsernamePassword() { }
        public Azure.Provisioning.BicepValue<string> Password { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SecurityToken { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Username { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesDeletedAccount : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesDeletedAccount(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Resources.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccountProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        public Azure.Provisioning.Authorization.RoleAssignment CreateRoleAssignment(Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole role, Azure.Provisioning.BicepValue<Azure.Provisioning.Authorization.RoleManagementPrincipalType> principalType, Azure.Provisioning.BicepValue<System.Guid> principalId, string bicepIdentifierSuffix = null) { throw null; }
        public Azure.Provisioning.Authorization.RoleAssignment CreateRoleAssignment(Azure.Provisioning.CognitiveServices.CognitiveServicesBuiltInRole role, Azure.Provisioning.Roles.UserAssignedIdentity identity) { throw null; }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesDeletedAccount FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesDeploymentRouting : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesDeploymentRouting() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesRoutingMode> Mode { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeploymentModel> Models { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesDeploymentServiceTier
    {
        Default = 0,
        Priority = 1,
    }
    public enum CognitiveServicesDeploymentState
    {
        Running = 0,
        Paused = 1,
    }
    public partial class CognitiveServicesEncryptionScope : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesEncryptionScope(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesEncryptionScopeProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesEncryptionScope FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2022_03_01;
            public static readonly string V2022_10_01;
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesEncryptionScopeProperties : Azure.Provisioning.CognitiveServices.ServiceAccountEncryptionProperties
    {
        public CognitiveServicesEncryptionScopeProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.EncryptionScopeProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.EncryptionScopeState> State { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesFirewallSku
    {
        Standard = 0,
        Basic = 1,
    }
    public partial class CognitiveServicesFqdnOutboundRule : Azure.Provisioning.CognitiveServices.CognitiveServicesOutboundRuleBasicProperties
    {
        public CognitiveServicesFqdnOutboundRule() { }
        public Azure.Provisioning.BicepValue<string> Destination { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesHostedAgentDeployment : Azure.Provisioning.CognitiveServices.CognitiveServicesAgentDeploymentProperties
    {
        public CognitiveServicesHostedAgentDeployment() { }
        public Azure.Provisioning.BicepValue<int> MaxReplicas { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> MinReplicas { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesIdentityKind
    {
        AgentBlueprint = 0,
        AgentInstance = 1,
        AgenticUser = 2,
        Managed = 3,
        None = 4,
    }
    public enum CognitiveServicesIdentityManagementType
    {
        System = 0,
        User = 1,
        None = 2,
    }
    public enum CognitiveServicesIdentityProvisioningState
    {
        Creating = 0,
        Updating = 1,
        Succeeded = 2,
        Failed = 3,
        Canceled = 4,
        Deleting = 5,
    }
    public partial class CognitiveServicesIPRule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesIPRule() { }
        public Azure.Provisioning.BicepValue<string> Value { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesIsolationMode
    {
        Disabled = 0,
        AllowInternetOutbound = 1,
        AllowOnlyApprovedOutbound = 2,
    }
    public partial class CognitiveServicesKeyVaultProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesKeyVaultProperties() { }
        public Azure.Provisioning.BicepValue<System.Guid> IdentityClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> KeyName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Uri> KeyVaultUri { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> KeyVersion { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesManagedAgentDeployment : Azure.Provisioning.CognitiveServices.CognitiveServicesAgentDeploymentProperties
    {
        public CognitiveServicesManagedAgentDeployment() { }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesManagedComputeDeployment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesManagedComputeDeployment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesManagedComputeDeploymentProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesManagedComputeDeployment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesManagedComputeDeploymentProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesManagedComputeDeploymentProperties() { }
        public Azure.Provisioning.BicepValue<int> AcceleratorsPerInstance { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> AcceleratorType { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<string> Capabilities { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ComputeId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DeploymentTemplate { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> GatedModelAccessConnectionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Uri> Model { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Priority { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesManagedComputeDeploymentProvisioningDetails ProvisioningDetails { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ServiceAccountProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesManagedComputeDeploymentRoutes Routes { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> TotalAccelerators { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.DeploymentModelVersionUpgradeOption> VersionUpgradeOption { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesManagedComputeDeploymentProvisioningDetails : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesManagedComputeDeploymentProvisioningDetails() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastOperationOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesManagedComputeDeploymentRoutes : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesManagedComputeDeploymentRoutes() { }
        public Azure.Provisioning.BicepValue<string> ChatCompletionsScoringPath { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> MessagesApiScoringPath { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Swagger { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesManagedNetworkConfiguration : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesManagedNetworkConfiguration() { }
        public Azure.Provisioning.BicepValue<string> FirewallPublicIPAddress { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesFirewallSku> FirewallSku { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesIsolationMode> IsolationMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesManagedNetworkKind> ManagedNetworkKind { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesManagedNetworkStatus> ManagedNetworkStatus { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> NetworkId { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.CognitiveServicesOutboundRuleBasicProperties> OutboundRules { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesManagedNetworkProvisioningState> ProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesManagedNetworkConfigurationExtended : Azure.Provisioning.CognitiveServices.CognitiveServicesManagedNetworkConfiguration
    {
        public CognitiveServicesManagedNetworkConfigurationExtended() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesIsolationMode> ChangeableIsolationModes { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesManagedNetworkKind
    {
        V1 = 0,
        V2 = 1,
    }
    public enum CognitiveServicesManagedNetworkProvisioningState
    {
        Deferred = 0,
        Updating = 1,
        Succeeded = 2,
        Failed = 3,
        Deleting = 4,
        Deleted = 5,
    }
    public partial class CognitiveServicesManagedNetworkSettings : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesManagedNetworkSettings(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesManagedNetworkSettingsProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesManagedNetworkSettings FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesManagedNetworkSettingsProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesManagedNetworkSettingsProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesManagedNetworkConfigurationExtended ManagedNetwork { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesManagedNetworkProvisioningState> ProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesManagedNetworkStatus
    {
        Inactive = 0,
        Active = 1,
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release.")]
    public partial class CognitiveServicesModelSku : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesModelSku() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesCapacityConfig Capacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.BillingMeterInfo> Cost { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> DeprecationOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.ServiceAccountCallRateLimit> RateLimits { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> UsageName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesMultiRegionSettings : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesMultiRegionSettings() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesRegionSetting> Regions { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesRoutingMethod> RoutingMethod { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesNetworkRuleAction
    {
        Allow = 0,
        Deny = 1,
    }
    public partial class CognitiveServicesNetworkRuleSet : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesNetworkRuleSet() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.TrustedServicesByPassSelection> Bypass { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesNetworkRuleAction> DefaultAction { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesIPRule> IPRules { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesVirtualNetworkRule> VirtualNetworkRules { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesNetworkSecurityPerimeter : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesNetworkSecurityPerimeter() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> PerimeterGuid { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesOutboundRuleBasic : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesOutboundRuleBasic(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesManagedNetworkSettings Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesOutboundRuleBasicProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesOutboundRuleBasic FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesOutboundRuleBasicProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesOutboundRuleBasicProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesServiceTagOutboundRuleCategory> Category { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ErrorInformation { get { throw null; } }
        public Azure.Provisioning.BicepList<string> ParentRuleNames { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesServiceTagOutboundRuleStatus> Status { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesPrivateEndpointConnection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesPrivateEndpointConnection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesPrivateLinkServiceConnectionState ConnectionState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepList<string> GroupIds { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrivateEndpointId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesPrivateEndpointConnectionProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesPrivateEndpointConnection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release. Use CognitiveServicesPrivateEndpointConnection instead.")]
    public partial class CognitiveServicesPrivateEndpointConnectionData : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesPrivateEndpointConnectionData() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesPrivateLinkServiceConnectionState ConnectionState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepList<string> GroupIds { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrivateEndpointId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesPrivateEndpointConnectionProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesPrivateEndpointConnectionProvisioningState
    {
        Succeeded = 0,
        Creating = 1,
        Deleting = 2,
        Failed = 3,
    }
    public partial class CognitiveServicesPrivateEndpointOutboundRule : Azure.Provisioning.CognitiveServices.CognitiveServicesOutboundRuleBasicProperties
    {
        public CognitiveServicesPrivateEndpointOutboundRule() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesPrivateEndpointOutboundRuleDestination Destination { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> Fqdns { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesPrivateEndpointOutboundRuleDestination : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesPrivateEndpointOutboundRuleDestination() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ServiceResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SubresourceTarget { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesPrivateEndpointServiceConnectionStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
    }
    public partial class CognitiveServicesPrivateLinkServiceConnectionState : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesPrivateLinkServiceConnectionState() { }
        public Azure.Provisioning.BicepValue<string> ActionsRequired { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesPrivateEndpointServiceConnectionStatus> Status { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesProject : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesProject(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Resources.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesProjectProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesProject FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release. Use CognitiveServicesProjectScopedCapabilityHost instead.")]
    public partial class CognitiveServicesProjectCapabilityHost : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesProjectCapabilityHost(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesProject Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesCapabilityHostProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesProjectCapabilityHost FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
        }
    }
    public partial class CognitiveServicesProjectConnection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesProjectConnection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesProject Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesProjectConnection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesProjectCostControl : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesProjectCostControl(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesProject Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CostControlProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesProjectCostControl FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesProjectProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesProjectProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAgentCapabilitySettings CapabilitySettings { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DisplayName { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<string> Endpoints { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsDefault { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ServiceAccountProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesProjectToolControls ToolControls { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesProjectScopedCapabilityHost : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesProjectScopedCapabilityHost(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesProject Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesProjectScopedCapabilityHostProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesProjectScopedCapabilityHost FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesProjectScopedCapabilityHostProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesProjectScopedCapabilityHostProperties() { }
        public Azure.Provisioning.BicepList<string> AiServicesConnections { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CapabilityHostProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepList<string> StorageConnections { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> ThreadStorageConnections { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> VectorStoreConnections { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesProjectToolControlEntry : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesProjectToolControlEntry() { }
        public Azure.Provisioning.BicepValue<string> ConnectorId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ServerUri { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesProjectToolControlType> Type { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesProjectToolControls : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesProjectToolControls() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesProjectToolControlEntry> AllowedTools { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesProjectToolControlsDefaultAction> DefaultAction { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesProjectToolControlsDefaultAction
    {
        Deny = 0,
    }
    public enum CognitiveServicesProjectToolControlType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="a2a")]
        A2a = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="azure_ai_search")]
        AzureAiSearch = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="azure_function")]
        AzureFunction = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="bing_grounding")]
        BingGrounding = 3,
        [System.Runtime.Serialization.DataMemberAttribute(Name="browser_automation")]
        BrowserAutomation = 4,
        [System.Runtime.Serialization.DataMemberAttribute(Name="capture_structured_outputs")]
        CaptureStructuredOutputs = 5,
        [System.Runtime.Serialization.DataMemberAttribute(Name="openapi")]
        Openapi = 6,
        [System.Runtime.Serialization.DataMemberAttribute(Name="function")]
        Function = 7,
        [System.Runtime.Serialization.DataMemberAttribute(Name="file_search")]
        FileSearch = 8,
        [System.Runtime.Serialization.DataMemberAttribute(Name="computer_use_preview")]
        ComputerUsePreview = 9,
        [System.Runtime.Serialization.DataMemberAttribute(Name="web_search")]
        WebSearch = 10,
        [System.Runtime.Serialization.DataMemberAttribute(Name="mcp")]
        Mcp = 11,
        [System.Runtime.Serialization.DataMemberAttribute(Name="code_interpreter")]
        CodeInterpreter = 12,
        [System.Runtime.Serialization.DataMemberAttribute(Name="image_generation")]
        ImageGeneration = 13,
        [System.Runtime.Serialization.DataMemberAttribute(Name="local_shell")]
        LocalShell = 14,
        [System.Runtime.Serialization.DataMemberAttribute(Name="shell")]
        Shell = 15,
        [System.Runtime.Serialization.DataMemberAttribute(Name="custom")]
        Custom = 16,
        [System.Runtime.Serialization.DataMemberAttribute(Name="web_search_preview")]
        WebSearchPreview = 17,
        [System.Runtime.Serialization.DataMemberAttribute(Name="apply_patch")]
        ApplyPatch = 18,
        [System.Runtime.Serialization.DataMemberAttribute(Name="a2a_preview")]
        A2aPreview = 19,
        [System.Runtime.Serialization.DataMemberAttribute(Name="bing_custom_search_preview")]
        BingCustomSearchPreview = 20,
        [System.Runtime.Serialization.DataMemberAttribute(Name="browser_automation_preview")]
        BrowserAutomationPreview = 21,
        [System.Runtime.Serialization.DataMemberAttribute(Name="fabric_dataagent_preview")]
        FabricDataagentPreview = 22,
        [System.Runtime.Serialization.DataMemberAttribute(Name="sharepoint_grounding_preview")]
        SharepointGroundingPreview = 23,
        [System.Runtime.Serialization.DataMemberAttribute(Name="memory_search_preview")]
        MemorySearchPreview = 24,
        [System.Runtime.Serialization.DataMemberAttribute(Name="work_iq_preview")]
        WorkIqPreview = 25,
        [System.Runtime.Serialization.DataMemberAttribute(Name="fabric_iq_preview")]
        FabricIqPreview = 26,
        [System.Runtime.Serialization.DataMemberAttribute(Name="toolbox_search_preview")]
        ToolboxSearchPreview = 27,
        [System.Runtime.Serialization.DataMemberAttribute(Name="web_iq_preview")]
        WebIqPreview = 28,
    }
    public partial class CognitiveServicesQuotaTier : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesQuotaTier(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesQuotaTierProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesQuotaTier FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesQuotaTierProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesQuotaTierProperties() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> AssignmentOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> CurrentTierName { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.QuotaTierUpgradeEligibilityInfo TierUpgradeEligibilityInfo { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesTierUpgradePolicy> TierUpgradePolicy { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesRegionSetting : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesRegionSetting() { }
        public Azure.Provisioning.BicepValue<string> Customsubdomain { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<float> Value { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesResourceBase : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesResourceBase() { }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesRoleBasedBuiltInAuthorizationPolicy : Azure.Provisioning.CognitiveServices.CognitiveServicesApplicationAuthorizationPolicy
    {
        public CognitiveServicesRoleBasedBuiltInAuthorizationPolicy() { }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesRoutingMethod
    {
        Priority = 0,
        Weighted = 1,
        Performance = 2,
    }
    public enum CognitiveServicesRoutingMode
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="cost")]
        Cost = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="balanced")]
        Balanced = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="quality")]
        Quality = 2,
    }
    public partial class CognitiveServicesServiceTagOutboundRule : Azure.Provisioning.CognitiveServices.CognitiveServicesOutboundRuleBasicProperties
    {
        public CognitiveServicesServiceTagOutboundRule() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesServiceTagOutboundRuleDestination Destination { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesServiceTagOutboundRuleAction
    {
        Allow = 0,
        Deny = 1,
    }
    public enum CognitiveServicesServiceTagOutboundRuleCategory
    {
        Required = 0,
        Recommended = 1,
        UserDefined = 2,
        Dependency = 3,
    }
    public partial class CognitiveServicesServiceTagOutboundRuleDestination : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesServiceTagOutboundRuleDestination() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesServiceTagOutboundRuleAction> Action { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> AddressPrefixes { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PortRanges { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Protocol { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ServiceTag { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesServiceTagOutboundRuleStatus
    {
        Inactive = 0,
        Active = 1,
        Provisioning = 2,
        Deleting = 3,
        Failed = 4,
    }
    public partial class CognitiveServicesSku : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesSku() { }
        public Azure.Provisioning.BicepValue<int> Capacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Family { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Size { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesSkuTier> Tier { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesSkuCapability : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesSkuCapability() { }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Value { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesSkuChangeInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesSkuChangeInfo() { }
        public Azure.Provisioning.BicepValue<float> CountOfDowngrades { get { throw null; } }
        public Azure.Provisioning.BicepValue<float> CountOfUpgradesAfterDowngrades { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastChangedOn { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesSkuTier
    {
        Free = 0,
        Basic = 1,
        Standard = 2,
        Premium = 3,
        Enterprise = 4,
    }
    public enum CognitiveServicesTierUpgradePolicy
    {
        OnceUpgradeIsAvailable = 0,
        NoAutoUpgrade = 1,
    }
    public enum CognitiveServicesTrafficRoutingProtocol
    {
        FixedRatio = 0,
    }
    public partial class CognitiveServicesTrafficRoutingRule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesTrafficRoutingRule() { }
        public Azure.Provisioning.BicepValue<string> DeploymentId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RuleId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> TrafficPercentage { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesTrustedCertificateSource : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesTrustedCertificateSource() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesCertificateBundleReference> CertificateBundleReferences { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesTrustedCertificateSourceType> Type { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesTrustedCertificateSourceType
    {
        AzureKeyVault = 0,
    }
    public partial class CognitiveServicesVersionedAgentReference : Azure.Provisioning.CognitiveServices.CognitiveServicesAgentReferenceProperties
    {
        public CognitiveServicesVersionedAgentReference() { }
        public Azure.Provisioning.BicepValue<string> AgentVersion { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CognitiveServicesVirtualNetworkRule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesVirtualNetworkRule() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IgnoreMissingVnetServiceEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> State { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesVmPriority
    {
        Regular = 0,
        Spot = 1,
    }
    public partial class CognitiveServicesWorkbench : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CognitiveServicesWorkbench(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Resources.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesProject Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesWorkbenchProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CognitiveServicesWorkbench FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CognitiveServicesWorkbenchProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CognitiveServicesWorkbenchProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesComputeConnectivityEndpoints ConnectivityEndpoints { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DatasetId { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.ResponseError> Errors { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> GpuCount { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> IdleTimeBeforeShutdown { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ImageLink { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> InstanceType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesWorkbenchProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesComputeSshSettings SshSettings { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CognitiveServicesWorkbenchStatus> Status { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> TargetClusterId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> WebEndpoint { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CognitiveServicesWorkbenchProvisioningState
    {
        Creating = 0,
        Succeeded = 1,
        Failed = 2,
        Canceled = 3,
    }
    public enum CognitiveServicesWorkbenchStatus
    {
        Unknown = 0,
        Creating = 1,
        Starting = 2,
        Running = 3,
        Stopping = 4,
        Stopped = 5,
        Restarting = 6,
        Updating = 7,
        Deleting = 8,
        Failed = 9,
    }
    public partial class CommitmentPeriod : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CommitmentPeriod() { }
        public Azure.Provisioning.BicepValue<int> Count { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndOn { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CommitmentQuota Quota { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Tier { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CommitmentPlan : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CommitmentPlan(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CommitmentPlanProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CommitmentPlan FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2017_04_18;
            public static readonly string V2021_04_30;
            public static readonly string V2021_10_01;
            public static readonly string V2022_03_01;
            public static readonly string V2022_10_01;
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CommitmentPlanAccountAssociation : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public CommitmentPlanAccountAssociation(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> AccountId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesCommitmentPlan Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.CommitmentPlanAccountAssociation FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class CommitmentPlanAssociation : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CommitmentPlanAssociation() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> CommitmentPlanId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> CommitmentPlanLocation { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CommitmentPlanProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CommitmentPlanProperties() { }
        public Azure.Provisioning.BicepValue<bool> AutoRenew { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> CommitmentPlanGuid { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CommitmentPeriod Current { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ServiceAccountHostingModel> HostingModel { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CommitmentPeriod Last { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.CommitmentPeriod Next { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PlanType { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> ProvisioningIssues { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CommitmentPlanProvisioningState> ProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CommitmentPlanProvisioningState
    {
        Accepted = 0,
        Creating = 1,
        Deleting = 2,
        Moving = 3,
        Failed = 4,
        Succeeded = 5,
        Canceled = 6,
    }
    public partial class CommitmentQuota : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CommitmentQuota() { }
        public Azure.Provisioning.BicepValue<long> Quantity { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Unit { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ContainerInstanceComputeProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesComputeProperties
    {
        public ContainerInstanceComputeProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesComputeConnectivityEndpoints ConnectivityEndpoints { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> IdleTimeBeforeShutdown { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ImageLink { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesComputeSshSettings SshSettings { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> TargetClusterId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CostControlAction : Azure.Provisioning.Primitives.ProvisionableConstruct, Azure.Provisioning.IBicepValue
    {
        public CostControlAction() { }
        bool Azure.Provisioning.IBicepValue.IsEmpty { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Operator { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<double> Threshold { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CostControlThresholdType> ThresholdType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Type { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CostControlAdditionalInfoFilter : Azure.Provisioning.Primitives.ProvisionableConstruct, Azure.Provisioning.IBicepValue
    {
        public CostControlAdditionalInfoFilter() { }
        bool Azure.Provisioning.IBicepValue.IsEmpty { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CostControlFilterName> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Operator { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> Values { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CostControlCategory
    {
        Cost = 0,
        Tokens = 1,
    }
    public partial class CostControlFilter : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CostControlFilter() { }
        public Azure.Provisioning.CognitiveServices.CostControlAdditionalInfoFilter AdditionalInfo { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CostControlFilter> And { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CostControlFilterName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="agent")]
        Agent = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="sessionId")]
        SessionId = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="project")]
        Project = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="deployment")]
        Deployment = 3,
        [System.Runtime.Serialization.DataMemberAttribute(Name="tokenType")]
        TokenType = 4,
    }
    public partial class CostControlGrouping : Azure.Provisioning.Primitives.ProvisionableConstruct, Azure.Provisioning.IBicepValue
    {
        public CostControlGrouping() { }
        bool Azure.Provisioning.IBicepValue.IsEmpty { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CostControlGroupingName> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Type { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CostControlGroupingName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="project")]
        Project = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="agent")]
        Agent = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="sessionId")]
        SessionId = 2,
    }
    public partial class CostControlNotification : Azure.Provisioning.Primitives.ProvisionableConstruct, Azure.Provisioning.IBicepValue
    {
        public CostControlNotification() { }
        bool Azure.Provisioning.IBicepValue.IsEmpty { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> Enabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> EventGridConnectionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Operator { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<double> Threshold { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CostControlThresholdType> ThresholdType { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CostControlProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CostControlProperties() { }
        public Azure.Provisioning.BicepValue<double> Amount { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CostControlCategory> Category { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CostControlFilter Filter { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CostControlGrouping> Grouping { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.CostControlNotification> Notifications { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CostControlPropertiesProvider> Provider { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.CostControlAction> ProviderActions { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.CostControlTimeGrain> TimeGrain { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CostControlTimePeriod TimePeriod { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum CostControlPropertiesProvider
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="Microsoft.CognitiveServices")]
        MicrosoftCognitiveServices = 0,
    }
    public enum CostControlThresholdType
    {
        Percentage = 0,
        Absolute = 1,
    }
    public enum CostControlTimeGrain
    {
        Daily = 0,
        Weekly = 1,
        Monthly = 2,
    }
    public partial class CostControlTimePeriod : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CostControlTimePeriod() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndsOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CustomBlocklistConfig : Azure.Provisioning.CognitiveServices.RaiBlocklistConfig
    {
        public CustomBlocklistConfig() { }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Use IsBlocking instead.")]
        public Azure.Provisioning.BicepValue<bool> Blocking { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiPolicyContentSource> Source { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class CustomKeysConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public CustomKeysConnectionProperties() { }
        public Azure.Provisioning.BicepDictionary<string> CredentialsKeys { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DefenderForAISetting : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public DefenderForAISetting(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.DefenderForAISettingState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.DefenderForAISetting FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2017_04_18;
            public static readonly string V2021_04_30;
            public static readonly string V2021_10_01;
            public static readonly string V2022_03_01;
            public static readonly string V2022_10_01;
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public enum DefenderForAISettingState
    {
        Disabled = 0,
        Enabled = 1,
    }
    public partial class DeploymentCapacitySettings : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DeploymentCapacitySettings() { }
        public Azure.Provisioning.BicepValue<int> DesignatedCapacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> Priority { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DeploymentModelVersionUpgradeOption
    {
        OnceNewDefaultVersionAvailable = 0,
        OnceCurrentVersionExpired = 1,
        NoAutoUpgrade = 2,
    }
    public partial class DeploymentSpeculativeDecoding : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DeploymentSpeculativeDecoding() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccountDeploymentModel DraftModel { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> DraftTokenCount { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum EncryptionScopeProvisioningState
    {
        Accepted = 0,
        Creating = 1,
        Deleting = 2,
        Moving = 3,
        Failed = 4,
        Succeeded = 5,
        Canceled = 6,
    }
    public enum EncryptionScopeState
    {
        Disabled = 0,
        Enabled = 1,
    }
    public abstract partial class FoundryAgentHostingConfiguration : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        protected FoundryAgentHostingConfiguration() { }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class FoundryAutoUpgrade : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public FoundryAutoUpgrade() { }
        public Azure.Provisioning.BicepValue<bool> IsPlannedByMicrosoft { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.FoundryAutoUpgradeMode> Mode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ScheduledOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StatusReason { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum FoundryAutoUpgradeMode
    {
        Enabled = 0,
        Disabled = 1,
    }
    public partial class ManagedClusterFoundryAgentHostingConfiguration : Azure.Provisioning.CognitiveServices.FoundryAgentHostingConfiguration
    {
        public ManagedClusterFoundryAgentHostingConfiguration() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ClusterResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> HostingManagementIdentityResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> StorageAccountResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> WorkloadIdentityResourceId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedIdentityAuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public ManagedIdentityAuthTypeConnectionProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionManagedIdentity Credentials { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ManagedPERequirement
    {
        Required = 0,
        NotRequired = 1,
        NotApplicable = 2,
    }
    public enum ManagedPEStatus
    {
        Inactive = 0,
        Active = 1,
        NotApplicable = 2,
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release.")]
    public enum ModelLifecycleStatus
    {
        GenerallyAvailable = 0,
        Preview = 1,
        Stable = 2,
        Deprecating = 3,
        Deprecated = 4,
    }
    public partial class NetworkSecurityPerimeterAccessRule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public NetworkSecurityPerimeterAccessRule() { }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterAccessRuleProperties Properties { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class NetworkSecurityPerimeterAccessRuleProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public NetworkSecurityPerimeterAccessRuleProperties() { }
        public Azure.Provisioning.BicepList<string> AddressPrefixes { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.NspAccessRuleDirection> Direction { get { throw null; } }
        public Azure.Provisioning.BicepList<string> FullyQualifiedDomainNames { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CognitiveServicesNetworkSecurityPerimeter> NetworkSecurityPerimeters { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterAccessRulePropertiesSubscriptionsItem> Subscriptions { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class NetworkSecurityPerimeterAccessRulePropertiesSubscriptionsItem : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public NetworkSecurityPerimeterAccessRulePropertiesSubscriptionsItem() { }
        public Azure.Provisioning.BicepValue<string> Id { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class NetworkSecurityPerimeterConfiguration : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal NetworkSecurityPerimeterConfiguration() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterConfigurationProperties Properties { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterConfiguration FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class NetworkSecurityPerimeterConfigurationAssociationInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public NetworkSecurityPerimeterConfigurationAssociationInfo() { }
        public Azure.Provisioning.BicepValue<string> AccessMode { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class NetworkSecurityPerimeterConfigurationProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public NetworkSecurityPerimeterConfigurationProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesNetworkSecurityPerimeter NetworkSecurityPerimeter { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterProfileInfo Profile { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterProvisioningIssue> ProvisioningIssues { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterConfigurationAssociationInfo ResourceAssociation { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class NetworkSecurityPerimeterProfileInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public NetworkSecurityPerimeterProfileInfo() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterAccessRule> AccessRules { get { throw null; } }
        public Azure.Provisioning.BicepValue<long> AccessRulesVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<long> DiagnosticSettingsVersion { get { throw null; } }
        public Azure.Provisioning.BicepList<string> EnabledLogCategories { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class NetworkSecurityPerimeterProvisioningIssue : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public NetworkSecurityPerimeterProvisioningIssue() { }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterProvisioningIssueProperties Properties { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class NetworkSecurityPerimeterProvisioningIssueProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public NetworkSecurityPerimeterProvisioningIssueProperties() { }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> IssueType { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Severity { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.NetworkSecurityPerimeterAccessRule> SuggestedAccessRules { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Core.ResourceIdentifier> SuggestedResourceIds { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class NoneAuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public NoneAuthTypeConnectionProperties() { }
        protected override void DefineProvisionableProperties() { }
    }
    public enum NspAccessRuleDirection
    {
        Inbound = 0,
        Outbound = 1,
    }
    public partial class OAuth2AuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public OAuth2AuthTypeConnectionProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionOAuth2 Credentials { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class OrganizationSharedBuiltInAuthorizationPolicy : Azure.Provisioning.CognitiveServices.CognitiveServicesApplicationAuthorizationPolicy
    {
        public OrganizationSharedBuiltInAuthorizationPolicy() { }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class PatAuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public PatAuthTypeConnectionProperties() { }
        public Azure.Provisioning.BicepValue<string> CredentialsPat { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum QuotaTierUpgradeAvailabilityStatus
    {
        Available = 0,
        NotAvailable = 1,
    }
    public partial class QuotaTierUpgradeEligibilityInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public QuotaTierUpgradeEligibilityInfo() { }
        public Azure.Provisioning.BicepValue<string> NextTierName { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> UpgradeApplicableOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.QuotaTierUpgradeAvailabilityStatus> UpgradeAvailabilityStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> UpgradeUnavailabilityReason { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsAgentShutdownInterventionPoint : Azure.Provisioning.Primitives.ProvisionableConstruct, Azure.Provisioning.IBicepValue
    {
        public RaiAcsAgentShutdownInterventionPoint() { }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.RaiAcsAnnotationBinding> Annotations { get { throw null; } set { } }
        bool Azure.Provisioning.IBicepValue.IsEmpty { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.RaiAcsPolicyBinding Policy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PolicyTarget { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PolicyTargetKind { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsAgentStartupInterventionPoint : Azure.Provisioning.Primitives.ProvisionableConstruct, Azure.Provisioning.IBicepValue
    {
        public RaiAcsAgentStartupInterventionPoint() { }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.RaiAcsAnnotationBinding> Annotations { get { throw null; } set { } }
        bool Azure.Provisioning.IBicepValue.IsEmpty { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.RaiAcsPolicyBinding Policy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PolicyTarget { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PolicyTargetKind { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsAnnotationBinding : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsAnnotationBinding() { }
        public Azure.Provisioning.BicepValue<string> From { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsAnnotatorConfiguration : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsAnnotatorConfiguration() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiAcsAnnotatorType> Type { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiAcsAnnotatorType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="classifier")]
        Classifier = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="llm")]
        Llm = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="endpoint")]
        Endpoint = 2,
    }
    public enum RaiAcsHarmCategory
    {
        Hate = 0,
        SelfHarm = 1,
        Sexual = 2,
        Violence = 3,
        PromptInjection = 4,
        ProtectedMaterialText = 5,
        ProtectedMaterialCode = 6,
    }
    public partial class RaiAcsHarmConfiguration : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsHarmConfiguration() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiAcsHarmCategory> Category { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> HarmConfigId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsInterventionPoint : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsInterventionPoint() { }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.RaiAcsAnnotationBinding> Annotations { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsPolicyBinding Policy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiAcsPolicyTarget> PolicyTarget { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiAcsPolicyTargetKind> PolicyTargetKind { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsInterventionPoints : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsInterventionPoints() { }
        public Azure.Provisioning.CognitiveServices.RaiAcsAgentShutdownInterventionPoint AgentShutdown { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsAgentStartupInterventionPoint AgentStartup { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsInterventionPoint Input { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsInterventionPoint Output { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsPostModelCallInterventionPoint PostModelCall { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsToolInterventionPoint PostToolCall { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsPreModelCallInterventionPoint PreModelCall { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsToolInterventionPoint PreToolCall { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsManifest : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsManifest() { }
        public Azure.Provisioning.BicepValue<string> AgentControlSpecificationVersion { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.RaiAcsAnnotatorConfiguration> Annotators { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsInterventionPoints InterventionPoints { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<System.BinaryData> Metadata { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.RaiAcsRegoPolicy> Policies { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.RaiAcsTool> Tools { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsModerationBindingExtension : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsModerationBindingExtension() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.RaiAcsHarmConfiguration> HarmConfigs { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiAcsModerationSubjectFormat> SubjectFormat { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiAcsModerationSubjectFormat
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="text")]
        Text = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="canonical_json")]
        CanonicalJson = 1,
    }
    public partial class RaiAcsPolicyBinding : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsPolicyBinding() { }
        public Azure.Provisioning.CognitiveServices.RaiAcsModerationBindingExtension AacsModeration { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Id { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Query { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiAcsPolicyDefinitionType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="rego")]
        Rego = 0,
    }
    public enum RaiAcsPolicyTarget
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="$snap.agent_init")]
        AgentInitialization = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="$snap.input")]
        Input = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="$snap.messages")]
        ModelMessages = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="$snap.response")]
        ModelResponse = 3,
        [System.Runtime.Serialization.DataMemberAttribute(Name="$snap.output")]
        Output = 4,
        [System.Runtime.Serialization.DataMemberAttribute(Name="$snap.tool_call.args")]
        ToolArguments = 5,
        [System.Runtime.Serialization.DataMemberAttribute(Name="$snap.tool_result.value")]
        ToolResult = 6,
        [System.Runtime.Serialization.DataMemberAttribute(Name="$snap.summary")]
        AgentSummary = 7,
    }
    public enum RaiAcsPolicyTargetKind
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="agent_init")]
        AgentInitialization = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="user_input")]
        UserInput = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="messages")]
        ModelMessages = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="model_response")]
        ModelResponse = 3,
        [System.Runtime.Serialization.DataMemberAttribute(Name="assistant_output")]
        AssistantOutput = 4,
        [System.Runtime.Serialization.DataMemberAttribute(Name="tool_args")]
        ToolArguments = 5,
        [System.Runtime.Serialization.DataMemberAttribute(Name="tool_result")]
        ToolResult = 6,
        [System.Runtime.Serialization.DataMemberAttribute(Name="agent_summary")]
        AgentSummary = 7,
    }
    public partial class RaiAcsPostModelCallInterventionPoint : Azure.Provisioning.Primitives.ProvisionableConstruct, Azure.Provisioning.IBicepValue
    {
        public RaiAcsPostModelCallInterventionPoint() { }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.RaiAcsAnnotationBinding> Annotations { get { throw null; } set { } }
        bool Azure.Provisioning.IBicepValue.IsEmpty { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.RaiAcsPolicyBinding Policy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PolicyTarget { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PolicyTargetKind { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsPreModelCallInterventionPoint : Azure.Provisioning.Primitives.ProvisionableConstruct, Azure.Provisioning.IBicepValue
    {
        public RaiAcsPreModelCallInterventionPoint() { }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.RaiAcsAnnotationBinding> Annotations { get { throw null; } set { } }
        bool Azure.Provisioning.IBicepValue.IsEmpty { get { throw null; } }
        public Azure.Provisioning.CognitiveServices.RaiAcsPolicyBinding Policy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PolicyTarget { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PolicyTargetKind { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsRegoPolicy : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsRegoPolicy() { }
        public Azure.Provisioning.BicepValue<string> Query { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiAcsPolicyDefinitionType> Type { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsTool : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsTool() { }
        public Azure.Provisioning.BicepValue<string> Clearance { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Id { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> SecurityLabels { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Type { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiAcsToolInterventionPoint : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiAcsToolInterventionPoint() { }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.CognitiveServices.RaiAcsAnnotationBinding> Annotations { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiAcsPolicyBinding Policy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiAcsPolicyTarget> PolicyTarget { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiAcsPolicyTargetKind> PolicyTargetKind { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiAcsToolNameSelector> ToolNameFrom { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiAcsToolNameSelector
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="$snap.tool_call.name")]
        ToolCallName = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="$.tool_call.name")]
        ToolCallNameAlias = 1,
    }
    public enum RaiActionType
    {
        None = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="BLOCKING")]
        Blocking = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="ANNOTATING")]
        Annotating = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="HITL")]
        Hitl = 3,
        [System.Runtime.Serialization.DataMemberAttribute(Name="RETRY")]
        Retry = 4,
    }
    public partial class RaiBinding : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public RaiBinding(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiBindingProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.RaiBinding FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class RaiBindingProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiBindingProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> BoundResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> TargetPolicyName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiBlocklist : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public RaiBlocklist(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RaiBlocklistDescription { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.RaiBlocklist FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2017_04_18;
            public static readonly string V2021_04_30;
            public static readonly string V2021_10_01;
            public static readonly string V2022_03_01;
            public static readonly string V2022_10_01;
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class RaiBlocklistConfig : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiBlocklistConfig() { }
        public Azure.Provisioning.BicepValue<string> BlocklistName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsBlocking { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiBlocklistItem : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public RaiBlocklistItem(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiBlocklist Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiBlocklistItemProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.RaiBlocklistItem FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2017_04_18;
            public static readonly string V2021_04_30;
            public static readonly string V2021_10_01;
            public static readonly string V2022_03_01;
            public static readonly string V2022_10_01;
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class RaiBlocklistItemProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiBlocklistItemProperties() { }
        public Azure.Provisioning.BicepValue<bool> IsRegex { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Pattern { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiContentFilter : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal RaiContentFilter() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiContentFilterProperties Properties { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.RaiContentFilter FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class RaiContentFilterProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiContentFilterProperties() { }
        public Azure.Provisioning.BicepValue<bool> IsMultiLevelFilter { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiPolicyContentSource> Source { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiEgressDefaultAction
    {
        Allow = 0,
        Deny = 1,
    }
    public enum RaiEgressHeaderOperation
    {
        Set = 0,
        Insert = 1,
        Remove = 2,
    }
    public partial class RaiEgressHeaderTransform : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiEgressHeaderTransform() { }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiEgressHeaderOperation> Operation { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Value { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiEgressHeaderValueReference ValueReference { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiEgressHeaderValueReference : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiEgressHeaderValueReference() { }
        public Azure.Provisioning.CognitiveServices.RaiEgressManagedIdentityReference ManagedIdentityReference { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiEgressSecretReference SecretReference { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiEgressManagedIdentityReference : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiEgressManagedIdentityReference() { }
        public Azure.Provisioning.BicepValue<string> Format { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Resource { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiEgressMode
    {
        Enforced = 0,
        Audit = 1,
    }
    public partial class RaiEgressPolicyConfig : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiEgressPolicyConfig() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiEgressDefaultAction> DefaultAction { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiEgressMode> Mode { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.RaiEgressRule> Rules { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiEgressRewriteTarget : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiEgressRewriteTarget() { }
        public Azure.Provisioning.BicepValue<string> Host { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Path { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiEgressScheme> Scheme { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiEgressRule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiEgressRule() { }
        public Azure.Provisioning.CognitiveServices.RaiEgressRuleAction Action { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiEgressRuleMatch Match { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiEgressRuleType> RuleType { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiEgressRuleAction : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiEgressRuleAction() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiEgressRuleActionType> ActionType { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.RaiEgressHeaderTransform> Headers { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiEgressRewriteTarget Rewrite { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiEgressRuleActionType
    {
        Allow = 0,
        Deny = 1,
        Transform = 2,
        Rewrite = 3,
    }
    public partial class RaiEgressRuleMatch : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiEgressRuleMatch() { }
        public Azure.Provisioning.BicepValue<string> Host { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Path { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiEgressRuleType
    {
        Fqdn = 0,
    }
    public enum RaiEgressScheme
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="http")]
        Http = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="https")]
        Https = 1,
    }
    public partial class RaiEgressSecretReference : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiEgressSecretReference() { }
        public Azure.Provisioning.BicepValue<string> Format { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SecretId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SecretKey { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiExternalSafetyProviderSchema : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public RaiExternalSafetyProviderSchema(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiExternalSafetyProviderSchemaProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.RaiExternalSafetyProviderSchema FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class RaiExternalSafetyProviderSchemaProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiExternalSafetyProviderSchemaProperties() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Uri> KeyVaultUri { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastModifiedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ManagedIdentity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Mode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ProviderId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ProviderName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SecretName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Uri> Uri { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiMonitorConfig : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiMonitorConfig() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> AdxStorageResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> IdentityClientId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public RaiPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiPolicyProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.RaiPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2017_04_18;
            public static readonly string V2021_04_30;
            public static readonly string V2021_10_01;
            public static readonly string V2022_03_01;
            public static readonly string V2022_10_01;
            public static readonly string V2022_12_01;
            public static readonly string V2023_05_01;
            public static readonly string V2024_10_01;
            public static readonly string V2025_06_01;
            public static readonly string V2025_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class RaiPolicyContentFilter : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiPolicyContentFilter() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiActionType> Action { get { throw null; } set { } }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Use IsBlocking instead.")]
        public Azure.Provisioning.BicepValue<bool> Blocking { get { throw null; } set { } }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Use IsEnabled instead.")]
        public Azure.Provisioning.BicepValue<bool> Enabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsBlocking { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiPolicyContentLevel> SeverityThreshold { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiPolicyContentSource> Source { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiPolicyContentLevel
    {
        Low = 0,
        Medium = 1,
        High = 2,
    }
    public enum RaiPolicyContentSource
    {
        Prompt = 0,
        Completion = 1,
        PreToolCall = 2,
        PostToolCall = 3,
        PreRun = 4,
        PostRun = 5,
        AgentStartup = 6,
        PreModelCall = 7,
        PostModelCall = 8,
        AgentShutdown = 9,
    }
    public partial class RaiPolicyCustomExternalSafetyProviderReference : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiPolicyCustomExternalSafetyProviderReference() { }
        public Azure.Provisioning.BicepValue<string> ExternalSafetyProviderName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsBlocking { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ManagedIdentityResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiPolicyContentSource> Source { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiPolicyFormat
    {
        ContentFilters = 0,
        ACS = 1,
    }
    public enum RaiPolicyMode
    {
        Default = 0,
        Deferred = 1,
        Blocking = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="Asynchronous_filter")]
        AsynchronousFilter = 3,
    }
    public partial class RaiPolicyProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiPolicyProperties() { }
        public Azure.Provisioning.CognitiveServices.RaiAcsManifest Acs { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.RaiRegoReference> AcsRegos { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> BasePolicyName { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.RaiPolicyContentFilter> ContentFilters { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.CustomBlocklistConfig> CustomBlocklists { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.RaiPolicyCustomExternalSafetyProviderReference> CustomExternalSafetyProviders { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiEgressPolicyConfig EgressPolicy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiPolicyFormat> Format { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiPolicyMode> Mode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiPolicyType> PolicyType { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.RaiSafetyProviderSourceConfig> SafetyProviders { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RaiPolicyType
    {
        UserManaged = 0,
        SystemManaged = 1,
    }
    public partial class RaiRego : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public RaiRego(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiRegoProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.RaiRego FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public enum RaiRegoEncoding
    {
        None = 0,
        Base64 = 1,
    }
    public partial class RaiRegoProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiRegoProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiRegoEncoding> Encoding { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Rego { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiRegoReference : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiRegoReference() { }
        public Azure.Provisioning.BicepValue<string> RegoName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiSafetyProviderConfig : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiSafetyProviderConfig() { }
        public Azure.Provisioning.BicepValue<bool> IsBlocking { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SafetyProviderName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiSafetyProviderSourceConfig : Azure.Provisioning.CognitiveServices.RaiSafetyProviderConfig
    {
        public RaiSafetyProviderSourceConfig() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.RaiPolicyContentSource> Source { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiToolLabel : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public RaiToolLabel(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiToolLabelProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.RaiToolLabel FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class RaiToolLabelProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiToolLabelProperties() { }
        public Azure.Provisioning.BicepDictionary<string> AccountScopeLabelValues { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.RaiToolLabelPropertiesProjectScopesItem> ProjectScopes { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ToolConnectionName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiToolLabelPropertiesProjectScopesItem : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiToolLabelPropertiesProjectScopesItem() { }
        public Azure.Provisioning.BicepDictionary<string> LabelValues { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Project { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RaiTopic : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public RaiTopic(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesAccount Parent { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiTopicProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.RaiTopic FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public partial class RaiTopicProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RaiTopicProperties() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> FailedReason { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastModifiedOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SampleBlobUri { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Status { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> TopicId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> TopicName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SASAuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public SASAuthTypeConnectionProperties() { }
        public Azure.Provisioning.BicepValue<string> CredentialsSas { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ServiceAccountApiKeys : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceAccountApiKeys() { }
        public Azure.Provisioning.BicepValue<string> Key1 { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Key2 { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ServiceAccountApiProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceAccountApiProperties() { }
        public Azure.Provisioning.BicepValue<System.Guid> AadClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> AadTenantId { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<System.BinaryData> AdditionalProperties { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> EnableStatistics { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> EventHubConnectionString { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> QnaAzureSearchEndpointId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> QnaAzureSearchEndpointKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> QnaRuntimeEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountConnectionString { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SuperUser { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> WebsiteName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ServiceAccountCallRateLimit : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceAccountCallRateLimit() { }
        public Azure.Provisioning.BicepValue<float> Count { get { throw null; } }
        public Azure.Provisioning.BicepValue<float> RenewalPeriod { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.ServiceAccountThrottlingRule> Rules { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ServiceAccountEncryptionKeySource
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="Microsoft.CognitiveServices")]
        MicrosoftCognitiveServices = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="Microsoft.KeyVault")]
        MicrosoftKeyVault = 1,
    }
    public partial class ServiceAccountEncryptionProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceAccountEncryptionProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.CognitiveServices.ServiceAccountEncryptionKeySource> KeySource { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesKeyVaultProperties KeyVaultProperties { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ServiceAccountHostingModel
    {
        Web = 0,
        ConnectedContainer = 1,
        DisconnectedContainer = 2,
        ProvisionedWeb = 3,
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release.")]
    public partial class ServiceAccountModelDeprecationInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceAccountModelDeprecationInfo() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> FineTuneOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> InferenceOn { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ServiceAccountProvisioningState
    {
        Accepted = 0,
        Creating = 1,
        Deleting = 2,
        Moving = 3,
        Failed = 4,
        Succeeded = 5,
        [System.Runtime.Serialization.DataMemberAttribute(Name="ResolvingDNS")]
        ResolvingDns = 6,
        Canceled = 7,
        ExtensionUnreachable = 8,
    }
    public enum ServiceAccountPublicNetworkAccess
    {
        Enabled = 0,
        Disabled = 1,
    }
    public partial class ServiceAccountQuotaLimit : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceAccountQuotaLimit() { }
        public Azure.Provisioning.BicepValue<float> Count { get { throw null; } }
        public Azure.Provisioning.BicepValue<float> RenewalPeriod { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.ServiceAccountThrottlingRule> Rules { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ServiceAccountThrottlingMatchPattern : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceAccountThrottlingMatchPattern() { }
        public Azure.Provisioning.BicepValue<string> Method { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Path { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ServiceAccountThrottlingRule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceAccountThrottlingRule() { }
        public Azure.Provisioning.BicepValue<float> Count { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsDynamicThrottlingEnabled { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Key { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.CognitiveServices.ServiceAccountThrottlingMatchPattern> MatchPatterns { get { throw null; } }
        public Azure.Provisioning.BicepValue<float> MinCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<float> RenewalPeriod { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ServiceAccountUserOwnedStorage : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServiceAccountUserOwnedStorage() { }
        public Azure.Provisioning.BicepValue<System.Guid> IdentityClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ResourceId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ServicePrincipalAuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public ServicePrincipalAuthTypeConnectionProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionServicePrincipal Credentials { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SubscriptionRaiPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SubscriptionRaiPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.ETag> ETag { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.CognitiveServices.RaiPolicyProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.CognitiveServices.SubscriptionRaiPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW;
            public static readonly string V2025_12_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW;
            public static readonly string V2026_03_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW;
            public static readonly string V2026_05_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW;
            public static readonly string V2026_07_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW;
            public static readonly string V2026_09_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_09_15_PREVIEW;
            public static readonly string V2026_11_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_11_15_PREVIEW;
        }
    }
    public enum TrustedServicesByPassSelection
    {
        None = 0,
        AzureServices = 1,
    }
    public partial class UsernamePasswordAuthTypeConnectionProperties : Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionProperties
    {
        public UsernamePasswordAuthTypeConnectionProperties() { }
        public Azure.Provisioning.CognitiveServices.CognitiveServicesConnectionUsernamePassword Credentials { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class UserOwnedAmlWorkspace : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public UserOwnedAmlWorkspace() { }
        public Azure.Provisioning.BicepValue<System.Guid> IdentityClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ResourceId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
}

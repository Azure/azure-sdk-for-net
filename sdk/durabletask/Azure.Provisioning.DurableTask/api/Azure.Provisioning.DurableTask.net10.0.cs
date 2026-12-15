namespace Azure.Provisioning.DurableTask
{
    public partial class DetectorDataset : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DetectorDataset() { }
        public Azure.Provisioning.DurableTask.DetectorRenderingProperties RenderingProperties { get { throw null; } }
        public Azure.Provisioning.DurableTask.DetectorTable Table { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DetectorMetadata : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DetectorMetadata() { }
        public Azure.Provisioning.BicepList<string> AnalysisTypes { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Author { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Category { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.BicepValue<double> Score { get { throw null; } }
        public Azure.Provisioning.BicepList<string> SupportTopicList { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DetectorType> Type { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DetectorProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DetectorProperties() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.DurableTask.DetectorDataset> Dataset { get { throw null; } }
        public Azure.Provisioning.DurableTask.DetectorMetadata Metadata { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.DurableTask.DetectorStatus Status { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DetectorRenderingProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DetectorRenderingProperties() { }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Title { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DetectorRenderingType> Type { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DetectorRenderingType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="1")]
        Table = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="2")]
        TimeSeriesGraph = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="3")]
        TimeSeriesPerInstanceGraph = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="4")]
        PieChart = 3,
        [System.Runtime.Serialization.DataMemberAttribute(Name="5")]
        DataSummary = 4,
        [System.Runtime.Serialization.DataMemberAttribute(Name="6")]
        EmailSnippet = 5,
        [System.Runtime.Serialization.DataMemberAttribute(Name="7")]
        Insight = 6,
        [System.Runtime.Serialization.DataMemberAttribute(Name="8")]
        DynamicInsight = 7,
        [System.Runtime.Serialization.DataMemberAttribute(Name="9")]
        Markdown = 8,
    }
    public partial class DetectorStatus : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DetectorStatus() { }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DetectorStatusId> StatusId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DetectorStatusId
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="0")]
        Critical = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="1")]
        Warning = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="2")]
        Info = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="3")]
        Success = 3,
        [System.Runtime.Serialization.DataMemberAttribute(Name="4")]
        None = 4,
    }
    public partial class DetectorTable : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DetectorTable() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.DurableTask.DetectorTableColumn> Columns { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<System.BinaryData>> Rows { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TableName { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DetectorTableColumn : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DetectorTableColumn() { }
        public Azure.Provisioning.BicepValue<string> ColumnName { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ColumnType { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DataType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DetectorType
    {
        Detector = 0,
        Analysis = 1,
        CategoryOverview = 2,
    }
    public partial class DurableTaskDetector : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal DurableTaskDetector() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskScheduler Parent { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DetectorProperties Properties { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.DurableTask.DurableTaskDetector FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_01_PREVIEW;
        }
    }
    public partial class DurableTaskHub : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public DurableTaskHub(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskScheduler Parent { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskHubProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.DurableTask.DurableTaskHub FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2024_10_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_04_01_PREVIEW;
            public static readonly string V2025_11_01;
            public static readonly string V2026_02_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_01_PREVIEW;
        }
    }
    public partial class DurableTaskHubProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DurableTaskHubProperties() { }
        public Azure.Provisioning.BicepList<string> Capabilities { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Uri> DashboardUri { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskProvisioningState> ProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DurableTaskPrivateEndpointConnection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public DurableTaskPrivateEndpointConnection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskScheduler Parent { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskPrivateEndpointConnectionProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.DurableTask.DurableTaskPrivateEndpointConnection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2026_02_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_01_PREVIEW;
        }
    }
    public partial class DurableTaskPrivateEndpointConnectionProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DurableTaskPrivateEndpointConnectionProperties() { }
        public Azure.Provisioning.BicepList<string> GroupIds { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrivateEndpointId { get { throw null; } }
        public Azure.Provisioning.DurableTask.DurableTaskPrivateLinkServiceConnectionState PrivateLinkServiceConnectionState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskPrivateEndpointConnectionProvisioningState> ProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DurableTaskPrivateEndpointConnectionProvisioningState
    {
        Succeeded = 0,
        Creating = 1,
        Deleting = 2,
        Failed = 3,
    }
    public enum DurableTaskPrivateEndpointServiceConnectionStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
    }
    public partial class DurableTaskPrivateLinkResourceProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DurableTaskPrivateLinkResourceProperties() { }
        public Azure.Provisioning.BicepValue<string> GroupId { get { throw null; } }
        public Azure.Provisioning.BicepList<string> RequiredMembers { get { throw null; } }
        public Azure.Provisioning.BicepList<string> RequiredZoneNames { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DurableTaskPrivateLinkServiceConnectionState : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DurableTaskPrivateLinkServiceConnectionState() { }
        public Azure.Provisioning.BicepValue<string> ActionsRequired { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskPrivateEndpointServiceConnectionStatus> Status { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DurableTaskProvisioningState
    {
        Succeeded = 0,
        Failed = 1,
        Canceled = 2,
        Provisioning = 3,
        Updating = 4,
        Deleting = 5,
        Accepted = 6,
    }
    public enum DurableTaskPublicNetworkAccess
    {
        Enabled = 0,
        Disabled = 1,
    }
    public enum DurableTaskPurgeableOrchestrationState
    {
        Completed = 0,
        Failed = 1,
        Terminated = 2,
        Canceled = 3,
    }
    public enum DurableTaskResourceRedundancyState
    {
        None = 0,
        Zone = 1,
    }
    public partial class DurableTaskRetentionPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public DurableTaskRetentionPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskScheduler Parent { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskRetentionPolicyProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.DurableTask.DurableTaskRetentionPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_04_01_PREVIEW;
            public static readonly string V2025_11_01;
            public static readonly string V2026_02_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_01_PREVIEW;
        }
    }
    public partial class DurableTaskRetentionPolicyDetails : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DurableTaskRetentionPolicyDetails() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskPurgeableOrchestrationState> OrchestrationState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionPeriodInDays { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DurableTaskRetentionPolicyProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DurableTaskRetentionPolicyProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.DurableTask.DurableTaskRetentionPolicyDetails> RetentionPolicies { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DurableTaskScheduler : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public DurableTaskScheduler(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Resources.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskSchedulerProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.DurableTask.DurableTaskScheduler FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2024_10_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_04_01_PREVIEW;
            public static readonly string V2025_11_01;
            public static readonly string V2026_02_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_01_PREVIEW;
        }
    }
    public enum DurableTaskSchedulerFailoverState
    {
        None = 0,
        InProgress = 1,
        Succeeded = 2,
        Failed = 3,
    }
    public partial class DurableTaskSchedulerPrivateLinkResource : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal DurableTaskSchedulerPrivateLinkResource() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskScheduler Parent { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskPrivateLinkResourceProperties Properties { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.DurableTask.DurableTaskSchedulerPrivateLinkResource FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2026_02_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_01_PREVIEW;
        }
    }
    public partial class DurableTaskSchedulerProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DurableTaskSchedulerProperties() { }
        public Azure.Provisioning.BicepValue<string> Endpoint { get { throw null; } }
        public Azure.Provisioning.BicepList<string> IPAllowlist { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.DurableTask.DurableTaskPrivateEndpointConnection> PrivateEndpointConnections { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskPublicNetworkAccess> PublicNetworkAccess { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskSchedulerSku Sku { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DurableTaskSchedulerReplicationRole
    {
        Primary = 0,
        Secondary = 1,
    }
    public partial class DurableTaskSchedulerSku : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DurableTaskSchedulerSku() { }
        public Azure.Provisioning.BicepValue<int> Capacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskSchedulerSkuName> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskResourceRedundancyState> RedundancyState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DurableTaskSchedulerSkuName
    {
        Dedicated = 0,
        Consumption = 1,
    }
    public partial class FailoverInstance : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public FailoverInstance(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskScheduler Parent { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.FailoverInstanceProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.DurableTask.FailoverInstance FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_01_PREVIEW;
        }
    }
    public partial class FailoverInstanceProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public FailoverInstanceProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskSchedulerFailoverState> FailoverState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> PartnerSchedulerLocation { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PartnerSchedulerResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskSchedulerReplicationRole> ReplicationRole { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class TaskQueue : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public TaskQueue(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskHub Parent { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.TaskQueueProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.DurableTask.TaskQueue FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_01_PREVIEW;
        }
    }
    public partial class TaskQueueProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public TaskQueueProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> ThroughputActionsPerSecond { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class TransparentDataEncryption : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public TransparentDataEncryption(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.DurableTaskScheduler Parent { get { throw null; } set { } }
        public Azure.Provisioning.DurableTask.TransparentDataEncryptionProperties Properties { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.DurableTask.TransparentDataEncryption FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public override Azure.Provisioning.Primitives.ResourceNameRequirements GetResourceNameRequirements() { throw null; }
        public static partial class ResourceVersions
        {
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_05_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_07_01_PREVIEW;
        }
    }
    public enum TransparentDataEncryptionKeySource
    {
        MicrosoftManaged = 0,
        CustomerManaged = 1,
    }
    public partial class TransparentDataEncryptionProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public TransparentDataEncryptionProperties() { }
        public Azure.Provisioning.BicepValue<bool> IsAutoRotationEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.TransparentDataEncryptionKeySource> KeySource { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Uri> KeyVaultKeyUri { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.DurableTask.DurableTaskProvisioningState> ProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
}

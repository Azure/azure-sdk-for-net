namespace Azure.Provisioning.Sql
{
    public enum ActionRetryableState
    {
        Yes = 0,
        No = 1,
    }
    public enum AdvancedThreatProtectionName
    {
        Default = 0,
    }
    public enum AdvancedThreatProtectionState
    {
        New = 0,
        Enabled = 1,
        Disabled = 2,
    }
    public enum AuthenticationName
    {
        Default = 0,
    }
    public enum AuthMetadataLookupMode
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="AzureAD")]
        Aad = 0,
        Paired = 1,
        Windows = 2,
    }
    public enum AutoExecuteStatus
    {
        Enabled = 0,
        Disabled = 1,
        Default = 2,
    }
    public enum AutoExecuteStatusInheritedFrom
    {
        Default = 0,
        Subscription = 1,
        Server = 2,
        ElasticPool = 3,
        Database = 4,
    }
    public enum AutomaticTuningDisabledReason
    {
        Default = 0,
        Disabled = 1,
        AutoConfigured = 2,
        InheritedFromServer = 3,
        QueryStoreOff = 4,
        QueryStoreReadOnly = 5,
        NotSupported = 6,
    }
    public enum AutomaticTuningMode
    {
        Inherit = 0,
        Custom = 1,
        Auto = 2,
        Unspecified = 3,
    }
    public enum AutomaticTuningOptionModeActual
    {
        Off = 0,
        On = 1,
    }
    public enum AutomaticTuningOptionModeDesired
    {
        Off = 0,
        On = 1,
        Default = 2,
    }
    public partial class AutomaticTuningOptions : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AutomaticTuningOptions() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningOptionModeActual> ActualState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningOptionModeDesired> DesiredState { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> ReasonCode { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningDisabledReason> ReasonDesc { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum AutomaticTuningServerMode
    {
        Custom = 0,
        Auto = 1,
        Unspecified = 2,
    }
    public partial class AutomaticTuningServerOptions : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public AutomaticTuningServerOptions() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningOptionModeActual> ActualState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningOptionModeDesired> DesiredState { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> ReasonCode { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningServerReason> ReasonDesc { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum AutomaticTuningServerReason
    {
        Default = 0,
        Disabled = 1,
        AutoConfigured = 2,
    }
    public partial class BackupShortTermRetentionPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public BackupShortTermRetentionPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<int> DiffBackupIntervalInHours { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ImmutabilityStatus> ImmutabilityStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> ShouldLockImmutability { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.BackupShortTermRetentionPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum BlobAuditingPolicyName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
    }
    public enum BlobAuditingPolicyState
    {
        Enabled = 0,
        Disabled = 1,
    }
    public enum CatalogCollationType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="DATABASE_DEFAULT")]
        DatabaseDefault = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="SQL_Latin1_General_CP1_CI_AS")]
        SqlLatin1GeneralCp1CiAs = 1,
    }
    public enum ClientClassificationSource
    {
        None = 0,
        Native = 1,
        Recommended = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="MIP")]
        Mip = 3,
    }
    public enum ConnectionPolicyName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
    }
    public partial class CreateDatabaseRestorePointDefinition : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public CreateDatabaseRestorePointDefinition() { }
        public Azure.Provisioning.BicepValue<string> RestorePointLabel { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DatabaseAdvancedThreatProtection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public DatabaseAdvancedThreatProtection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AdvancedThreatProtectionState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.DatabaseAdvancedThreatProtection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class DatabaseIdentity : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DatabaseIdentity() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.DatabaseIdentityType> IdentityType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.Resources.UserAssignedIdentityDetails> UserAssignedIdentities { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DatabaseIdentityType
    {
        None = 0,
        UserAssigned = 1,
    }
    public enum DatabaseLicenseType
    {
        LicenseIncluded = 0,
        BasePrice = 1,
    }
    public enum DatabaseReadScale
    {
        Enabled = 0,
        Disabled = 1,
    }
    public partial class DatabaseVulnerabilityAssessmentRuleBaselineItem : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DatabaseVulnerabilityAssessmentRuleBaselineItem() { }
        public Azure.Provisioning.BicepList<string> Result { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DataMaskingPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public DataMaskingPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> ApplicationPrincipals { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.DataMaskingState> DataMaskingState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ExemptPrincipals { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> MaskingLevel { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.DataMaskingPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum DataMaskingState
    {
        Disabled = 0,
        Enabled = 1,
    }
    public partial class DataSyncParticipantIdentity : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DataSyncParticipantIdentity() { }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.DataSyncParticipantIdentityType> Type { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.Sql.DataSyncParticipantUserAssignedIdentity> UserAssignedIdentities { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum DataSyncParticipantIdentityType
    {
        None = 0,
        SystemAssigned = 1,
        UserAssigned = 2,
        SystemAssignedUserAssigned = 3,
    }
    public partial class DataSyncParticipantUserAssignedIdentity : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DataSyncParticipantUserAssignedIdentity() { }
        public Azure.Provisioning.BicepValue<System.Guid> ClientId { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> PrincipalId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class DataWarehouseUserActivity : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal DataWarehouseUserActivity() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<int> ActiveQueriesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.DataWarehouseUserActivity FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class DeletedServer : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal DeletedServer() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> DeletedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> FullyQualifiedDomainName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> OriginalId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> OriginalResourceGroup { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ScheduledPurgeOn { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Version { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.DeletedServer FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release. Please use SqlDistributedAvailabilityGroup instead.", false)]
    public partial class DistributedAvailabilityGroup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public DistributedAvailabilityGroup(string bicepIdentifier, string? resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.Guid> DistributedAvailabilityGroupId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastHardenedLsn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LinkState { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance? Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PrimaryAvailabilityGroupName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.DistributedAvailabilityGroupReplicationMode> ReplicationMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SecondaryAvailabilityGroupName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SourceEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> SourceReplicaId { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TargetDatabase { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> TargetReplicaId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.DistributedAvailabilityGroup FromExisting(string bicepIdentifier, string? resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
        }
    }
    public partial class DistributedAvailabilityGroupDatabase : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public DistributedAvailabilityGroupDatabase() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlReplicaConnectedState> ConnectedState { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DatabaseName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> InstanceRedoReplicationLagSeconds { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> InstanceReplicaId { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> InstanceSendReplicationLagSeconds { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastBackupLsn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastBackupOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastCommitLsn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastCommitOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastHardenedLsn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastHardenedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastReceivedLsn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastReceivedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastSentLsn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastSentOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> MostRecentLinkError { get { throw null; } }
        public Azure.Provisioning.Sql.SqlServerCertificateInfo PartnerAuthCertValidity { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> PartnerReplicaId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ReplicaState { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> SeedingProgress { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlReplicaSynchronizationHealth> SynchronizationHealth { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    [System.ObsoleteAttribute("This type is obsolete and will be removed in a future release. Please use SqlReplicationModeType instead.", false)]
    public enum DistributedAvailabilityGroupReplicationMode
    {
        Async = 0,
        Sync = 1,
    }
    public enum DtcName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="current")]
        Current = 0,
    }
    public partial class ElasticPool : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ElasticPool(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<int> AutoPauseDelay { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAvailabilityZoneType> AvailabilityZone { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.Sql.SqlSku CurrentSku { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> HighAvailabilityReplicaCount { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsZoneRedundant { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ElasticPoolLicenseType> LicenseType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> MaintenanceConfigurationId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<long> MaxSizeBytes { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<double> MinCapacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ElasticPoolPerDatabaseSettings PerDatabaseSettings { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAlwaysEncryptedEnclaveType> PreferredEnclaveType { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ElasticPoolState> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ElasticPool FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2015_05_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ElasticPoolLicenseType
    {
        LicenseIncluded = 0,
        BasePrice = 1,
    }
    public partial class ElasticPoolPerDatabaseSettings : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ElasticPoolPerDatabaseSettings() { }
        public Azure.Provisioning.BicepValue<int> AutoPauseDelay { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<double> MaxCapacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<double> MinCapacity { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ElasticPoolState
    {
        Creating = 0,
        Ready = 1,
        Disabled = 2,
    }
    public partial class EncryptionProtector : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public EncryptionProtector(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAutoRotationEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> KeyVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ServerKeyName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerKeyType> ServerKeyType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Subregion { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Thumbprint { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Uri> Uri { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.EncryptionProtector FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum EncryptionProtectorName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="current")]
        Current = 0,
    }
    public partial class EndpointCertificate : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal EndpointCertificate() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PublicBlob { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.EndpointTrustedRootCertificateInfo> TrustedRootCertificates { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.EndpointCertificate FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class EndpointTrustedRootCertificateInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public EndpointTrustedRootCertificateInfo() { }
        public Azure.Provisioning.BicepValue<string> PublicBlob { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Subject { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ExtendedDatabaseBlobAuditingPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ExtendedDatabaseBlobAuditingPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<string> AuditActionsAndGroups { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAzureMonitorTargetEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsManagedIdentityInUse { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsStorageSecondaryKeyInUse { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PredicateExpression { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> QueueDelayMs { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> RequiredFields { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.BlobAuditingPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> StorageAccountSubscriptionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ExtendedDatabaseBlobAuditingPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2015_01_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ExtendedServerBlobAuditingPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ExtendedServerBlobAuditingPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<string> AuditActionsAndGroups { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAzureMonitorTargetEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsDevopsAuditEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsManagedIdentityInUse { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsStorageSecondaryKeyInUse { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PredicateExpression { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> QueueDelayMs { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> RequiredFields { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.BlobAuditingPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> StorageAccountSubscriptionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ExtendedServerBlobAuditingPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ExternalGovernanceStatus
    {
        Enabled = 0,
        Disabled = 1,
    }
    public partial class FailoverGroup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public FailoverGroup(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<Azure.Core.ResourceIdentifier> FailoverDatabases { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.PartnerServerInfo> PartnerServers { get { throw null; } set { } }
        public Azure.Provisioning.Sql.FailoverGroupReadOnlyEndpoint ReadOnlyEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Sql.FailoverGroupReadWriteEndpoint ReadWriteEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.FailoverGroupReplicationRole> ReplicationRole { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ReplicationState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.FailoverGroupDatabasesSecondaryType> SecondaryType { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.FailoverGroup FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum FailoverGroupDatabasesSecondaryType
    {
        Geo = 0,
        Standby = 1,
    }
    public partial class FailoverGroupReadOnlyEndpoint : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public FailoverGroupReadOnlyEndpoint() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ReadOnlyEndpointFailoverPolicy> FailoverPolicy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> TargetServer { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class FailoverGroupReadWriteEndpoint : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public FailoverGroupReadWriteEndpoint() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ReadWriteEndpointFailoverPolicy> FailoverPolicy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> FailoverWithDataLossGracePeriodMinutes { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum FailoverGroupReplicationRole
    {
        Primary = 0,
        Secondary = 1,
    }
    public enum FreeLimitExhaustionBehavior
    {
        AutoPause = 0,
        BillOverUsage = 1,
    }
    public partial class GeoBackupPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public GeoBackupPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.GeoBackupPolicyState> GeoBackupPolicyState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.GeoBackupPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageType { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.GeoBackupPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum GeoBackupPolicyName
    {
        Default = 0,
    }
    public enum GeoBackupPolicyState
    {
        Disabled = 0,
        Enabled = 1,
    }
    public enum GeoSecondaryInstanceType
    {
        Geo = 0,
        Standby = 1,
    }
    public enum HybridSecondaryUsage
    {
        Active = 0,
        Passive = 1,
    }
    public enum HybridSecondaryUsageDetected
    {
        Active = 0,
        Passive = 1,
    }
    public enum ImmutabilityStatus
    {
        Disabled = 0,
        Enabled = 1,
        Locked = 2,
    }
    public enum ImplementationMethod
    {
        TSql = 0,
        AzurePowerShell = 1,
    }
    public partial class InstanceFailoverGroup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public InstanceFailoverGroup(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.ManagedInstancePairInfo> ManagedInstancePairs { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.PartnerRegionInfo> PartnerRegions { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ReadOnlyEndpointFailoverPolicy> ReadOnlyEndpointFailoverPolicy { get { throw null; } set { } }
        public Azure.Provisioning.Sql.InstanceFailoverGroupReadWriteEndpoint ReadWriteEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.InstanceFailoverGroupReplicationRole> ReplicationRole { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ReplicationState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.GeoSecondaryInstanceType> SecondaryType { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.InstanceFailoverGroup FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class InstanceFailoverGroupReadWriteEndpoint : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public InstanceFailoverGroupReadWriteEndpoint() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ReadWriteEndpointFailoverPolicy> FailoverPolicy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> FailoverWithDataLossGracePeriodMinutes { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum InstanceFailoverGroupReplicationRole
    {
        Primary = 0,
        Secondary = 1,
    }
    public partial class InstancePool : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public InstancePool(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> DnsZone { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.InstancePoolLicenseType> LicenseType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> MaintenanceConfigurationId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SubnetId { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> VCores { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.InstancePool FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum InstancePoolLicenseType
    {
        LicenseIncluded = 0,
        BasePrice = 1,
    }
    public partial class IPv6FirewallRule : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public IPv6FirewallRule(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> EndIPv6Address { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StartIPv6Address { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.IPv6FirewallRule FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class JobAgentIdentity : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public JobAgentIdentity() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobAgentIdentityType> IdentityType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.Resources.UserAssignedIdentityDetails> UserAssignedIdentities { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum JobAgentIdentityType
    {
        None = 0,
        SystemAssigned = 1,
        UserAssigned = 2,
        SystemAssignedUserAssigned = 3,
    }
    public enum JobAgentState
    {
        Creating = 0,
        Ready = 1,
        Updating = 2,
        Deleting = 3,
        Disabled = 4,
    }
    public enum JobExecutionLifecycle
    {
        Created = 0,
        InProgress = 1,
        WaitingForChildJobExecutions = 2,
        WaitingForRetry = 3,
        Succeeded = 4,
        SucceededWithSkipped = 5,
        Failed = 6,
        TimedOut = 7,
        Canceled = 8,
        Skipped = 9,
    }
    public enum JobExecutionProvisioningState
    {
        Created = 0,
        InProgress = 1,
        Succeeded = 2,
        Failed = 3,
        Canceled = 4,
    }
    public partial class JobExecutionTarget : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public JobExecutionTarget() { }
        public Azure.Provisioning.BicepValue<string> DatabaseName { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ServerName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobTargetType> TargetType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class JobStepAction : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public JobStepAction() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobStepActionType> ActionType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobStepActionSource> Source { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Value { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum JobStepActionSource
    {
        Inline = 0,
    }
    public enum JobStepActionType
    {
        TSql = 0,
    }
    public partial class JobStepExecutionOptions : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public JobStepExecutionOptions() { }
        public Azure.Provisioning.BicepValue<int> InitialRetryIntervalSeconds { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> MaximumRetryIntervalSeconds { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetryAttempts { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<float> RetryIntervalBackoffMultiplier { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> TimeoutSeconds { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class JobStepOutput : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public JobStepOutput() { }
        public Azure.Provisioning.BicepValue<string> Credential { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DatabaseName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobStepOutputType> OutputType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ResourceGroupName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SchemaName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ServerName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> SubscriptionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> TableName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum JobStepOutputType
    {
        SqlDatabase = 0,
    }
    public partial class JobTarget : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public JobTarget() { }
        public Azure.Provisioning.BicepValue<string> DatabaseName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ElasticPoolName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobTargetGroupMembershipType> MembershipType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RefreshCredential { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ServerName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ShardMapName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobTargetType> TargetType { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum JobTargetGroupMembershipType
    {
        Include = 0,
        Exclude = 1,
    }
    public enum JobTargetType
    {
        TargetGroup = 0,
        SqlDatabase = 1,
        SqlElasticPool = 2,
        SqlShardMap = 3,
        SqlServer = 4,
    }
    public partial class LedgerDigestUpload : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public LedgerDigestUpload(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> DigestStorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.LedgerDigestUploadsState> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.LedgerDigestUpload FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum LedgerDigestUploadsName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="current")]
        Current = 0,
    }
    public enum LedgerDigestUploadsState
    {
        Enabled = 0,
        Disabled = 1,
    }
    public enum LinkModeType
    {
        SingleDatabase = 0,
        MultiDatabase = 1,
    }
    public partial class LogicalDatabaseTransparentDataEncryption : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public LogicalDatabaseTransparentDataEncryption(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TransparentDataEncryptionScanState> ScanState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TransparentDataEncryptionState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.LogicalDatabaseTransparentDataEncryption FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class LongTermRetentionBackup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal LongTermRetentionBackup() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> BackupExpiresOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> BackupOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageAccessTier> BackupStorageAccessTier { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageRedundancy> BackupStorageRedundancy { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> DatabaseDeletedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DatabaseName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsBackupImmutable { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SetLegalHoldImmutability> LegalHoldImmutability { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageRedundancy> RequestedBackupStorageRedundancy { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ServerCreateOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ServerName { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TimeBasedImmutability> TimeBasedImmutability { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TimeBasedImmutabilityMode> TimeBasedImmutabilityMode { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.LongTermRetentionBackup FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class LongTermRetentionPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public LongTermRetentionPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageAccessTier> BackupStorageAccessTier { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> MakeBackupsImmutable { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> MonthlyRetention { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TimeBasedImmutability> TimeBasedImmutability { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TimeBasedImmutabilityMode> TimeBasedImmutabilityMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> WeeklyRetention { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> WeekOfYear { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> YearlyRetention { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.LongTermRetentionPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum LongTermRetentionPolicyName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
    }
    public partial class MaintenanceWindowOption : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal MaintenanceWindowOption() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<bool> AllowMultipleMaintenanceWindowsPerCycle { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> DefaultDurationInMinutes { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsEnabled { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.MaintenanceWindowTimeRange> MaintenanceWindowCycles { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> MinCycles { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> MinDurationInMinutes { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> TimeGranularityInMinutes { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.MaintenanceWindowOption FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class MaintenanceWindows : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public MaintenanceWindows(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.MaintenanceWindowTimeRange> TimeRanges { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.MaintenanceWindows FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class MaintenanceWindowTimeRange : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public MaintenanceWindowTimeRange() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlDayOfWeek> DayOfWeek { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.TimeSpan> Duration { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StartTime { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedBackupShortTermRetentionPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedBackupShortTermRetentionPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ImmutabilityStatus> ImmutabilityStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> ShouldLockImmutability { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedBackupShortTermRetentionPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedDatabase : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedDatabase(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<bool> AllowAutoCompleteRestore { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.CatalogCollationType> CatalogCollation { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Collation { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedDatabaseCreateMode> CreateMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> CrossSubscriptionRestorableDroppedDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> CrossSubscriptionSourceDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> CrossSubscriptionTargetManagedInstanceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> DefaultSecondaryLocation { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EarliestRestorePoint { get { throw null; } }
        public Azure.Provisioning.Sql.ManagedDatabaseExtendedAccessibilityInfo ExtendedAccessibilityInfo { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> FailoverGroupId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsLedgerOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> LastBackupName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> LongTermRetentionBackupResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> RecoverableDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> RestorableDroppedDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> RestorePointInTime { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SourceDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedDatabaseStatus> Status { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> StorageContainerIdentity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageContainerSasToken { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Uri> StorageContainerUri { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabase FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedDatabaseAdvancedThreatProtection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedDatabaseAdvancedThreatProtection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AdvancedThreatProtectionState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseAdvancedThreatProtection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedDatabaseColumn : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ManagedDatabaseColumn() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlColumnDataType> ColumnType { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsComputed { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsMemoryOptimized { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabaseTable Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TableTemporalType> TemporalType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseColumn FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedDatabaseCreateMode
    {
        Default = 0,
        RestoreExternalBackup = 1,
        PointInTimeRestore = 2,
        Recovery = 3,
        RestoreLongTermRetentionBackup = 4,
    }
    public partial class ManagedDatabaseExtendedAccessibilityInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedDatabaseExtendedAccessibilityInfo() { }
        public Azure.Provisioning.BicepValue<string> InaccessibilityReasonDescription { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> InaccessibilityReasonErrorCode { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedDatabaseInaccessibilityReason> InaccessibilityReasonKind { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> InaccessibilityReasonTdeKeyUri { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ManagedDatabaseInaccessibilityReason
    {
        Unknown = 0,
        TransparentDataEncryption = 1,
        DatabaseReplication = 2,
    }
    public partial class ManagedDatabaseRestoreDetail : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ManagedDatabaseRestoreDetail() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> BlockReason { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> CompletedPercent { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> CurrentBackupType { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> CurrentRestoredSizeInMB { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> CurrentRestorePlanSizeInMB { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> CurrentRestoringFileName { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.ManagedDatabaseRestoreDetailBackupSetProperties> DiffBackupSets { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.ManagedDatabaseRestoreDetailBackupSetProperties> FullBackupSets { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastRestoredFileName { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastRestoredFileOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastUploadedFileName { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastUploadedFileOn { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.ManagedDatabaseRestoreDetailBackupSetProperties> LogBackupSets { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> NumberOfFilesFound { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> NumberOfFilesQueued { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> NumberOfFilesRestored { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> NumberOfFilesRestoring { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> NumberOfFilesSkipped { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> NumberOfFilesUnrestorable { get { throw null; } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RestoreType { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Status { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.ManagedDatabaseRestoreDetailUnrestorableFileProperties> UnrestorableFileList { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseRestoreDetail FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedDatabaseRestoreDetailBackupSetProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedDatabaseRestoreDetailBackupSetProperties() { }
        public Azure.Provisioning.BicepValue<int> BackupSizeInMB { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> FirstStripeName { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> NumberOfStripes { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> RestoreFinishedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> RestoreStartedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Status { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedDatabaseRestoreDetailUnrestorableFileProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedDatabaseRestoreDetailUnrestorableFileProperties() { }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedDatabaseSchema : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ManagedDatabaseSchema() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseSchema FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedDatabaseSecurityAlertPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedDatabaseSecurityAlertPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepList<string> DisabledAlerts { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> EmailAddresses { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> SendToEmailAccountAdmins { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SecurityAlertPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseSecurityAlertPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedDatabaseSensitivityLabel : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedDatabaseSensitivityLabel(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ClientClassificationSource> ClientClassificationSource { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ColumnName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> InformationType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> InformationTypeId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsDisabled { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LabelId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> LabelName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ManagedBy { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabaseColumn Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SensitivityLabelRank> Rank { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SchemaName { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TableName { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseSensitivityLabel FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedDatabaseStatus
    {
        Online = 0,
        Offline = 1,
        Shutdown = 2,
        Creating = 3,
        Inaccessible = 4,
        Restoring = 5,
        Updating = 6,
        Stopping = 7,
        Stopped = 8,
        Starting = 9,
        [System.Runtime.Serialization.DataMemberAttribute(Name="DbMoving")]
        DBMoving = 10,
        [System.Runtime.Serialization.DataMemberAttribute(Name="DbCopying")]
        DBCopying = 11,
    }
    public partial class ManagedDatabaseTable : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ManagedDatabaseTable() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsMemoryOptimized { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabaseSchema Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TableTemporalType> TemporalType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseTable FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedDatabaseVulnerabilityAssessment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedDatabaseVulnerabilityAssessment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.VulnerabilityAssessmentRecurringScansProperties RecurringScans { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageContainerPath { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageContainerSasKey { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseVulnerabilityAssessment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedDatabaseVulnerabilityAssessmentRuleBaseline : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedDatabaseVulnerabilityAssessmentRuleBaseline(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.DatabaseVulnerabilityAssessmentRuleBaselineItem> BaselineResults { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseVulnerabilityAssessmentRuleBaseline FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedDatabaseVulnerabilityAssessmentScan : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ManagedDatabaseVulnerabilityAssessmentScan() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndsOn { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.VulnerabilityAssessmentScanError> Errors { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> NumberOfFailedSecurityChecks { get { throw null; } }
        public Azure.Provisioning.Sql.ManagedDatabaseVulnerabilityAssessment Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ScanId { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.VulnerabilityAssessmentScanState> State { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> StorageContainerPath { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.VulnerabilityAssessmentScanTriggerType> TriggerType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedDatabaseVulnerabilityAssessmentScan FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstance : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstance(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> AdministratorLogin { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> AdministratorLoginPassword { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstanceExternalAdministrator Administrators { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AuthMetadataLookupMode> AuthenticationMetadata { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Collation { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreateOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageRedundancy> CurrentBackupStorageRedundancy { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedInstanceDatabaseFormat> DatabaseFormat { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DnsZone { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ExternalGovernanceStatus> ExternalGovernanceStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> FullyQualifiedDomainName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.HybridSecondaryUsage> HybridSecondaryUsage { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.HybridSecondaryUsageDetected> HybridSecondaryUsageDetected { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Resources.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> InstancePoolId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsGeneralPurposeV2 { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsPublicDataEndpointEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsZoneRedundant { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Uri> KeyId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedInstanceLicenseType> LicenseType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> MaintenanceConfigurationId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ManagedDnsZonePartner { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedServerCreateMode> ManagedInstanceCreateMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> MemorySizeInGB { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> MinimalTlsVersion { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlManagedInstancePricingModel> PricingModel { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrimaryUserAssignedIdentityId { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.ManagedInstancePecProperty> PrivateEndpointConnections { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedInstancePropertiesProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedInstanceProxyOverride> ProxyOverride { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageRedundancy> RequestedBackupStorageRedundancy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAvailabilityZoneType> RequestedLogicalAvailabilityZone { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> RestorePointInTime { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServicePrincipal ServicePrincipal { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SourceManagedInstanceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> State { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> StorageIOps { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> StorageSizeInGB { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> StorageThroughputMBps { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SubnetId { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> TimezoneId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> VCores { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> VirtualClusterId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstance FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstanceAdministrator : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceAdministrator(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedInstanceAdministratorType> AdministratorType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Login { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedInstanceAdministratorPrincipalType> PrincipalType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> Sid { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceAdministrator FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedInstanceAdministratorPrincipalType
    {
        User = 0,
        Group = 1,
        Application = 2,
    }
    public enum ManagedInstanceAdministratorType
    {
        ActiveDirectory = 0,
    }
    public partial class ManagedInstanceAdvancedThreatProtection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceAdvancedThreatProtection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AdvancedThreatProtectionState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceAdvancedThreatProtection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstanceAzureADOnlyAuthentication : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceAzureADOnlyAuthentication(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAzureADOnlyAuthenticationEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceAzureADOnlyAuthentication FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedInstanceDatabaseFormat
    {
        AlwaysUpToDate = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="SQLServer2022")]
        SqlServer2022 = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="SQLServer2025")]
        SqlServer2025 = 2,
    }
    public partial class ManagedInstanceDtc : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceDtc(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<bool> DtcEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DtcHostNameDnsSuffix { get { throw null; } }
        public Azure.Provisioning.BicepList<string> ExternalDnsSuffixSearchList { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsFqdnEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobExecutionProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.Sql.ManagedInstanceDtcSecuritySettings SecuritySettings { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceDtc FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstanceDtcSecuritySettings : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstanceDtcSecuritySettings() { }
        public Azure.Provisioning.BicepValue<bool> IsXATransactionsEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> SnaLu6Point2TransactionsEnabled { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstanceDtcTransactionManagerCommunicationSettings TransactionManagerCommunicationSettings { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> XATransactionsDefaultTimeoutInSeconds { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> XATransactionsMaximumTimeoutInSeconds { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedInstanceDtcTransactionManagerCommunicationSettings : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstanceDtcTransactionManagerCommunicationSettings() { }
        public Azure.Provisioning.BicepValue<bool> AllowInboundEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> AllowOutboundEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Authentication { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedInstanceEncryptionProtector : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceEncryptionProtector(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAutoRotationEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ServerKeyName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerKeyType> ServerKeyType { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Thumbprint { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Uri> Uri { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceEncryptionProtector FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstanceExternalAdministrator : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstanceExternalAdministrator() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAdministratorType> AdministratorType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsAzureADOnlyAuthenticationEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Login { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerPrincipalType> PrincipalType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> Sid { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedInstanceKey : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceKey(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAutoRotationEnabled { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerKeyType> ServerKeyType { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Thumbprint { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Uri> Uri { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceKey FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedInstanceLicenseType
    {
        LicenseIncluded = 0,
        BasePrice = 1,
    }
    public partial class ManagedInstanceLongTermRetentionBackup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ManagedInstanceLongTermRetentionBackup() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> BackupExpiresOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> BackupOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageAccessTier> BackupStorageAccessTier { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageRedundancy> BackupStorageRedundancy { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> DatabaseDeletedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DatabaseName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsBackupImmutable { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SetLegalHoldImmutability> LegalHoldImmutability { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ManagedInstanceCreateOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ManagedInstanceName { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TimeBasedImmutability> TimeBasedImmutability { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TimeBasedImmutabilityMode> TimeBasedImmutabilityMode { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceLongTermRetentionBackup FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstanceLongTermRetentionPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceLongTermRetentionPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageAccessTier> BackupStorageAccessTier { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> MonthlyRetention { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TimeBasedImmutability> TimeBasedImmutability { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TimeBasedImmutabilityMode> TimeBasedImmutabilityMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> WeeklyRetention { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> WeekOfYear { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> YearlyRetention { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceLongTermRetentionPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedInstanceLongTermRetentionPolicyName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
    }
    public partial class ManagedInstanceOperation : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ManagedInstanceOperation() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> ErrorCode { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ErrorDescription { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> ErrorSeverity { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EstimatedCompleteOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsCancellable { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsUserError { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ManagedInstanceName { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Operation { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> OperationFriendlyName { get { throw null; } }
        public Azure.Provisioning.Sql.ManagedInstanceOperationParametersPair OperationParameters { get { throw null; } }
        public Azure.Provisioning.Sql.ManagedInstanceOperationSteps OperationSteps { get { throw null; } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> PercentComplete { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagementOperationState> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceOperation FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstanceOperationParametersPair : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstanceOperationParametersPair() { }
        public Azure.Provisioning.Sql.UpsertManagedServerOperationParameters CurrentParameters { get { throw null; } }
        public Azure.Provisioning.Sql.UpsertManagedServerOperationParameters RequestedParameters { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedInstanceOperationSteps : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstanceOperationSteps() { }
        public Azure.Provisioning.BicepValue<int> CurrentStep { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.UpsertManagedServerOperationStep> StepsList { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TotalSteps { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedInstancePairInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstancePairInfo() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PartnerManagedInstanceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrimaryManagedInstanceId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedInstancePecProperty : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstancePecProperty() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Sql.ManagedInstancePrivateEndpointConnectionProperties Properties { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedInstancePrivateEndpointConnection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstancePrivateEndpointConnection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Please use PrivateLinkServiceConnectionState instead.", false)]
        public Azure.Provisioning.Sql.ManagedInstancePrivateLinkServiceConnectionStateProperty ConnectionState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrivateEndpointId { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstancePrivateLinkServiceConnectionStateProperty PrivateLinkServiceConnectionState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstancePrivateEndpointConnection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstancePrivateEndpointConnectionProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstancePrivateEndpointConnectionProperties() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrivateEndpointId { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstancePrivateLinkServiceConnectionStateProperty PrivateLinkServiceConnectionState { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedInstancePrivateLink : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ManagedInstancePrivateLink() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstancePrivateLinkProperties Properties { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstancePrivateLink FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstancePrivateLinkProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstancePrivateLinkProperties() { }
        public Azure.Provisioning.BicepValue<string> GroupId { get { throw null; } }
        public Azure.Provisioning.BicepList<string> RequiredMembers { get { throw null; } }
        public Azure.Provisioning.BicepList<string> RequiredZoneNames { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class ManagedInstancePrivateLinkServiceConnectionStateProperty : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ManagedInstancePrivateLinkServiceConnectionStateProperty() { }
        public Azure.Provisioning.BicepValue<string> ActionsRequired { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Status { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ManagedInstancePropertiesProvisioningState
    {
        Creating = 0,
        Deleting = 1,
        Updating = 2,
        Unknown = 3,
        Succeeded = 4,
        Failed = 5,
        Accepted = 6,
        Created = 7,
        Deleted = 8,
        Unrecognized = 9,
        Running = 10,
        Canceled = 11,
        NotSpecified = 12,
        Registering = 13,
        TimedOut = 14,
        InProgress = 15,
    }
    public enum ManagedInstanceProxyOverride
    {
        Proxy = 0,
        Redirect = 1,
        Default = 2,
    }
    public partial class ManagedInstanceQuery : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal ManagedInstanceQuery() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> QueryText { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceQuery FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstanceServerConfigurationOption : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceServerConfigurationOption(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobExecutionProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> ServerConfigurationOptionValue { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceServerConfigurationOption FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedInstanceServerConfigurationOptionName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="allowPolybaseExport")]
        AllowPolybaseExport = 0,
    }
    public partial class ManagedInstanceServerTrustCertificate : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceServerTrustCertificate(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> CertificateName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PublicBlob { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Thumbprint { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceServerTrustCertificate FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedInstanceStartStopSchedule : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceStartStopSchedule(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> NextExecutionTime { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> NextRunAction { get { throw null; } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SqlScheduleItem> ScheduleList { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TimeZoneId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceStartStopSchedule FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedInstanceStartStopScheduleName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
    }
    public partial class ManagedInstanceVulnerabilityAssessment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedInstanceVulnerabilityAssessment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.VulnerabilityAssessmentRecurringScansProperties RecurringScans { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageContainerPath { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageContainerSasKey { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedInstanceVulnerabilityAssessment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedLedgerDigestUpload : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedLedgerDigestUpload(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> DigestStorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagedLedgerDigestUploadsState> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedLedgerDigestUpload FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedLedgerDigestUploadsName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="current")]
        Current = 0,
    }
    public enum ManagedLedgerDigestUploadsState
    {
        Enabled = 0,
        Disabled = 1,
    }
    public partial class ManagedRestorableDroppedDbBackupShortTermRetentionPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedRestorableDroppedDbBackupShortTermRetentionPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ImmutabilityStatus> ImmutabilityStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.RestorableDroppedManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> ShouldLockImmutability { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedRestorableDroppedDbBackupShortTermRetentionPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedServerCreateMode
    {
        Default = 0,
        PointInTimeRestore = 1,
    }
    public partial class ManagedServerDnsAlias : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedServerDnsAlias(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> AzureDnsRecord { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> CreateDnsRecord { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PublicAzureDnsRecord { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedServerDnsAlias FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class ManagedServerSecurityAlertPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedServerSecurityAlertPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepList<string> DisabledAlerts { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> EmailAddresses { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> SendToEmailAccountAdmins { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SecurityAlertsPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedServerSecurityAlertPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagedShortTermRetentionPolicyName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
    }
    public partial class ManagedTransparentDataEncryption : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ManagedTransparentDataEncryption(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TransparentDataEncryptionState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ManagedTransparentDataEncryption FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ManagementOperationState
    {
        Pending = 0,
        InProgress = 1,
        Succeeded = 2,
        Failed = 3,
        CancelInProgress = 4,
        Cancelled = 5,
    }
    public partial class OutboundFirewallRule : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public OutboundFirewallRule(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.OutboundFirewallRule FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class PartnerRegionInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public PartnerRegionInfo() { }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.InstanceFailoverGroupReplicationRole> ReplicationRole { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class PartnerServerInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public PartnerServerInfo() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.FailoverGroupReplicationRole> ReplicationRole { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ReadOnlyEndpointFailoverPolicy
    {
        Disabled = 0,
        Enabled = 1,
    }
    public enum ReadWriteEndpointFailoverPolicy
    {
        Manual = 0,
        Automatic = 1,
    }
    public partial class RecommendedAction : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal RecommendedAction() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepDictionary<string> ActionDetails { get { throw null; } }
        public Azure.Provisioning.Sql.RecommendedActionErrorInfo ErrorDetails { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.RecommendedActionImpactRecord> EstimatedImpact { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.TimeSpan> ExecuteActionDuration { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.RecommendedActionInitiatedBy> ExecuteActionInitiatedBy { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ExecuteActionInitiatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ExecuteActionStartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Sql.RecommendedActionImplementationInfo ImplementationDetails { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsArchivedAction { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsExecutableAction { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsRevertableAction { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastRefresh { get { throw null; } }
        public Azure.Provisioning.BicepList<string> LinkedObjects { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.RecommendedActionImpactRecord> ObservedImpact { get { throw null; } }
        public Azure.Provisioning.Sql.SqlDatabaseAdvisor Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RecommendationReason { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.TimeSpan> RevertActionDuration { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.RecommendedActionInitiatedBy> RevertActionInitiatedBy { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> RevertActionInitiatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> RevertActionStartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> Score { get { throw null; } }
        public Azure.Provisioning.Sql.RecommendedActionStateInfo State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.RecommendedActionMetricInfo> TimeSeries { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ValidSince { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.RecommendedAction FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum RecommendedActionCurrentState
    {
        Active = 0,
        Pending = 1,
        Executing = 2,
        Verifying = 3,
        PendingRevert = 4,
        RevertCancelled = 5,
        Reverting = 6,
        Reverted = 7,
        Ignored = 8,
        Expired = 9,
        Monitoring = 10,
        Resolved = 11,
        Success = 12,
        Error = 13,
    }
    public partial class RecommendedActionErrorInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RecommendedActionErrorInfo() { }
        public Azure.Provisioning.BicepValue<string> ErrorCode { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ActionRetryableState> IsRetryable { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RecommendedActionImpactRecord : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RecommendedActionImpactRecord() { }
        public Azure.Provisioning.BicepValue<double> AbsoluteValue { get { throw null; } }
        public Azure.Provisioning.BicepValue<double> ChangeValueAbsolute { get { throw null; } }
        public Azure.Provisioning.BicepValue<double> ChangeValueRelative { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DimensionName { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Unit { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RecommendedActionImplementationInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RecommendedActionImplementationInfo() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ImplementationMethod> Method { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Script { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum RecommendedActionInitiatedBy
    {
        User = 0,
        System = 1,
    }
    public partial class RecommendedActionMetricInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RecommendedActionMetricInfo() { }
        public Azure.Provisioning.BicepValue<string> MetricName { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TimeGrain { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Unit { get { throw null; } }
        public Azure.Provisioning.BicepValue<double> Value { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RecommendedActionStateInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public RecommendedActionStateInfo() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.RecommendedActionInitiatedBy> ActionInitiatedBy { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.RecommendedActionCurrentState> CurrentValue { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastModified { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class RecoverableDatabase : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal RecoverableDatabase() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> Edition { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ElasticPoolName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.Sql.SqlDatabaseKey> Keys { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastAvailableBackupOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ServiceLevelObjective { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.RecoverableDatabase FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class RecoverableManagedDatabase : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal RecoverableManagedDatabase() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastAvailableBackupDate { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.RecoverableManagedDatabase FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ReplicationLinkState
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="PENDING")]
        Pending = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="SEEDING")]
        Seeding = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="CATCH_UP")]
        CatchUp = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="SUSPENDED")]
        Suspended = 3,
    }
    public enum ReplicationLinkType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="GEO")]
        Geo = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="NAMED")]
        Named = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="STANDBY")]
        Standby = 2,
    }
    public partial class RestorableDroppedDatabase : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal RestorableDroppedDatabase() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageRedundancy> BackupStorageRedundancy { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DatabaseName { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> DeletedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EarliestRestoreOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.Sql.SqlDatabaseKey> Keys { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<long> MaxSizeBytes { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlSku Sku { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.RestorableDroppedDatabase FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class RestorableDroppedManagedDatabase : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal RestorableDroppedManagedDatabase() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DatabaseName { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> DeletedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EarliestRestoreOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.RestorableDroppedManagedDatabase FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum RestorePointType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="CONTINUOUS")]
        Continuous = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="DISCRETE")]
        Discrete = 1,
    }
    public enum SampleSchemaName
    {
        AdventureWorksLT = 0,
        WideWorldImportersStd = 1,
        WideWorldImportersFull = 2,
    }
    public enum SecondaryType
    {
        Geo = 0,
        Named = 1,
        Standby = 2,
    }
    public enum SecurityAlertPolicyState
    {
        New = 0,
        Enabled = 1,
        Disabled = 2,
    }
    public enum SecurityAlertsPolicyState
    {
        Enabled = 0,
        Disabled = 1,
    }
    public enum SeedingModeType
    {
        Automatic = 0,
        Manual = 1,
    }
    public enum SensitivityLabelRank
    {
        None = 0,
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4,
    }
    public partial class ServerAdvancedThreatProtection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public ServerAdvancedThreatProtection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AdvancedThreatProtectionState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.ServerAdvancedThreatProtection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum ServerConnectionType
    {
        Default = 0,
        Redirect = 1,
        Proxy = 2,
    }
    public partial class ServerExternalAdministrator : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServerExternalAdministrator() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAdministratorType> AdministratorType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsAzureADOnlyAuthenticationEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Login { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerPrincipalType> PrincipalType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> Sid { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ServerNetworkAccessFlag
    {
        Enabled = 0,
        Disabled = 1,
        SecuredByPerimeter = 2,
    }
    public partial class ServerPrivateEndpointConnectionProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServerPrivateEndpointConnectionProperties() { }
        public Azure.Provisioning.Sql.SqlPrivateLinkServiceConnectionStateProperty ConnectionState { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> GroupIds { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrivateEndpointId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlPrivateEndpointProvisioningState> ProvisioningState { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ServerTrustGroupPropertiesTrustScopesItem
    {
        GlobalTransactions = 0,
        ServiceBroker = 1,
    }
    public partial class ServerTrustGroupServerInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public ServerTrustGroupServerInfo() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ServerId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum ServerWorkspaceFeature
    {
        Connected = 0,
        Disconnected = 1,
    }
    public enum SetLegalHoldImmutability
    {
        Enabled = 0,
        Disabled = 1,
    }
    public enum ShortTermRetentionPolicyName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
    }
    public enum SqlAdministratorName
    {
        ActiveDirectory = 0,
    }
    public enum SqlAdministratorType
    {
        ActiveDirectory = 0,
    }
    public enum SqlAdvisorStatus
    {
        GA = 0,
        PublicPreview = 1,
        LimitedPublicPreview = 2,
        PrivatePreview = 3,
    }
    public partial class SqlAgentConfiguration : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlAgentConfiguration(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAgentConfigurationPropertiesState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlAgentConfiguration FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2018_06_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlAgentConfigurationPropertiesState
    {
        Enabled = 0,
        Disabled = 1,
    }
    public enum SqlAlwaysEncryptedEnclaveType
    {
        Default = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="VBS")]
        Vbs = 1,
    }
    public enum SqlAvailabilityZoneType
    {
        NoPreference = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="1")]
        One = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="2")]
        Two = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="3")]
        Three = 3,
    }
    public enum SqlBackupStorageAccessTier
    {
        Hot = 0,
        Archive = 1,
    }
    public enum SqlBackupStorageRedundancy
    {
        Geo = 0,
        Local = 1,
        Zone = 2,
        GeoZone = 3,
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlBuiltInRole : System.IEquatable<Azure.Provisioning.Sql.SqlBuiltInRole>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlBuiltInRole(string value) { throw null; }
        public static Azure.Provisioning.Sql.SqlBuiltInRole AzureConnectedSqlServerOnboarding { get { throw null; } }
        public static Azure.Provisioning.Sql.SqlBuiltInRole SqlDBContributor { get { throw null; } }
        public static Azure.Provisioning.Sql.SqlBuiltInRole SqlManagedInstanceContributor { get { throw null; } }
        public static Azure.Provisioning.Sql.SqlBuiltInRole SqlSecurityManager { get { throw null; } }
        public static Azure.Provisioning.Sql.SqlBuiltInRole SqlServerContributor { get { throw null; } }
        public bool Equals(Azure.Provisioning.Sql.SqlBuiltInRole other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public static string GetBuiltInRoleName(Azure.Provisioning.Sql.SqlBuiltInRole value) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.Provisioning.Sql.SqlBuiltInRole left, Azure.Provisioning.Sql.SqlBuiltInRole right) { throw null; }
        public static implicit operator Azure.Provisioning.Sql.SqlBuiltInRole (string value) { throw null; }
        public static bool operator !=(Azure.Provisioning.Sql.SqlBuiltInRole left, Azure.Provisioning.Sql.SqlBuiltInRole right) { throw null; }
        public override string ToString() { throw null; }
    }
    public enum SqlColumnDataType
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="image")]
        Image = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="text")]
        Text = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="uniqueidentifier")]
        Uniqueidentifier = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="date")]
        Date = 3,
        [System.Runtime.Serialization.DataMemberAttribute(Name="time")]
        Time = 4,
        [System.Runtime.Serialization.DataMemberAttribute(Name="datetime2")]
        Datetime2 = 5,
        [System.Runtime.Serialization.DataMemberAttribute(Name="datetimeoffset")]
        Datetimeoffset = 6,
        [System.Runtime.Serialization.DataMemberAttribute(Name="tinyint")]
        Tinyint = 7,
        [System.Runtime.Serialization.DataMemberAttribute(Name="smallint")]
        Smallint = 8,
        [System.Runtime.Serialization.DataMemberAttribute(Name="int")]
        Int = 9,
        [System.Runtime.Serialization.DataMemberAttribute(Name="smalldatetime")]
        Smalldatetime = 10,
        [System.Runtime.Serialization.DataMemberAttribute(Name="real")]
        Real = 11,
        [System.Runtime.Serialization.DataMemberAttribute(Name="money")]
        Money = 12,
        [System.Runtime.Serialization.DataMemberAttribute(Name="datetime")]
        Datetime = 13,
        [System.Runtime.Serialization.DataMemberAttribute(Name="float")]
        Float = 14,
        [System.Runtime.Serialization.DataMemberAttribute(Name="sql_variant")]
        SqlVariant = 15,
        [System.Runtime.Serialization.DataMemberAttribute(Name="ntext")]
        Ntext = 16,
        [System.Runtime.Serialization.DataMemberAttribute(Name="bit")]
        Bit = 17,
        [System.Runtime.Serialization.DataMemberAttribute(Name="decimal")]
        Decimal = 18,
        [System.Runtime.Serialization.DataMemberAttribute(Name="numeric")]
        Numeric = 19,
        [System.Runtime.Serialization.DataMemberAttribute(Name="smallmoney")]
        Smallmoney = 20,
        [System.Runtime.Serialization.DataMemberAttribute(Name="bigint")]
        Bigint = 21,
        [System.Runtime.Serialization.DataMemberAttribute(Name="hierarchyid")]
        HierarchyId = 22,
        [System.Runtime.Serialization.DataMemberAttribute(Name="geometry")]
        Geometry = 23,
        [System.Runtime.Serialization.DataMemberAttribute(Name="geography")]
        Geography = 24,
        [System.Runtime.Serialization.DataMemberAttribute(Name="varbinary")]
        Varbinary = 25,
        [System.Runtime.Serialization.DataMemberAttribute(Name="varchar")]
        Varchar = 26,
        [System.Runtime.Serialization.DataMemberAttribute(Name="binary")]
        Binary = 27,
        [System.Runtime.Serialization.DataMemberAttribute(Name="char")]
        Char = 28,
        [System.Runtime.Serialization.DataMemberAttribute(Name="timestamp")]
        Timestamp = 29,
        [System.Runtime.Serialization.DataMemberAttribute(Name="nvarchar")]
        Nvarchar = 30,
        [System.Runtime.Serialization.DataMemberAttribute(Name="nchar")]
        Nchar = 31,
        [System.Runtime.Serialization.DataMemberAttribute(Name="xml")]
        Xml = 32,
        [System.Runtime.Serialization.DataMemberAttribute(Name="sysname")]
        Sysname = 33,
    }
    public partial class SqlDatabase : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDatabase(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<int> AutoPauseDelay { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAvailabilityZoneType> AvailabilityZone { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.CatalogCollationType> CatalogCollation { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Collation { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlDatabaseCreateMode> CreateMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageRedundancy> CurrentBackupStorageRedundancy { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> CurrentServiceObjectiveName { get { throw null; } }
        public Azure.Provisioning.Sql.SqlSku CurrentSku { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> DatabaseId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> DefaultSecondaryLocation { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EarliestRestoreOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> ElasticPoolId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> EncryptionProtector { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> EncryptionProtectorAutoRotation { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> FailoverGroupId { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> FederatedClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.FreeLimitExhaustionBehavior> FreeLimitExhaustionBehavior { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> HighAvailabilityReplicaCount { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Sql.DatabaseIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsInfraEncryptionEnabled { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsLedgerOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsZoneRedundant { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.Sql.SqlDatabaseKey> Keys { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.DatabaseLicenseType> LicenseType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> LongTermRetentionBackupResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> MaintenanceConfigurationId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ManagedBy { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> ManualCutover { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<long> MaxLogSizeBytes { get { throw null; } }
        public Azure.Provisioning.BicepValue<long> MaxSizeBytes { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<double> MinCapacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> PausedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> PerformCutover { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAlwaysEncryptedEnclaveType> PreferredEnclaveType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.DatabaseReadScale> ReadScale { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> RecoverableDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> RecoveryServicesRecoveryPointId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlBackupStorageRedundancy> RequestedBackupStorageRedundancy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RequestedServiceObjectiveName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> RestorableDroppedDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> RestorePointInTime { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ResumedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SampleSchemaName> SampleName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SecondaryType> SecondaryType { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> SourceDatabaseDeletedOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SourceDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SourceResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlDatabaseStatus> Status { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> UseFreeLimit { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabase FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2015_01_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseAdvisor : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlDatabaseAdvisor() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAdvisorStatus> AdvisorStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutoExecuteStatus> AutoExecuteStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutoExecuteStatusInheritedFrom> AutoExecuteStatusInheritedFrom { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastCheckedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RecommendationsStatus { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.RecommendedAction> RecommendedActions { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseAdvisor FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseAutomaticTuning : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlDatabaseAutomaticTuning() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningMode> ActualState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningMode> DesiredState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.Sql.AutomaticTuningOptions> Options { get { throw null; } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseAutomaticTuning FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseBlobAuditingPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDatabaseBlobAuditingPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<string> AuditActionsAndGroups { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAzureMonitorTargetEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsManagedIdentityInUse { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsStorageSecondaryKeyInUse { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> QueueDelayMs { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> RequiredFields { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.BlobAuditingPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> StorageAccountSubscriptionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseBlobAuditingPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseColumn : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlDatabaseColumn() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlColumnDataType> ColumnType { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsComputed { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsMemoryOptimized { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabaseTable Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TableTemporalType> TemporalType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseColumn FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlDatabaseCreateMode
    {
        Default = 0,
        Copy = 1,
        Secondary = 2,
        PointInTimeRestore = 3,
        Restore = 4,
        Recovery = 5,
        RestoreExternalBackup = 6,
        RestoreExternalBackupSecondary = 7,
        RestoreLongTermRetentionBackup = 8,
        OnlineSecondary = 9,
    }
    public partial class SqlDatabaseKey : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlDatabaseKey() { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlDatabaseKeyType> KeyType { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> KeyVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Subregion { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Thumbprint { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SqlDatabaseKeyType
    {
        AzureKeyVault = 0,
    }
    public partial class SqlDatabaseSchema : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlDatabaseSchema() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseSchema FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseSecurityAlertPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDatabaseSecurityAlertPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepList<string> DisabledAlerts { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> EmailAddresses { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> SendToEmailAccountAdmins { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SecurityAlertsPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseSecurityAlertPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseSensitivityLabel : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDatabaseSensitivityLabel(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ClientClassificationSource> ClientClassificationSource { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ColumnName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> InformationType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> InformationTypeId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsDisabled { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LabelId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> LabelName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ManagedBy { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabaseColumn Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SensitivityLabelRank> Rank { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> SchemaName { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TableName { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseSensitivityLabel FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseSqlVulnerabilityAssessment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDatabaseSqlVulnerabilityAssessment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseSqlVulnerabilityAssessment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseSqlVulnerabilityAssessmentBaseline : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDatabaseSqlVulnerabilityAssessmentBaseline(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsLatestScan { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabaseSqlVulnerabilityAssessment Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>>> Results { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseSqlVulnerabilityAssessmentBaseline FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseSqlVulnerabilityAssessmentBaselineRule : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDatabaseSqlVulnerabilityAssessmentBaselineRule(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsLatestScan { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabaseSqlVulnerabilityAssessmentBaseline Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>> Results { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseSqlVulnerabilityAssessmentBaselineRule FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseSqlVulnerabilityAssessmentScan : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlDatabaseSqlVulnerabilityAssessmentScan() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> Database { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndsOn { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentScanError> Errors { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> HighSeverityFailedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsBaselineApplied { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastScanOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> LowSeverityFailedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> MediumSeverityFailedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabaseSqlVulnerabilityAssessment Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ScanId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Server { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> SqlVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.VulnerabilityAssessmentScanState> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> TotalFailedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> TotalPassedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> TotalRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.VulnerabilityAssessmentScanTriggerType> TriggerType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseSqlVulnerabilityAssessmentScan FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseSqlVulnerabilityAssessmentScanResult : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlDatabaseSqlVulnerabilityAssessmentScanResult() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.Sql.SqlVulnerabilityAssessmentBaselineAdjustedResult BaselineAdjustedResult { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ErrorMessage { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsTrimmed { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabaseSqlVulnerabilityAssessmentScan Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>> QueryResults { get { throw null; } }
        public Azure.Provisioning.Sql.SqlVulnerabilityAssessmentRemediation Remediation { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> RuleId { get { throw null; } }
        public Azure.Provisioning.Sql.SqlVulnerabilityAssessmentRuleMetadata RuleMetadata { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentRuleStatus> Status { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseSqlVulnerabilityAssessmentScanResult FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlDatabaseStatus
    {
        Online = 0,
        Restoring = 1,
        RecoveryPending = 2,
        Recovering = 3,
        Suspect = 4,
        Offline = 5,
        Standby = 6,
        Shutdown = 7,
        EmergencyMode = 8,
        AutoClosed = 9,
        Copying = 10,
        Creating = 11,
        Inaccessible = 12,
        OfflineSecondary = 13,
        Pausing = 14,
        Paused = 15,
        Resuming = 16,
        Scaling = 17,
        OfflineChangingDwPerformanceTiers = 18,
        OnlineChangingDwPerformanceTiers = 19,
        Disabled = 20,
        Stopping = 21,
        Stopped = 22,
        Starting = 23,
    }
    public partial class SqlDatabaseTable : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlDatabaseTable() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsMemoryOptimized { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabaseSchema Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.TableTemporalType> TemporalType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseTable FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseVulnerabilityAssessment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDatabaseVulnerabilityAssessment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.VulnerabilityAssessmentRecurringScansProperties RecurringScans { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageContainerPath { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageContainerSasKey { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseVulnerabilityAssessment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseVulnerabilityAssessmentRuleBaseline : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDatabaseVulnerabilityAssessmentRuleBaseline(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.DatabaseVulnerabilityAssessmentRuleBaselineItem> BaselineResults { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseVulnerabilityAssessmentRuleBaseline FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlDatabaseVulnerabilityAssessmentScan : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlDatabaseVulnerabilityAssessmentScan() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndsOn { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.VulnerabilityAssessmentScanError> Errors { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> NumberOfFailedSecurityChecks { get { throw null; } }
        public Azure.Provisioning.Sql.SqlDatabaseVulnerabilityAssessment Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ScanId { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.VulnerabilityAssessmentScanState> State { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> StorageContainerPath { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.VulnerabilityAssessmentScanTriggerType> TriggerType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDatabaseVulnerabilityAssessmentScan FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlDayOfWeek
    {
        Sunday = 0,
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
    }
    public partial class SqlDistributedAvailabilityGroup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlDistributedAvailabilityGroup(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.DistributedAvailabilityGroupDatabase> Databases { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> DistributedAvailabilityGroupId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DistributedAvailabilityGroupName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerFailoverModeType> FailoverMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> InstanceAvailabilityGroupName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerSideLinkRole> InstanceLinkRole { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.LinkModeType> LinkMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> MostRecentErrorCode { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> MostRecentErrorMessage { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> MostRecentErrorOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ManagedInstance Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PartnerAvailabilityGroupName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PartnerEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerSideLinkRole> PartnerLinkRole { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlReplicationModeType> ReplicationMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SeedingModeType> SeedingMode { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlDistributedAvailabilityGroup FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlFirewallRule : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlFirewallRule(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> EndIPAddress { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StartIPAddress { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlFirewallRule FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlInstancePoolOperation : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlInstancePoolOperation() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> ErrorCode { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ErrorDescription { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> ErrorSeverity { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlInstancePoolOperationErrorType> ErrorType { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EstimatedCompleteOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> InstancePoolName { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsCancellable { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Operation { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> OperationFriendlyName { get { throw null; } }
        public Azure.Provisioning.Sql.InstancePool Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> PercentComplete { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ManagementOperationState> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlInstancePoolOperation FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlInstancePoolOperationErrorType
    {
        None = 0,
        User = 1,
    }
    public enum SqlManagedInstancePricingModel
    {
        Regular = 0,
        Freemium = 1,
    }
    public enum SqlMinimalTlsVersion
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="None")]
        TlsNone = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="1.0")]
        Tls1_0 = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="1.1")]
        Tls1_1 = 2,
        [System.Runtime.Serialization.DataMemberAttribute(Name="1.2")]
        Tls1_2 = 3,
        [System.Runtime.Serialization.DataMemberAttribute(Name="1.3")]
        Tls1_3 = 4,
    }
    public partial class SqlNetworkSecurityPerimeterConfigAccessRule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlNetworkSecurityPerimeterConfigAccessRule() { }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.Sql.SqlNetworkSecurityPerimeterConfigAccessRuleProperties Properties { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlNetworkSecurityPerimeterConfigAccessRuleProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlNetworkSecurityPerimeterConfigAccessRuleProperties() { }
        public Azure.Provisioning.BicepList<string> AddressPrefixes { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Direction { get { throw null; } }
        public Azure.Provisioning.BicepList<string> FullyQualifiedDomainNames { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SqlNetworkSecurityPerimeterConfigRule> NetworkSecurityPerimeters { get { throw null; } }
        public Azure.Provisioning.BicepList<string> ServiceTags { get { throw null; } }
        public Azure.Provisioning.BicepList<string> Subscriptions { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlNetworkSecurityPerimeterConfigAssociation : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlNetworkSecurityPerimeterConfigAssociation() { }
        public Azure.Provisioning.BicepValue<string> AccessMode { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlNetworkSecurityPerimeterConfigPerimeter : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlNetworkSecurityPerimeterConfigPerimeter() { }
        public Azure.Provisioning.BicepValue<string> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> PerimeterGuid { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlNetworkSecurityPerimeterConfigProfile : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlNetworkSecurityPerimeterConfigProfile() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SqlNetworkSecurityPerimeterConfigAccessRule> AccessRules { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> AccessRulesVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlNetworkSecurityPerimeterConfigRule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlNetworkSecurityPerimeterConfigRule() { }
        public Azure.Provisioning.BicepValue<string> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> PerimeterGuid { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlNetworkSecurityPerimeterConfiguration : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlNetworkSecurityPerimeterConfiguration() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlNetworkSecurityPerimeterConfigPerimeter NetworkSecurityPerimeter { get { throw null; } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlNetworkSecurityPerimeterConfigProfile Profile { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SqlNetworkSecurityPerimeterProvisioningIssue> ProvisioningIssues { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.Sql.SqlNetworkSecurityPerimeterConfigAssociation ResourceAssociation { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlNetworkSecurityPerimeterConfiguration FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlNetworkSecurityPerimeterProvisioningIssue : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlNetworkSecurityPerimeterProvisioningIssue() { }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.Sql.SqlNetworkSecurityPerimeterProvisioningIssueProperties Properties { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlNetworkSecurityPerimeterProvisioningIssueProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlNetworkSecurityPerimeterProvisioningIssueProperties() { }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> IssueType { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Severity { get { throw null; } }
        public Azure.Provisioning.BicepList<string> SuggestedAccessRules { get { throw null; } }
        public Azure.Provisioning.BicepList<string> SuggestedResourceIds { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlPrivateEndpointConnection : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlPrivateEndpointConnection(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.Sql.SqlPrivateLinkServiceConnectionStateProperty ConnectionState { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> GroupIds { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrivateEndpointId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlPrivateEndpointProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlPrivateEndpointConnection FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlPrivateEndpointProvisioningState
    {
        Approving = 0,
        Ready = 1,
        Dropping = 2,
        Failed = 3,
        Rejecting = 4,
        Created = 5,
        InProgress = 6,
        Succeeded = 7,
        Canceled = 8,
    }
    public partial class SqlPrivateLinkResource : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlPrivateLinkResource() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlPrivateLinkResourceProperties Properties { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlPrivateLinkResource FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlPrivateLinkResourceProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlPrivateLinkResourceProperties() { }
        public Azure.Provisioning.BicepValue<string> GroupId { get { throw null; } }
        public Azure.Provisioning.BicepList<string> RequiredMembers { get { throw null; } }
        public Azure.Provisioning.BicepList<string> RequiredZoneNames { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SqlPrivateLinkServiceConnectionActionsRequired
    {
        None = 0,
    }
    public partial class SqlPrivateLinkServiceConnectionStateProperty : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlPrivateLinkServiceConnectionStateProperty() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlPrivateLinkServiceConnectionActionsRequired> ActionsRequired { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlPrivateLinkServiceConnectionStatus> Status { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SqlPrivateLinkServiceConnectionStatus
    {
        Approved = 0,
        Pending = 1,
        Rejected = 2,
        Disconnected = 3,
    }
    public enum SqlReplicaConnectedState
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="DISCONNECTED")]
        Disconnected = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="CONNECTED")]
        Connected = 1,
    }
    public enum SqlReplicaSynchronizationHealth
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="NOT_HEALTHY")]
        NotHealthy = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="PARTIALLY_HEALTHY")]
        PartiallyHealthy = 1,
        [System.Runtime.Serialization.DataMemberAttribute(Name="HEALTHY")]
        Healthy = 2,
    }
    public enum SqlReplicationModeType
    {
        Async = 0,
        Sync = 1,
    }
    public partial class SqlScheduleItem : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlScheduleItem() { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlDayOfWeek> StartDay { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StartTime { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlDayOfWeek> StopDay { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StopTime { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SqlSecurityAlertPolicyName
    {
        Default = 0,
    }
    public partial class SqlServer : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServer(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> AdministratorLogin { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> AdministratorLoginPassword { get { throw null; } set { } }
        public Azure.Provisioning.Sql.ServerExternalAdministrator Administrators { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerCreateMode> CreateMode { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ExternalGovernanceStatus> ExternalGovernanceStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> FederatedClientId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> FullyQualifiedDomainName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Resources.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ServerNetworkAccessFlag> IsIPv6Enabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Uri> KeyId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlMinimalTlsVersion> MinTlsVersion { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> PrimaryUserAssignedIdentityId { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SqlServerPrivateEndpointConnection> PrivateEndpointConnections { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ServerNetworkAccessFlag> PublicNetworkAccess { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ServerNetworkAccessFlag> RestrictOutboundNetworkAccess { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Version { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ServerWorkspaceFeature> WorkspaceFeature { get { throw null; } }
        public Azure.Provisioning.Authorization.RoleAssignment CreateRoleAssignment(Azure.Provisioning.Sql.SqlBuiltInRole role, Azure.Provisioning.BicepValue<Azure.Provisioning.Authorization.RoleManagementPrincipalType> principalType, Azure.Provisioning.BicepValue<System.Guid> principalId, string bicepIdentifierSuffix = null) { throw null; }
        public Azure.Provisioning.Authorization.RoleAssignment CreateRoleAssignment(Azure.Provisioning.Sql.SqlBuiltInRole role, Azure.Provisioning.Roles.UserAssignedIdentity identity) { throw null; }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServer FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerAdvisor : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlServerAdvisor() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAdvisorStatus> AdvisorStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutoExecuteStatus> AutoExecuteStatus { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutoExecuteStatusInheritedFrom> AutoExecuteStatusInheritedFrom { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastCheckedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> RecommendationsStatus { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.RecommendedAction> RecommendedActions { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerAdvisor FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerAutomaticTuning : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlServerAutomaticTuning() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningServerMode> ActualState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.AutomaticTuningServerMode> DesiredState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.Sql.AutomaticTuningServerOptions> Options { get { throw null; } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerAutomaticTuning FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerAzureADAdministrator : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerAzureADAdministrator(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlAdministratorType> AdministratorType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAzureADOnlyAuthenticationEnabled { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Login { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> Sid { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerAzureADAdministrator FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerAzureADOnlyAuthentication : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerAzureADOnlyAuthentication(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAzureADOnlyAuthenticationEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerAzureADOnlyAuthentication FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerBlobAuditingPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerBlobAuditingPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<string> AuditActionsAndGroups { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAzureMonitorTargetEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsDevopsAuditEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsManagedIdentityInUse { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsStorageSecondaryKeyInUse { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> QueueDelayMs { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> RequiredFields { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.BlobAuditingPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> StorageAccountSubscriptionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerBlobAuditingPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerCertificateInfo : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlServerCertificateInfo() { }
        public Azure.Provisioning.BicepValue<string> CertificateName { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ExpiryOn { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlServerCommunicationLink : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerCommunicationLink(string bicepIdentifier, string? resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer? Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PartnerServer { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerCommunicationLink FromExisting(string bicepIdentifier, string? resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
        }
    }
    public partial class SqlServerConnectionPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerConnectionPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ServerConnectionType> ConnectionType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerConnectionPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlServerCreateMode
    {
        Normal = 0,
        Restore = 1,
    }
    public partial class SqlServerDatabaseReplicationLink : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerDatabaseReplicationLink(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsTerminationAllowed { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LinkId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ReplicationLinkType> LinkType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PartnerDatabase { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> PartnerDatabaseId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> PartnerLocation { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerDatabaseReplicationRole> PartnerRole { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> PartnerServer { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> PercentComplete { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ReplicationMode { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.ReplicationLinkState> ReplicationState { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerDatabaseReplicationRole> Role { get { throw null; } }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Please use StartsOn instead.", false)]
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerDatabaseReplicationLink FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlServerDatabaseReplicationRole
    {
        Primary = 0,
        Secondary = 1,
        NonReadableSecondary = 2,
        Source = 3,
        Copy = 4,
    }
    public partial class SqlServerDatabaseRestorePoint : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerDatabaseRestorePoint(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EarliestRestoreOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> RestorePointCreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> RestorePointLabel { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.RestorePointType> RestorePointType { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerDatabaseRestorePoint FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2015_01_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerDevOpsAuditingSetting : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerDevOpsAuditingSetting(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAzureMonitorTargetEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsManagedIdentityInUse { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.BlobAuditingPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> StorageAccountSubscriptionId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerDevOpsAuditingSetting FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerDnsAlias : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerDnsAlias(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> AzureDnsRecord { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerDnsAlias FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlServerFailoverModeType
    {
        None = 0,
        Manual = 1,
    }
    public partial class SqlServerJob : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerJob(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJobAgent Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJobSchedule Schedule { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> Version { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJob FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerJobAgent : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerJobAgent(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> DatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Sql.JobAgentIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobAgentState> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJobAgent FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerJobCredential : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerJobCredential(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJobAgent Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Password { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Username { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJobCredential FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerJobExecution : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerJobExecution(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreateOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> CurrentAttempts { get { throw null; } set { } }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Please use CurrentAttemptStartsOn instead.", false)]
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CurrentAttemptStartOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CurrentAttemptStartsOn { get { throw null; } }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Please use EndsOn instead.", false)]
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> JobExecutionId { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> JobVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastMessage { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobExecutionLifecycle> Lifecycle { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJob Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobExecutionProvisioningState> ProvisioningState { get { throw null; } }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Please use StartsOn instead.", false)]
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> StepId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> StepName { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.Sql.JobExecutionTarget Target { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJobExecution FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerJobExecutionStep : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerJobExecutionStep(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreateOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> CurrentAttempts { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CurrentAttemptStartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> JobExecutionId { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> JobVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastMessage { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobExecutionLifecycle> Lifecycle { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJobExecution Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobExecutionProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> StepId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> StepName { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.Sql.JobExecutionTarget Target { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJobExecutionStep FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerJobExecutionStepTarget : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerJobExecutionStepTarget(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreateOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> CurrentAttempts { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CurrentAttemptStartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> JobExecutionId { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> JobVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> LastMessage { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobExecutionLifecycle> Lifecycle { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJobExecutionStep Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.JobExecutionProvisioningState> ProvisioningState { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> StepId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> StepName { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.Sql.JobExecutionTarget Target { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJobExecutionStepTarget FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerJobSchedule : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlServerJobSchedule() { }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Please use EndsOn instead.", false)]
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndsOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.TimeSpan> Interval { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerJobScheduleType> ScheduleType { get { throw null; } set { } }
        [System.ObsoleteAttribute("This property is obsolete and will be removed in a future release. Please use StartsOn instead.", false)]
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartOn { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SqlServerJobScheduleType
    {
        Once = 0,
        Recurring = 1,
    }
    public partial class SqlServerJobStep : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerJobStep(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.Sql.JobStepAction Action { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Credential { get { throw null; } set { } }
        public Azure.Provisioning.Sql.JobStepExecutionOptions ExecutionOptions { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.JobStepOutput Output { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJob Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> StepId { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TargetGroup { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJobStep FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerJobTargetGroup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerJobTargetGroup(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.JobTarget> Members { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJobAgent Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJobTargetGroup FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerJobVersion : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlServerJobVersion() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJob Parent { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJobVersion FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerJobVersionStep : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerJobVersionStep(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.Sql.JobStepAction Action { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Credential { get { throw null; } set { } }
        public Azure.Provisioning.Sql.JobStepExecutionOptions ExecutionOptions { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.JobStepOutput Output { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerJobVersion Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> StepId { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TargetGroup { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerJobVersionStep FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerKey : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerKey(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAutoRotationEnabled { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> KeyVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Kind { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerKeyType> ServerKeyType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Subregion { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Thumbprint { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Uri> Uri { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerKey FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlServerKeyType
    {
        ServiceManaged = 0,
        AzureKeyVault = 1,
    }
    public enum SqlServerPrincipalType
    {
        User = 0,
        Group = 1,
        Application = 2,
    }
    public partial class SqlServerPrivateEndpointConnection : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlServerPrivateEndpointConnection() { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Sql.ServerPrivateEndpointConnectionProperties Properties { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlServerSecurityAlertPolicy : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerSecurityAlertPolicy(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> CreatedOn { get { throw null; } }
        public Azure.Provisioning.BicepList<string> DisabledAlerts { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<string> EmailAddresses { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> RetentionDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> SendToEmailAccountAdmins { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SecurityAlertsPolicyState> State { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerSecurityAlertPolicy FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlServerSideLinkRole
    {
        Primary = 0,
        Secondary = 1,
    }
    public partial class SqlServerSqlVulnerabilityAssessment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerSqlVulnerabilityAssessment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentState> State { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerSqlVulnerabilityAssessment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerSqlVulnerabilityAssessmentBaseline : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerSqlVulnerabilityAssessmentBaseline(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsLatestScan { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerSqlVulnerabilityAssessment Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepDictionary<Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>>> Results { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerSqlVulnerabilityAssessmentBaseline FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerSqlVulnerabilityAssessmentBaselineRule : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerSqlVulnerabilityAssessmentBaselineRule(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsLatestScan { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerSqlVulnerabilityAssessmentBaseline Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>> Results { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerSqlVulnerabilityAssessmentBaselineRule FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2014_01_01;
            public static readonly string V2014_04_01;
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerSqlVulnerabilityAssessmentScan : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlServerSqlVulnerabilityAssessmentScan() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> Database { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> EndsOn { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentScanError> Errors { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> HighSeverityFailedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsBaselineApplied { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastScanOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> LowSeverityFailedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> MediumSeverityFailedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerSqlVulnerabilityAssessment Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> ScanId { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Server { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> SqlVersion { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.VulnerabilityAssessmentScanState> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> TotalFailedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> TotalPassedRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> TotalRulesCount { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.VulnerabilityAssessmentScanTriggerType> TriggerType { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerSqlVulnerabilityAssessmentScan FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerSqlVulnerabilityAssessmentScanResult : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlServerSqlVulnerabilityAssessmentScanResult() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.Sql.SqlVulnerabilityAssessmentBaselineAdjustedResult BaselineAdjustedResult { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ErrorMessage { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsTrimmed { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServerSqlVulnerabilityAssessmentScan Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>> QueryResults { get { throw null; } }
        public Azure.Provisioning.Sql.SqlVulnerabilityAssessmentRemediation Remediation { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> RuleId { get { throw null; } }
        public Azure.Provisioning.Sql.SqlVulnerabilityAssessmentRuleMetadata RuleMetadata { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentRuleStatus> Status { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerSqlVulnerabilityAssessmentScanResult FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerTrustGroup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerTrustGroup(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.ServerTrustGroupServerInfo> GroupMembers { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.ServerTrustGroupPropertiesTrustScopesItem> TrustScopes { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerTrustGroup FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServerVirtualNetworkRule : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerVirtualNetworkRule(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IgnoreMissingVnetServiceEndpoint { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServerVirtualNetworkRuleState> State { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> VirtualNetworkSubnetId { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerVirtualNetworkRule FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SqlServerVirtualNetworkRuleState
    {
        Initializing = 0,
        InProgress = 1,
        Ready = 2,
        Failed = 3,
        Deleting = 4,
        Unknown = 5,
    }
    public partial class SqlServerVulnerabilityAssessment : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SqlServerVulnerabilityAssessment(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.Sql.VulnerabilityAssessmentRecurringScansProperties RecurringScans { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageAccountAccessKey { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageContainerPath { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StorageContainerSasKey { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlServerVulnerabilityAssessment FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlServicePrincipal : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlServicePrincipal() { }
        public Azure.Provisioning.BicepValue<System.Guid> ClientId { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.Guid> PrincipalId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlServicePrincipalType> PrincipalType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> TenantId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SqlServicePrincipalType
    {
        None = 0,
        SystemAssigned = 1,
    }
    public partial class SqlSku : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlSku() { }
        public Azure.Provisioning.BicepValue<int> Capacity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Family { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Size { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Tier { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlTimeZone : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SqlTimeZone() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> DisplayName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TimeZoneId { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SqlTimeZone FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SqlVulnerabilityAssessmentBaselineAdjustedResult : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlVulnerabilityAssessmentBaselineAdjustedResult() { }
        public Azure.Provisioning.Sql.SqlVulnerabilityAssessmentBaselineDetails Baseline { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>> ResultsNotInBaseline { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>> ResultsOnlyInBaseline { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentRuleStatus> Status { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlVulnerabilityAssessmentBaselineDetails : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlVulnerabilityAssessmentBaselineDetails() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>> ExpectedResults { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> UpdatedOn { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SqlVulnerabilityAssessmentBaselineName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
    }
    public partial class SqlVulnerabilityAssessmentBenchmarkReference : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlVulnerabilityAssessmentBenchmarkReference() { }
        public Azure.Provisioning.BicepValue<string> Benchmark { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Reference { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlVulnerabilityAssessmentQueryCheck : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlVulnerabilityAssessmentQueryCheck() { }
        public Azure.Provisioning.BicepList<string> ColumnNames { get { throw null; } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.BicepList<string>> ExpectedResult { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Query { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlVulnerabilityAssessmentRemediation : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlVulnerabilityAssessmentRemediation() { }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsAutomated { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> PortalLink { get { throw null; } }
        public Azure.Provisioning.BicepList<string> Scripts { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SqlVulnerabilityAssessmentRuleMetadata : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlVulnerabilityAssessmentRuleMetadata() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentBenchmarkReference> BenchmarkReferences { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Category { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Description { get { throw null; } }
        public Azure.Provisioning.Sql.SqlVulnerabilityAssessmentQueryCheck QueryCheck { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Rationale { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> RuleId { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentRuleType> RuleType { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SqlVulnerabilityAssessmentRuleSeverity> Severity { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Title { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SqlVulnerabilityAssessmentRuleSeverity
    {
        High = 0,
        Medium = 1,
        Low = 2,
        Informational = 3,
        Obsolete = 4,
    }
    public enum SqlVulnerabilityAssessmentRuleStatus
    {
        NonFinding = 0,
        Finding = 1,
        InternalError = 2,
    }
    public enum SqlVulnerabilityAssessmentRuleType
    {
        Binary = 0,
        BaselineExpected = 1,
        PositiveList = 2,
        NegativeList = 3,
    }
    public partial class SqlVulnerabilityAssessmentScanError : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SqlVulnerabilityAssessmentScanError() { }
        public Azure.Provisioning.BicepValue<string> Code { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SqlVulnerabilityAssessmentState
    {
        Enabled = 0,
        Disabled = 1,
    }
    public partial class SubscriptionUsage : Azure.Provisioning.Primitives.ProvisionableResource
    {
        internal SubscriptionUsage() : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<double> CurrentValue { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> DisplayName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<double> Limit { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Unit { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SubscriptionUsage FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SyncAgent : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SyncAgent(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        [System.ObsoleteAttribute("This property is deprecated and will be removed in a future version. Please use ExpiresOn instead.")]
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ExpireOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> ExpiresOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> IsUpToDate { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastAliveOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlServer Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SyncAgentState> State { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> SyncAgentName { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SyncDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Version { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SyncAgent FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SyncAgentState
    {
        Online = 0,
        Offline = 1,
        NeverConnected = 2,
    }
    public enum SyncConflictResolutionPolicy
    {
        HubWin = 0,
        MemberWin = 1,
    }
    public enum SyncDirection
    {
        Bidirectional = 0,
        OneWayMemberToHub = 1,
        OneWayHubToMember = 2,
    }
    public partial class SyncGroup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SyncGroup(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<int> ConflictLoggingRetentionInDays { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SyncConflictResolutionPolicy> ConflictResolutionPolicy { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> HubDatabasePassword { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> HubDatabaseUserName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Sql.DataSyncParticipantIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> Interval { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsConflictLoggingEnabled { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> LastSyncOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PrivateEndpointName { get { throw null; } }
        public Azure.Provisioning.Sql.SyncGroupSchema Schema { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlSku Sku { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SyncDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SyncGroupState> SyncState { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> UsePrivateLinkConnection { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SyncGroup FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class SyncGroupSchema : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SyncGroupSchema() { }
        public Azure.Provisioning.BicepValue<string> MasterSyncMemberName { get { throw null; } set { } }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SyncGroupSchemaTable> Tables { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SyncGroupSchemaTable : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SyncGroupSchemaTable() { }
        public Azure.Provisioning.BicepList<Azure.Provisioning.Sql.SyncGroupSchemaTableColumn> Columns { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> QuotedName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class SyncGroupSchemaTableColumn : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public SyncGroupSchemaTableColumn() { }
        public Azure.Provisioning.BicepValue<string> DataSize { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> DataType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> QuotedName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum SyncGroupState
    {
        NotReady = 0,
        Error = 1,
        Warning = 2,
        Progressing = 3,
        Good = 4,
    }
    public partial class SyncMember : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public SyncMember(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> DatabaseName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SyncMemberDbType> DatabaseType { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.Sql.DataSyncParticipantIdentity Identity { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SyncGroup Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Password { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> PrivateEndpointName { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> ServerName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<System.Guid> SqlServerDatabaseId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SyncAgentId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SyncDirection> SyncDirection { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SyncMemberAzureDatabaseResourceId { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.SyncMemberState> SyncState { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepValue<bool> UsePrivateLinkConnection { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> UserName { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.SyncMember FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum SyncMemberDbType
    {
        AzureSqlDatabase = 0,
        SqlServerDatabase = 1,
    }
    public enum SyncMemberState
    {
        SyncInProgress = 0,
        SyncSucceeded = 1,
        SyncFailed = 2,
        DisabledTombstoneCleanup = 3,
        DisabledBackupRestore = 4,
        SyncSucceededWithWarnings = 5,
        SyncCancelling = 6,
        SyncCancelled = 7,
        UnProvisioned = 8,
        Provisioning = 9,
        Provisioned = 10,
        ProvisionFailed = 11,
        DeProvisioning = 12,
        DeProvisioned = 13,
        DeProvisionFailed = 14,
        Reprovisioning = 15,
        ReprovisionFailed = 16,
        UnReprovisioned = 17,
    }
    public enum TableTemporalType
    {
        NonTemporalTable = 0,
        HistoryTable = 1,
        SystemVersionedTemporalTable = 2,
    }
    public enum TimeBasedImmutability
    {
        Enabled = 0,
        Disabled = 1,
    }
    public enum TimeBasedImmutabilityMode
    {
        Locked = 0,
        Unlocked = 1,
    }
    public enum TransparentDataEncryptionName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="current")]
        Current = 0,
    }
    public enum TransparentDataEncryptionScanState
    {
        None = 0,
        Resume = 1,
        Running = 2,
        Suspend = 3,
        Aborted = 4,
        Completed = 5,
    }
    public enum TransparentDataEncryptionState
    {
        Enabled = 0,
        Disabled = 1,
    }
    public partial class UpsertManagedServerOperationParameters : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public UpsertManagedServerOperationParameters() { }
        public Azure.Provisioning.BicepValue<string> Family { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> StorageSizeInGB { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Tier { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> VCores { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class UpsertManagedServerOperationStep : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public UpsertManagedServerOperationStep() { }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } }
        public Azure.Provisioning.BicepValue<int> Order { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Provisioning.Sql.UpsertManagedServerOperationStepStatus> Status { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StepEndsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<System.DateTimeOffset> StepStartsOn { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> TimeElapsed { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum UpsertManagedServerOperationStepStatus
    {
        NotStarted = 0,
        InProgress = 1,
        SlowedDown = 2,
        Completed = 3,
        Failed = 4,
        Canceled = 5,
    }
    public partial class VirtualCluster : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public VirtualCluster(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepList<string> ChildResources { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<Azure.Core.AzureLocation> Location { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> SubnetId { get { throw null; } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        public Azure.Provisioning.BicepDictionary<string> Tags { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Version { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.VirtualCluster FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public enum VulnerabilityAssessmentName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
    }
    public enum VulnerabilityAssessmentPolicyBaselineName
    {
        [System.Runtime.Serialization.DataMemberAttribute(Name="default")]
        Default = 0,
        [System.Runtime.Serialization.DataMemberAttribute(Name="master")]
        Master = 1,
    }
    public partial class VulnerabilityAssessmentRecurringScansProperties : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public VulnerabilityAssessmentRecurringScansProperties() { }
        public Azure.Provisioning.BicepList<string> Emails { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> EmailSubscriptionAdmins { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<bool> IsEnabled { get { throw null; } set { } }
        protected override void DefineProvisionableProperties() { }
    }
    public partial class VulnerabilityAssessmentScanError : Azure.Provisioning.Primitives.ProvisionableConstruct
    {
        public VulnerabilityAssessmentScanError() { }
        public Azure.Provisioning.BicepValue<string> Code { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Message { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
    }
    public enum VulnerabilityAssessmentScanState
    {
        Passed = 0,
        Failed = 1,
        FailedToRun = 2,
        InProgress = 3,
    }
    public enum VulnerabilityAssessmentScanTriggerType
    {
        OnDemand = 0,
        Recurring = 1,
    }
    public partial class WorkloadClassifier : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public WorkloadClassifier(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<string> Context { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> EndTime { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Importance { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Label { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> MemberName { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.WorkloadGroup Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> StartTime { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.WorkloadClassifier FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
    public partial class WorkloadGroup : Azure.Provisioning.Primitives.ProvisionableResource
    {
        public WorkloadGroup(string bicepIdentifier, string resourceVersion = null) : base (default(string), default(Azure.Core.ResourceType), default(string)) { }
        public Azure.Provisioning.BicepValue<Azure.Core.ResourceIdentifier> Id { get { throw null; } }
        public Azure.Provisioning.BicepValue<string> Importance { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> MaxResourcePercent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<double> MaxResourcePercentPerRequest { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> MinResourcePercent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<double> MinResourcePercentPerRequest { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<string> Name { get { throw null; } set { } }
        public Azure.Provisioning.Sql.SqlDatabase Parent { get { throw null; } set { } }
        public Azure.Provisioning.BicepValue<int> QueryExecutionTimeout { get { throw null; } set { } }
        public Azure.Provisioning.Resources.SystemData SystemData { get { throw null; } }
        protected override void DefineProvisionableProperties() { }
        public static Azure.Provisioning.Sql.WorkloadGroup FromExisting(string bicepIdentifier, string resourceVersion = null) { throw null; }
        public static partial class ResourceVersions
        {
            public static readonly string V2021_11_01;
            public static readonly string V2023_08_01;
            public static readonly string V2025_01_01;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_02_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2025_08_01_PREVIEW;
            [System.Diagnostics.CodeAnalysis.ExperimentalAttribute("AZPROVISION001")]
            public static readonly string V2026_08_01_PREVIEW;
        }
    }
}

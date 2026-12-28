namespace Azure.ResourceManager.ManagedOps
{
    public partial class AzureResourceManagerManagedOpsContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerManagedOpsContext() { }
        public static Azure.ResourceManager.ManagedOps.AzureResourceManagerManagedOpsContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class ManagedOpCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ManagedOps.ManagedOpResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ManagedOps.ManagedOpResource>, System.Collections.IEnumerable
    {
        protected ManagedOpCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ManagedOps.ManagedOpResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string managedOpsName, Azure.ResourceManager.ManagedOps.ManagedOpData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ManagedOps.ManagedOpResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string managedOpsName, Azure.ResourceManager.ManagedOps.ManagedOpData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ManagedOps.ManagedOpResource> Get(string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ManagedOps.ManagedOpResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ManagedOps.ManagedOpResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ManagedOps.ManagedOpResource>> GetAsync(string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ManagedOps.ManagedOpResource> GetIfExists(string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ManagedOps.ManagedOpResource>> GetIfExistsAsync(string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ManagedOps.ManagedOpResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ManagedOps.ManagedOpResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ManagedOps.ManagedOpResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ManagedOps.ManagedOpResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ManagedOpData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.ManagedOpData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.ManagedOpData>
    {
        public ManagedOpData() { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.ManagedOpData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.ManagedOpData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.ManagedOpData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.ManagedOpData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ManagedOpResource() { }
        public virtual Azure.ResourceManager.ManagedOps.ManagedOpData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string managedOpsName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ManagedOps.ManagedOpResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ManagedOps.ManagedOpResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ManagedOps.ManagedOpData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.ManagedOpData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.ManagedOpData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ManagedOps.ManagedOpResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ManagedOps.ManagedOpResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public static partial class ManagedOpsExtensions
    {
        public static Azure.Response<Azure.ResourceManager.ManagedOps.ManagedOpResource> GetManagedOp(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ManagedOps.ManagedOpResource>> GetManagedOpAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ManagedOps.ManagedOpResource GetManagedOpResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ManagedOps.ManagedOpCollection GetManagedOps(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource) { throw null; }
    }
}
namespace Azure.ResourceManager.ManagedOps.Mocking
{
    public partial class MockableManagedOpsArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableManagedOpsArmClient() { }
        public virtual Azure.ResourceManager.ManagedOps.ManagedOpResource GetManagedOpResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableManagedOpsSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableManagedOpsSubscriptionResource() { }
        public virtual Azure.Response<Azure.ResourceManager.ManagedOps.ManagedOpResource> GetManagedOp(string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ManagedOps.ManagedOpResource>> GetManagedOpAsync(string managedOpsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ManagedOps.ManagedOpCollection GetManagedOps() { throw null; }
    }
}
namespace Azure.ResourceManager.ManagedOps.Models
{
    public static partial class ArmManagedOpsModelFactory
    {
        public static Azure.ResourceManager.ManagedOps.ManagedOpData ManagedOpData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch ManagedOpPatch(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch managedOpUpdateDesiredConfiguration = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation ManagedOpsAzureMonitorInformation(Azure.Core.ResourceIdentifier dcrId = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus enablementStatus = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus), Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation ManagedOpsChangeTrackingInformation(Azure.Core.ResourceIdentifier dcrId = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus enablementStatus = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus), Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation ManagedOpsDefenderCspmInformation(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus enablementStatus = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus), Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation ManagedOpsDefenderForServersInformation(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus enablementStatus = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus), Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration ManagedOpsDesiredConfiguration(Azure.Core.ResourceIdentifier changeTrackingAndInventoryLogAnalyticsWorkspaceId = null, Azure.Core.ResourceIdentifier azureMonitorWorkspaceId = null, Azure.Core.ResourceIdentifier userAssignedManagedIdentityId = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState? defenderForServers = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState?), Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState? defenderCspm = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState?)) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch ManagedOpsDesiredConfigurationPatch(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState? defenderForServers = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState?), Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState? defenderCspm = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState?)) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails ManagedOpsErrorDetails(string code = null, string message = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation ManagedOpsGuestConfigurationInformation(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus enablementStatus = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus), Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties ManagedOpsProperties(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku sku = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState? provisioningState = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState?), Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration desiredConfiguration = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation services = null, Azure.Core.ResourceIdentifier policyInitiativeAssignmentId = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation ManagedOpsServiceInformation(Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation changeTrackingAndInventory = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation azureMonitorInsights = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation azureUpdateManager = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation azurePolicyAndMachineConfiguration = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation defenderForServers = null, Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation defenderCspm = null) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku ManagedOpsSku(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName name = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName), Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier tier = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier)) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation ManagedOpsUpdateManagerInformation(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus enablementStatus = default(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus), Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails errorDetails = null) { throw null; }
    }
    public partial class ManagedOpPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch>
    {
        public ManagedOpPatch() { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch ManagedOpUpdateDesiredConfiguration { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpsAzureMonitorInformation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation>
    {
        internal ManagedOpsAzureMonitorInformation() { }
        public Azure.Core.ResourceIdentifier DcrId { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus EnablementStatus { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails ErrorDetails { get { throw null; } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpsChangeTrackingInformation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation>
    {
        internal ManagedOpsChangeTrackingInformation() { }
        public Azure.Core.ResourceIdentifier DcrId { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus EnablementStatus { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails ErrorDetails { get { throw null; } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpsDefenderCspmInformation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation>
    {
        internal ManagedOpsDefenderCspmInformation() { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus EnablementStatus { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails ErrorDetails { get { throw null; } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpsDefenderForServersInformation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation>
    {
        internal ManagedOpsDefenderForServersInformation() { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus EnablementStatus { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails ErrorDetails { get { throw null; } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpsDesiredConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration>
    {
        public ManagedOpsDesiredConfiguration(Azure.Core.ResourceIdentifier changeTrackingAndInventoryLogAnalyticsWorkspaceId, Azure.Core.ResourceIdentifier azureMonitorWorkspaceId, Azure.Core.ResourceIdentifier userAssignedManagedIdentityId) { }
        public Azure.Core.ResourceIdentifier AzureMonitorWorkspaceId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ChangeTrackingAndInventoryLogAnalyticsWorkspaceId { get { throw null; } set { } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState? DefenderCspm { get { throw null; } set { } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState? DefenderForServers { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier UserAssignedManagedIdentityId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpsDesiredConfigurationPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch>
    {
        public ManagedOpsDesiredConfigurationPatch() { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState? DefenderCspm { get { throw null; } set { } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState? DefenderForServers { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfigurationPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ManagedOpsDesiredEnablementState : System.IEquatable<Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ManagedOpsDesiredEnablementState(string value) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState Disable { get { throw null; } }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState Enable { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredEnablementState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ManagedOpsEnablementStatus : System.IEquatable<Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ManagedOpsEnablementStatus(string value) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus Disabled { get { throw null; } }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus Enabled { get { throw null; } }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus InProgress { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ManagedOpsErrorDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails>
    {
        internal ManagedOpsErrorDetails() { }
        public string Code { get { throw null; } }
        public string Message { get { throw null; } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpsGuestConfigurationInformation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation>
    {
        internal ManagedOpsGuestConfigurationInformation() { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus EnablementStatus { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails ErrorDetails { get { throw null; } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpsProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties>
    {
        public ManagedOpsProperties(Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration desiredConfiguration) { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsDesiredConfiguration DesiredConfiguration { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier PolicyInitiativeAssignmentId { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation Services { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku Sku { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ManagedOpsProvisioningState : System.IEquatable<Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ManagedOpsProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ManagedOpsServiceInformation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation>
    {
        internal ManagedOpsServiceInformation() { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsAzureMonitorInformation AzureMonitorInsights { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsGuestConfigurationInformation AzurePolicyAndMachineConfiguration { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation AzureUpdateManager { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsChangeTrackingInformation ChangeTrackingAndInventory { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderCspmInformation DefenderCspm { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsDefenderForServersInformation DefenderForServers { get { throw null; } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsServiceInformation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedOpsSku : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku>
    {
        public ManagedOpsSku(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName name, Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier tier) { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName Name { get { throw null; } set { } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier Tier { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsSku>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ManagedOpsSkuName : System.IEquatable<Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ManagedOpsSkuName(string value) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName ManagedOps { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName right) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuName right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ManagedOpsSkuTier : System.IEquatable<Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ManagedOpsSkuTier(string value) { throw null; }
        public static Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier Essential { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier right) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier left, Azure.ResourceManager.ManagedOps.Models.ManagedOpsSkuTier right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ManagedOpsUpdateManagerInformation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation>
    {
        internal ManagedOpsUpdateManagerInformation() { }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsEnablementStatus EnablementStatus { get { throw null; } }
        public Azure.ResourceManager.ManagedOps.Models.ManagedOpsErrorDetails ErrorDetails { get { throw null; } }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ManagedOps.Models.ManagedOpsUpdateManagerInformation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

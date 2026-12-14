namespace Azure.ResourceManager.DataTransfer
{
    public partial class AzureResourceManagerDataTransferContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerDataTransferContext() { }
        public static Azure.ResourceManager.DataTransfer.AzureResourceManagerDataTransferContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class DataTransferConnectionCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>, System.Collections.IEnumerable
    {
        protected DataTransferConnectionCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string connectionName, Azure.ResourceManager.DataTransfer.DataTransferConnectionData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string connectionName, Azure.ResourceManager.DataTransfer.DataTransferConnectionData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> Get(string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> GetAsync(string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> GetIfExists(string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> GetIfExistsAsync(string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class DataTransferConnectionData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>
    {
        public DataTransferConnectionData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.ConnectionProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.DataTransferConnectionData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.DataTransferConnectionData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DataTransferConnectionResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected DataTransferConnectionResource() { }
        public virtual Azure.ResourceManager.DataTransfer.DataTransferConnectionData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string connectionName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> GetDataTransferFlow(string flowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> GetDataTransferFlowAsync(string flowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.DataTransferFlowCollection GetDataTransferFlows() { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.Models.PendingConnection> GetPendingConnections(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.Models.PendingConnection> GetPendingConnectionsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.Models.PendingFlow> GetPendingFlows(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.Models.PendingFlow> GetPendingFlowsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> Link(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference connection, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> LinkAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference connection, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.DataTransfer.DataTransferConnectionData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.DataTransferConnectionData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferConnectionData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public static partial class DataTransferExtensions
    {
        public static Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> GetDataTransferConnection(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> GetDataTransferConnectionAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.DataTransferConnectionResource GetDataTransferConnectionResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.DataTransfer.DataTransferConnectionCollection GetDataTransferConnections(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> GetDataTransferConnections(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> GetDataTransferConnectionsAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult> GetDataTransferFlowProfiles(this Azure.ResourceManager.Resources.TenantResource tenantResource, Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult>> GetDataTransferFlowProfilesAsync(this Azure.ResourceManager.Resources.TenantResource tenantResource, Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.DataTransferFlowResource GetDataTransferFlowResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> GetDataTransferPipeline(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> GetDataTransferPipelineAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult> GetDataTransferPipelineMetadata(this Azure.ResourceManager.Resources.TenantResource tenantResource, Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult>> GetDataTransferPipelineMetadataAsync(this Azure.ResourceManager.Resources.TenantResource tenantResource, Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.DataTransferPipelineResource GetDataTransferPipelineResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.DataTransfer.DataTransferPipelineCollection GetDataTransferPipelines(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> GetDataTransferPipelines(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> GetDataTransferPipelinesAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.FlowProfileResource GetFlowProfileResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> GetMessagingTransferFlow(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> GetMessagingTransferFlowAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource GetMessagingTransferFlowResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.DataTransfer.MessagingTransferFlowCollection GetMessagingTransferFlows(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> GetMessagingTransferFlows(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> GetMessagingTransferFlowsAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> GetStorageTransferFlow(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> GetStorageTransferFlowAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.StorageTransferFlowResource GetStorageTransferFlowResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.DataTransfer.StorageTransferFlowCollection GetStorageTransferFlows(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> GetStorageTransferFlows(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> GetStorageTransferFlowsAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class DataTransferFlowCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>, System.Collections.IEnumerable
    {
        protected DataTransferFlowCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string flowName, Azure.ResourceManager.DataTransfer.DataTransferFlowData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string flowName, Azure.ResourceManager.DataTransfer.DataTransferFlowData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string flowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string flowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> Get(string flowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> GetAsync(string flowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> GetIfExists(string flowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> GetIfExistsAsync(string flowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class DataTransferFlowData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>
    {
        public DataTransferFlowData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.Models.ArmPlan Plan { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.DataTransferFlowData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.DataTransferFlowData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DataTransferFlowResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected DataTransferFlowResource() { }
        public virtual Azure.ResourceManager.DataTransfer.DataTransferFlowData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string connectionName, string flowName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> Disable(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> DisableAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> Enable(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> EnableAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> GeneratePassphrase(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> GeneratePassphraseAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult> GetDestinationEndpointPorts(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult>> GetDestinationEndpointPortsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult> GetDestinationEndpoints(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult>> GetDestinationEndpointsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses> GetSourceAddresses(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses>> GetSourceAddressesAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult> GetStreamConnectionString(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult>> GetStreamConnectionStringAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> Link(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference flow, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> LinkAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference flow, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> SetDestinationEndpointPorts(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> SetDestinationEndpointPortsAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> SetDestinationEndpoints(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> SetDestinationEndpointsAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> SetPassphrase(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> SetPassphraseAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> SetSourceAddresses(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> SetSourceAddressesAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.DataTransfer.DataTransferFlowData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.DataTransferFlowData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferFlowData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferFlowResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class DataTransferPipelineCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>, System.Collections.IEnumerable
    {
        protected DataTransferPipelineCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string pipelineName, Azure.ResourceManager.DataTransfer.DataTransferPipelineData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string pipelineName, Azure.ResourceManager.DataTransfer.DataTransferPipelineData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> Get(string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> GetAsync(string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> GetIfExists(string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> GetIfExistsAsync(string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class DataTransferPipelineData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>
    {
        public DataTransferPipelineData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.PipelineProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.DataTransferPipelineData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.DataTransferPipelineData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DataTransferPipelineResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected DataTransferPipelineResource() { }
        public virtual Azure.ResourceManager.DataTransfer.DataTransferPipelineData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> ApproveConnection(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference connection, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> ApproveConnectionAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference connection, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult> ApproveTransferFlow(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult>> ApproveTransferFlowAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string pipelineName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> ExecuteAction(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferAction action, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> ExecuteActionAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferAction action, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource> GetFlowProfile(string flowProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource>> GetFlowProfileAsync(string flowProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.FlowProfileCollection GetFlowProfiles() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult> GetFlowsByConnection(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> connections = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult>> GetFlowsByConnectionAsync(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> connections = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary> GetTransferFlows(Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter filter = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary> GetTransferFlowsAsync(Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter filter = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> RejectConnection(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference connection, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> RejectConnectionAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference connection, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult> RejectTransferFlow(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult>> RejectTransferFlowAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.DataTransfer.DataTransferPipelineData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.DataTransferPipelineData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.DataTransferPipelineData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class FlowProfileCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.FlowProfileResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.FlowProfileResource>, System.Collections.IEnumerable
    {
        protected FlowProfileCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.FlowProfileResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string flowProfileName, Azure.ResourceManager.DataTransfer.FlowProfileData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.FlowProfileResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string flowProfileName, Azure.ResourceManager.DataTransfer.FlowProfileData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string flowProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string flowProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource> Get(string flowProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.FlowProfileResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.FlowProfileResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource>> GetAsync(string flowProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.DataTransfer.FlowProfileResource> GetIfExists(string flowProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.DataTransfer.FlowProfileResource>> GetIfExistsAsync(string flowProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.DataTransfer.FlowProfileResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.FlowProfileResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.DataTransfer.FlowProfileResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.FlowProfileResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class FlowProfileData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.FlowProfileData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.FlowProfileData>
    {
        public FlowProfileData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.FlowProfileData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.FlowProfileData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowProfileResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.FlowProfileData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.FlowProfileData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected FlowProfileResource() { }
        public virtual Azure.ResourceManager.DataTransfer.FlowProfileData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string pipelineName, string flowProfileName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.FlowProfileResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.DataTransfer.FlowProfileData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.FlowProfileData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.FlowProfileData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.FlowProfileResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.FlowProfileResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class MessagingTransferFlowCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>, System.Collections.IEnumerable
    {
        protected MessagingTransferFlowCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string messagingTransferFlowName, Azure.ResourceManager.DataTransfer.MessagingTransferFlowData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string messagingTransferFlowName, Azure.ResourceManager.DataTransfer.MessagingTransferFlowData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> Get(string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> GetAsync(string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> GetIfExists(string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> GetIfExistsAsync(string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class MessagingTransferFlowData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>
    {
        public MessagingTransferFlowData(Azure.Core.AzureLocation location, Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties properties) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.MessagingTransferFlowData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.MessagingTransferFlowData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MessagingTransferFlowResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected MessagingTransferFlowResource() { }
        public virtual Azure.ResourceManager.DataTransfer.MessagingTransferFlowData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string messagingTransferFlowName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> DisableTransfer(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> DisableTransferAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> EnableTransfer(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> EnableTransferAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> LinkRemoteFlow(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> LinkRemoteFlowAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.DataTransfer.MessagingTransferFlowData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.MessagingTransferFlowData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.MessagingTransferFlowData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class StorageTransferFlowCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>, System.Collections.IEnumerable
    {
        protected StorageTransferFlowCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string storageTransferFlowName, Azure.ResourceManager.DataTransfer.StorageTransferFlowData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string storageTransferFlowName, Azure.ResourceManager.DataTransfer.StorageTransferFlowData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> Get(string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> GetAsync(string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> GetIfExists(string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> GetIfExistsAsync(string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class StorageTransferFlowData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>
    {
        public StorageTransferFlowData(Azure.Core.AzureLocation location, Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties properties) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.StorageTransferFlowData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.StorageTransferFlowData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class StorageTransferFlowResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected StorageTransferFlowResource() { }
        public virtual Azure.ResourceManager.DataTransfer.StorageTransferFlowData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string storageTransferFlowName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> DisableTransfer(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> DisableTransferAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> EnableTransfer(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> EnableTransferAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> LinkRemoteFlow(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> LinkRemoteFlowAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.DataTransfer.StorageTransferFlowData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.StorageTransferFlowData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.StorageTransferFlowData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.DataTransfer.Mocking
{
    public partial class MockableDataTransferArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableDataTransferArmClient() { }
        public virtual Azure.ResourceManager.DataTransfer.DataTransferConnectionResource GetDataTransferConnectionResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.DataTransferFlowResource GetDataTransferFlowResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.DataTransferPipelineResource GetDataTransferPipelineResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.FlowProfileResource GetFlowProfileResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource GetMessagingTransferFlowResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.StorageTransferFlowResource GetStorageTransferFlowResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableDataTransferResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableDataTransferResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> GetDataTransferConnection(string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource>> GetDataTransferConnectionAsync(string connectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.DataTransferConnectionCollection GetDataTransferConnections() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> GetDataTransferPipeline(string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource>> GetDataTransferPipelineAsync(string pipelineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.DataTransferPipelineCollection GetDataTransferPipelines() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> GetMessagingTransferFlow(string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource>> GetMessagingTransferFlowAsync(string messagingTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.MessagingTransferFlowCollection GetMessagingTransferFlows() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> GetStorageTransferFlow(string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource>> GetStorageTransferFlowAsync(string storageTransferFlowName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.DataTransfer.StorageTransferFlowCollection GetStorageTransferFlows() { throw null; }
    }
    public partial class MockableDataTransferSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableDataTransferSubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> GetDataTransferConnections(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.DataTransferConnectionResource> GetDataTransferConnectionsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> GetDataTransferPipelines(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.DataTransferPipelineResource> GetDataTransferPipelinesAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> GetMessagingTransferFlows(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.MessagingTransferFlowResource> GetMessagingTransferFlowsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> GetStorageTransferFlows(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DataTransfer.StorageTransferFlowResource> GetStorageTransferFlowsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class MockableDataTransferTenantResource : Azure.ResourceManager.ArmResource
    {
        protected MockableDataTransferTenantResource() { }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult> GetDataTransferFlowProfiles(Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult>> GetDataTransferFlowProfilesAsync(Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult> GetDataTransferPipelineMetadata(Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult>> GetDataTransferPipelineMetadataAsync(Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.DataTransfer.Models
{
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AntivirusSolution : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.AntivirusSolution>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AntivirusSolution(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.AntivirusSolution ClamAv { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.AntivirusSolution Defender { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.AntivirusSolution other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.AntivirusSolution left, Azure.ResourceManager.DataTransfer.Models.AntivirusSolution right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.AntivirusSolution (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.AntivirusSolution? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.AntivirusSolution left, Azure.ResourceManager.DataTransfer.Models.AntivirusSolution right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ApiFlowAuthentication : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication>
    {
        public ApiFlowAuthentication() { }
        public System.Collections.Generic.IList<string> ApplicationIds { get { throw null; } }
        public string Audience { get { throw null; } set { } }
        public System.Uri Authority { get { throw null; } set { } }
        public string ClientIdOverride { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.IdentityTranslation? IdentityTranslation { get { throw null; } set { } }
        public string Instance { get { throw null; } set { } }
        public string TenantId { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.AuthenticationType? Type { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ApiFlowConfig : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig>
    {
        public ApiFlowConfig() { }
        public Azure.ResourceManager.DataTransfer.Models.ApiMode? ApiMode { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication> AuthenticationMethods { get { throw null; } }
        public string Cname { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings RemoteEndpointSettings { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ApiMode : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.ApiMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ApiMode(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.ApiMode Endpoint { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ApiMode Sdk { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.ApiMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.ApiMode left, Azure.ResourceManager.DataTransfer.Models.ApiMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ApiMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ApiMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.ApiMode left, Azure.ResourceManager.DataTransfer.Models.ApiMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ArchiveRuleset : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset>
    {
        public ArchiveRuleset() { }
        public double? MaximumCompressionRatioLimit { get { throw null; } set { } }
        public long? MaximumDepthLimit { get { throw null; } set { } }
        public long? MaximumExpansionSizeLimit { get { throw null; } set { } }
        public long? MinimumSizeForExpansion { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class ArmDataTransferModelFactory
    {
        public static Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication ApiFlowAuthentication(Azure.ResourceManager.DataTransfer.Models.AuthenticationType? type = default(Azure.ResourceManager.DataTransfer.Models.AuthenticationType?), string instance = null, string tenantId = null, System.Uri authority = null, System.Collections.Generic.IEnumerable<string> applicationIds = null, string audience = null, string clientIdOverride = null, Azure.ResourceManager.DataTransfer.Models.IdentityTranslation? identityTranslation = default(Azure.ResourceManager.DataTransfer.Models.IdentityTranslation?)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig ApiFlowConfig(string cname = null, Azure.ResourceManager.DataTransfer.Models.ApiMode? apiMode = default(Azure.ResourceManager.DataTransfer.Models.ApiMode?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication> authenticationMethods = null, Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings remoteEndpointSettings = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset ArchiveRuleset(long? minimumSizeForExpansion = default(long?), long? maximumExpansionSizeLimit = default(long?), long? maximumDepthLimit = default(long?), double? maximumCompressionRatioLimit = default(double?)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.ConnectionProperties ConnectionProperties(string pipeline = null, Azure.ResourceManager.DataTransfer.Models.DataTransferDirection? direction = default(Azure.ResourceManager.DataTransfer.Models.DataTransferDirection?), string justification = null, Azure.ResourceManager.DataTransfer.Models.ConnectionStatus? status = default(Azure.ResourceManager.DataTransfer.Models.ConnectionStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> forceDisabledStatus = null, string statusReason = null, Azure.ResourceManager.DataTransfer.Models.LinkStatus? linkStatus = default(Azure.ResourceManager.DataTransfer.Models.LinkStatus?), Azure.Core.ResourceIdentifier linkedConnectionId = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata> flowProfiles = null, string requirementId = null, string remoteSubscriptionId = null, string approver = null, string pin = null, System.DateTimeOffset? submittedOn = default(System.DateTimeOffset?), string primaryContact = null, System.Collections.Generic.IEnumerable<string> secondaryContacts = null, Azure.ResourceManager.DataTransfer.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.DataTransfer.Models.ProvisioningState?), string apiHostname = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset DataSizeRuleset(long? maximum = default(long?), long? minimum = default(long?)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferAction DataTransferAction(Azure.ResourceManager.DataTransfer.Models.DataTransferActionType actionType = default(Azure.ResourceManager.DataTransfer.Models.DataTransferActionType), Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType targetType = default(Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType), System.Collections.Generic.IEnumerable<string> targets = null, string justification = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.DataTransferConnectionData DataTransferConnectionData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.DataTransfer.Models.ConnectionProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch DataTransferConnectionPatch(Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.DataTransferFlowData DataTransferFlowData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.DataTransfer.Models.FlowProperties properties = null, Azure.ResourceManager.Models.ArmPlan plan = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch DataTransferFlowPatch(Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties DataTransferFlowPatchProperties(Azure.ResourceManager.DataTransfer.Models.StreamProtocol? streamProtocol = default(Azure.ResourceManager.DataTransfer.Models.StreamProtocol?), string passphrase = null, string streamId = null, long? streamLatencyInMilliseconds = default(long?)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.DataTransferPipelineData DataTransferPipelineData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.DataTransfer.Models.PipelineProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch DataTransferPipelinePatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference DataTransferResourceReference(Azure.Core.ResourceIdentifier id = null, string statusReason = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DirectionSettings DirectionSettings(Azure.ResourceManager.DataTransfer.Models.EnablementStatus completeLinking = default(Azure.ResourceManager.DataTransfer.Models.EnablementStatus), Azure.ResourceManager.DataTransfer.Models.EnablementStatus connectionApprovals = default(Azure.ResourceManager.DataTransfer.Models.EnablementStatus), Azure.ResourceManager.DataTransfer.Models.EnablementStatus? flowApprovals = default(Azure.ResourceManager.DataTransfer.Models.EnablementStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.FlowType> flowTypesAvailable = null, Azure.ResourceManager.DataTransfer.Models.EnablementStatus? messagingFlowTypeSchemaValidation = default(Azure.ResourceManager.DataTransfer.Models.EnablementStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.DataClassType> flowProfileDataClassesAvailable = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.FlowBillingTier> messagingFlowsPricingOptions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.LocationMapping> storageLocationMappings = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.LocationMapping> messagingLocationMappings = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent FlowDestinationEndpointPortsContent(System.Collections.Generic.IEnumerable<long> ports = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult FlowDestinationEndpointPortsResult(System.Collections.Generic.IEnumerable<long> ports = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent FlowDestinationEndpointsContent(System.Collections.Generic.IEnumerable<string> endpoints = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult FlowDestinationEndpointsResult(System.Collections.Generic.IEnumerable<string> endpoints = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.FlowProfileData FlowProfileData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent FlowProfileFilterContent(string pipeline = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata FlowProfileMetadata(string pipeline = null, string name = null, Azure.ResourceManager.DataTransfer.Models.DataClassType replicationScenario = default(Azure.ResourceManager.DataTransfer.Models.DataClassType), System.Guid flowProfileId = default(System.Guid), Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus status = default(Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus), string description = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch FlowProfilePatch(Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties FlowProfilePatchProperties(Azure.ResourceManager.DataTransfer.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.DataTransfer.Models.ProvisioningState?), string description = null, Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets rulesets = null, Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus? status = default(Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus?)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties FlowProfileProperties(Azure.ResourceManager.DataTransfer.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.DataTransfer.Models.ProvisioningState?), System.Guid? flowProfileId = default(System.Guid?), Azure.ResourceManager.DataTransfer.Models.DataClassType replicationScenario = default(Azure.ResourceManager.DataTransfer.Models.DataClassType), Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus status = default(Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus), string description = null, Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets rulesets = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets FlowProfileRulesets(System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.AntivirusSolution> antivirusSolutions = null, Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset archives = null, Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset dataSize = null, Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset mimeFilters = null, Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset xmlFilters = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny> textMatchingDeny = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult FlowProfilesListResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata> value = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProperties FlowProperties(Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo connection = null, System.Guid? flowId = default(System.Guid?), System.Uri keyVaultUri = null, Azure.ResourceManager.DataTransfer.Models.LinkStatus? linkStatus = default(Azure.ResourceManager.DataTransfer.Models.LinkStatus?), Azure.Core.ResourceIdentifier linkedFlowId = null, Azure.ResourceManager.DataTransfer.Models.FlowStatus? status = default(Azure.ResourceManager.DataTransfer.Models.FlowStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> forceDisabledStatus = null, string storageAccountName = null, Azure.Core.ResourceIdentifier storageAccountId = null, string storageContainerName = null, string storageTableName = null, Azure.Core.ResourceIdentifier serviceBusQueueId = null, Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata flowProfile = null, Azure.ResourceManager.DataTransfer.Models.DataClass? dataClass = default(Azure.ResourceManager.DataTransfer.Models.DataClass?), Azure.ResourceManager.DataTransfer.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.DataTransfer.Models.ProvisioningState?), Azure.ResourceManager.DataTransfer.Models.MessagingConfig messagingOptions = null, Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig apiFlowOptions = null, System.Uri customerManagedKeyVaultUri = null, string streamId = null, Azure.ResourceManager.DataTransfer.Models.StreamProtocol? streamProtocol = default(Azure.ResourceManager.DataTransfer.Models.StreamProtocol?), long? streamLatencyInMilliseconds = default(long?), string passphrase = null, System.Collections.Generic.IEnumerable<string> sourceAddresses = null, System.Collections.Generic.IEnumerable<string> destinationEndpoints = null, System.Collections.Generic.IEnumerable<long> destinationEndpointPorts = null, Azure.Core.ResourceIdentifier eventHubId = null, string consumerGroup = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent FlowSourceAddressesContent(System.Collections.Generic.IEnumerable<string> values = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult FlowStreamConnectionStringResult(string connectionString = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent FlowStreamPassphraseContent(string value = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.LocationMapping LocationMapping(Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.Core.AzureLocation pairedLocation = default(Azure.Core.AzureLocation)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.MessagingConfig MessagingConfig(Azure.ResourceManager.DataTransfer.Models.FlowBillingTier? billingTier = default(Azure.ResourceManager.DataTransfer.Models.FlowBillingTier?), Azure.ResourceManager.DataTransfer.Models.EnablementStatus? performancePriority = default(Azure.ResourceManager.DataTransfer.Models.EnablementStatus?)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.MessagingTransferFlowData MessagingTransferFlowData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch MessagingTransferFlowPatch(Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties MessagingTransferFlowProperties(string pipeline = null, System.Guid? flowId = default(System.Guid?), Azure.ResourceManager.DataTransfer.Models.TransferRole transferRole = default(Azure.ResourceManager.DataTransfer.Models.TransferRole), Azure.Core.ResourceIdentifier remoteTransferFlowResourceId = null, Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? status = default(Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> forceDisabledStatus = null, string flowProfileName = null, Azure.ResourceManager.DataTransfer.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.DataTransfer.Models.ProvisioningState?), Azure.Core.ResourceIdentifier messagingDataResourceId = null, string consumerGroup = null, Azure.ResourceManager.DataTransfer.Models.MessagingConfig messagingOptions = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset MimeFilterRuleset(Azure.ResourceManager.DataTransfer.Models.MimeFilterType? type = default(Azure.ResourceManager.DataTransfer.Models.MimeFilterType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter> filters = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter MimeTypeFilter(string media = null, System.Collections.Generic.IEnumerable<string> extensions = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties OperationStatusProperties(Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus? status = default(Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus?), string id = null, string message = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PendingConnection PendingConnection(string subscriptionId = null, string pipeline = null, Azure.ResourceManager.DataTransfer.Models.DataTransferDirection? direction = default(Azure.ResourceManager.DataTransfer.Models.DataTransferDirection?), string justification = null, Azure.ResourceManager.DataTransfer.Models.ConnectionStatus? status = default(Azure.ResourceManager.DataTransfer.Models.ConnectionStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> forceDisabledStatus = null, string statusReason = null, Azure.ResourceManager.DataTransfer.Models.LinkStatus? linkStatus = default(Azure.ResourceManager.DataTransfer.Models.LinkStatus?), Azure.Core.ResourceIdentifier linkedConnectionId = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata> flowProfiles = null, string requirementId = null, string remoteSubscriptionId = null, string approver = null, string pin = null, System.DateTimeOffset? submittedOn = default(System.DateTimeOffset?), string primaryContact = null, System.Collections.Generic.IEnumerable<string> secondaryContacts = null, Azure.ResourceManager.DataTransfer.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.DataTransfer.Models.ProvisioningState?), string apiHostname = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType? type = default(Azure.Core.ResourceType?), Azure.ResourceManager.Models.SystemData systemData = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PendingFlow PendingFlow(string subscriptionId = null, string connectionId = null, Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo connection = null, System.Guid? flowId = default(System.Guid?), System.Uri keyVaultUri = null, Azure.ResourceManager.DataTransfer.Models.LinkStatus? linkStatus = default(Azure.ResourceManager.DataTransfer.Models.LinkStatus?), Azure.Core.ResourceIdentifier linkedFlowId = null, Azure.ResourceManager.DataTransfer.Models.FlowStatus? status = default(Azure.ResourceManager.DataTransfer.Models.FlowStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> forceDisabledStatus = null, string storageAccountName = null, Azure.Core.ResourceIdentifier storageAccountId = null, string storageContainerName = null, string storageTableName = null, Azure.Core.ResourceIdentifier serviceBusQueueId = null, Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata flowProfile = null, Azure.ResourceManager.DataTransfer.Models.DataClass? dataClass = default(Azure.ResourceManager.DataTransfer.Models.DataClass?), Azure.ResourceManager.DataTransfer.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.DataTransfer.Models.ProvisioningState?), Azure.ResourceManager.DataTransfer.Models.MessagingConfig messagingOptions = null, Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig apiFlowOptions = null, System.Uri customerManagedKeyVaultUri = null, string streamId = null, Azure.ResourceManager.DataTransfer.Models.StreamProtocol? streamProtocol = default(Azure.ResourceManager.DataTransfer.Models.StreamProtocol?), long? streamLatencyInMilliseconds = default(long?), string passphrase = null, System.Collections.Generic.IEnumerable<string> sourceAddresses = null, System.Collections.Generic.IEnumerable<string> destinationEndpoints = null, System.Collections.Generic.IEnumerable<long> destinationEndpointPorts = null, Azure.Core.ResourceIdentifier eventHubId = null, string consumerGroup = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType? type = default(Azure.Core.ResourceType?), Azure.ResourceManager.Models.SystemData systemData = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineConnection PipelineConnection(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType? type = default(Azure.Core.ResourceType?), Azure.Core.AzureLocation? location = default(Azure.Core.AzureLocation?), Azure.ETag? eTag = default(Azure.ETag?), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties properties = null, System.Collections.Generic.IReadOnlyDictionary<string, System.BinaryData> additionalProperties = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows PipelineConnectionFlows(Azure.Core.ResourceIdentifier id = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.DataTransferFlowData> flows = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata PipelineConnectionMetadata(Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties operationStatus = null, string statusSetBy = null, System.Collections.Generic.IReadOnlyDictionary<string, System.BinaryData> additionalProperties = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties PipelineConnectionProperties(Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata metadata = null, System.Collections.Generic.IReadOnlyDictionary<string, System.BinaryData> additionalProperties = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult PipelineFlowsResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows> value = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent PipelineMetadataFilterContent(string pipeline = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult PipelineMetadataResult(Azure.ResourceManager.DataTransfer.Models.DirectionSettings send = null, Azure.ResourceManager.DataTransfer.Models.DirectionSettings receive = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineProperties PipelineProperties(string remoteCloud = null, string displayName = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.PipelineConnection> connections = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber> subscribers = null, Azure.ResourceManager.DataTransfer.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.DataTransfer.Models.ProvisioningState?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.FlowType> disabledFlowTypes = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.DataClass> disabledDataClasses = null, string quarantineDownloadStorageAccount = null, string quarantineDownloadStorageContainer = null, Azure.ResourceManager.DataTransfer.Models.PipelineStatus? status = default(Azure.ResourceManager.DataTransfer.Models.PipelineStatus?)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber PipelineSubscriber(string email = null, long? notifications = default(long?)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings RemoteEndpointSettings(System.Uri endpoint = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication> authenticationMethods = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo SelectedResourceInfo(string name = null, Azure.Core.ResourceIdentifier id = null, Azure.Core.AzureLocation? location = default(Azure.Core.AzureLocation?), string subscriptionName = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.StorageTransferFlowData StorageTransferFlowData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch StorageTransferFlowPatch(Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties StorageTransferFlowProperties(string pipeline = null, System.Guid? flowId = default(System.Guid?), Azure.ResourceManager.DataTransfer.Models.TransferRole transferRole = default(Azure.ResourceManager.DataTransfer.Models.TransferRole), Azure.Core.ResourceIdentifier remoteTransferFlowResourceId = null, Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? status = default(Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> forceDisabledStatus = null, string flowProfileName = null, Azure.ResourceManager.DataTransfer.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.DataTransfer.Models.ProvisioningState?), Azure.Core.ResourceIdentifier storageDataResourceId = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses StreamSourceAddresses(System.Collections.Generic.IEnumerable<string> sourceAddresses = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny TextMatchingRulesetDeny(string text = null, Azure.ResourceManager.DataTransfer.Models.TextMatchType matchType = default(Azure.ResourceManager.DataTransfer.Models.TextMatchType), Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing caseSensitivity = default(Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent TransferFlowApprovalContent(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> transferFlowIds = null, string statusReason = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult TransferFlowApprovalResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus> transferFlows = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus TransferFlowApprovalStatus(Azure.Core.ResourceIdentifier id = null, Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? status = default(Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus?)) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter TransferFlowFilter(Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? status = default(Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.DataTransfer.Models.DataClassType> dataClassTypes = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary TransferFlowSummary(Azure.Core.ResourceIdentifier id = null, Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? status = default(Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus?), Azure.ResourceManager.DataTransfer.Models.TransferRole? transferRole = default(Azure.ResourceManager.DataTransfer.Models.TransferRole?), string flowProfileName = null, Azure.Core.ResourceIdentifier remoteTransferFlowResourceId = null, Azure.Core.ResourceIdentifier dataResourceId = null, string requestor = null, string pipeline = null, Azure.ResourceManager.DataTransfer.Models.DataClassType? dataClassType = default(Azure.ResourceManager.DataTransfer.Models.DataClassType?), string tenantId = null) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset XmlFilterRuleset(string defaultNamespace = null, Azure.ResourceManager.DataTransfer.Models.XmlReferenceType? reference = default(Azure.ResourceManager.DataTransfer.Models.XmlReferenceType?), string schema = null) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AuthenticationType : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.AuthenticationType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AuthenticationType(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.AuthenticationType Jwt { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.AuthenticationType None { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.AuthenticationType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.AuthenticationType left, Azure.ResourceManager.DataTransfer.Models.AuthenticationType right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.AuthenticationType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.AuthenticationType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.AuthenticationType left, Azure.ResourceManager.DataTransfer.Models.AuthenticationType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CommonTransferFlowStatus : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CommonTransferFlowStatus(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus ApprovedWaitingToBeLinked { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus AwaitingApproval { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus Disabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus Enabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus Rejected { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus left, Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus left, Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ConnectionPatchOperationStatus : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ConnectionPatchOperationStatus(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus left, Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus left, Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ConnectionProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ConnectionProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ConnectionProperties>
    {
        public ConnectionProperties(string pipeline) { }
        public string ApiHostname { get { throw null; } set { } }
        public string Approver { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.DataTransferDirection? Direction { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata> FlowProfiles { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> ForceDisabledStatus { get { throw null; } }
        public string Justification { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier LinkedConnectionId { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.LinkStatus? LinkStatus { get { throw null; } }
        public string Pin { get { throw null; } set { } }
        public string Pipeline { get { throw null; } set { } }
        public string PrimaryContact { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public string RemoteSubscriptionId { get { throw null; } set { } }
        public string RequirementId { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> SecondaryContacts { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.ConnectionStatus? Status { get { throw null; } }
        public string StatusReason { get { throw null; } }
        public System.DateTimeOffset? SubmittedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.ConnectionProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.ConnectionProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.ConnectionProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ConnectionProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.ConnectionProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.ConnectionProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ConnectionProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ConnectionProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.ConnectionProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ConnectionStatus : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.ConnectionStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ConnectionStatus(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.ConnectionStatus Accepted { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ConnectionStatus Approved { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ConnectionStatus InReview { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ConnectionStatus Rejected { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.ConnectionStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.ConnectionStatus left, Azure.ResourceManager.DataTransfer.Models.ConnectionStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ConnectionStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ConnectionStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.ConnectionStatus left, Azure.ResourceManager.DataTransfer.Models.ConnectionStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DataClass : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.DataClass>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DataClass(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataClass ApiEndpoint { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClass ApiSdk { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClass Blob { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClass EventHub { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClass ServiceBus { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClass Table { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClass Video { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.DataClass other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.DataClass left, Azure.ResourceManager.DataTransfer.Models.DataClass right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataClass (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataClass? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.DataClass left, Azure.ResourceManager.DataTransfer.Models.DataClass right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DataClassType : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.DataClassType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DataClassType(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataClassType Api { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClassType Complex { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClassType Files { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClassType Messaging { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClassType SoftwareArtifacts { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataClassType Stream { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.DataClassType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.DataClassType left, Azure.ResourceManager.DataTransfer.Models.DataClassType right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataClassType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataClassType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.DataClassType left, Azure.ResourceManager.DataTransfer.Models.DataClassType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DataSizeRuleset : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset>
    {
        public DataSizeRuleset() { }
        public long? Maximum { get { throw null; } set { } }
        public long? Minimum { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DataTransferAction : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferAction>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferAction>
    {
        public DataTransferAction(Azure.ResourceManager.DataTransfer.Models.DataTransferActionType actionType, Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType targetType) { }
        public Azure.ResourceManager.DataTransfer.Models.DataTransferActionType ActionType { get { throw null; } }
        public string Justification { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> Targets { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType TargetType { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferAction JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferAction PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.DataTransferAction System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferAction>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferAction>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.DataTransferAction System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferAction>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferAction>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferAction>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DataTransferActionTargetType : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DataTransferActionTargetType(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType Connection { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType FlowProfile { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType FlowType { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType MessagingTransferFlow { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType Pipeline { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType StorageTransferFlow { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType left, Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType left, Azure.ResourceManager.DataTransfer.Models.DataTransferActionTargetType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DataTransferActionType : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.DataTransferActionType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DataTransferActionType(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferActionType AllowUpdates { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferActionType ForceDisable { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.DataTransferActionType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.DataTransferActionType left, Azure.ResourceManager.DataTransfer.Models.DataTransferActionType right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataTransferActionType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataTransferActionType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.DataTransferActionType left, Azure.ResourceManager.DataTransfer.Models.DataTransferActionType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DataTransferConnectionPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch>
    {
        public DataTransferConnectionPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferConnectionPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DataTransferDirection : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.DataTransferDirection>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DataTransferDirection(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferDirection Receive { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.DataTransferDirection Send { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.DataTransferDirection other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.DataTransferDirection left, Azure.ResourceManager.DataTransfer.Models.DataTransferDirection right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataTransferDirection (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.DataTransferDirection? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.DataTransferDirection left, Azure.ResourceManager.DataTransfer.Models.DataTransferDirection right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DataTransferFlowPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch>
    {
        public DataTransferFlowPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties Properties { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DataTransferFlowPatchProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties>
    {
        public DataTransferFlowPatchProperties() { }
        public string Passphrase { get { throw null; } set { } }
        public string StreamId { get { throw null; } set { } }
        public long? StreamLatencyInMilliseconds { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.StreamProtocol? StreamProtocol { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferFlowPatchProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DataTransferPipelinePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch>
    {
        public DataTransferPipelinePatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferPipelinePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DataTransferResourceReference : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference>
    {
        public DataTransferResourceReference(Azure.Core.ResourceIdentifier id) { }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } }
        public string StatusReason { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DataTransferResourceReference>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DirectionSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DirectionSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DirectionSettings>
    {
        internal DirectionSettings() { }
        public Azure.ResourceManager.DataTransfer.Models.EnablementStatus CompleteLinking { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.EnablementStatus ConnectionApprovals { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.EnablementStatus? FlowApprovals { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.DataClassType> FlowProfileDataClassesAvailable { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.FlowType> FlowTypesAvailable { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.FlowBillingTier> MessagingFlowsPricingOptions { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.EnablementStatus? MessagingFlowTypeSchemaValidation { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.LocationMapping> MessagingLocationMappings { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.LocationMapping> StorageLocationMappings { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DirectionSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.DirectionSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.DirectionSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DirectionSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.DirectionSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.DirectionSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DirectionSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DirectionSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.DirectionSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EnablementStatus : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.EnablementStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EnablementStatus(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.EnablementStatus Disabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.EnablementStatus Enabled { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.EnablementStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.EnablementStatus left, Azure.ResourceManager.DataTransfer.Models.EnablementStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.EnablementStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.EnablementStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.EnablementStatus left, Azure.ResourceManager.DataTransfer.Models.EnablementStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct FlowBillingTier : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.FlowBillingTier>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public FlowBillingTier(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowBillingTier BlobTransport { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowBillingTier Premium { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowBillingTier Standard { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.FlowBillingTier other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.FlowBillingTier left, Azure.ResourceManager.DataTransfer.Models.FlowBillingTier right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.FlowBillingTier (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.FlowBillingTier? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.FlowBillingTier left, Azure.ResourceManager.DataTransfer.Models.FlowBillingTier right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class FlowDestinationEndpointPortsContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent>
    {
        public FlowDestinationEndpointPortsContent() { }
        public System.Collections.Generic.IList<long> Ports { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowDestinationEndpointPortsResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult>
    {
        internal FlowDestinationEndpointPortsResult() { }
        public System.Collections.Generic.IList<long> Ports { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointPortsResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowDestinationEndpointsContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent>
    {
        public FlowDestinationEndpointsContent() { }
        public System.Collections.Generic.IList<string> Endpoints { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowDestinationEndpointsResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult>
    {
        internal FlowDestinationEndpointsResult() { }
        public System.Collections.Generic.IList<string> Endpoints { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowDestinationEndpointsResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowProfileFilterContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent>
    {
        public FlowProfileFilterContent() { }
        public string Pipeline { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileFilterContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowProfileMetadata : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata>
    {
        public FlowProfileMetadata(string pipeline, string name, Azure.ResourceManager.DataTransfer.Models.DataClassType replicationScenario, System.Guid flowProfileId, Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus status, string description) { }
        public string Description { get { throw null; } set { } }
        public System.Guid FlowProfileId { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public string Pipeline { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.DataClassType ReplicationScenario { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus Status { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowProfilePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch>
    {
        public FlowProfilePatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties Properties { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowProfilePatchProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties>
    {
        public FlowProfilePatchProperties() { }
        public string Description { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets Rulesets { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus? Status { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilePatchProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowProfileProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties>
    {
        public FlowProfileProperties(Azure.ResourceManager.DataTransfer.Models.DataClassType replicationScenario, Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus status, string description) { }
        public string Description { get { throw null; } set { } }
        public System.Guid? FlowProfileId { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.DataClassType ReplicationScenario { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets Rulesets { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus Status { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowProfileRulesets : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets>
    {
        public FlowProfileRulesets() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.AntivirusSolution> AntivirusSolutions { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.ArchiveRuleset Archives { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.DataSizeRuleset DataSize { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset MimeFilters { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny> TextMatchingDeny { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset XmlFilters { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfileRulesets>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowProfilesListResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult>
    {
        internal FlowProfilesListResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata> Value { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProfilesListResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct FlowProfileStatus : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public FlowProfileStatus(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus Disabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus Enabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus Obsolete { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus left, Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus left, Azure.ResourceManager.DataTransfer.Models.FlowProfileStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class FlowProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProperties>
    {
        public FlowProperties() { }
        public Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig ApiFlowOptions { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo Connection { get { throw null; } set { } }
        public string ConsumerGroup { get { throw null; } set { } }
        public System.Uri CustomerManagedKeyVaultUri { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.DataClass? DataClass { get { throw null; } set { } }
        public System.Collections.Generic.IList<long> DestinationEndpointPorts { get { throw null; } }
        public System.Collections.Generic.IList<string> DestinationEndpoints { get { throw null; } }
        public Azure.Core.ResourceIdentifier EventHubId { get { throw null; } set { } }
        public System.Guid? FlowId { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata FlowProfile { get { throw null; } set { } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> ForceDisabledStatus { get { throw null; } }
        public System.Uri KeyVaultUri { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier LinkedFlowId { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.LinkStatus? LinkStatus { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.MessagingConfig MessagingOptions { get { throw null; } set { } }
        public string Passphrase { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.Core.ResourceIdentifier ServiceBusQueueId { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> SourceAddresses { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.FlowStatus? Status { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier StorageAccountId { get { throw null; } set { } }
        public string StorageAccountName { get { throw null; } set { } }
        public string StorageContainerName { get { throw null; } set { } }
        public string StorageTableName { get { throw null; } set { } }
        public string StreamId { get { throw null; } set { } }
        public long? StreamLatencyInMilliseconds { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.StreamProtocol? StreamProtocol { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowSourceAddressesContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent>
    {
        public FlowSourceAddressesContent() { }
        public System.Collections.Generic.IList<string> Values { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowSourceAddressesContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct FlowStatus : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.FlowStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public FlowStatus(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowStatus Disabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowStatus Enabled { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.FlowStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.FlowStatus left, Azure.ResourceManager.DataTransfer.Models.FlowStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.FlowStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.FlowStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.FlowStatus left, Azure.ResourceManager.DataTransfer.Models.FlowStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class FlowStreamConnectionStringResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult>
    {
        internal FlowStreamConnectionStringResult() { }
        public string ConnectionString { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamConnectionStringResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FlowStreamPassphraseContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent>
    {
        public FlowStreamPassphraseContent() { }
        public string Value { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.FlowStreamPassphraseContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct FlowType : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.FlowType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public FlowType(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType Api { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType BasicFiles { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType Complex { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType Data { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType DevSecOps { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType DiskImages { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType Messaging { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType MicrosoftInternal { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType Mission { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType MissionOpaqueXml { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType Opaque { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType Standard { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType StreamingVideo { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.FlowType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.FlowType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.FlowType left, Azure.ResourceManager.DataTransfer.Models.FlowType right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.FlowType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.FlowType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.FlowType left, Azure.ResourceManager.DataTransfer.Models.FlowType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ForceDisabledStatus : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ForceDisabledStatus(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus ConnectionForceDisabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus FlowProfileForceDisabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus FlowTypeForceDisabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus PipelineForceDisabled { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus left, Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus left, Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct IdentityTranslation : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.IdentityTranslation>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public IdentityTranslation(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.IdentityTranslation ServiceIdentity { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.IdentityTranslation UserIdentity { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.IdentityTranslation other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.IdentityTranslation left, Azure.ResourceManager.DataTransfer.Models.IdentityTranslation right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.IdentityTranslation (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.IdentityTranslation? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.IdentityTranslation left, Azure.ResourceManager.DataTransfer.Models.IdentityTranslation right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct LinkStatus : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.LinkStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public LinkStatus(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.LinkStatus Linked { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.LinkStatus Unlinked { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.LinkStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.LinkStatus left, Azure.ResourceManager.DataTransfer.Models.LinkStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.LinkStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.LinkStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.LinkStatus left, Azure.ResourceManager.DataTransfer.Models.LinkStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class LocationMapping : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.LocationMapping>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.LocationMapping>
    {
        internal LocationMapping() { }
        public Azure.Core.AzureLocation Location { get { throw null; } }
        public Azure.Core.AzureLocation PairedLocation { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.LocationMapping JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.LocationMapping PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.LocationMapping System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.LocationMapping>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.LocationMapping>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.LocationMapping System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.LocationMapping>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.LocationMapping>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.LocationMapping>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MessagingConfig : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MessagingConfig>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingConfig>
    {
        public MessagingConfig() { }
        public Azure.ResourceManager.DataTransfer.Models.FlowBillingTier? BillingTier { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.EnablementStatus? PerformancePriority { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MessagingConfig JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MessagingConfig PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.MessagingConfig System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MessagingConfig>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MessagingConfig>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.MessagingConfig System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingConfig>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingConfig>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingConfig>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MessagingTransferFlowPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch>
    {
        public MessagingTransferFlowPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MessagingTransferFlowProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties>
    {
        public MessagingTransferFlowProperties(string pipeline, Azure.ResourceManager.DataTransfer.Models.TransferRole transferRole, Azure.Core.ResourceIdentifier remoteTransferFlowResourceId, string flowProfileName, Azure.Core.ResourceIdentifier messagingDataResourceId) { }
        public string ConsumerGroup { get { throw null; } set { } }
        public System.Guid? FlowId { get { throw null; } }
        public string FlowProfileName { get { throw null; } set { } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> ForceDisabledStatus { get { throw null; } }
        public Azure.Core.ResourceIdentifier MessagingDataResourceId { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.MessagingConfig MessagingOptions { get { throw null; } set { } }
        public string Pipeline { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.Core.ResourceIdentifier RemoteTransferFlowResourceId { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? Status { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.TransferRole TransferRole { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MessagingTransferFlowProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MimeFilterRuleset : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset>
    {
        public MimeFilterRuleset() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter> Filters { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.MimeFilterType? Type { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MimeFilterRuleset>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MimeFilterType : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.MimeFilterType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MimeFilterType(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.MimeFilterType Allow { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.MimeFilterType Deny { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.MimeFilterType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.MimeFilterType left, Azure.ResourceManager.DataTransfer.Models.MimeFilterType right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.MimeFilterType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.MimeFilterType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.MimeFilterType left, Azure.ResourceManager.DataTransfer.Models.MimeFilterType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class MimeTypeFilter : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter>
    {
        public MimeTypeFilter() { }
        public System.Collections.Generic.IList<string> Extensions { get { throw null; } }
        public string Media { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.MimeTypeFilter>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class OperationStatusProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties>
    {
        internal OperationStatusProperties() { }
        public string Id { get { throw null; } }
        public string Message { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.ConnectionPatchOperationStatus? Status { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PendingConnection : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PendingConnection>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PendingConnection>
    {
        internal PendingConnection() { }
        public string ApiHostname { get { throw null; } }
        public string Approver { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.DataTransferDirection? Direction { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata> FlowProfiles { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> ForceDisabledStatus { get { throw null; } }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } }
        public string Justification { get { throw null; } }
        public Azure.Core.ResourceIdentifier LinkedConnectionId { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.LinkStatus? LinkStatus { get { throw null; } }
        public Azure.Core.AzureLocation Location { get { throw null; } }
        public string Name { get { throw null; } }
        public string Pin { get { throw null; } }
        public string Pipeline { get { throw null; } }
        public string PrimaryContact { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public string RemoteSubscriptionId { get { throw null; } }
        public string RequirementId { get { throw null; } }
        public System.Collections.Generic.IList<string> SecondaryContacts { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.ConnectionStatus? Status { get { throw null; } }
        public string StatusReason { get { throw null; } }
        public System.DateTimeOffset? SubmittedOn { get { throw null; } }
        public string SubscriptionId { get { throw null; } }
        public Azure.ResourceManager.Models.SystemData SystemData { get { throw null; } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        public Azure.Core.ResourceType? Type { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PendingConnection JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PendingConnection PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PendingConnection System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PendingConnection>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PendingConnection>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PendingConnection System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PendingConnection>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PendingConnection>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PendingConnection>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PendingFlow : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PendingFlow>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PendingFlow>
    {
        internal PendingFlow() { }
        public Azure.ResourceManager.DataTransfer.Models.ApiFlowConfig ApiFlowOptions { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo Connection { get { throw null; } }
        public string ConnectionId { get { throw null; } }
        public string ConsumerGroup { get { throw null; } }
        public System.Uri CustomerManagedKeyVaultUri { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.DataClass? DataClass { get { throw null; } }
        public System.Collections.Generic.IList<long> DestinationEndpointPorts { get { throw null; } }
        public System.Collections.Generic.IList<string> DestinationEndpoints { get { throw null; } }
        public Azure.Core.ResourceIdentifier EventHubId { get { throw null; } }
        public System.Guid? FlowId { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.FlowProfileMetadata FlowProfile { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> ForceDisabledStatus { get { throw null; } }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } }
        public System.Uri KeyVaultUri { get { throw null; } }
        public Azure.Core.ResourceIdentifier LinkedFlowId { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.LinkStatus? LinkStatus { get { throw null; } }
        public Azure.Core.AzureLocation Location { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.MessagingConfig MessagingOptions { get { throw null; } }
        public string Name { get { throw null; } }
        public string Passphrase { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.Core.ResourceIdentifier ServiceBusQueueId { get { throw null; } }
        public System.Collections.Generic.IList<string> SourceAddresses { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.FlowStatus? Status { get { throw null; } }
        public Azure.Core.ResourceIdentifier StorageAccountId { get { throw null; } }
        public string StorageAccountName { get { throw null; } }
        public string StorageContainerName { get { throw null; } }
        public string StorageTableName { get { throw null; } }
        public string StreamId { get { throw null; } }
        public long? StreamLatencyInMilliseconds { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.StreamProtocol? StreamProtocol { get { throw null; } }
        public string SubscriptionId { get { throw null; } }
        public Azure.ResourceManager.Models.SystemData SystemData { get { throw null; } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        public Azure.Core.ResourceType? Type { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PendingFlow JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PendingFlow PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PendingFlow System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PendingFlow>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PendingFlow>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PendingFlow System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PendingFlow>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PendingFlow>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PendingFlow>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PipelineConnection : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnection>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnection>
    {
        internal PipelineConnection() { }
        public System.Collections.Generic.IReadOnlyDictionary<string, System.BinaryData> AdditionalProperties { get { throw null; } }
        public Azure.ETag? ETag { get { throw null; } }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } }
        public Azure.Core.AzureLocation? Location { get { throw null; } }
        public string Name { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties Properties { get { throw null; } }
        public Azure.ResourceManager.Models.SystemData SystemData { get { throw null; } }
        public Azure.Core.ResourceType? Type { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineConnection JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineConnection PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PipelineConnection System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnection>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnection>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PipelineConnection System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnection>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnection>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnection>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PipelineConnectionFlows : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows>
    {
        internal PipelineConnectionFlows() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.DataTransferFlowData> Flows { get { throw null; } }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PipelineConnectionMetadata : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata>
    {
        internal PipelineConnectionMetadata() { }
        public System.Collections.Generic.IReadOnlyDictionary<string, System.BinaryData> AdditionalProperties { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.OperationStatusProperties OperationStatus { get { throw null; } }
        public string StatusSetBy { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PipelineConnectionProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties>
    {
        internal PipelineConnectionProperties() { }
        public System.Collections.Generic.IReadOnlyDictionary<string, System.BinaryData> AdditionalProperties { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.PipelineConnectionMetadata Metadata { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PipelineFlowsResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult>
    {
        internal PipelineFlowsResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.PipelineConnectionFlows> Value { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineFlowsResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PipelineMetadataFilterContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent>
    {
        public PipelineMetadataFilterContent(string pipeline) { }
        public string Pipeline { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataFilterContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PipelineMetadataResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult>
    {
        internal PipelineMetadataResult() { }
        public Azure.ResourceManager.DataTransfer.Models.DirectionSettings Receive { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.DirectionSettings Send { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineMetadataResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PipelineProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineProperties>
    {
        public PipelineProperties(string remoteCloud) { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.DataTransfer.Models.PipelineConnection> Connections { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.DataClass> DisabledDataClasses { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.FlowType> DisabledFlowTypes { get { throw null; } }
        public string DisplayName { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public string QuarantineDownloadStorageAccount { get { throw null; } set { } }
        public string QuarantineDownloadStorageContainer { get { throw null; } set { } }
        public string RemoteCloud { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.PipelineStatus? Status { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber> Subscribers { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PipelineProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PipelineProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct PipelineStatus : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.PipelineStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public PipelineStatus(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineStatus Disabled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.PipelineStatus Enabled { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.PipelineStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.PipelineStatus left, Azure.ResourceManager.DataTransfer.Models.PipelineStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.PipelineStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.PipelineStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.PipelineStatus left, Azure.ResourceManager.DataTransfer.Models.PipelineStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class PipelineSubscriber : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber>
    {
        public PipelineSubscriber() { }
        public string Email { get { throw null; } set { } }
        public long? Notifications { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.PipelineSubscriber>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ProvisioningState : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.ProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.ProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.ProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.ProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.ProvisioningState left, Azure.ResourceManager.DataTransfer.Models.ProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.ProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.ProvisioningState left, Azure.ResourceManager.DataTransfer.Models.ProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RemoteEndpointSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings>
    {
        public RemoteEndpointSettings(System.Uri endpoint) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.ApiFlowAuthentication> AuthenticationMethods { get { throw null; } }
        public System.Uri Endpoint { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.RemoteEndpointSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SelectedResourceInfo : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo>
    {
        public SelectedResourceInfo(Azure.Core.ResourceIdentifier id) { }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } set { } }
        public Azure.Core.AzureLocation? Location { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public string SubscriptionName { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.SelectedResourceInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class StorageTransferFlowPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch>
    {
        public StorageTransferFlowPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class StorageTransferFlowProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties>
    {
        public StorageTransferFlowProperties(string pipeline, Azure.ResourceManager.DataTransfer.Models.TransferRole transferRole, Azure.Core.ResourceIdentifier remoteTransferFlowResourceId, string flowProfileName, Azure.Core.ResourceIdentifier storageDataResourceId) { }
        public System.Guid? FlowId { get { throw null; } }
        public string FlowProfileName { get { throw null; } set { } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.DataTransfer.Models.ForceDisabledStatus> ForceDisabledStatus { get { throw null; } }
        public string Pipeline { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.Core.ResourceIdentifier RemoteTransferFlowResourceId { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? Status { get { throw null; } }
        public Azure.Core.ResourceIdentifier StorageDataResourceId { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.TransferRole TransferRole { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StorageTransferFlowProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct StreamProtocol : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.StreamProtocol>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public StreamProtocol(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.StreamProtocol Rtp { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.StreamProtocol Srt { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.StreamProtocol Udp { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.StreamProtocol other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.StreamProtocol left, Azure.ResourceManager.DataTransfer.Models.StreamProtocol right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.StreamProtocol (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.StreamProtocol? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.StreamProtocol left, Azure.ResourceManager.DataTransfer.Models.StreamProtocol right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class StreamSourceAddresses : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses>
    {
        public StreamSourceAddresses() { }
        public System.Collections.Generic.IList<string> SourceAddresses { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.StreamSourceAddresses>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TextMatchingCasing : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TextMatchingCasing(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing Insensitive { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing Sensitive { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing left, Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing left, Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class TextMatchingRulesetDeny : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny>
    {
        public TextMatchingRulesetDeny(string text, Azure.ResourceManager.DataTransfer.Models.TextMatchType matchType, Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing caseSensitivity) { }
        public Azure.ResourceManager.DataTransfer.Models.TextMatchingCasing CaseSensitivity { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.TextMatchType MatchType { get { throw null; } set { } }
        public string Text { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TextMatchingRulesetDeny>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TextMatchType : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.TextMatchType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TextMatchType(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.TextMatchType Complete { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.TextMatchType Partial { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.TextMatchType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.TextMatchType left, Azure.ResourceManager.DataTransfer.Models.TextMatchType right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.TextMatchType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.TextMatchType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.TextMatchType left, Azure.ResourceManager.DataTransfer.Models.TextMatchType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class TransferFlowApprovalContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent>
    {
        public TransferFlowApprovalContent() { }
        public string StatusReason { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> TransferFlowIds { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TransferFlowApprovalResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult>
    {
        internal TransferFlowApprovalResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus> TransferFlows { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TransferFlowApprovalStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus>
    {
        internal TransferFlowApprovalStatus() { }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? Status { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowApprovalStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TransferFlowFilter : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter>
    {
        public TransferFlowFilter() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.DataTransfer.Models.DataClassType> DataClassTypes { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? Status { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowFilter>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TransferFlowSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary>
    {
        internal TransferFlowSummary() { }
        public Azure.ResourceManager.DataTransfer.Models.DataClassType? DataClassType { get { throw null; } }
        public Azure.Core.ResourceIdentifier DataResourceId { get { throw null; } }
        public string FlowProfileName { get { throw null; } }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } }
        public string Pipeline { get { throw null; } }
        public Azure.Core.ResourceIdentifier RemoteTransferFlowResourceId { get { throw null; } }
        public string Requestor { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.CommonTransferFlowStatus? Status { get { throw null; } }
        public string TenantId { get { throw null; } }
        public Azure.ResourceManager.DataTransfer.Models.TransferRole? TransferRole { get { throw null; } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.TransferFlowSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TransferRole : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.TransferRole>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TransferRole(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.TransferRole Destination { get { throw null; } }
        public static Azure.ResourceManager.DataTransfer.Models.TransferRole Source { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.TransferRole other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.TransferRole left, Azure.ResourceManager.DataTransfer.Models.TransferRole right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.TransferRole (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.TransferRole? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.TransferRole left, Azure.ResourceManager.DataTransfer.Models.TransferRole right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class XmlFilterRuleset : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset>
    {
        public XmlFilterRuleset() { }
        public string DefaultNamespace { get { throw null; } set { } }
        public Azure.ResourceManager.DataTransfer.Models.XmlReferenceType? Reference { get { throw null; } set { } }
        public string Schema { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DataTransfer.Models.XmlFilterRuleset>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct XmlReferenceType : System.IEquatable<Azure.ResourceManager.DataTransfer.Models.XmlReferenceType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public XmlReferenceType(string value) { throw null; }
        public static Azure.ResourceManager.DataTransfer.Models.XmlReferenceType Inline { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DataTransfer.Models.XmlReferenceType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DataTransfer.Models.XmlReferenceType left, Azure.ResourceManager.DataTransfer.Models.XmlReferenceType right) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.XmlReferenceType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DataTransfer.Models.XmlReferenceType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DataTransfer.Models.XmlReferenceType left, Azure.ResourceManager.DataTransfer.Models.XmlReferenceType right) { throw null; }
        public override string ToString() { throw null; }
    }
}

namespace Azure.ResourceManager.AppService.SreAgent
{
    public partial class AgentConnectorCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>, System.Collections.IEnumerable
    {
        protected AgentConnectorCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string connectorName, Azure.ResourceManager.AppService.SreAgent.AgentConnectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string connectorName, Azure.ResourceManager.AppService.SreAgent.AgentConnectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string connectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string connectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> Get(string connectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>> GetAsync(string connectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> GetIfExists(string connectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>> GetIfExistsAsync(string connectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AgentConnectorData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>
    {
        public AgentConnectorData() { }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.AgentConnectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.AgentConnectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AgentConnectorResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AgentConnectorResource() { }
        public virtual Azure.ResourceManager.AppService.SreAgent.AgentConnectorData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string agentName, string connectorName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets> GetSecrets(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets>> GetSecretsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.AgentConnectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.AgentConnectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.AgentConnectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.AppService.SreAgent.AgentConnectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.AppService.SreAgent.AgentConnectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public static partial class AppServiceSreAgentExtensions
    {
        public static Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource GetAgentConnectorResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> GetSreAgent(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> GetSreAgentAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.SreAgentResource GetSreAgentResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.SreAgentCollection GetSreAgents(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> GetSreAgents(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> GetSreAgentsAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel> GetSreAgentSupportedModels(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, Azure.Core.AzureLocation location, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel> GetSreAgentSupportedModelsAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, Azure.Core.AzureLocation location, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AzureResourceManagerAppServiceSreAgentContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerAppServiceSreAgentContext() { }
        public static Azure.ResourceManager.AppService.SreAgent.AzureResourceManagerAppServiceSreAgentContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class SreAgentCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>, System.Collections.IEnumerable
    {
        protected SreAgentCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string agentName, Azure.ResourceManager.AppService.SreAgent.SreAgentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string agentName, Azure.ResourceManager.AppService.SreAgent.SreAgentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> Get(string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> GetAsync(string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> GetIfExists(string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> GetIfExistsAsync(string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class SreAgentData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>
    {
        public SreAgentData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.SreAgentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.SreAgentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SreAgentResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected SreAgentResource() { }
        public virtual Azure.ResourceManager.AppService.SreAgent.SreAgentData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string agentName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource> GetAgentConnector(string connectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource>> GetAgentConnectorAsync(string connectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.AppService.SreAgent.AgentConnectorCollection GetAgentConnectors() { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets> GetAgentConnectorsWithSecrets(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets> GetAgentConnectorsWithSecretsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> Start(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> StartAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> Stop(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> StopAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.SreAgentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.SreAgentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.SreAgentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.AppService.SreAgent.Mocking
{
    public partial class MockableAppServiceSreAgentArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableAppServiceSreAgentArmClient() { }
        public virtual Azure.ResourceManager.AppService.SreAgent.AgentConnectorResource GetAgentConnectorResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.AppService.SreAgent.SreAgentResource GetSreAgentResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableAppServiceSreAgentResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableAppServiceSreAgentResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> GetSreAgent(string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AppService.SreAgent.SreAgentResource>> GetSreAgentAsync(string agentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.AppService.SreAgent.SreAgentCollection GetSreAgents() { throw null; }
    }
    public partial class MockableAppServiceSreAgentSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableAppServiceSreAgentSubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> GetSreAgents(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.AppService.SreAgent.SreAgentResource> GetSreAgentsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel> GetSreAgentSupportedModels(Azure.Core.AzureLocation location, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel> GetSreAgentSupportedModelsAsync(Azure.Core.AzureLocation location, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.AppService.SreAgent.Models
{
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AgentAccessLevel : System.IEquatable<Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AgentAccessLevel(string value) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel High { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel Low { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel left, Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel right) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel left, Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AgentActionConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration>
    {
        public AgentActionConfiguration() { }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel? AccessLevel { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier Identity { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentMode? Mode { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AgentConnectorProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties>
    {
        public AgentConnectorProperties() { }
        public string DataConnectorType { get { throw null; } set { } }
        public string DataSource { get { throw null; } set { } }
        public string DeploymentError { get { throw null; } }
        public System.Uri Endpoint { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, System.BinaryData> ExtendedProperties { get { throw null; } }
        public Azure.Core.ResourceIdentifier Identity { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AgentConnectorPropertiesWithSecrets : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets>
    {
        internal AgentConnectorPropertiesWithSecrets() { }
        public string DataConnectorType { get { throw null; } }
        public string DataSource { get { throw null; } }
        public string DeploymentError { get { throw null; } }
        public System.Uri Endpoint { get { throw null; } }
        public System.Collections.Generic.IDictionary<string, System.BinaryData> ExtendedProperties { get { throw null; } }
        public Azure.Core.ResourceIdentifier Identity { get { throw null; } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AgentConnectorProvisioningState : System.IEquatable<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AgentConnectorProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState InProgress { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState left, Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState left, Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AgentConnectorWithSecrets : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets>
    {
        internal AgentConnectorWithSecrets() { }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AgentIdentity : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity>
    {
        public AgentIdentity(string initialSponsorGroupId) { }
        public System.Guid? ClientId { get { throw null; } }
        public string InitialSponsorGroupId { get { throw null; } set { } }
        public bool? IsEnabled { get { throw null; } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AgentIncidentManagementConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration>
    {
        public AgentIncidentManagementConfiguration() { }
        public string ConnectionKey { get { throw null; } set { } }
        public string ConnectionName { get { throw null; } set { } }
        public System.Uri ConnectionUri { get { throw null; } set { } }
        public string OnBehalfOfUser { get { throw null; } set { } }
        public string Type { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AgentKnowledgeGraphConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration>
    {
        public AgentKnowledgeGraphConfiguration() { }
        public Azure.Core.ResourceIdentifier Identity { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> ManagedResources { get { throw null; } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AgentMode : System.IEquatable<Azure.ResourceManager.AppService.SreAgent.Models.AgentMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AgentMode(string value) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentMode Autonomous { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentMode ReadOnly { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentMode Review { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AppService.SreAgent.Models.AgentMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AppService.SreAgent.Models.AgentMode left, Azure.ResourceManager.AppService.SreAgent.Models.AgentMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AppService.SreAgent.Models.AgentMode left, Azure.ResourceManager.AppService.SreAgent.Models.AgentMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AgentPatchProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties>
    {
        public AgentPatchProperties() { }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration ActionConfiguration { get { throw null; } set { } }
        public string AgentIdentityInitialSponsorGroupId { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel DefaultModel { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration IncidentManagementConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration KnowledgeGraphConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration LogApplicationInsightsConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration SandboxConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel? UpgradeChannel { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier VnetSubnetResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AgentPowerState : System.IEquatable<Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AgentPowerState(string value) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState Running { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState Stopped { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState left, Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState right) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState left, Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AgentProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties>
    {
        public AgentProperties() { }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration ActionConfiguration { get { throw null; } set { } }
        public System.Uri AgentEndpoint { get { throw null; } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity AgentIdentity { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel DefaultModel { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration IncidentManagementConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration KnowledgeGraphConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration LogApplicationInsightsConfiguration { get { throw null; } set { } }
        public System.Collections.Generic.IReadOnlyList<string> OutboundIPAddresses { get { throw null; } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState? PowerState { get { throw null; } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState? ProvisioningState { get { throw null; } }
        public string RunningState { get { throw null; } }
        public Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration SandboxConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel? UpgradeChannel { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier VnetSubnetResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AgentProvisioningState : System.IEquatable<Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AgentProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState InProgress { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState left, Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState left, Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AgentUpgradeChannel : System.IEquatable<Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AgentUpgradeChannel(string value) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel Preview { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel Stable { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel left, Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel right) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel left, Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ApplicationInsightsConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration>
    {
        public ApplicationInsightsConfiguration() { }
        public System.Guid? AppId { get { throw null; } set { } }
        public string ConnectionString { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class ArmAppServiceSreAgentModelFactory
    {
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration AgentActionConfiguration(Azure.Core.ResourceIdentifier identity = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentMode? mode = default(Azure.ResourceManager.AppService.SreAgent.Models.AgentMode?), Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel? accessLevel = default(Azure.ResourceManager.AppService.SreAgent.Models.AgentAccessLevel?)) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.AgentConnectorData AgentConnectorData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties properties = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProperties AgentConnectorProperties(System.Uri endpoint = null, string dataSource = null, Azure.Core.ResourceIdentifier identity = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState? provisioningState = default(Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState?), string deploymentError = null, System.Collections.Generic.IDictionary<string, System.BinaryData> extendedProperties = null, string dataConnectorType = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets AgentConnectorPropertiesWithSecrets(System.Uri endpoint = null, Azure.Core.ResourceIdentifier identity = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState? provisioningState = default(Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorProvisioningState?), string deploymentError = null, System.Collections.Generic.IDictionary<string, System.BinaryData> extendedProperties = null, string dataSource = null, string dataConnectorType = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorWithSecrets AgentConnectorWithSecrets(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentConnectorPropertiesWithSecrets properties = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity AgentIdentity(bool? isEnabled = default(bool?), System.Guid? clientId = default(System.Guid?), string initialSponsorGroupId = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration AgentIncidentManagementConfiguration(string type = null, string connectionName = null, System.Uri connectionUri = null, string connectionKey = null, string onBehalfOfUser = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration AgentKnowledgeGraphConfiguration(Azure.Core.ResourceIdentifier identity = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> managedResources = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties AgentPatchProperties(Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration knowledgeGraphConfiguration = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration actionConfiguration = null, Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration logApplicationInsightsConfiguration = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration incidentManagementConfiguration = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel? upgradeChannel = default(Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel?), string agentIdentityInitialSponsorGroupId = null, Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel defaultModel = null, Azure.Core.ResourceIdentifier vnetSubnetResourceId = null, Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration sandboxConfiguration = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties AgentProperties(Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState? provisioningState = default(Azure.ResourceManager.AppService.SreAgent.Models.AgentProvisioningState?), System.Uri agentEndpoint = null, System.Collections.Generic.IEnumerable<string> outboundIPAddresses = null, string runningState = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState? powerState = default(Azure.ResourceManager.AppService.SreAgent.Models.AgentPowerState?), Azure.ResourceManager.AppService.SreAgent.Models.AgentKnowledgeGraphConfiguration knowledgeGraphConfiguration = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentActionConfiguration actionConfiguration = null, Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration logApplicationInsightsConfiguration = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentIncidentManagementConfiguration incidentManagementConfiguration = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel? upgradeChannel = default(Azure.ResourceManager.AppService.SreAgent.Models.AgentUpgradeChannel?), Azure.ResourceManager.AppService.SreAgent.Models.AgentIdentity agentIdentity = null, Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel defaultModel = null, Azure.Core.ResourceIdentifier vnetSubnetResourceId = null, Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration sandboxConfiguration = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.ApplicationInsightsConfiguration ApplicationInsightsConfiguration(System.Guid? appId = default(System.Guid?), string connectionString = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration SandboxConfiguration(Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration egress = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification> packages = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration SandboxEgressConfiguration(Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode? mode = default(Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode?), bool? allowHttpMcpServerNetworkAccess = default(bool?), System.Collections.Generic.IEnumerable<string> allowedHosts = null, System.Collections.Generic.IEnumerable<string> allowedRegistries = null, System.Collections.Generic.IEnumerable<string> allowedCodeRepositories = null, Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration httpProxy = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration SandboxHttpProxyConfiguration(System.Uri httpUri = null, System.Uri httpsUri = null, System.Collections.Generic.IEnumerable<string> noProxy = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification SandboxPackageSpecification(string name = null, string version = null, Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager packageManager = default(Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager)) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.SreAgentData SreAgentData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.AppService.SreAgent.Models.AgentProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel SreAgentDefaultModel(string provider = null, string name = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch SreAgentPatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties properties = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel SupportedAgentModel(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties properties = null) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties SupportedAgentModelProperties(string providerName = null, string providerDisplayName = null, string modelName = null, string modelDisplayName = null, string multiplier = null, bool isDefault = false) { throw null; }
    }
    public partial class SandboxConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration>
    {
        public SandboxConfiguration() { }
        public Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration Egress { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification> Packages { get { throw null; } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SandboxEgressConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration>
    {
        public SandboxEgressConfiguration() { }
        public System.Collections.Generic.IList<string> AllowedCodeRepositories { get { throw null; } }
        public System.Collections.Generic.IList<string> AllowedHosts { get { throw null; } }
        public System.Collections.Generic.IList<string> AllowedRegistries { get { throw null; } }
        public bool? AllowHttpMcpServerNetworkAccess { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration HttpProxy { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode? Mode { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SandboxEgressMode : System.IEquatable<Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SandboxEgressMode(string value) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode AzureVNet { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode Limited { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode Unrestricted { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode left, Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode left, Azure.ResourceManager.AppService.SreAgent.Models.SandboxEgressMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SandboxHttpProxyConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration>
    {
        public SandboxHttpProxyConfiguration() { }
        public System.Uri HttpsUri { get { throw null; } set { } }
        public System.Uri HttpUri { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> NoProxy { get { throw null; } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxHttpProxyConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SandboxPackageManager : System.IEquatable<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SandboxPackageManager(string value) { throw null; }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager Npm { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager NuGet { get { throw null; } }
        public static Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager Pip { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager left, Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager right) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager left, Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SandboxPackageSpecification : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification>
    {
        public SandboxPackageSpecification(string name, Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager packageManager) { }
        public string Name { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageManager PackageManager { get { throw null; } set { } }
        public string Version { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SandboxPackageSpecification>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SreAgentDefaultModel : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel>
    {
        public SreAgentDefaultModel() { }
        public string Name { get { throw null; } set { } }
        public string Provider { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentDefaultModel>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SreAgentPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch>
    {
        public SreAgentPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.AppService.SreAgent.Models.AgentPatchProperties Properties { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SreAgentPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SupportedAgentModel : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel>
    {
        internal SupportedAgentModel() { }
        public Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModel>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SupportedAgentModelProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties>
    {
        internal SupportedAgentModelProperties() { }
        public bool IsDefault { get { throw null; } }
        public string ModelDisplayName { get { throw null; } }
        public string ModelName { get { throw null; } }
        public string Multiplier { get { throw null; } }
        public string ProviderDisplayName { get { throw null; } }
        public string ProviderName { get { throw null; } }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AppService.SreAgent.Models.SupportedAgentModelProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

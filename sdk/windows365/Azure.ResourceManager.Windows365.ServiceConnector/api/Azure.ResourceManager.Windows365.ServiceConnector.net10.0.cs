namespace Azure.ResourceManager.Windows365.ServiceConnector
{
    public partial class AzureResourceManagerWindows365ServiceConnectorContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerWindows365ServiceConnectorContext() { }
        public static Azure.ResourceManager.Windows365.ServiceConnector.AzureResourceManagerWindows365ServiceConnectorContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class ServiceConnectorCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>, System.Collections.IEnumerable
    {
        protected ServiceConnectorCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string serviceConnectorName, Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string serviceConnectorName, Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> Get(string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> GetAsync(string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> GetIfExists(string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> GetIfExistsAsync(string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ServiceConnectorData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>
    {
        public ServiceConnectorData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ServiceConnectorResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ServiceConnectorResource() { }
        public virtual Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string serviceConnectorName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> Update(Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> UpdateAsync(Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public static partial class Windows365ServiceConnectorExtensions
    {
        public static Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> GetServiceConnector(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> GetServiceConnectorAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource GetServiceConnectorResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorCollection GetServiceConnectors(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> GetServiceConnectors(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> GetServiceConnectorsAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Windows365.ServiceConnector.Mocking
{
    public partial class MockableWindows365ServiceConnectorArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableWindows365ServiceConnectorArmClient() { }
        public virtual Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource GetServiceConnectorResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableWindows365ServiceConnectorResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableWindows365ServiceConnectorResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> GetServiceConnector(string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource>> GetServiceConnectorAsync(string serviceConnectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorCollection GetServiceConnectors() { throw null; }
    }
    public partial class MockableWindows365ServiceConnectorSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableWindows365ServiceConnectorSubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> GetServiceConnectors(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorResource> GetServiceConnectorsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Windows365.ServiceConnector.Models
{
    public static partial class ArmWindows365ServiceConnectorModelFactory
    {
        public static Azure.ResourceManager.Windows365.ServiceConnector.ServiceConnectorData ServiceConnectorData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch ServiceConnectorPatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping> serviceConnectorUpdateTargetResourceIdentityMappings = null) { throw null; }
        public static Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties ServiceConnectorProperties(Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState? provisioningState = default(Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping> targetResourceIdentityMappings = null) { throw null; }
        public static Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping TargetResourceIdentityMapping(Azure.Core.ResourceIdentifier targetResourceId = null, System.Guid principalId = default(System.Guid)) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResourceProvisioningState : System.IEquatable<Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResourceProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState left, Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState left, Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ServiceConnectorPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch>
    {
        public ServiceConnectorPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping> ServiceConnectorUpdateTargetResourceIdentityMappings { get { throw null; } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ServiceConnectorProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties>
    {
        public ServiceConnectorProperties() { }
        public Azure.ResourceManager.Windows365.ServiceConnector.Models.ResourceProvisioningState? ProvisioningState { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping> TargetResourceIdentityMappings { get { throw null; } }
        protected virtual Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.ServiceConnectorProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TargetResourceIdentityMapping : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping>
    {
        public TargetResourceIdentityMapping(Azure.Core.ResourceIdentifier targetResourceId, System.Guid principalId) { }
        public System.Guid PrincipalId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier TargetResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Windows365.ServiceConnector.Models.TargetResourceIdentityMapping>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

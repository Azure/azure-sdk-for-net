namespace Azure.ResourceManager.AIGateway
{
    public partial class AIGatewayCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.AIGateway.AIGatewayResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.AIGateway.AIGatewayResource>, System.Collections.IEnumerable
    {
        protected AIGatewayCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AIGateway.AIGatewayResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string aiGatewayName, Azure.ResourceManager.AIGateway.AIGatewayData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AIGateway.AIGatewayResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string aiGatewayName, Azure.ResourceManager.AIGateway.AIGatewayData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AIGateway.AIGatewayResource> Get(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.AIGateway.AIGatewayResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.AIGateway.AIGatewayResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AIGateway.AIGatewayResource>> GetAsync(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.AIGateway.AIGatewayResource> GetIfExists(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.AIGateway.AIGatewayResource>> GetIfExistsAsync(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.AIGateway.AIGatewayResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.AIGateway.AIGatewayResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.AIGateway.AIGatewayResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.AIGateway.AIGatewayResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AIGatewayData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.AIGatewayData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.AIGatewayData>
    {
        public AIGatewayData(Azure.Core.AzureLocation location, Azure.ResourceManager.AIGateway.Models.AIGatewayProperties properties) { }
        public Azure.ETag? ETag { get { throw null; } }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.AIGatewayProperties Properties { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.AIGatewaySku Sku { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.AIGatewayData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.AIGatewayData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.AIGatewayData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.AIGatewayData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.AIGatewayData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.AIGatewayData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.AIGatewayData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class AIGatewayExtensions
    {
        public static Azure.Response<Azure.ResourceManager.AIGateway.AIGatewayResource> GetAIGateway(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AIGateway.AIGatewayResource>> GetAIGatewayAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.AIGateway.AIGatewayResource GetAIGatewayResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.AIGateway.AIGatewayCollection GetAIGateways(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.AIGateway.AIGatewayResource> GetAIGateways(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.AIGateway.AIGatewayResource> GetAIGatewaysAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AIGatewayResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.AIGatewayData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.AIGatewayData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AIGatewayResource() { }
        public virtual Azure.ResourceManager.AIGateway.AIGatewayData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string aiGatewayName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, Azure.ETag ifMatch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, Azure.ETag ifMatch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AIGateway.AIGatewayResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AIGateway.AIGatewayResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.AIGateway.AIGatewayData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.AIGatewayData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.AIGatewayData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.AIGatewayData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.AIGatewayData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.AIGatewayData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.AIGatewayData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AIGateway.AIGatewayResource> Update(Azure.WaitUntil waitUntil, Azure.ETag ifMatch, Azure.ResourceManager.AIGateway.Models.AIGatewayPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AIGateway.AIGatewayResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ETag ifMatch, Azure.ResourceManager.AIGateway.Models.AIGatewayPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AzureResourceManagerAIGatewayContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerAIGatewayContext() { }
        public static Azure.ResourceManager.AIGateway.AzureResourceManagerAIGatewayContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
}
namespace Azure.ResourceManager.AIGateway.Mocking
{
    public partial class MockableAIGatewayArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableAIGatewayArmClient() { }
        public virtual Azure.ResourceManager.AIGateway.AIGatewayResource GetAIGatewayResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableAIGatewayResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableAIGatewayResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.AIGateway.AIGatewayResource> GetAIGateway(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AIGateway.AIGatewayResource>> GetAIGatewayAsync(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.AIGateway.AIGatewayCollection GetAIGateways() { throw null; }
    }
    public partial class MockableAIGatewaySubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableAIGatewaySubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.AIGateway.AIGatewayResource> GetAIGateways(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.AIGateway.AIGatewayResource> GetAIGatewaysAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.AIGateway.Models
{
    public partial class AIGatewayPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewayPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewayPatch>
    {
        public AIGatewayPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch Sku { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.AIGateway.Models.AIGatewayPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AIGateway.Models.AIGatewayPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.Models.AIGatewayPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewayPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewayPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.Models.AIGatewayPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewayPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewayPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewayPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AIGatewayProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewayProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewayProperties>
    {
        public AIGatewayProperties() { }
        public Azure.Core.ResourceIdentifier BackendSubnetId { get { throw null; } set { } }
        public string FrontendDefaultHostname { get { throw null; } }
        public Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.AIGateway.Models.AIGatewayProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AIGateway.Models.AIGatewayProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.Models.AIGatewayProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewayProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewayProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.Models.AIGatewayProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewayProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewayProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewayProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AIGatewayProvisioningState : System.IEquatable<Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AIGatewayProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState left, Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState left, Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AIGatewaySku : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySku>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySku>
    {
        public AIGatewaySku(string name) { }
        public int? Capacity { get { throw null; } set { } }
        public string Family { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public string Size { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.AIGatewaySkuTier? Tier { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AIGateway.Models.AIGatewaySku JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AIGateway.Models.AIGatewaySku PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.Models.AIGatewaySku System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySku>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySku>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.Models.AIGatewaySku System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySku>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySku>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySku>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AIGatewaySkuPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch>
    {
        public AIGatewaySkuPatch() { }
        public int? Capacity { get { throw null; } set { } }
        public string Family { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public string Size { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.AIGatewaySkuTier? Tier { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public enum AIGatewaySkuTier
    {
        Free = 0,
        Basic = 1,
        Standard = 2,
        Premium = 3,
    }
    public static partial class ArmAIGatewayModelFactory
    {
        public static Azure.ResourceManager.AIGateway.AIGatewayData AIGatewayData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.AIGateway.Models.AIGatewayProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, Azure.ResourceManager.AIGateway.Models.AIGatewaySku sku = null, Azure.ETag? eTag = default(Azure.ETag?)) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.AIGatewayPatch AIGatewayPatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch sku = null) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.AIGatewayProperties AIGatewayProperties(Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState? provisioningState = default(Azure.ResourceManager.AIGateway.Models.AIGatewayProvisioningState?), string frontendDefaultHostname = null, Azure.Core.ResourceIdentifier backendSubnetId = null) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.AIGatewaySku AIGatewaySku(string name = null, Azure.ResourceManager.AIGateway.Models.AIGatewaySkuTier? tier = default(Azure.ResourceManager.AIGateway.Models.AIGatewaySkuTier?), string size = null, string family = null, int? capacity = default(int?)) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.AIGatewaySkuPatch AIGatewaySkuPatch(string name = null, Azure.ResourceManager.AIGateway.Models.AIGatewaySkuTier? tier = default(Azure.ResourceManager.AIGateway.Models.AIGatewaySkuTier?), string size = null, string family = null, int? capacity = default(int?)) { throw null; }
    }
}

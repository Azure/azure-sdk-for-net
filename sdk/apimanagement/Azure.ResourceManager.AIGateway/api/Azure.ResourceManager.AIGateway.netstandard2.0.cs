namespace Azure.ResourceManager.AIGateway
{
    public static partial class AIGatewayExtensions
    {
        public static Azure.Response<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> GetApiManagementAIGateway(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>> GetApiManagementAIGatewayAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource GetApiManagementAIGatewayResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.AIGateway.ApiManagementAIGatewayCollection GetApiManagementAIGateways(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> GetApiManagementAIGateways(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> GetApiManagementAIGatewaysAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class ApiManagementAIGatewayCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>, System.Collections.IEnumerable
    {
        protected ApiManagementAIGatewayCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string aiGatewayName, Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string aiGatewayName, Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> Get(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>> GetAsync(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> GetIfExists(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>> GetIfExistsAsync(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ApiManagementAIGatewayData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>
    {
        public ApiManagementAIGatewayData(Azure.Core.AzureLocation location, Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties properties) { }
        public Azure.ETag? ETag { get { throw null; } }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties Properties { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku Sku { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ApiManagementAIGatewayResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ApiManagementAIGatewayResource() { }
        public virtual Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string aiGatewayName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, Azure.ETag ifMatch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, Azure.ETag ifMatch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> Update(Azure.WaitUntil waitUntil, Azure.ETag ifMatch, Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ETag ifMatch, Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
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
        public virtual Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource GetApiManagementAIGatewayResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableAIGatewayResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableAIGatewayResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> GetApiManagementAIGateway(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource>> GetApiManagementAIGatewayAsync(string aiGatewayName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.AIGateway.ApiManagementAIGatewayCollection GetApiManagementAIGateways() { throw null; }
    }
    public partial class MockableAIGatewaySubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableAIGatewaySubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> GetApiManagementAIGateways(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.AIGateway.ApiManagementAIGatewayResource> GetApiManagementAIGatewaysAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.AIGateway.Models
{
    public partial class ApiManagementAIGatewayPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch>
    {
        public ApiManagementAIGatewayPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch Sku { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ApiManagementAIGatewayProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties>
    {
        public ApiManagementAIGatewayProperties() { }
        public Azure.Core.ResourceIdentifier BackendSubnetId { get { throw null; } set { } }
        public string FrontendDefaultHostname { get { throw null; } }
        public Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ApiManagementAIGatewayProvisioningState : System.IEquatable<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ApiManagementAIGatewayProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState left, Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState left, Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ApiManagementAIGatewaySku : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku>
    {
        public ApiManagementAIGatewaySku(string name) { }
        public int? Capacity { get { throw null; } set { } }
        public string Family { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public string Size { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuTier? Tier { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ApiManagementAIGatewaySkuPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch>
    {
        public ApiManagementAIGatewaySkuPatch() { }
        public int? Capacity { get { throw null; } set { } }
        public string Family { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public string Size { get { throw null; } set { } }
        public Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuTier? Tier { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public enum ApiManagementAIGatewaySkuTier
    {
        Free = 0,
        Basic = 1,
        Standard = 2,
        Premium = 3,
    }
    public static partial class ArmAIGatewayModelFactory
    {
        public static Azure.ResourceManager.AIGateway.ApiManagementAIGatewayData ApiManagementAIGatewayData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku sku = null, Azure.ETag? eTag = default(Azure.ETag?)) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayPatch ApiManagementAIGatewayPatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch sku = null) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProperties ApiManagementAIGatewayProperties(Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState? provisioningState = default(Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewayProvisioningState?), string frontendDefaultHostname = null, Azure.Core.ResourceIdentifier backendSubnetId = null) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySku ApiManagementAIGatewaySku(string name = null, Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuTier? tier = default(Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuTier?), string size = null, string family = null, int? capacity = default(int?)) { throw null; }
        public static Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuPatch ApiManagementAIGatewaySkuPatch(string name = null, Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuTier? tier = default(Azure.ResourceManager.AIGateway.Models.ApiManagementAIGatewaySkuTier?), string size = null, string family = null, int? capacity = default(int?)) { throw null; }
    }
}

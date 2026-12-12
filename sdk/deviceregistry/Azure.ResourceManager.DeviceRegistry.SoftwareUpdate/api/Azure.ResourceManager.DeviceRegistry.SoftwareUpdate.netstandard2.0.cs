namespace Azure.ResourceManager.DeviceRegistry.SoftwareUpdate
{
    public partial class AzureResourceManagerDeviceRegistrySoftwareUpdateContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerDeviceRegistrySoftwareUpdateContext() { }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.AzureResourceManagerDeviceRegistrySoftwareUpdateContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class DeviceRegistrySoftwareUpdateExtensions
    {
        public static Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult> CheckUpdateInstanceNameAvailability(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult>> CheckUpdateInstanceNameAvailabilityAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> GetUpdateInstance(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> GetUpdateInstanceAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource GetUpdateInstanceResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceCollection GetUpdateInstances(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> GetUpdateInstances(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> GetUpdateInstancesAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class UpdateInstanceCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>, System.Collections.IEnumerable
    {
        protected UpdateInstanceCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string updateInstanceName, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string updateInstanceName, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> Get(string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> GetAsync(string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> GetIfExists(string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> GetIfExistsAsync(string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class UpdateInstanceData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>
    {
        public UpdateInstanceData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UpdateInstanceResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected UpdateInstanceResource() { }
        public virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string updateInstanceName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Mocking
{
    public partial class MockableDeviceRegistrySoftwareUpdateArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableDeviceRegistrySoftwareUpdateArmClient() { }
        public virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource GetUpdateInstanceResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableDeviceRegistrySoftwareUpdateResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableDeviceRegistrySoftwareUpdateResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> GetUpdateInstance(string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource>> GetUpdateInstanceAsync(string updateInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceCollection GetUpdateInstances() { throw null; }
    }
    public partial class MockableDeviceRegistrySoftwareUpdateSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableDeviceRegistrySoftwareUpdateSubscriptionResource() { }
        public virtual Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult> CheckUpdateInstanceNameAvailability(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult>> CheckUpdateInstanceNameAvailabilityAsync(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> GetUpdateInstances(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceResource> GetUpdateInstancesAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models
{
    public partial class AccountLinking : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking>
    {
        internal AccountLinking() { }
        public Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState LinkingState { get { throw null; } }
        public Azure.Core.ResourceIdentifier NamespaceResourceId { get { throw null; } }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AccountLinkingState : System.IEquatable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AccountLinkingState(string value) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState InProgress { get { throw null; } }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState Orphaned { get { throw null; } }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState left, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState right) { throw null; }
        public static implicit operator Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState left, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public static partial class ArmDeviceRegistrySoftwareUpdateModelFactory
    {
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking AccountLinking(Azure.Core.ResourceIdentifier namespaceResourceId = null, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState linkingState = default(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinkingState)) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.UpdateInstanceData UpdateInstanceData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent UpdateInstanceNameAvailabilityContent(string name = null, Azure.Core.ResourceType? resourceType = default(Azure.Core.ResourceType?)) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult UpdateInstanceNameAvailabilityResult(bool? isNameAvailable = default(bool?), Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason? reason = default(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason?), string message = null) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch UpdateInstancePatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties UpdateInstanceProperties(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState? provisioningState = default(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState?), string serviceAddress = null, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking linking = null) { throw null; }
    }
    public partial class UpdateInstanceNameAvailabilityContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent>
    {
        public UpdateInstanceNameAvailabilityContent() { }
        public string Name { get { throw null; } set { } }
        public Azure.Core.ResourceType? ResourceType { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UpdateInstanceNameAvailabilityResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult>
    {
        internal UpdateInstanceNameAvailabilityResult() { }
        public bool? IsNameAvailable { get { throw null; } }
        public string Message { get { throw null; } }
        public Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason? Reason { get { throw null; } }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameAvailabilityResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct UpdateInstanceNameUnavailableReason : System.IEquatable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public UpdateInstanceNameUnavailableReason(string value) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason AlreadyExists { get { throw null; } }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason Invalid { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason left, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason right) { throw null; }
        public static implicit operator Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason left, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceNameUnavailableReason right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class UpdateInstancePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch>
    {
        public UpdateInstancePatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstancePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UpdateInstanceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties>
    {
        public UpdateInstanceProperties() { }
        public Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.AccountLinking Linking { get { throw null; } }
        public Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState? ProvisioningState { get { throw null; } }
        public string ServiceAddress { get { throw null; } }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct UpdateInstanceProvisioningState : System.IEquatable<Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public UpdateInstanceProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState Creating { get { throw null; } }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState left, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState left, Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models.UpdateInstanceProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
}

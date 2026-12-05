namespace Azure.ResourceManager.Compute.WorkloadManager
{
    public partial class AzureResourceManagerComputeWorkloadManagerContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerComputeWorkloadManagerContext() { }
        public static Azure.ResourceManager.Compute.WorkloadManager.AzureResourceManagerComputeWorkloadManagerContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class ComputeWorkloadManagerExtensions
    {
        public static Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource GetRuntimeBindingResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource GetRuntimeLinkResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource GetWorkloadCapabilityResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> GetWorkloadSpace(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> GetWorkloadSpaceAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource GetWorkloadSpaceResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceCollection GetWorkloadSpaces(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> GetWorkloadSpaces(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> GetWorkloadSpacesAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class RuntimeBindingCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>, System.Collections.IEnumerable
    {
        protected RuntimeBindingCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string bindingName, Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string bindingName, Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string bindingName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string bindingName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> Get(string bindingName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>> GetAsync(string bindingName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> GetIfExists(string bindingName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>> GetIfExistsAsync(string bindingName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class RuntimeBindingData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>
    {
        public RuntimeBindingData(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties properties, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind kind) { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind Kind { get { throw null; } set { } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RuntimeBindingResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected RuntimeBindingResource() { }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string spaceName, string bindingName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class RuntimeLinkCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>, System.Collections.IEnumerable
    {
        protected RuntimeLinkCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string linkName, Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string linkName, Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string linkName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string linkName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> Get(string linkName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>> GetAsync(string linkName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> GetIfExists(string linkName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>> GetIfExistsAsync(string linkName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class RuntimeLinkData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>
    {
        public RuntimeLinkData(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties properties) { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RuntimeLinkResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected RuntimeLinkResource() { }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string spaceName, string linkName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class WorkloadCapabilityCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>, System.Collections.IEnumerable
    {
        protected WorkloadCapabilityCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string capabilityName, Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string capabilityName, Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string capabilityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string capabilityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> Get(string capabilityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>> GetAsync(string capabilityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> GetIfExists(string capabilityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>> GetIfExistsAsync(string capabilityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class WorkloadCapabilityData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>
    {
        public WorkloadCapabilityData(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties properties, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind kind) { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind Kind { get { throw null; } set { } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WorkloadCapabilityResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected WorkloadCapabilityResource() { }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string spaceName, string capabilityName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class WorkloadSpaceCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>, System.Collections.IEnumerable
    {
        protected WorkloadSpaceCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string spaceName, Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string spaceName, Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> Get(string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> GetAsync(string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> GetIfExists(string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> GetIfExistsAsync(string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class WorkloadSpaceData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>
    {
        public WorkloadSpaceData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WorkloadSpaceResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected WorkloadSpaceResource() { }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string spaceName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource> GetRuntimeBinding(string bindingName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource>> GetRuntimeBindingAsync(string bindingName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingCollection GetRuntimeBindings() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource> GetRuntimeLink(string linkName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource>> GetRuntimeLinkAsync(string linkName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkCollection GetRuntimeLinks() { throw null; }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityCollection GetWorkloadCapabilities() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource> GetWorkloadCapability(string capabilityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource>> GetWorkloadCapabilityAsync(string capabilityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Compute.WorkloadManager.Mocking
{
    public partial class MockableComputeWorkloadManagerArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableComputeWorkloadManagerArmClient() { }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingResource GetRuntimeBindingResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkResource GetRuntimeLinkResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityResource GetWorkloadCapabilityResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource GetWorkloadSpaceResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableComputeWorkloadManagerResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableComputeWorkloadManagerResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> GetWorkloadSpace(string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource>> GetWorkloadSpaceAsync(string spaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceCollection GetWorkloadSpaces() { throw null; }
    }
    public partial class MockableComputeWorkloadManagerSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableComputeWorkloadManagerSubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> GetWorkloadSpaces(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceResource> GetWorkloadSpacesAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Compute.WorkloadManager.Models
{
    public static partial class ArmComputeWorkloadManagerModelFactory
    {
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties CapabilityUpdateProperties(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy? versionPolicy = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting> settings = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity ExecutionIdentity(string provisioningMode = null, Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope scope = default(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope)) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties ManagedRuntimeBindingProperties(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? provisioningState = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState?), Azure.Core.ResourceIdentifier providerResourceId = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState? state = default(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState?), Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership? ownership = default(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership?), string message = null, Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity executionIdentity = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile networkProfile = null, Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile managedProfile = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile ManagedRuntimeProfile(string offering = null, string provider = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity ReferencedExecutionIdentity(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope scope = default(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope), Azure.Core.ResourceIdentifier userAssignedIdentityResourceId = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties ReferencedRuntimeBindingProperties(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? provisioningState = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState?), Azure.Core.ResourceIdentifier providerResourceId = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState? state = default(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState?), Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership? ownership = default(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership?), string message = null, Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity executionIdentity = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile networkProfile = null, Azure.Core.ResourceIdentifier resourceId = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.RuntimeBindingData RuntimeBindingData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties properties = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind kind = default(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind)) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch RuntimeBindingPatch(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties RuntimeBindingProperties(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? provisioningState = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState?), Azure.Core.ResourceIdentifier providerResourceId = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState? state = default(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState?), Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership? ownership = default(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership?), string message = null, string provisioningMode = null, Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity executionIdentity = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile networkProfile = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties RuntimeBindingUpdateProperties(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope? executionIdentityScope = default(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope?), Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile networkProfile = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile RuntimeLinkCapacityProfile(int minimumNodes = 0, int maximumNodes = 0) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch RuntimeLinkCapacityProfilePatch(int? minimumNodes = default(int?), int? maximumNodes = default(int?)) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.RuntimeLinkData RuntimeLinkData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch RuntimeLinkPatch(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch runtimeLinkUpdateCapacityProfile = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties RuntimeLinkProperties(Azure.Core.ResourceIdentifier orchestratorBindingResourceId = null, Azure.Core.ResourceIdentifier executionBindingResourceId = null, Azure.Core.ResourceIdentifier subnetResourceId = null, Azure.Core.ResourceIdentifier integrationManagedIdentityResourceId = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile capacityProfile = null, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? provisioningState = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState?), Azure.Core.ResourceIdentifier providerResourceId = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState? state = default(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState?), string message = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile RuntimeNetworkProfile(Azure.Core.ResourceIdentifier subnetResourceId = null, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode? egressMode = default(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode?)) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity ServiceManagedExecutionIdentity(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope scope = default(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope), Azure.Core.ResourceIdentifier userAssignedIdentityResourceId = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity SystemAssignedServiceIdentity(System.Guid? principalId = default(System.Guid?), System.Guid? tenantId = default(System.Guid?), Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType type = default(Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType)) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.WorkloadCapabilityData WorkloadCapabilityData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties properties = null, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind kind = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind)) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch WorkloadCapabilityPatch(Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties WorkloadCapabilityProperties(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy? versionPolicy = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting> settings = null, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? provisioningState = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState?), Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState? state = default(Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState?), string message = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting WorkloadCapabilitySetting(string name = null, string value = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus WorkloadSpaceAggregateOperationStatus(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus kubernetesBinding = null, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus serverlessBinding = null, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus runtimeLink = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus> capabilities = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus WorkloadSpaceCapabilityDependencyStatus(string name = null, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState state = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState), string message = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.WorkloadSpaceData WorkloadSpaceData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties properties = null, Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus WorkloadSpaceDependencyStatus(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState state = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState), Azure.Core.ResourceIdentifier providerResourceId = null, string message = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch WorkloadSpacePatch(Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity identity = null, System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties WorkloadSpaceProperties(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? provisioningState = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState?), Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState? state = default(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState?), Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus operationStatus = null) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CapabilityState : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CapabilityState(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState Failed { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState Pending { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState Ready { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState left, Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState left, Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CapabilityUpdateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties>
    {
        public CapabilityUpdateProperties() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting> Settings { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy? VersionPolicy { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class ExecutionIdentity : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity>
    {
        internal ExecutionIdentity() { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope Scope { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ExecutionIdentityScope : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ExecutionIdentityScope(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope SandboxGroup { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope left, Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope left, Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ManagedRuntimeBindingProperties : Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties>
    {
        public ManagedRuntimeBindingProperties(Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile managedProfile) { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile ManagedProfile { get { throw null; } set { } }
        protected override Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeBindingProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ManagedRuntimeProfile : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile>
    {
        public ManagedRuntimeProfile() { }
        public string Offering { get { throw null; } set { } }
        public string Provider { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ManagedRuntimeProfile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ReferencedExecutionIdentity : Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity>
    {
        public ReferencedExecutionIdentity(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope scope, Azure.Core.ResourceIdentifier userAssignedIdentityResourceId) { }
        public Azure.Core.ResourceIdentifier UserAssignedIdentityResourceId { get { throw null; } set { } }
        protected override Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedExecutionIdentity>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ReferencedRuntimeBindingProperties : Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties>
    {
        public ReferencedRuntimeBindingProperties(Azure.Core.ResourceIdentifier resourceId) { }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } set { } }
        protected override Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ReferencedRuntimeBindingProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RuntimeBindingKind : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RuntimeBindingKind(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind Kubernetes { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind ServerlessContainers { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind left, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind left, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RuntimeBindingPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch>
    {
        public RuntimeBindingPatch() { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class RuntimeBindingProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties>
    {
        internal RuntimeBindingProperties() { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity ExecutionIdentity { get { throw null; } set { } }
        public string Message { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile NetworkProfile { get { throw null; } set { } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership? Ownership { get { throw null; } }
        public Azure.Core.ResourceIdentifier ProviderResourceId { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState? State { get { throw null; } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RuntimeBindingUpdateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties>
    {
        public RuntimeBindingUpdateProperties() { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope? ExecutionIdentityScope { get { throw null; } set { } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile NetworkProfile { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeBindingUpdateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RuntimeEgressMode : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RuntimeEgressMode(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode CustomerManaged { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode ServiceManaged { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode left, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode left, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RuntimeLinkCapacityProfile : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile>
    {
        public RuntimeLinkCapacityProfile(int minimumNodes, int maximumNodes) { }
        public int MaximumNodes { get { throw null; } set { } }
        public int MinimumNodes { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RuntimeLinkCapacityProfilePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch>
    {
        public RuntimeLinkCapacityProfilePatch() { }
        public int? MaximumNodes { get { throw null; } set { } }
        public int? MinimumNodes { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RuntimeLinkPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch>
    {
        public RuntimeLinkPatch() { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfilePatch RuntimeLinkUpdateCapacityProfile { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RuntimeLinkProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties>
    {
        public RuntimeLinkProperties(Azure.Core.ResourceIdentifier orchestratorBindingResourceId) { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkCapacityProfile CapacityProfile { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ExecutionBindingResourceId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier IntegrationManagedIdentityResourceId { get { throw null; } set { } }
        public string Message { get { throw null; } }
        public Azure.Core.ResourceIdentifier OrchestratorBindingResourceId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ProviderResourceId { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState? State { get { throw null; } }
        public Azure.Core.ResourceIdentifier SubnetResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeLinkProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RuntimeNetworkProfile : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile>
    {
        public RuntimeNetworkProfile() { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeEgressMode? EgressMode { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier SubnetResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeNetworkProfile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RuntimeOwnership : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RuntimeOwnership(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership Created { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership Referenced { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership left, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership left, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeOwnership right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RuntimeState : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RuntimeState(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState Failed { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState Pending { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState Ready { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState left, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState left, Azure.ResourceManager.Compute.WorkloadManager.Models.RuntimeState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ServiceManagedExecutionIdentity : Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity>
    {
        public ServiceManagedExecutionIdentity(Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentityScope scope) { }
        public Azure.Core.ResourceIdentifier UserAssignedIdentityResourceId { get { throw null; } }
        protected override Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.Compute.WorkloadManager.Models.ExecutionIdentity PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.ServiceManagedExecutionIdentity>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SystemAssignedServiceIdentity : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity>
    {
        public SystemAssignedServiceIdentity(Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType type) { }
        public System.Guid? PrincipalId { get { throw null; } }
        public System.Guid? TenantId { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType Type { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SystemAssignedServiceIdentityType : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SystemAssignedServiceIdentityType(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType None { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType SystemAssigned { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType left, Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType left, Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentityType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WorkloadCapabilityKind : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WorkloadCapabilityKind(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind AgentSandbox { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind PodSnapshotRestore { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WorkloadCapabilityPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch>
    {
        public WorkloadCapabilityPatch() { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityUpdateProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WorkloadCapabilityProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties>
    {
        public WorkloadCapabilityProperties() { }
        public string Message { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? ProvisioningState { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting> Settings { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.CapabilityState? State { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy? VersionPolicy { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WorkloadCapabilitySetting : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting>
    {
        public WorkloadCapabilitySetting(string name, string value) { }
        public string Name { get { throw null; } set { } }
        public string Value { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilitySetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WorkloadCapabilityVersionPolicy : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WorkloadCapabilityVersionPolicy(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy ServiceManaged { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadCapabilityVersionPolicy right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WorkloadManagerProvisioningState : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WorkloadManagerProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WorkloadSpaceAggregateOperationStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus>
    {
        internal WorkloadSpaceAggregateOperationStatus() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus> Capabilities { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus KubernetesBinding { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus RuntimeLink { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus ServerlessBinding { get { throw null; } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WorkloadSpaceCapabilityDependencyStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus>
    {
        internal WorkloadSpaceCapabilityDependencyStatus() { }
        public string Message { get { throw null; } }
        public string Name { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState State { get { throw null; } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceCapabilityDependencyStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WorkloadSpaceDependencyState : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WorkloadSpaceDependencyState(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState Failed { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState InProgress { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState NotRequested { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState Pending { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WorkloadSpaceDependencyStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus>
    {
        internal WorkloadSpaceDependencyStatus() { }
        public string Message { get { throw null; } }
        public Azure.Core.ResourceIdentifier ProviderResourceId { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyState State { get { throw null; } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceDependencyStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WorkloadSpacePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch>
    {
        public WorkloadSpacePatch() { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.SystemAssignedServiceIdentity Identity { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpacePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WorkloadSpaceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties>
    {
        public WorkloadSpaceProperties() { }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceAggregateOperationStatus OperationStatus { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadManagerProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState? State { get { throw null; } }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WorkloadSpaceState : System.IEquatable<Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WorkloadSpaceState(string value) { throw null; }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState Failed { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState PendingConfiguration { get { throw null; } }
        public static Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState Ready { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState left, Azure.ResourceManager.Compute.WorkloadManager.Models.WorkloadSpaceState right) { throw null; }
        public override string ToString() { throw null; }
    }
}

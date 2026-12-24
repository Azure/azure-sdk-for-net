namespace Azure.ResourceManager.FoundryLocal
{
    public partial class AzureResourceManagerFoundryLocalContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerFoundryLocalContext() { }
        public static Azure.ResourceManager.FoundryLocal.AzureResourceManagerFoundryLocalContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class FoundryLocalExtensions
    {
        public static Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource GetFoundryLocalModelDeploymentResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> GetFoundryLocalModelsService(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> GetFoundryLocalModelsServiceAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource GetFoundryLocalModelsServiceResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceCollection GetFoundryLocalModelsServices(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> GetFoundryLocalModelsServices(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> GetFoundryLocalModelsServicesAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class FoundryLocalModelDeploymentCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>, System.Collections.IEnumerable
    {
        protected FoundryLocalModelDeploymentCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string modelDeploymentName, Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string modelDeploymentName, Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string modelDeploymentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string modelDeploymentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> Get(string modelDeploymentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>> GetAsync(string modelDeploymentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> GetIfExists(string modelDeploymentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>> GetIfExistsAsync(string modelDeploymentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class FoundryLocalModelDeploymentData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>
    {
        public FoundryLocalModelDeploymentData(Azure.Core.AzureLocation location, Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties properties, Azure.ResourceManager.Resources.Models.ExtendedLocation extendedLocation) { }
        public Azure.ResourceManager.Resources.Models.ExtendedLocation ExtendedLocation { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FoundryLocalModelDeploymentResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected FoundryLocalModelDeploymentResource() { }
        public virtual Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string modelsServiceName, string modelDeploymentName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class FoundryLocalModelsServiceCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>, System.Collections.IEnumerable
    {
        protected FoundryLocalModelsServiceCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string modelsServiceName, Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string modelsServiceName, Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> Get(string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> GetAsync(string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> GetIfExists(string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> GetIfExistsAsync(string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class FoundryLocalModelsServiceData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>
    {
        public FoundryLocalModelsServiceData(Azure.Core.AzureLocation location, Azure.ResourceManager.Resources.Models.ExtendedLocation extendedLocation) { }
        public Azure.ResourceManager.Resources.Models.ExtendedLocation ExtendedLocation { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FoundryLocalModelsServiceResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected FoundryLocalModelsServiceResource() { }
        public virtual Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string modelsServiceName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource> GetFoundryLocalModelDeployment(string modelDeploymentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource>> GetFoundryLocalModelDeploymentAsync(string modelDeploymentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentCollection GetFoundryLocalModelDeployments() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.FoundryLocal.Mocking
{
    public partial class MockableFoundryLocalArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableFoundryLocalArmClient() { }
        public virtual Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentResource GetFoundryLocalModelDeploymentResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource GetFoundryLocalModelsServiceResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableFoundryLocalResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableFoundryLocalResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> GetFoundryLocalModelsService(string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource>> GetFoundryLocalModelsServiceAsync(string modelsServiceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceCollection GetFoundryLocalModelsServices() { throw null; }
    }
    public partial class MockableFoundryLocalSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableFoundryLocalSubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> GetFoundryLocalModelsServices(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceResource> GetFoundryLocalModelsServicesAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.FoundryLocal.Models
{
    public static partial class ArmFoundryLocalModelFactory
    {
        public static Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource AzureMLCustomModelSource(string assetId = null, string registry = null, string modelName = null, string modelVersion = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.CatalogModel CatalogModel(string assetId = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.CustomModel CustomModel(string task = null, Azure.ResourceManager.FoundryLocal.Models.CustomModelSource source = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.CustomModelSource CustomModelSource(string kind = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.DeploymentModel DeploymentModel(string kind = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration EndpointConfiguration(Azure.ResourceManager.FoundryLocal.Models.EndpointExposure? exposure = default(Azure.ResourceManager.FoundryLocal.Models.EndpointExposure?), string host = null, string path = null, string rewritePath = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate EndpointConfigurationUpdate(Azure.ResourceManager.FoundryLocal.Models.EndpointExposure? exposure = default(Azure.ResourceManager.FoundryLocal.Models.EndpointExposure?), string host = null, string path = null, string rewritePath = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.FoundryLocalModelDeploymentData FoundryLocalModelDeploymentData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties properties = null, Azure.ResourceManager.Resources.Models.ExtendedLocation extendedLocation = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch FoundryLocalModelDeploymentPatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties FoundryLocalModelDeploymentProperties(Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState? provisioningState = default(Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState?), Azure.ResourceManager.FoundryLocal.Models.DeploymentModel model = null, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType? compute = default(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType?), Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType? workloadType = default(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType?), Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType? runtime = default(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType?), string displayName = null, int? replicas = default(int?), Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration vllmConfiguration = null, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements resources = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.FoundryLocal.Models.Toleration> tolerations = null, System.Collections.Generic.IDictionary<string, string> nodeSelector = null, Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration endpoint = null, Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus status = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus FoundryLocalModelDeploymentStatus(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase? phase = default(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase?), string message = null, System.Uri endpointUri = null, int? readyReplicas = default(int?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition> conditions = null, Azure.ResourceManager.FoundryLocal.Models.ResolvedModel resolvedModel = null, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType? effectiveCompute = default(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType?), Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType? effectiveRuntime = default(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType?), System.DateTimeOffset? lastObservedOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.FoundryLocalModelsServiceData FoundryLocalModelsServiceData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties properties = null, Azure.ResourceManager.Resources.Models.ExtendedLocation extendedLocation = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch FoundryLocalModelsServicePatch(System.Collections.Generic.IDictionary<string, string> tags = null, string displayName = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties FoundryLocalModelsServiceProperties(string displayName = null, Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState? provisioningState = default(Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState?), string statusMessage = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.MaasModel MaasModel(Azure.ResourceManager.FoundryLocal.Models.MaasFormat format = default(Azure.ResourceManager.FoundryLocal.Models.MaasFormat), string modelName = null, string modelVersion = null, string backendName = null, string maasDeploymentName = null, Azure.ResourceManager.FoundryLocal.Models.MaasSku sku = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.MaasSku MaasSku(string name = null, int capacity = 0) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition ModelDeploymentCondition(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType type = default(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType), Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus status = default(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus), string reason = null, string message = null, System.DateTimeOffset? lastTransitionOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources ModelDeploymentRequestedResources(string cpu = null, string memory = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits ModelDeploymentResourceLimits(string cpu = null, string memory = null, int? gpu = default(int?)) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements ModelDeploymentResourceRequirements(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources requests = null, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits limits = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties ModelDeploymentUpdateProperties(string displayName = null, int? replicas = default(int?), Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration vllmConfiguration = null, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements resources = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.FoundryLocal.Models.Toleration> tolerations = null, System.Collections.Generic.IDictionary<string, string> nodeSelector = null, Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate endpoint = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ResolvedModel ResolvedModel(string name = null, string variant = null, string assetId = null) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.Toleration Toleration(string key = null, Azure.ResourceManager.FoundryLocal.Models.TolerationOperator @operator = default(Azure.ResourceManager.FoundryLocal.Models.TolerationOperator), string value = null, Azure.ResourceManager.FoundryLocal.Models.TolerationEffect effect = default(Azure.ResourceManager.FoundryLocal.Models.TolerationEffect), System.TimeSpan? tolerationDuration = default(System.TimeSpan?)) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration VllmConfiguration(int? modelCacheStorageInGiB = default(int?), bool? isEppEnabled = default(bool?)) { throw null; }
    }
    public partial class AzureMLCustomModelSource : Azure.ResourceManager.FoundryLocal.Models.CustomModelSource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource>
    {
        public AzureMLCustomModelSource() { }
        public string AssetId { get { throw null; } set { } }
        public string ModelName { get { throw null; } set { } }
        public string ModelVersion { get { throw null; } set { } }
        public string Registry { get { throw null; } set { } }
        protected override Azure.ResourceManager.FoundryLocal.Models.CustomModelSource JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.FoundryLocal.Models.CustomModelSource PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.AzureMLCustomModelSource>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CatalogModel : Azure.ResourceManager.FoundryLocal.Models.DeploymentModel, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.CatalogModel>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CatalogModel>
    {
        public CatalogModel(string assetId) { }
        public string AssetId { get { throw null; } set { } }
        protected override Azure.ResourceManager.FoundryLocal.Models.DeploymentModel JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.FoundryLocal.Models.DeploymentModel PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.CatalogModel System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.CatalogModel>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.CatalogModel>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.CatalogModel System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CatalogModel>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CatalogModel>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CatalogModel>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CustomModel : Azure.ResourceManager.FoundryLocal.Models.DeploymentModel, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.CustomModel>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CustomModel>
    {
        public CustomModel(Azure.ResourceManager.FoundryLocal.Models.CustomModelSource source) { }
        public Azure.ResourceManager.FoundryLocal.Models.CustomModelSource Source { get { throw null; } set { } }
        public string Task { get { throw null; } set { } }
        protected override Azure.ResourceManager.FoundryLocal.Models.DeploymentModel JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.FoundryLocal.Models.DeploymentModel PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.CustomModel System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.CustomModel>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.CustomModel>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.CustomModel System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CustomModel>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CustomModel>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CustomModel>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class CustomModelSource : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.CustomModelSource>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CustomModelSource>
    {
        internal CustomModelSource() { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.CustomModelSource JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.CustomModelSource PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.CustomModelSource System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.CustomModelSource>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.CustomModelSource>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.CustomModelSource System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CustomModelSource>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CustomModelSource>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.CustomModelSource>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class DeploymentModel : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.DeploymentModel>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.DeploymentModel>
    {
        internal DeploymentModel() { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.DeploymentModel JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.DeploymentModel PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.DeploymentModel System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.DeploymentModel>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.DeploymentModel>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.DeploymentModel System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.DeploymentModel>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.DeploymentModel>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.DeploymentModel>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EndpointConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration>
    {
        public EndpointConfiguration() { }
        public Azure.ResourceManager.FoundryLocal.Models.EndpointExposure? Exposure { get { throw null; } set { } }
        public string Host { get { throw null; } set { } }
        public string Path { get { throw null; } set { } }
        public string RewritePath { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EndpointConfigurationUpdate : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate>
    {
        public EndpointConfigurationUpdate() { }
        public Azure.ResourceManager.FoundryLocal.Models.EndpointExposure? Exposure { get { throw null; } set { } }
        public string Host { get { throw null; } set { } }
        public string Path { get { throw null; } set { } }
        public string RewritePath { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EndpointExposure : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.EndpointExposure>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EndpointExposure(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.EndpointExposure External { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.EndpointExposure Internal { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.EndpointExposure None { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.EndpointExposure other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.EndpointExposure left, Azure.ResourceManager.FoundryLocal.Models.EndpointExposure right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.EndpointExposure (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.EndpointExposure? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.EndpointExposure left, Azure.ResourceManager.FoundryLocal.Models.EndpointExposure right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class FoundryLocalModelDeploymentPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch>
    {
        public FoundryLocalModelDeploymentPatch() { }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties Properties { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FoundryLocalModelDeploymentProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties>
    {
        public FoundryLocalModelDeploymentProperties(Azure.ResourceManager.FoundryLocal.Models.DeploymentModel model) { }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType? Compute { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.EndpointConfiguration Endpoint { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.DeploymentModel Model { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> NodeSelector { get { throw null; } }
        public Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState? ProvisioningState { get { throw null; } }
        public int? Replicas { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements Resources { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType? Runtime { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus Status { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.FoundryLocal.Models.Toleration> Tolerations { get { throw null; } }
        public Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration VllmConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType? WorkloadType { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FoundryLocalModelDeploymentStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus>
    {
        internal FoundryLocalModelDeploymentStatus() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition> Conditions { get { throw null; } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType? EffectiveCompute { get { throw null; } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType? EffectiveRuntime { get { throw null; } }
        public System.Uri EndpointUri { get { throw null; } }
        public System.DateTimeOffset? LastObservedOn { get { throw null; } }
        public string Message { get { throw null; } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase? Phase { get { throw null; } }
        public int? ReadyReplicas { get { throw null; } }
        public Azure.ResourceManager.FoundryLocal.Models.ResolvedModel ResolvedModel { get { throw null; } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelDeploymentStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FoundryLocalModelsServicePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch>
    {
        public FoundryLocalModelsServicePatch() { }
        public string DisplayName { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServicePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FoundryLocalModelsServiceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties>
    {
        public FoundryLocalModelsServiceProperties() { }
        public string DisplayName { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState? ProvisioningState { get { throw null; } }
        public string StatusMessage { get { throw null; } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalModelsServiceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct FoundryLocalProvisioningState : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public FoundryLocalProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState left, Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState left, Azure.ResourceManager.FoundryLocal.Models.FoundryLocalProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MaasFormat : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.MaasFormat>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MaasFormat(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.MaasFormat OpenAI { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.MaasFormat other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.MaasFormat left, Azure.ResourceManager.FoundryLocal.Models.MaasFormat right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.MaasFormat (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.MaasFormat? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.MaasFormat left, Azure.ResourceManager.FoundryLocal.Models.MaasFormat right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class MaasModel : Azure.ResourceManager.FoundryLocal.Models.DeploymentModel, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.MaasModel>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.MaasModel>
    {
        public MaasModel(Azure.ResourceManager.FoundryLocal.Models.MaasFormat format, string modelName, string modelVersion, string backendName, string maasDeploymentName, Azure.ResourceManager.FoundryLocal.Models.MaasSku sku) { }
        public string BackendName { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.MaasFormat Format { get { throw null; } set { } }
        public string MaasDeploymentName { get { throw null; } set { } }
        public string ModelName { get { throw null; } set { } }
        public string ModelVersion { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.MaasSku Sku { get { throw null; } set { } }
        protected override Azure.ResourceManager.FoundryLocal.Models.DeploymentModel JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.FoundryLocal.Models.DeploymentModel PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.MaasModel System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.MaasModel>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.MaasModel>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.MaasModel System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.MaasModel>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.MaasModel>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.MaasModel>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MaasSku : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.MaasSku>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.MaasSku>
    {
        public MaasSku(string name, int capacity) { }
        public int Capacity { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.MaasSku JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.MaasSku PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.MaasSku System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.MaasSku>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.MaasSku>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.MaasSku System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.MaasSku>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.MaasSku>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.MaasSku>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ModelDeploymentComputeType : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ModelDeploymentComputeType(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType Cpu { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType Gpu { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentComputeType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ModelDeploymentCondition : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition>
    {
        internal ModelDeploymentCondition() { }
        public System.DateTimeOffset? LastTransitionOn { get { throw null; } }
        public string Message { get { throw null; } }
        public string Reason { get { throw null; } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus Status { get { throw null; } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType Type { get { throw null; } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentCondition>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ModelDeploymentConditionStatus : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ModelDeploymentConditionStatus(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus False { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus True { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ModelDeploymentConditionType : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ModelDeploymentConditionType(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType Available { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType Degraded { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType Progressing { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentConditionType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ModelDeploymentPhase : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ModelDeploymentPhase(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase Creating { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase Error { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase Pending { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase Running { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase Starting { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase Terminating { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentPhase right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ModelDeploymentRequestedResources : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources>
    {
        public ModelDeploymentRequestedResources() { }
        public string Cpu { get { throw null; } set { } }
        public string Memory { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ModelDeploymentResourceLimits : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits>
    {
        public ModelDeploymentResourceLimits() { }
        public string Cpu { get { throw null; } set { } }
        public int? Gpu { get { throw null; } set { } }
        public string Memory { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ModelDeploymentResourceRequirements : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements>
    {
        public ModelDeploymentResourceRequirements() { }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceLimits Limits { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRequestedResources Requests { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ModelDeploymentRuntimeType : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ModelDeploymentRuntimeType(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType Maas { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType OnnxGenAI { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType Vllm { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentRuntimeType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ModelDeploymentUpdateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties>
    {
        public ModelDeploymentUpdateProperties() { }
        public string DisplayName { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.EndpointConfigurationUpdate Endpoint { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> NodeSelector { get { throw null; } }
        public int? Replicas { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentResourceRequirements Resources { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.FoundryLocal.Models.Toleration> Tolerations { get { throw null; } }
        public Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration VllmConfiguration { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentUpdateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ModelDeploymentWorkloadType : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ModelDeploymentWorkloadType(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType Generative { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType Predictive { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType left, Azure.ResourceManager.FoundryLocal.Models.ModelDeploymentWorkloadType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResolvedModel : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ResolvedModel>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ResolvedModel>
    {
        internal ResolvedModel() { }
        public string AssetId { get { throw null; } }
        public string Name { get { throw null; } }
        public string Variant { get { throw null; } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ResolvedModel JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.ResolvedModel PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.ResolvedModel System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ResolvedModel>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.ResolvedModel>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.ResolvedModel System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ResolvedModel>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ResolvedModel>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.ResolvedModel>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class Toleration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.Toleration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.Toleration>
    {
        public Toleration(string key, Azure.ResourceManager.FoundryLocal.Models.TolerationOperator @operator, Azure.ResourceManager.FoundryLocal.Models.TolerationEffect effect) { }
        public Azure.ResourceManager.FoundryLocal.Models.TolerationEffect Effect { get { throw null; } set { } }
        public string Key { get { throw null; } set { } }
        public Azure.ResourceManager.FoundryLocal.Models.TolerationOperator Operator { get { throw null; } set { } }
        public System.TimeSpan? TolerationDuration { get { throw null; } set { } }
        public string Value { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.Toleration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.Toleration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.Toleration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.Toleration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.Toleration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.Toleration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.Toleration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.Toleration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.Toleration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TolerationEffect : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.TolerationEffect>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TolerationEffect(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.TolerationEffect NoExecute { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.TolerationEffect NoSchedule { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.TolerationEffect PreferNoSchedule { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.TolerationEffect other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.TolerationEffect left, Azure.ResourceManager.FoundryLocal.Models.TolerationEffect right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.TolerationEffect (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.TolerationEffect? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.TolerationEffect left, Azure.ResourceManager.FoundryLocal.Models.TolerationEffect right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TolerationOperator : System.IEquatable<Azure.ResourceManager.FoundryLocal.Models.TolerationOperator>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TolerationOperator(string value) { throw null; }
        public static Azure.ResourceManager.FoundryLocal.Models.TolerationOperator Equal { get { throw null; } }
        public static Azure.ResourceManager.FoundryLocal.Models.TolerationOperator Exists { get { throw null; } }
        public bool Equals(Azure.ResourceManager.FoundryLocal.Models.TolerationOperator other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.FoundryLocal.Models.TolerationOperator left, Azure.ResourceManager.FoundryLocal.Models.TolerationOperator right) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.TolerationOperator (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.FoundryLocal.Models.TolerationOperator? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.FoundryLocal.Models.TolerationOperator left, Azure.ResourceManager.FoundryLocal.Models.TolerationOperator right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class VllmConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration>
    {
        public VllmConfiguration() { }
        public bool? IsEppEnabled { get { throw null; } set { } }
        public int? ModelCacheStorageInGiB { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.FoundryLocal.Models.VllmConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

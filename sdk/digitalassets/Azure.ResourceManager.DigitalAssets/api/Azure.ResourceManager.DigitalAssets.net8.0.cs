namespace Azure.ResourceManager.DigitalAssets
{
    public partial class AzureResourceManagerDigitalAssetsContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerDigitalAssetsContext() { }
        public static Azure.ResourceManager.DigitalAssets.AzureResourceManagerDigitalAssetsContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class DigitalAssetsExtensions
    {
        public static Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> GetZkpRollup(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> GetZkpRollupAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource GetZkpRollupPartitionResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.ZkpRollupResource GetZkpRollupResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.ZkpRollupCollection GetZkpRollups(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> GetZkpRollups(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> GetZkpRollupsAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class ZkpRollupCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>, System.Collections.IEnumerable
    {
        protected ZkpRollupCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string zkpRollupName, Azure.ResourceManager.DigitalAssets.ZkpRollupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string zkpRollupName, Azure.ResourceManager.DigitalAssets.ZkpRollupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> Get(string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> GetAsync(string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> GetIfExists(string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> GetIfExistsAsync(string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ZkpRollupData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>
    {
        public ZkpRollupData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DigitalAssets.ZkpRollupData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.ZkpRollupData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZkpRollupPartitionCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>, System.Collections.IEnumerable
    {
        protected ZkpRollupPartitionCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string partitionName, Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string partitionName, Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string partitionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string partitionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> Get(string partitionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>> GetAsync(string partitionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> GetIfExists(string partitionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>> GetIfExistsAsync(string partitionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ZkpRollupPartitionData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>
    {
        public ZkpRollupPartitionData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZkpRollupPartitionResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ZkpRollupPartitionResource() { }
        public virtual Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string zkpRollupName, string partitionName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> Update(Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>> UpdateAsync(Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class ZkpRollupResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ZkpRollupResource() { }
        public virtual Azure.ResourceManager.DigitalAssets.ZkpRollupData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string zkpRollupName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource> GetZkpRollupPartition(string partitionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource>> GetZkpRollupPartitionAsync(string partitionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionCollection GetZkpRollupPartitions() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.DigitalAssets.ZkpRollupData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.ZkpRollupData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.ZkpRollupData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.DigitalAssets.Mocking
{
    public partial class MockableDigitalAssetsArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableDigitalAssetsArmClient() { }
        public virtual Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionResource GetZkpRollupPartitionResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.DigitalAssets.ZkpRollupResource GetZkpRollupResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableDigitalAssetsResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableDigitalAssetsResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> GetZkpRollup(string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.DigitalAssets.ZkpRollupResource>> GetZkpRollupAsync(string zkpRollupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.DigitalAssets.ZkpRollupCollection GetZkpRollups() { throw null; }
    }
    public partial class MockableDigitalAssetsSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableDigitalAssetsSubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> GetZkpRollups(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.DigitalAssets.ZkpRollupResource> GetZkpRollupsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.DigitalAssets.Models
{
    public static partial class ArmDigitalAssetsModelFactory
    {
        public static Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus DigitalAssetsOperationalStatus(string status = null, System.DateTimeOffset evaluatedOn = default(System.DateTimeOffset), System.DateTimeOffset expiresOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.ZkpRollupData ZkpRollupData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch ZkpRollupIdentityPatch(Azure.ResourceManager.Models.ManagedServiceIdentityType? type = default(Azure.ResourceManager.Models.ManagedServiceIdentityType?), System.Collections.Generic.IDictionary<Azure.Core.ResourceIdentifier, Azure.ResourceManager.Models.UserAssignedIdentity> userAssignedIdentities = null) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.ZkpRollupPartitionData ZkpRollupPartitionData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties properties = null) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch ZkpRollupPartitionPatch(System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties ZkpRollupPartitionProperties(Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState? provisioningState = default(Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState?), Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus operationalStatus = null) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch ZkpRollupPatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch identity = null, Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties properties = null) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties ZkpRollupPatchProperties(System.Collections.Generic.IEnumerable<string> tokenOwnerAccounts = null, string bootNodeId = null, string bootNodeIP = null, int? bootNodeP2pPort = default(int?), int? bootNodeRpcPort = default(int?)) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties ZkpRollupProperties(System.Collections.Generic.IEnumerable<string> tokenOwnerAccounts = null, Azure.Core.ResourceIdentifier keyVaultId = null, Azure.Core.ResourceIdentifier keyVaultUserAssignedIdentityResourceId = null, int? blocksPerProof = default(int?), string customerVpnPublicIP = null, System.Collections.Generic.IEnumerable<string> customerOnPremAddressPrefixes = null, string serviceVpnPublicIP = null, string serviceVpnAddressSpace = null, string bootNodeId = null, string bootNodeIP = null, int bootNodeP2pPort = 0, int bootNodeRpcPort = 0, System.Uri serviceBusEndpoint = null, string serviceBusQueueName = null, Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState? provisioningState = default(Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState?), Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus operationalStatus = null) { throw null; }
    }
    public partial class DigitalAssetsOperationalStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus>
    {
        internal DigitalAssetsOperationalStatus() { }
        public System.DateTimeOffset EvaluatedOn { get { throw null; } }
        public System.DateTimeOffset ExpiresOn { get { throw null; } }
        public string Status { get { throw null; } }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DigitalAssetsProvisioningState : System.IEquatable<Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DigitalAssetsProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState left, Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState left, Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ZkpRollupIdentityPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch>
    {
        public ZkpRollupIdentityPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentityType? Type { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<Azure.Core.ResourceIdentifier, Azure.ResourceManager.Models.UserAssignedIdentity> UserAssignedIdentities { get { throw null; } }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZkpRollupPartitionPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch>
    {
        public ZkpRollupPartitionPatch() { }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZkpRollupPartitionProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties>
    {
        public ZkpRollupPartitionProperties() { }
        public Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus OperationalStatus { get { throw null; } }
        public Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPartitionProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZkpRollupPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch>
    {
        public ZkpRollupPatch() { }
        public Azure.ResourceManager.DigitalAssets.Models.ZkpRollupIdentityPatch Identity { get { throw null; } set { } }
        public Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties Properties { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZkpRollupPatchProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties>
    {
        public ZkpRollupPatchProperties() { }
        public string BootNodeId { get { throw null; } set { } }
        public string BootNodeIP { get { throw null; } set { } }
        public int? BootNodeP2pPort { get { throw null; } set { } }
        public int? BootNodeRpcPort { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> TokenOwnerAccounts { get { throw null; } }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupPatchProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZkpRollupProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties>
    {
        public ZkpRollupProperties(System.Collections.Generic.IEnumerable<string> tokenOwnerAccounts, Azure.Core.ResourceIdentifier keyVaultId, Azure.Core.ResourceIdentifier keyVaultUserAssignedIdentityResourceId, string bootNodeId, string bootNodeIP, int bootNodeP2pPort, int bootNodeRpcPort, System.Uri serviceBusEndpoint, string serviceBusQueueName) { }
        public int? BlocksPerProof { get { throw null; } set { } }
        public string BootNodeId { get { throw null; } set { } }
        public string BootNodeIP { get { throw null; } set { } }
        public int BootNodeP2pPort { get { throw null; } set { } }
        public int BootNodeRpcPort { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> CustomerOnPremAddressPrefixes { get { throw null; } }
        public string CustomerVpnPublicIP { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier KeyVaultId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier KeyVaultUserAssignedIdentityResourceId { get { throw null; } set { } }
        public Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsOperationalStatus OperationalStatus { get { throw null; } }
        public Azure.ResourceManager.DigitalAssets.Models.DigitalAssetsProvisioningState? ProvisioningState { get { throw null; } }
        public System.Uri ServiceBusEndpoint { get { throw null; } set { } }
        public string ServiceBusQueueName { get { throw null; } set { } }
        public string ServiceVpnAddressSpace { get { throw null; } }
        public string ServiceVpnPublicIP { get { throw null; } }
        public System.Collections.Generic.IList<string> TokenOwnerAccounts { get { throw null; } }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.DigitalAssets.Models.ZkpRollupProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

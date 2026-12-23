namespace Azure.ResourceManager.Migrate.Collectors
{
    public partial class AzureResourceManagerMigrateCollectorsContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerMigrateCollectorsContext() { }
        public static Azure.ResourceManager.Migrate.Collectors.AzureResourceManagerMigrateCollectorsContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class HypervCollectorCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>, System.Collections.IEnumerable
    {
        protected HypervCollectorCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string hypervCollectorName, Azure.ResourceManager.Migrate.Collectors.HypervCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string hypervCollectorName, Azure.ResourceManager.Migrate.Collectors.HypervCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> Get(string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>> GetAsync(string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> GetIfExists(string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>> GetIfExistsAsync(string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class HypervCollectorData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>
    {
        public HypervCollectorData() { }
        public Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.HypervCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.HypervCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HypervCollectorResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected HypervCollectorResource() { }
        public virtual Azure.ResourceManager.Migrate.Collectors.HypervCollectorData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string hypervCollectorName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.HypervCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.HypervCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.HypervCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.HypervCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.HypervCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class ImportCollectorCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>, System.Collections.IEnumerable
    {
        protected ImportCollectorCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string importCollectorName, Azure.ResourceManager.Migrate.Collectors.ImportCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string importCollectorName, Azure.ResourceManager.Migrate.Collectors.ImportCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> Get(string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>> GetAsync(string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> GetIfExists(string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>> GetIfExistsAsync(string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ImportCollectorData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>
    {
        public ImportCollectorData() { }
        public Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.ImportCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.ImportCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ImportCollectorResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ImportCollectorResource() { }
        public virtual Azure.ResourceManager.Migrate.Collectors.ImportCollectorData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string importCollectorName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.ImportCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.ImportCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.ImportCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.ImportCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class ImportSqlCollectorCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>, System.Collections.IEnumerable
    {
        protected ImportSqlCollectorCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string importSqlCollectorsName, Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string importSqlCollectorsName, Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> Get(string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>> GetAsync(string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> GetIfExists(string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>> GetIfExistsAsync(string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ImportSqlCollectorData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>
    {
        public ImportSqlCollectorData() { }
        public Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ImportSqlCollectorResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ImportSqlCollectorResource() { }
        public virtual Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string importSqlCollectorsName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public static partial class MigrateCollectorsExtensions
    {
        public static Azure.Response<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> GetHypervCollector(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>> GetHypervCollectorAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource GetHypervCollectorResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.HypervCollectorCollection GetHypervCollectors(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> GetImportCollector(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>> GetImportCollectorAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource GetImportCollectorResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.ImportCollectorCollection GetImportCollectors(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> GetImportSqlCollector(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>> GetImportSqlCollectorAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource GetImportSqlCollectorResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorCollection GetImportSqlCollectors(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> GetServerCollector(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>> GetServerCollectorAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource GetServerCollectorResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.ServerCollectorCollection GetServerCollectors(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> GetSqlCollector(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>> GetSqlCollectorAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource GetSqlCollectorResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.SqlCollectorCollection GetSqlCollectors(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> GetVmwareCollector(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>> GetVmwareCollectorAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource GetVmwareCollectorResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.VmwareCollectorCollection GetVmwareCollectors(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> GetWebAppCollector(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>> GetWebAppCollectorAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource GetWebAppCollectorResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.WebAppCollectorCollection GetWebAppCollectors(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
    }
    public partial class ServerCollectorCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>, System.Collections.IEnumerable
    {
        protected ServerCollectorCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string serverCollectorName, Azure.ResourceManager.Migrate.Collectors.ServerCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string serverCollectorName, Azure.ResourceManager.Migrate.Collectors.ServerCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> Get(string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>> GetAsync(string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> GetIfExists(string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>> GetIfExistsAsync(string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ServerCollectorData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>
    {
        public ServerCollectorData() { }
        public Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.ServerCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.ServerCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ServerCollectorResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ServerCollectorResource() { }
        public virtual Azure.ResourceManager.Migrate.Collectors.ServerCollectorData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string serverCollectorName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.ServerCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.ServerCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.ServerCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.ServerCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.ServerCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class SqlCollectorCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>, System.Collections.IEnumerable
    {
        protected SqlCollectorCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string collectorName, Azure.ResourceManager.Migrate.Collectors.SqlCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string collectorName, Azure.ResourceManager.Migrate.Collectors.SqlCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> Get(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>> GetAsync(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> GetIfExists(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>> GetIfExistsAsync(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class SqlCollectorData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>
    {
        public SqlCollectorData() { }
        public Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.SqlCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.SqlCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlCollectorResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected SqlCollectorResource() { }
        public virtual Azure.ResourceManager.Migrate.Collectors.SqlCollectorData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string collectorName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.SqlCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.SqlCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.SqlCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.SqlCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.SqlCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class VmwareCollectorCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>, System.Collections.IEnumerable
    {
        protected VmwareCollectorCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string vmWareCollectorName, Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string vmWareCollectorName, Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> Get(string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>> GetAsync(string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> GetIfExists(string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>> GetIfExistsAsync(string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class VmwareCollectorData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>
    {
        public VmwareCollectorData() { }
        public Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmwareCollectorResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected VmwareCollectorResource() { }
        public virtual Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string vmWareCollectorName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class WebAppCollectorCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>, System.Collections.IEnumerable
    {
        protected WebAppCollectorCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string collectorName, Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string collectorName, Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> Get(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>> GetAsync(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> GetIfExists(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>> GetIfExistsAsync(string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class WebAppCollectorData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>
    {
        public WebAppCollectorData() { }
        public Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppCollectorResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected WebAppCollectorResource() { }
        public virtual Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string collectorName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.Collectors.Mocking
{
    public partial class MockableMigrateCollectorsArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateCollectorsArmClient() { }
        public virtual Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource GetHypervCollectorResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource GetImportCollectorResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource GetImportSqlCollectorResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource GetServerCollectorResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource GetSqlCollectorResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource GetVmwareCollectorResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource GetWebAppCollectorResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableMigrateCollectorsResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateCollectorsResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource> GetHypervCollector(string projectName, string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.HypervCollectorResource>> GetHypervCollectorAsync(string projectName, string hypervCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.HypervCollectorCollection GetHypervCollectors(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource> GetImportCollector(string projectName, string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportCollectorResource>> GetImportCollectorAsync(string projectName, string importCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.ImportCollectorCollection GetImportCollectors(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource> GetImportSqlCollector(string projectName, string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorResource>> GetImportSqlCollectorAsync(string projectName, string importSqlCollectorsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorCollection GetImportSqlCollectors(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource> GetServerCollector(string projectName, string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.ServerCollectorResource>> GetServerCollectorAsync(string projectName, string serverCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.ServerCollectorCollection GetServerCollectors(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource> GetSqlCollector(string projectName, string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.SqlCollectorResource>> GetSqlCollectorAsync(string projectName, string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.SqlCollectorCollection GetSqlCollectors(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource> GetVmwareCollector(string projectName, string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.VmwareCollectorResource>> GetVmwareCollectorAsync(string projectName, string vmWareCollectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.VmwareCollectorCollection GetVmwareCollectors(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource> GetWebAppCollector(string projectName, string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Collectors.WebAppCollectorResource>> GetWebAppCollectorAsync(string projectName, string collectorName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Collectors.WebAppCollectorCollection GetWebAppCollectors(string projectName) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.Collectors.Models
{
    public static partial class ArmMigrateCollectorsModelFactory
    {
        public static Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase CollectorAgentPropertiesBase(string id = null, string version = null, System.DateTimeOffset? lastHeartbeatOn = default(System.DateTimeOffset?), Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase spnDetails = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase CollectorAgentSpnPropertiesBase(System.Uri authority = null, string applicationId = null, string audience = null, string objectId = null, string tenantId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase CollectorPropertiesBase(Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState?), string discoverySiteId = null, System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent CollectorPropertiesBaseWithAgent(Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState?), Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase agentProperties = null, string discoverySiteId = null, System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.HypervCollectorData HypervCollectorData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.ImportCollectorData ImportCollectorData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.ImportSqlCollectorData ImportSqlCollectorData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties ImportSqlCollectorProperties(Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState?), string discoverySiteId = null, System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.ServerCollectorData ServerCollectorData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.SqlCollectorData SqlCollectorData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.VmwareCollectorData VmwareCollectorData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.WebAppCollectorData WebAppCollectorData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent properties = null) { throw null; }
    }
    public partial class CollectorAgentPropertiesBase : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase>
    {
        public CollectorAgentPropertiesBase() { }
        public string Id { get { throw null; } set { } }
        public System.DateTimeOffset? LastHeartbeatOn { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase SpnDetails { get { throw null; } set { } }
        public string Version { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CollectorAgentSpnPropertiesBase : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase>
    {
        public CollectorAgentSpnPropertiesBase() { }
        public string ApplicationId { get { throw null; } set { } }
        public string Audience { get { throw null; } set { } }
        public System.Uri Authority { get { throw null; } set { } }
        public string ObjectId { get { throw null; } set { } }
        public string TenantId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentSpnPropertiesBase>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CollectorPropertiesBase : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase>
    {
        public CollectorPropertiesBase() { }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public string DiscoverySiteId { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBase>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CollectorPropertiesBaseWithAgent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent>
    {
        public CollectorPropertiesBaseWithAgent() { }
        public Azure.ResourceManager.Migrate.Collectors.Models.CollectorAgentPropertiesBase AgentProperties { get { throw null; } set { } }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public string DiscoverySiteId { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.CollectorPropertiesBaseWithAgent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ImportSqlCollectorProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties>
    {
        public ImportSqlCollectorProperties() { }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public string DiscoverySiteId { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Collectors.Models.ImportSqlCollectorProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState left, Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState left, Azure.ResourceManager.Migrate.Collectors.Models.ProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
}

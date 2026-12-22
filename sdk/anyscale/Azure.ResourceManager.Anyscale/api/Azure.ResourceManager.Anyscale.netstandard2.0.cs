namespace Azure.ResourceManager.Anyscale
{
    public partial class AnyscaleAgreementCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>, System.Collections.IEnumerable
    {
        protected AnyscaleAgreementCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string agreementName, Azure.ResourceManager.Anyscale.AnyscaleAgreementData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string agreementName, Azure.ResourceManager.Anyscale.AnyscaleAgreementData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> Get(string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>> GetAsync(string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> GetIfExists(string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>> GetIfExistsAsync(string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AnyscaleAgreementData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>
    {
        public AnyscaleAgreementData() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleAgreementData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleAgreementData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleAgreementResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AnyscaleAgreementResource() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleAgreementData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string agreementName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleAgreementData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleAgreementData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleAgreementData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Anyscale.AnyscaleAgreementData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Anyscale.AnyscaleAgreementData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AnyscaleCloudCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>, System.Collections.IEnumerable
    {
        protected AnyscaleCloudCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string cloudName, Azure.ResourceManager.Anyscale.AnyscaleCloudData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string cloudName, Azure.ResourceManager.Anyscale.AnyscaleCloudData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> Get(string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> GetAsync(string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> GetIfExists(string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> GetIfExistsAsync(string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AnyscaleCloudData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>
    {
        public AnyscaleCloudData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleCloudData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleCloudData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleCloudResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AnyscaleCloudResource() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleCloudData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string cloudName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> GetAnyscaleComputeConfiguration(string computeConfigurationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>> GetAnyscaleComputeConfigurationAsync(string computeConfigurationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationCollection GetAnyscaleComputeConfigurations() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> GetAnyscaleComputeResource(string computeResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>> GetAnyscaleComputeResourceAsync(string computeResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleComputeResourceCollection GetAnyscaleComputeResources() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> GetAnyscaleContainerImage(string containerImageName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>> GetAnyscaleContainerImageAsync(string containerImageName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleContainerImageCollection GetAnyscaleContainerImages() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> GetAnyscaleProject(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>> GetAnyscaleProjectAsync(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleProjectCollection GetAnyscaleProjects() { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleCloudData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleCloudData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleCloudData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> Update(Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> UpdateAsync(Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AnyscaleComputeConfigurationCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>, System.Collections.IEnumerable
    {
        protected AnyscaleComputeConfigurationCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string computeConfigurationName, Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string computeConfigurationName, Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string computeConfigurationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string computeConfigurationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> Get(string computeConfigurationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>> GetAsync(string computeConfigurationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> GetIfExists(string computeConfigurationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>> GetIfExistsAsync(string computeConfigurationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AnyscaleComputeConfigurationData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>
    {
        public AnyscaleComputeConfigurationData() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleComputeConfigurationResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AnyscaleComputeConfigurationResource() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string cloudName, string computeConfigurationName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource> Update(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource>> UpdateAsync(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AnyscaleComputeResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AnyscaleComputeResource() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string cloudName, string computeResourceName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> Update(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>> UpdateAsync(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AnyscaleComputeResourceCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>, System.Collections.IEnumerable
    {
        protected AnyscaleComputeResourceCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string computeResourceName, Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string computeResourceName, Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string computeResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string computeResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> Get(string computeResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>> GetAsync(string computeResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> GetIfExists(string computeResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>> GetIfExistsAsync(string computeResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Anyscale.AnyscaleComputeResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleComputeResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AnyscaleComputeResourceData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>
    {
        public AnyscaleComputeResourceData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleContainerImageCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>, System.Collections.IEnumerable
    {
        protected AnyscaleContainerImageCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string containerImageName, Azure.ResourceManager.Anyscale.AnyscaleContainerImageData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string containerImageName, Azure.ResourceManager.Anyscale.AnyscaleContainerImageData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string containerImageName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string containerImageName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> Get(string containerImageName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>> GetAsync(string containerImageName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> GetIfExists(string containerImageName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>> GetIfExistsAsync(string containerImageName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AnyscaleContainerImageData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>
    {
        public AnyscaleContainerImageData() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleContainerImageData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleContainerImageData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleContainerImageResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AnyscaleContainerImageResource() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleContainerImageData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string cloudName, string containerImageName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleContainerImageData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleContainerImageData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleContainerImageData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource> Update(Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource>> UpdateAsync(Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public static partial class AnyscaleExtensions
    {
        public static Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> GetAnyscaleAgreement(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>> GetAnyscaleAgreementAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleAgreementResource GetAnyscaleAgreementResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleAgreementCollection GetAnyscaleAgreements(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> GetAnyscaleCloud(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> GetAnyscaleCloudAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleCloudResource GetAnyscaleCloudResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleCloudCollection GetAnyscaleClouds(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> GetAnyscaleClouds(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> GetAnyscaleCloudsAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource GetAnyscaleComputeConfigurationResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleComputeResource GetAnyscaleComputeResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource GetAnyscaleContainerImageResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleJobResource GetAnyscaleJobResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleProjectResource GetAnyscaleProjectResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleServiceResource GetAnyscaleServiceResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource GetAnyscaleWorkspaceResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class AnyscaleJobCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleJobResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleJobResource>, System.Collections.IEnumerable
    {
        protected AnyscaleJobCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleJobResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string jobName, Azure.ResourceManager.Anyscale.AnyscaleJobData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleJobResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string jobName, Azure.ResourceManager.Anyscale.AnyscaleJobData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string jobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string jobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleJobResource> Get(string jobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleJobResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleJobResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleJobResource>> GetAsync(string jobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleJobResource> GetIfExists(string jobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleJobResource>> GetIfExistsAsync(string jobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Anyscale.AnyscaleJobResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleJobResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Anyscale.AnyscaleJobResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleJobResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AnyscaleJobData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>
    {
        public AnyscaleJobData() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleJobData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleJobData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleJobResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AnyscaleJobResource() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleJobData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string cloudName, string projectName, string jobName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleJobResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleJobResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleJobData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleJobData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleJobData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleJobResource> Update(Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleJobResource>> UpdateAsync(Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AnyscaleProjectCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>, System.Collections.IEnumerable
    {
        protected AnyscaleProjectCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Anyscale.AnyscaleProjectData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Anyscale.AnyscaleProjectData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> Get(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>> GetAsync(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> GetIfExists(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>> GetIfExistsAsync(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AnyscaleProjectData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>
    {
        public AnyscaleProjectData() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleProjectData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleProjectData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleProjectResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AnyscaleProjectResource() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleProjectData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string cloudName, string projectName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleJobResource> GetAnyscaleJob(string jobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleJobResource>> GetAnyscaleJobAsync(string jobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleJobCollection GetAnyscaleJobs() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> GetAnyscaleService(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>> GetAnyscaleServiceAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleServiceCollection GetAnyscaleServices() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> GetAnyscaleWorkspace(string workspaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>> GetAnyscaleWorkspaceAsync(string workspaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleWorkspaceCollection GetAnyscaleWorkspaces() { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleProjectData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleProjectData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleProjectData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleProjectResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Anyscale.AnyscaleProjectData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleProjectResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Anyscale.AnyscaleProjectData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AnyscaleServiceCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>, System.Collections.IEnumerable
    {
        protected AnyscaleServiceCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string serviceName, Azure.ResourceManager.Anyscale.AnyscaleServiceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string serviceName, Azure.ResourceManager.Anyscale.AnyscaleServiceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> Get(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>> GetAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> GetIfExists(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>> GetIfExistsAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AnyscaleServiceData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>
    {
        public AnyscaleServiceData() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleServiceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleServiceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleServiceResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AnyscaleServiceResource() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleServiceData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string cloudName, string projectName, string serviceName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleServiceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleServiceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleServiceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleServiceResource> Update(Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleServiceResource>> UpdateAsync(Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AnyscaleWorkspaceCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>, System.Collections.IEnumerable
    {
        protected AnyscaleWorkspaceCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string workspaceName, Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string workspaceName, Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string workspaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string workspaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> Get(string workspaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>> GetAsync(string workspaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> GetIfExists(string workspaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>> GetIfExistsAsync(string workspaceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AnyscaleWorkspaceData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>
    {
        public AnyscaleWorkspaceData() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleWorkspaceResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AnyscaleWorkspaceResource() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string cloudName, string projectName, string workspaceName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource> Update(Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource>> UpdateAsync(Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AzureResourceManagerAnyscaleContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerAnyscaleContext() { }
        public static Azure.ResourceManager.Anyscale.AzureResourceManagerAnyscaleContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
}
namespace Azure.ResourceManager.Anyscale.Mocking
{
    public partial class MockableAnyscaleArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableAnyscaleArmClient() { }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleAgreementResource GetAnyscaleAgreementResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleCloudResource GetAnyscaleCloudResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationResource GetAnyscaleComputeConfigurationResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleComputeResource GetAnyscaleComputeResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleContainerImageResource GetAnyscaleContainerImageResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleJobResource GetAnyscaleJobResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleProjectResource GetAnyscaleProjectResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleServiceResource GetAnyscaleServiceResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleWorkspaceResource GetAnyscaleWorkspaceResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableAnyscaleResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableAnyscaleResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> GetAnyscaleCloud(string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleCloudResource>> GetAnyscaleCloudAsync(string cloudName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleCloudCollection GetAnyscaleClouds() { throw null; }
    }
    public partial class MockableAnyscaleSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableAnyscaleSubscriptionResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource> GetAnyscaleAgreement(string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Anyscale.AnyscaleAgreementResource>> GetAnyscaleAgreementAsync(string agreementName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Anyscale.AnyscaleAgreementCollection GetAnyscaleAgreements() { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> GetAnyscaleClouds(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Anyscale.AnyscaleCloudResource> GetAnyscaleCloudsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Anyscale.Models
{
    public partial class AnyscaleAgreementProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties>
    {
        public AnyscaleAgreementProperties() { }
        public System.Uri AgreementLink { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public System.DateTimeOffset? EffectiveOn { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus? Status { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleAgreementStatus : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleAgreementStatus(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus Active { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus Pending { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus left, Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus left, Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleCloudPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch>
    {
        public AnyscaleCloudPatch() { }
        public Azure.Core.ResourceIdentifier AcrResourceId { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleCloudProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties>
    {
        public AnyscaleCloudProperties() { }
        public Azure.Core.ResourceIdentifier AcrResourceId { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? ProvisioningState { get { throw null; } }
        public System.Uri SsoUri { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleCloudProvider : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleCloudProvider(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider Aws { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider Azure { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider Gcp { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider Generic { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider left, Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider left, Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleComputeConfigurationPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch>
    {
        public AnyscaleComputeConfigurationPatch() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile> SpecificationOptions { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleComputeConfigurationProfile : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile>
    {
        public AnyscaleComputeConfigurationProfile(Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType headNode) { }
        public string AdvancedInstanceConfiguration { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> ComputeResourceIds { get { throw null; } }
        public System.Collections.Generic.IDictionary<string, System.BinaryData> Flags { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType HeadNode { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode> WorkerNodes { get { throw null; } }
        public System.Collections.Generic.IList<string> Zones { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleComputeConfigurationProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties>
    {
        public AnyscaleComputeConfigurationProperties() { }
        public System.Uri ConsoleUri { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? ProvisioningState { get { throw null; } }
        public int? Revision { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile> SpecificationOptions { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleComputeConfigurationSpecificationOrReference : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference>
    {
        public AnyscaleComputeConfigurationSpecificationOrReference() { }
        public Azure.Core.ResourceIdentifier ComputeConfigurationId { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile> SpecificationOptions { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleComputeResourcePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch>
    {
        public AnyscaleComputeResourcePatch() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties Properties { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleComputeResourceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties>
    {
        public AnyscaleComputeResourceProperties(Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider provider, Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack computeStack, System.Uri cloudStorageBucketUri, System.Uri cloudStorageBucketEndpoint) { }
        public string AnyscaleOperatorIamIdentity { get { throw null; } set { } }
        public string CloudResourceId { get { throw null; } }
        public System.Uri CloudStorageBucketEndpoint { get { throw null; } set { } }
        public string CloudStorageBucketRegion { get { throw null; } set { } }
        public System.Uri CloudStorageBucketUri { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack ComputeStack { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider Provider { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? ProvisioningState { get { throw null; } }
        public string Region { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleComputeResourceUpdateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties>
    {
        public AnyscaleComputeResourceUpdateProperties() { }
        public string AnyscaleOperatorIamIdentity { get { throw null; } set { } }
        public System.Uri CloudStorageBucketEndpoint { get { throw null; } set { } }
        public System.Uri CloudStorageBucketUri { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack? ComputeStack { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider? Provider { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleComputeStack : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleComputeStack(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack K8s { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack left, Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack left, Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleContainerImageBuildState : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleContainerImageBuildState(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState BuildFailed { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState BuildInProgress { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState BuildPending { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState BuildSucceeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState left, Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState left, Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleContainerImagePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch>
    {
        public AnyscaleContainerImagePatch() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleContainerImageProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties>
    {
        public AnyscaleContainerImageProperties() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState? BuildState { get { throw null; } }
        public System.Uri ConsoleUri { get { throw null; } }
        public string Containerfile { get { throw null; } set { } }
        public string ContainerImageReference { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? ProvisioningState { get { throw null; } }
        public int? Revision { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleContainerImageUpdateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties>
    {
        public AnyscaleContainerImageUpdateProperties() { }
        public string Containerfile { get { throw null; } set { } }
        public string ContainerImageReference { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleCpuArchitecture : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleCpuArchitecture(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture Arm64 { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture X64 { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture left, Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture left, Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleJobConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration>
    {
        public AnyscaleJobConfiguration() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference ComputeConfiguration { get { throw null; } set { } }
        public string Entrypoint { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> EnvironmentVariables { get { throw null; } }
        public string ImageReference { get { throw null; } set { } }
        public int? MaxRetries { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> PipRequirements { get { throw null; } }
        public System.Collections.Generic.IList<string> PythonModules { get { throw null; } }
        public System.TimeSpan? Timeout { get { throw null; } set { } }
        public string WorkingDirectory { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleJobPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch>
    {
        public AnyscaleJobPatch() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration Configuration { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleJobProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties>
    {
        public AnyscaleJobProperties(Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration configuration) { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration Configuration { get { throw null; } set { } }
        public System.Uri ConsoleUri { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleJobState? State { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleJobState : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleJobState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleJobState(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleJobState Failed { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleJobState Running { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleJobState Starting { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleJobState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleJobState Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleJobState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleJobState left, Azure.ResourceManager.Anyscale.Models.AnyscaleJobState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleJobState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleJobState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleJobState left, Azure.ResourceManager.Anyscale.Models.AnyscaleJobState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleLogicalResources : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources>
    {
        public AnyscaleLogicalResources() { }
        public long? Cpu { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, double> CustomResources { get { throw null; } }
        public long? Gpu { get { throw null; } set { } }
        public long? Memory { get { throw null; } set { } }
        public long? ObjectStoreMemory { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleNodeMarketType : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleNodeMarketType(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType OnDemand { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType PreferSpot { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType Spot { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType left, Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType left, Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleNodeType : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType>
    {
        public AnyscaleNodeType(string name) { }
        public string AdvancedInstanceConfiguration { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, System.BinaryData> Flags { get { throw null; } }
        public string InstanceType { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Labels { get { throw null; } }
        public string Name { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> RequiredLabels { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources RequiredResources { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources Resources { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscalePhysicalResources : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources>
    {
        public AnyscalePhysicalResources() { }
        public string Accelerator { get { throw null; } set { } }
        public long? Cpu { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture? CpuArchitecture { get { throw null; } set { } }
        public long? Gpu { get { throw null; } set { } }
        public long? Memory { get { throw null; } set { } }
        public long? Tpu { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleProjectProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties>
    {
        public AnyscaleProjectProperties() { }
        public System.Uri ConsoleUri { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleProvisioningState : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState left, Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState left, Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleServiceCurrentState : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleServiceCurrentState(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState RollingBack { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState RollingOut { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState Running { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState Starting { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState SystemFailure { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState Terminated { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState Terminating { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState Unhealthy { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState Updating { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState UserErrorFailure { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState left, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState left, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleServiceDeploymentConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration>
    {
        public AnyscaleServiceDeploymentConfiguration() { }
        public System.Collections.Generic.IList<System.Collections.Generic.IDictionary<string, System.BinaryData>> Applications { get { throw null; } }
        public int? CanaryPercent { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference ComputeConfiguration { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> ConnectionIds { get { throw null; } }
        public string Description { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> EnvironmentVariables { get { throw null; } }
        public System.Collections.Generic.IDictionary<string, System.BinaryData> GrpcConfiguration { get { throw null; } }
        public System.Collections.Generic.IDictionary<string, System.BinaryData> HttpConfiguration { get { throw null; } }
        public string ImageReference { get { throw null; } set { } }
        public bool? IsAutoCompleteRolloutEnabled { get { throw null; } set { } }
        public int? MaxSurgePercent { get { throw null; } set { } }
        public System.TimeSpan? MaxUptime { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration RayGcsExternalStorageConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy? RolloutStrategy { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration TracingConfiguration { get { throw null; } set { } }
        public int? TrafficPercent { get { throw null; } set { } }
        public string Version { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleServicePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch>
    {
        public AnyscaleServicePatch() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration DeploymentConfiguration { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleServiceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties>
    {
        public AnyscaleServiceProperties() { }
        public System.Uri BaseUri { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail CanaryVersion { get { throw null; } }
        public System.Uri ConsoleUri { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState? CurrentState { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration DeploymentConfiguration { get { throw null; } set { } }
        public string Hostname { get { throw null; } }
        public bool? IsAutoRolloutEnabled { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail PrimaryVersion { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleServiceRolloutStrategy : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleServiceRolloutStrategy(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy InPlace { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy MultiVersion { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy Rollout { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy left, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy left, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleServiceVersionDetail : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail>
    {
        internal AnyscaleServiceVersionDetail() { }
        public System.Collections.Generic.IList<System.Collections.Generic.IDictionary<string, System.BinaryData>> Applications { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference ComputeConfiguration { get { throw null; } }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState CurrentState { get { throw null; } }
        public int? CurrentWeight { get { throw null; } }
        public string ImageReference { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration RayGcsExternalStorageConfiguration { get { throw null; } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration TracingConfiguration { get { throw null; } }
        public string Version { get { throw null; } }
        public int Weight { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleServiceVersionState : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleServiceVersionState(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState Running { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState Starting { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState SystemFailure { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState Terminated { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState Terminating { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState Unhealthy { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState Unknown { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState left, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState left, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleTracingConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration>
    {
        public AnyscaleTracingConfiguration() { }
        public string ExporterImportPath { get { throw null; } set { } }
        public bool? IsEnabled { get { throw null; } set { } }
        public double? SamplingRatio { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleWorkerNode : Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode>
    {
        public AnyscaleWorkerNode(string name) : base (default(string)) { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType? MarketType { get { throw null; } set { } }
        public int? MaxNodes { get { throw null; } set { } }
        public int? MinNodes { get { throw null; } set { } }
        protected override Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleWorkspacePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch>
    {
        public AnyscaleWorkspacePatch() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AnyscaleWorkspaceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties>
    {
        public AnyscaleWorkspaceProperties(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference computeConfiguration, string imageReference) { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference ComputeConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState? CurrentStatus { get { throw null; } }
        public int? IdleTerminationMinutes { get { throw null; } set { } }
        public string ImageReference { get { throw null; } set { } }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AnyscaleWorkspaceState : System.IEquatable<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AnyscaleWorkspaceState(string value) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState Errored { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState Running { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState Starting { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState Terminated { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState Terminating { get { throw null; } }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState left, Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState left, Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AnyscaleWorkspaceUpdateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties>
    {
        public AnyscaleWorkspaceUpdateProperties() { }
        public Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference ComputeConfiguration { get { throw null; } set { } }
        public int? IdleTerminationMinutes { get { throw null; } set { } }
        public string ImageReference { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class ArmAnyscaleModelFactory
    {
        public static Azure.ResourceManager.Anyscale.AnyscaleAgreementData AnyscaleAgreementData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementProperties AnyscaleAgreementProperties(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? provisioningState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState?), string displayName = null, System.Uri agreementLink = null, Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus? status = default(Azure.ResourceManager.Anyscale.Models.AnyscaleAgreementStatus?), System.DateTimeOffset? effectiveOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleCloudData AnyscaleCloudData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleCloudPatch AnyscaleCloudPatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.ResourceIdentifier acrResourceId = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProperties AnyscaleCloudProperties(Azure.Core.ResourceIdentifier acrResourceId = null, System.Uri ssoUri = null, Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? provisioningState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleComputeConfigurationData AnyscaleComputeConfigurationData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationPatch AnyscaleComputeConfigurationPatch(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile> specificationOptions = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile AnyscaleComputeConfigurationProfile(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> computeResourceIds = null, Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType headNode = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode> workerNodes = null, System.Collections.Generic.IEnumerable<string> zones = null, string advancedInstanceConfiguration = null, System.Collections.Generic.IDictionary<string, System.BinaryData> flags = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProperties AnyscaleComputeConfigurationProperties(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile> specificationOptions = null, System.Uri consoleUri = null, int? revision = default(int?), Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? provisioningState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference AnyscaleComputeConfigurationSpecificationOrReference(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationProfile> specificationOptions = null, Azure.Core.ResourceIdentifier computeConfigurationId = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleComputeResourceData AnyscaleComputeResourceData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourcePatch AnyscaleComputeResourcePatch(System.Collections.Generic.IDictionary<string, string> tags = null, Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceProperties AnyscaleComputeResourceProperties(string cloudResourceId = null, Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider provider = default(Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider), Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack computeStack = default(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack), System.Uri cloudStorageBucketUri = null, System.Uri cloudStorageBucketEndpoint = null, string region = null, string cloudStorageBucketRegion = null, string anyscaleOperatorIamIdentity = null, Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? provisioningState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleComputeResourceUpdateProperties AnyscaleComputeResourceUpdateProperties(Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider? provider = default(Azure.ResourceManager.Anyscale.Models.AnyscaleCloudProvider?), Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack? computeStack = default(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeStack?), System.Uri cloudStorageBucketUri = null, System.Uri cloudStorageBucketEndpoint = null, string anyscaleOperatorIamIdentity = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleContainerImageData AnyscaleContainerImageData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImagePatch AnyscaleContainerImagePatch(Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageProperties AnyscaleContainerImageProperties(string containerfile = null, string containerImageReference = null, System.Uri consoleUri = null, int? revision = default(int?), Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState? buildState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageBuildState?), Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? provisioningState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleContainerImageUpdateProperties AnyscaleContainerImageUpdateProperties(string containerfile = null, string containerImageReference = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration AnyscaleJobConfiguration(string imageReference = null, Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference computeConfiguration = null, string entrypoint = null, string workingDirectory = null, System.Collections.Generic.IEnumerable<string> pythonModules = null, System.Collections.Generic.IEnumerable<string> pipRequirements = null, System.Collections.Generic.IDictionary<string, string> environmentVariables = null, int? maxRetries = default(int?), System.TimeSpan? timeout = default(System.TimeSpan?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleJobData AnyscaleJobData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleJobPatch AnyscaleJobPatch(Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration configuration = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleJobProperties AnyscaleJobProperties(Azure.ResourceManager.Anyscale.Models.AnyscaleJobConfiguration configuration = null, Azure.ResourceManager.Anyscale.Models.AnyscaleJobState? state = default(Azure.ResourceManager.Anyscale.Models.AnyscaleJobState?), System.Uri consoleUri = null, Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? provisioningState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources AnyscaleLogicalResources(long? cpu = default(long?), long? gpu = default(long?), long? memory = default(long?), long? objectStoreMemory = default(long?), System.Collections.Generic.IDictionary<string, double> customResources = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleNodeType AnyscaleNodeType(string name = null, string instanceType = null, Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources resources = null, Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources requiredResources = null, System.Collections.Generic.IDictionary<string, string> labels = null, System.Collections.Generic.IDictionary<string, string> requiredLabels = null, string advancedInstanceConfiguration = null, System.Collections.Generic.IDictionary<string, System.BinaryData> flags = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources AnyscalePhysicalResources(long? cpu = default(long?), long? gpu = default(long?), long? memory = default(long?), long? tpu = default(long?), string accelerator = null, Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture? cpuArchitecture = default(Azure.ResourceManager.Anyscale.Models.AnyscaleCpuArchitecture?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleProjectData AnyscaleProjectData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleProjectProperties AnyscaleProjectProperties(System.Uri consoleUri = null, Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? provisioningState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleServiceData AnyscaleServiceData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration AnyscaleServiceDeploymentConfiguration(string description = null, Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference computeConfiguration = null, string imageReference = null, System.Collections.Generic.IEnumerable<System.Collections.Generic.IDictionary<string, System.BinaryData>> applications = null, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy? rolloutStrategy = default(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceRolloutStrategy?), string version = null, int? canaryPercent = default(int?), int? maxSurgePercent = default(int?), bool? isAutoCompleteRolloutEnabled = default(bool?), int? trafficPercent = default(int?), System.Collections.Generic.IDictionary<string, System.BinaryData> httpConfiguration = null, System.Collections.Generic.IDictionary<string, System.BinaryData> grpcConfiguration = null, System.TimeSpan? maxUptime = default(System.TimeSpan?), System.Collections.Generic.IDictionary<string, string> environmentVariables = null, Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration tracingConfiguration = null, Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration rayGcsExternalStorageConfiguration = null, System.Collections.Generic.IEnumerable<string> connectionIds = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServicePatch AnyscaleServicePatch(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration deploymentConfiguration = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceProperties AnyscaleServiceProperties(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceDeploymentConfiguration deploymentConfiguration = null, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState? currentState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceCurrentState?), string hostname = null, System.Uri baseUri = null, bool? isAutoRolloutEnabled = default(bool?), Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail primaryVersion = null, Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail canaryVersion = null, System.Uri consoleUri = null, Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? provisioningState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionDetail AnyscaleServiceVersionDetail(string version = null, int weight = 0, int? currentWeight = default(int?), Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState currentState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleServiceVersionState), string imageReference = null, Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference computeConfiguration = null, System.Collections.Generic.IEnumerable<System.Collections.Generic.IDictionary<string, System.BinaryData>> applications = null, Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration rayGcsExternalStorageConfiguration = null, Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration tracingConfiguration = null, System.DateTimeOffset? createdOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleTracingConfiguration AnyscaleTracingConfiguration(bool? isEnabled = default(bool?), string exporterImportPath = null, double? samplingRatio = default(double?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkerNode AnyscaleWorkerNode(string name = null, string instanceType = null, Azure.ResourceManager.Anyscale.Models.AnyscaleLogicalResources resources = null, Azure.ResourceManager.Anyscale.Models.AnyscalePhysicalResources requiredResources = null, System.Collections.Generic.IDictionary<string, string> labels = null, System.Collections.Generic.IDictionary<string, string> requiredLabels = null, string advancedInstanceConfiguration = null, System.Collections.Generic.IDictionary<string, System.BinaryData> flags = null, int? minNodes = default(int?), int? maxNodes = default(int?), Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType? marketType = default(Azure.ResourceManager.Anyscale.Models.AnyscaleNodeMarketType?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.AnyscaleWorkspaceData AnyscaleWorkspaceData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspacePatch AnyscaleWorkspacePatch(Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceProperties AnyscaleWorkspaceProperties(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference computeConfiguration = null, string imageReference = null, int? idleTerminationMinutes = default(int?), Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState? currentStatus = default(Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceState?), Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState? provisioningState = default(Azure.ResourceManager.Anyscale.Models.AnyscaleProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.AnyscaleWorkspaceUpdateProperties AnyscaleWorkspaceUpdateProperties(Azure.ResourceManager.Anyscale.Models.AnyscaleComputeConfigurationSpecificationOrReference computeConfiguration = null, string imageReference = null, int? idleTerminationMinutes = default(int?)) { throw null; }
        public static Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration RayGcsExternalStorageConfiguration(string address = null, string certificatePath = null) { throw null; }
    }
    public partial class RayGcsExternalStorageConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration>
    {
        public RayGcsExternalStorageConfiguration() { }
        public string Address { get { throw null; } set { } }
        public string CertificatePath { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Anyscale.Models.RayGcsExternalStorageConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

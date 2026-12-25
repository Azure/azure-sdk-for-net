namespace Azure.ResourceManager.GuestConfiguration.Inventory
{
    public partial class ArcApplicationCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource>, System.Collections.IEnumerable
    {
        protected ArcApplicationCollection() { }
        public virtual Azure.Response<bool> Exists(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource> Get(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource>> GetAsync(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource> GetIfExists(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource>> GetIfExistsAsync(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ArcApplicationResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ArcApplicationResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string machineName, string applicationName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ArcCertificateCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource>, System.Collections.IEnumerable
    {
        protected ArcCertificateCollection() { }
        public virtual Azure.Response<bool> Exists(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource> Get(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource>> GetAsync(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource> GetIfExists(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource>> GetIfExistsAsync(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ArcCertificateResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ArcCertificateResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string machineName, string certificateName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ArcDeviceInformationCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource>, System.Collections.IEnumerable
    {
        protected ArcDeviceInformationCollection() { }
        public virtual Azure.Response<bool> Exists(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource> Get(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource>> GetAsync(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource> GetIfExists(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource>> GetIfExistsAsync(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ArcDeviceInformationResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ArcDeviceInformationResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string machineName, string deviceInformationName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ArcFirmwareCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource>, System.Collections.IEnumerable
    {
        protected ArcFirmwareCollection() { }
        public virtual Azure.Response<bool> Exists(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource> Get(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource>> GetAsync(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource> GetIfExists(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource>> GetIfExistsAsync(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ArcFirmwareResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ArcFirmwareResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string machineName, string firmwareName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ArcGroupCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource>, System.Collections.IEnumerable
    {
        protected ArcGroupCollection() { }
        public virtual Azure.Response<bool> Exists(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource> Get(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource>> GetAsync(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource> GetIfExists(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource>> GetIfExistsAsync(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ArcGroupResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ArcGroupResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string machineName, string groupName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ArcServiceCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource>, System.Collections.IEnumerable
    {
        protected ArcServiceCollection() { }
        public virtual Azure.Response<bool> Exists(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource> Get(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource>> GetAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource> GetIfExists(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource>> GetIfExistsAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ArcServiceResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ArcServiceResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string machineName, string serviceName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ArcUserCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource>, System.Collections.IEnumerable
    {
        protected ArcUserCollection() { }
        public virtual Azure.Response<bool> Exists(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource> Get(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource>> GetAsync(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource> GetIfExists(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource>> GetIfExistsAsync(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ArcUserResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ArcUserResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string machineName, string userName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ArcWindowsRoleCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource>, System.Collections.IEnumerable
    {
        protected ArcWindowsRoleCollection() { }
        public virtual Azure.Response<bool> Exists(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource> Get(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource>> GetAsync(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource> GetIfExists(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource>> GetIfExistsAsync(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ArcWindowsRoleResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ArcWindowsRoleResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string machineName, string windowsRoleName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AzureResourceManagerGuestConfigurationInventoryContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerGuestConfigurationInventoryContext() { }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.AzureResourceManagerGuestConfigurationInventoryContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class GuestConfigurationInventoryApplicationData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>
    {
        internal GuestConfigurationInventoryApplicationData() { }
        public Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryCertificateData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>
    {
        internal GuestConfigurationInventoryCertificateData() { }
        public Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryDeviceInformationData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>
    {
        internal GuestConfigurationInventoryDeviceInformationData() { }
        public Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class GuestConfigurationInventoryExtensions
    {
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationCollection GetAllArcDeviceInformation(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationCollection GetAllVmDeviceInformation(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource> GetArcApplication(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource>> GetArcApplicationAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource GetArcApplicationResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationCollection GetArcApplications(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource> GetArcCertificate(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource>> GetArcCertificateAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource GetArcCertificateResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateCollection GetArcCertificates(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource> GetArcDeviceInformation(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource>> GetArcDeviceInformationAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource GetArcDeviceInformationResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource> GetArcFirmware(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource>> GetArcFirmwareAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource GetArcFirmwareResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareCollection GetArcFirmwares(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource> GetArcGroup(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource>> GetArcGroupAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource GetArcGroupResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupCollection GetArcGroups(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource> GetArcService(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource>> GetArcServiceAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource GetArcServiceResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceCollection GetArcServices(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource> GetArcUser(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource>> GetArcUserAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource GetArcUserResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserCollection GetArcUsers(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource> GetArcWindowsRole(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource>> GetArcWindowsRoleAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource GetArcWindowsRoleResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleCollection GetArcWindowsRoles(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource> GetVmApplication(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource>> GetVmApplicationAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource GetVmApplicationResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationCollection GetVmApplications(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource> GetVmCertificate(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource>> GetVmCertificateAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource GetVmCertificateResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateCollection GetVmCertificates(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource> GetVmDeviceInformation(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource>> GetVmDeviceInformationAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource GetVmDeviceInformationResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource> GetVmFirmware(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource>> GetVmFirmwareAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource GetVmFirmwareResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareCollection GetVmFirmwares(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource> GetVmGroup(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource>> GetVmGroupAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource GetVmGroupResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupCollection GetVmGroups(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource> GetVmService(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource>> GetVmServiceAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource GetVmServiceResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceCollection GetVmServices(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource> GetVmUser(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource>> GetVmUserAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource GetVmUserResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmUserCollection GetVmUsers(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource> GetVmWindowsRole(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource>> GetVmWindowsRoleAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource GetVmWindowsRoleResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleCollection GetVmWindowsRoles(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
    }
    public partial class GuestConfigurationInventoryFirmwareData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>
    {
        internal GuestConfigurationInventoryFirmwareData() { }
        public Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryGroupData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>
    {
        internal GuestConfigurationInventoryGroupData() { }
        public Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryServiceData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>
    {
        internal GuestConfigurationInventoryServiceData() { }
        public Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryUserData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>
    {
        internal GuestConfigurationInventoryUserData() { }
        public Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmApplicationCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource>, System.Collections.IEnumerable
    {
        protected VmApplicationCollection() { }
        public virtual Azure.Response<bool> Exists(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource> Get(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource>> GetAsync(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource> GetIfExists(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource>> GetIfExistsAsync(string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class VmApplicationResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected VmApplicationResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string vmName, string applicationName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmCertificateCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource>, System.Collections.IEnumerable
    {
        protected VmCertificateCollection() { }
        public virtual Azure.Response<bool> Exists(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource> Get(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource>> GetAsync(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource> GetIfExists(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource>> GetIfExistsAsync(string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class VmCertificateResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected VmCertificateResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string vmName, string certificateName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmDeviceInformationCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource>, System.Collections.IEnumerable
    {
        protected VmDeviceInformationCollection() { }
        public virtual Azure.Response<bool> Exists(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource> Get(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource>> GetAsync(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource> GetIfExists(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource>> GetIfExistsAsync(string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class VmDeviceInformationResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected VmDeviceInformationResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string vmName, string deviceInformationName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmFirmwareCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource>, System.Collections.IEnumerable
    {
        protected VmFirmwareCollection() { }
        public virtual Azure.Response<bool> Exists(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource> Get(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource>> GetAsync(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource> GetIfExists(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource>> GetIfExistsAsync(string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class VmFirmwareResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected VmFirmwareResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string vmName, string firmwareName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmGroupCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource>, System.Collections.IEnumerable
    {
        protected VmGroupCollection() { }
        public virtual Azure.Response<bool> Exists(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource> Get(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource>> GetAsync(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource> GetIfExists(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource>> GetIfExistsAsync(string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class VmGroupResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected VmGroupResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string vmName, string groupName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmServiceCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource>, System.Collections.IEnumerable
    {
        protected VmServiceCollection() { }
        public virtual Azure.Response<bool> Exists(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource> Get(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource>> GetAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource> GetIfExists(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource>> GetIfExistsAsync(string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class VmServiceResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected VmServiceResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string vmName, string serviceName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmUserCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource>, System.Collections.IEnumerable
    {
        protected VmUserCollection() { }
        public virtual Azure.Response<bool> Exists(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource> Get(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource>> GetAsync(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource> GetIfExists(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource>> GetIfExistsAsync(string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class VmUserResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected VmUserResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string vmName, string userName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmWindowsRoleCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource>, System.Collections.IEnumerable
    {
        protected VmWindowsRoleCollection() { }
        public virtual Azure.Response<bool> Exists(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource> Get(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource>> GetAsync(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource> GetIfExists(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource>> GetIfExistsAsync(string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class VmWindowsRoleResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected VmWindowsRoleResource() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string vmName, string windowsRoleName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WindowsRoleData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>
    {
        internal WindowsRoleData() { }
        public Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}
namespace Azure.ResourceManager.GuestConfiguration.Inventory.Mocking
{
    public partial class MockableGuestConfigurationInventoryArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableGuestConfigurationInventoryArmClient() { }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationCollection GetAllArcDeviceInformation(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationCollection GetAllVmDeviceInformation(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource> GetArcApplication(Azure.Core.ResourceIdentifier scope, string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource>> GetArcApplicationAsync(Azure.Core.ResourceIdentifier scope, string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationResource GetArcApplicationResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcApplicationCollection GetArcApplications(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource> GetArcCertificate(Azure.Core.ResourceIdentifier scope, string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource>> GetArcCertificateAsync(Azure.Core.ResourceIdentifier scope, string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateResource GetArcCertificateResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcCertificateCollection GetArcCertificates(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource> GetArcDeviceInformation(Azure.Core.ResourceIdentifier scope, string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource>> GetArcDeviceInformationAsync(Azure.Core.ResourceIdentifier scope, string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcDeviceInformationResource GetArcDeviceInformationResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource> GetArcFirmware(Azure.Core.ResourceIdentifier scope, string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource>> GetArcFirmwareAsync(Azure.Core.ResourceIdentifier scope, string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareResource GetArcFirmwareResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcFirmwareCollection GetArcFirmwares(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource> GetArcGroup(Azure.Core.ResourceIdentifier scope, string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource>> GetArcGroupAsync(Azure.Core.ResourceIdentifier scope, string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupResource GetArcGroupResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcGroupCollection GetArcGroups(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource> GetArcService(Azure.Core.ResourceIdentifier scope, string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource>> GetArcServiceAsync(Azure.Core.ResourceIdentifier scope, string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceResource GetArcServiceResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcServiceCollection GetArcServices(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource> GetArcUser(Azure.Core.ResourceIdentifier scope, string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource>> GetArcUserAsync(Azure.Core.ResourceIdentifier scope, string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserResource GetArcUserResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcUserCollection GetArcUsers(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource> GetArcWindowsRole(Azure.Core.ResourceIdentifier scope, string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource>> GetArcWindowsRoleAsync(Azure.Core.ResourceIdentifier scope, string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleResource GetArcWindowsRoleResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.ArcWindowsRoleCollection GetArcWindowsRoles(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource> GetVmApplication(Azure.Core.ResourceIdentifier scope, string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource>> GetVmApplicationAsync(Azure.Core.ResourceIdentifier scope, string applicationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationResource GetVmApplicationResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmApplicationCollection GetVmApplications(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource> GetVmCertificate(Azure.Core.ResourceIdentifier scope, string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource>> GetVmCertificateAsync(Azure.Core.ResourceIdentifier scope, string certificateName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateResource GetVmCertificateResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmCertificateCollection GetVmCertificates(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource> GetVmDeviceInformation(Azure.Core.ResourceIdentifier scope, string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource>> GetVmDeviceInformationAsync(Azure.Core.ResourceIdentifier scope, string deviceInformationName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmDeviceInformationResource GetVmDeviceInformationResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource> GetVmFirmware(Azure.Core.ResourceIdentifier scope, string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource>> GetVmFirmwareAsync(Azure.Core.ResourceIdentifier scope, string firmwareName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareResource GetVmFirmwareResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmFirmwareCollection GetVmFirmwares(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource> GetVmGroup(Azure.Core.ResourceIdentifier scope, string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource>> GetVmGroupAsync(Azure.Core.ResourceIdentifier scope, string groupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupResource GetVmGroupResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmGroupCollection GetVmGroups(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource> GetVmService(Azure.Core.ResourceIdentifier scope, string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource>> GetVmServiceAsync(Azure.Core.ResourceIdentifier scope, string serviceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceResource GetVmServiceResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmServiceCollection GetVmServices(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource> GetVmUser(Azure.Core.ResourceIdentifier scope, string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource>> GetVmUserAsync(Azure.Core.ResourceIdentifier scope, string userName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmUserResource GetVmUserResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmUserCollection GetVmUsers(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource> GetVmWindowsRole(Azure.Core.ResourceIdentifier scope, string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource>> GetVmWindowsRoleAsync(Azure.Core.ResourceIdentifier scope, string windowsRoleName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleResource GetVmWindowsRoleResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.GuestConfiguration.Inventory.VmWindowsRoleCollection GetVmWindowsRoles(Azure.Core.ResourceIdentifier scope) { throw null; }
    }
}
namespace Azure.ResourceManager.GuestConfiguration.Inventory.Models
{
    public static partial class ArmGuestConfigurationInventoryModelFactory
    {
        public static Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryApplicationData GuestConfigurationInventoryApplicationData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties properties = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties GuestConfigurationInventoryApplicationProperties(System.DateTimeOffset? lastObservedOn = default(System.DateTimeOffset?), string version = null, string publisher = null, string architecture = null, string applicationType = null, string displayName = null, string productCode = null, string packageCode = null, string description = null, System.DateTimeOffset? installedOn = default(System.DateTimeOffset?), string installLocation = null, string installSource = null, string packageSource = null, System.Uri uri = null, string uninstallString = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryCertificateData GuestConfigurationInventoryCertificateData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties GuestConfigurationInventoryCertificateProperties(System.DateTimeOffset? lastObservedOn = default(System.DateTimeOffset?), string subject = null, string issuer = null, System.DateTimeOffset? notBeforeOn = default(System.DateTimeOffset?), System.DateTimeOffset? notAfterOn = default(System.DateTimeOffset?), string thumbprint = null, string serialNumber = null, bool? hasPrivateKey = default(bool?), string keyAlgorithm = null, int? keySize = default(int?), System.Collections.Generic.IEnumerable<string> keyUsage = null, System.Collections.Generic.IEnumerable<string> extendedKeyUsage = null, System.Collections.Generic.IEnumerable<string> subjectAlternativeNames = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryDeviceInformationData GuestConfigurationInventoryDeviceInformationData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties properties = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties GuestConfigurationInventoryDeviceInformationProperties(System.DateTimeOffset? lastObservedOn = default(System.DateTimeOffset?), string biosVersion = null, System.DateTimeOffset? biosReleasedOn = default(System.DateTimeOffset?), string systemManufacturer = null, string systemProductName = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryFirmwareData GuestConfigurationInventoryFirmwareData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties properties = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties GuestConfigurationInventoryFirmwareProperties(System.DateTimeOffset? lastObservedOn = default(System.DateTimeOffset?), System.Collections.Generic.IEnumerable<string> firmwareClasses = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryGroupData GuestConfigurationInventoryGroupData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties properties = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties GuestConfigurationInventoryGroupProperties(System.DateTimeOffset? lastObservedOn = default(System.DateTimeOffset?), string groupId = null, bool? isLocalAccount = default(bool?), string comment = null, System.Collections.Generic.IEnumerable<string> members = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryServiceData GuestConfigurationInventoryServiceData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties GuestConfigurationInventoryServiceProperties(System.DateTimeOffset? lastObservedOn = default(System.DateTimeOffset?), string displayName = null, string serviceType = null, string description = null, string status = null, string state = null, int? processId = default(int?), string startType = null, string pathName = null, string userName = null, bool? canPause = default(bool?), bool? canStop = default(bool?), bool? isAutoStartDelayed = default(bool?), bool? isStarted = default(bool?), int? exitCode = default(int?), string errorControl = null, int? checkpoint = default(int?), bool? canInteractWithDesktop = default(bool?)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.GuestConfigurationInventoryUserData GuestConfigurationInventoryUserData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties properties = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties GuestConfigurationInventoryUserProperties(System.DateTimeOffset? lastObservedOn = default(System.DateTimeOffset?), string fullName = null, string description = null, string sid = null, string domain = null, bool? isEnabled = default(bool?), bool? isLockedOut = default(bool?), bool? canChangePassword = default(bool?), bool? doesPasswordExpire = default(bool?), System.DateTimeOffset? passwordExpiresOn = default(System.DateTimeOffset?), System.DateTimeOffset? passwordLastSetOn = default(System.DateTimeOffset?), bool? isPasswordRequired = default(bool?), System.DateTimeOffset? accountExpiresOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.WindowsRoleData WindowsRoleData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties properties = null) { throw null; }
        public static Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties WindowsRoleProperties(System.DateTimeOffset? lastObservedOn = default(System.DateTimeOffset?), string displayName = null, string description = null, string installedState = null, string path = null, string parentRole = null, System.Collections.Generic.IEnumerable<string> dependsOn = null, System.Collections.Generic.IEnumerable<string> subFeatures = null) { throw null; }
    }
    public partial class GuestConfigurationInventoryApplicationProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties>
    {
        internal GuestConfigurationInventoryApplicationProperties() { }
        public string ApplicationType { get { throw null; } }
        public string Architecture { get { throw null; } }
        public string Description { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public System.DateTimeOffset? InstalledOn { get { throw null; } }
        public string InstallLocation { get { throw null; } }
        public string InstallSource { get { throw null; } }
        public System.DateTimeOffset? LastObservedOn { get { throw null; } }
        public string PackageCode { get { throw null; } }
        public string PackageSource { get { throw null; } }
        public string ProductCode { get { throw null; } }
        public string Publisher { get { throw null; } }
        public string UninstallString { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        public string Version { get { throw null; } }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryApplicationProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryCertificateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties>
    {
        internal GuestConfigurationInventoryCertificateProperties() { }
        public System.Collections.Generic.IReadOnlyList<string> ExtendedKeyUsage { get { throw null; } }
        public bool? HasPrivateKey { get { throw null; } }
        public string Issuer { get { throw null; } }
        public string KeyAlgorithm { get { throw null; } }
        public int? KeySize { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> KeyUsage { get { throw null; } }
        public System.DateTimeOffset? LastObservedOn { get { throw null; } }
        public System.DateTimeOffset? NotAfterOn { get { throw null; } }
        public System.DateTimeOffset? NotBeforeOn { get { throw null; } }
        public string SerialNumber { get { throw null; } }
        public string Subject { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> SubjectAlternativeNames { get { throw null; } }
        public string Thumbprint { get { throw null; } }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryCertificateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryDeviceInformationProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties>
    {
        internal GuestConfigurationInventoryDeviceInformationProperties() { }
        public System.DateTimeOffset? BiosReleasedOn { get { throw null; } }
        public string BiosVersion { get { throw null; } }
        public System.DateTimeOffset? LastObservedOn { get { throw null; } }
        public string SystemManufacturer { get { throw null; } }
        public string SystemProductName { get { throw null; } }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryDeviceInformationProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryFirmwareProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties>
    {
        internal GuestConfigurationInventoryFirmwareProperties() { }
        public System.Collections.Generic.IReadOnlyList<string> FirmwareClasses { get { throw null; } }
        public System.DateTimeOffset? LastObservedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryFirmwareProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryGroupProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties>
    {
        internal GuestConfigurationInventoryGroupProperties() { }
        public string Comment { get { throw null; } }
        public string GroupId { get { throw null; } }
        public bool? IsLocalAccount { get { throw null; } }
        public System.DateTimeOffset? LastObservedOn { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> Members { get { throw null; } }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryGroupProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryServiceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties>
    {
        internal GuestConfigurationInventoryServiceProperties() { }
        public bool? CanInteractWithDesktop { get { throw null; } }
        public bool? CanPause { get { throw null; } }
        public bool? CanStop { get { throw null; } }
        public int? Checkpoint { get { throw null; } }
        public string Description { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public string ErrorControl { get { throw null; } }
        public int? ExitCode { get { throw null; } }
        public bool? IsAutoStartDelayed { get { throw null; } }
        public bool? IsStarted { get { throw null; } }
        public System.DateTimeOffset? LastObservedOn { get { throw null; } }
        public string PathName { get { throw null; } }
        public int? ProcessId { get { throw null; } }
        public string ServiceType { get { throw null; } }
        public string StartType { get { throw null; } }
        public string State { get { throw null; } }
        public string Status { get { throw null; } }
        public string UserName { get { throw null; } }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryServiceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GuestConfigurationInventoryUserProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties>
    {
        internal GuestConfigurationInventoryUserProperties() { }
        public System.DateTimeOffset? AccountExpiresOn { get { throw null; } }
        public bool? CanChangePassword { get { throw null; } }
        public string Description { get { throw null; } }
        public bool? DoesPasswordExpire { get { throw null; } }
        public string Domain { get { throw null; } }
        public string FullName { get { throw null; } }
        public bool? IsEnabled { get { throw null; } }
        public bool? IsLockedOut { get { throw null; } }
        public bool? IsPasswordRequired { get { throw null; } }
        public System.DateTimeOffset? LastObservedOn { get { throw null; } }
        public System.DateTimeOffset? PasswordExpiresOn { get { throw null; } }
        public System.DateTimeOffset? PasswordLastSetOn { get { throw null; } }
        public string Sid { get { throw null; } }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.GuestConfigurationInventoryUserProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WindowsRoleProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties>
    {
        internal WindowsRoleProperties() { }
        public System.Collections.Generic.IReadOnlyList<string> DependsOn { get { throw null; } }
        public string Description { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public string InstalledState { get { throw null; } }
        public System.DateTimeOffset? LastObservedOn { get { throw null; } }
        public string ParentRole { get { throw null; } }
        public string Path { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> SubFeatures { get { throw null; } }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.GuestConfiguration.Inventory.Models.WindowsRoleProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

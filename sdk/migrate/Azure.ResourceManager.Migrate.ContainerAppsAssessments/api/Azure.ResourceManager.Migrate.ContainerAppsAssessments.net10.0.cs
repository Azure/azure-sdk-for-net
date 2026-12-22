namespace Azure.ResourceManager.Migrate.ContainerAppsAssessments
{
    public partial class AssessedWebApplicationCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource>, System.Collections.IEnumerable
    {
        protected AssessedWebApplicationCollection() { }
        public virtual Azure.Response<bool> Exists(string assessedWorkload, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessedWorkload, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource> Get(string assessedWorkload, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource>> GetAsync(string assessedWorkload, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource> GetIfExists(string assessedWorkload, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource>> GetIfExistsAsync(string assessedWorkload, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AssessedWebApplicationData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>
    {
        internal AssessedWebApplicationData() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedWebApplicationResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AssessedWebApplicationResource() { }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string assessedWorkload) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AzureResourceManagerMigrateContainerAppsAssessmentsContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerMigrateContainerAppsAssessmentsContext() { }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.AzureResourceManagerMigrateContainerAppsAssessmentsContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class ContainerAppsAssessmentCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>, System.Collections.IEnumerable
    {
        protected ContainerAppsAssessmentCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string assessmentName, Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string assessmentName, Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> Get(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>> GetAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> GetIfExists(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>> GetIfExistsAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ContainerAppsAssessmentConfigCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource>, System.Collections.IEnumerable
    {
        protected ContainerAppsAssessmentConfigCollection() { }
        public virtual Azure.Response<bool> Exists(string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource> Get(string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource>> GetAsync(string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource> GetIfExists(string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource>> GetIfExistsAsync(string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ContainerAppsAssessmentConfigData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>
    {
        internal ContainerAppsAssessmentConfigData() { }
        public System.Collections.Generic.IReadOnlyDictionary<string, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup> ContainerAppsAssessmentOptionsEdges { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentConfigResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ContainerAppsAssessmentConfigResource() { }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentOptionsName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>
    {
        public ContainerAppsAssessmentData() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ContainerAppsAssessmentResource() { }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource> GetAssessedWebApplication(string assessedWorkload, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource>> GetAssessedWebApplicationAsync(string assessedWorkload, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationCollection GetAssessedWebApplications() { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail> GetContainerAppsCostDetails(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail> GetContainerAppsCostDetailsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource> GetContainerAppsManagedEnvironment(string managedEnvironmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource>> GetContainerAppsManagedEnvironmentAsync(string managedEnvironmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentCollection GetContainerAppsManagedEnvironments() { throw null; }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryCollection GetContainerAppsSummaries() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource> GetContainerAppsSummary(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource>> GetContainerAppsSummaryAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult> GetReportDownloadUri(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult>> GetReportDownloadUriAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class ContainerAppsManagedEnvironmentCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource>, System.Collections.IEnumerable
    {
        protected ContainerAppsManagedEnvironmentCollection() { }
        public virtual Azure.Response<bool> Exists(string managedEnvironmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string managedEnvironmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource> Get(string managedEnvironmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource>> GetAsync(string managedEnvironmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource> GetIfExists(string managedEnvironmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource>> GetIfExistsAsync(string managedEnvironmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ContainerAppsManagedEnvironmentData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>
    {
        internal ContainerAppsManagedEnvironmentData() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsManagedEnvironmentResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ContainerAppsManagedEnvironmentResource() { }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string managedEnvironmentName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsSummaryCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource>, System.Collections.IEnumerable
    {
        protected ContainerAppsSummaryCollection() { }
        public virtual Azure.Response<bool> Exists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource> Get(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource>> GetAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource> GetIfExists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource>> GetIfExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ContainerAppsSummaryData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>
    {
        internal ContainerAppsSummaryData() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsSummaryResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ContainerAppsSummaryResource() { }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string summaryName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class MigrateContainerAppsAssessmentsExtensions
    {
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource GetAssessedWebApplicationResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> GetContainerAppsAssessment(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>> GetContainerAppsAssessmentAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource> GetContainerAppsAssessmentConfig(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource>> GetContainerAppsAssessmentConfigAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource GetContainerAppsAssessmentConfigResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigCollection GetContainerAppsAssessmentConfigs(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource GetContainerAppsAssessmentResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentCollection GetContainerAppsAssessments(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource GetContainerAppsManagedEnvironmentResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource GetContainerAppsSummaryResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.ContainerAppsAssessments.Mocking
{
    public partial class MockableMigrateContainerAppsAssessmentsArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateContainerAppsAssessmentsArmClient() { }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationResource GetAssessedWebApplicationResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource GetContainerAppsAssessmentConfigResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource GetContainerAppsAssessmentResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentResource GetContainerAppsManagedEnvironmentResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryResource GetContainerAppsSummaryResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableMigrateContainerAppsAssessmentsResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateContainerAppsAssessmentsResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource> GetContainerAppsAssessment(string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentResource>> GetContainerAppsAssessmentAsync(string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource> GetContainerAppsAssessmentConfig(string projectName, string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigResource>> GetContainerAppsAssessmentConfigAsync(string projectName, string assessmentOptionsName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigCollection GetContainerAppsAssessmentConfigs(string projectName) { throw null; }
        public virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentCollection GetContainerAppsAssessments(string projectName) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models
{
    public static partial class ArmMigrateContainerAppsAssessmentsModelFactory
    {
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.AssessedWebApplicationData AssessedWebApplicationData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties AssessedWebApplicationProperties(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType? workloadType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage> linkages = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation> recommendations = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult recommendationResult = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType webAppType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails AssessmentDetails(float? confidenceRatingInPercentage = default(float?), System.DateTimeOffset? pricesOn = default(System.DateTimeOffset?), System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus? status = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp ContainerApp(Azure.Core.ResourceIdentifier containerAppId = null, string containerAppName = null, string environmentName = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType? workloadProfileType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku? sku = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku?), double? cores = default(double?), double? memoryInGib = default(double?), double? monthlyCost = default(double?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings ContainerAppsAssessmentBillingSettings(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram? licensingProgram = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram?), string subscriptionId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentConfigData ContainerAppsAssessmentConfigData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IReadOnlyDictionary<string, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup> containerAppsAssessmentOptionsEdges = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount ContainerAppsAssessmentCostAmount(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType? name = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType?), float? value = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails ContainerAppsAssessmentCostDetails(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption? savingsOption = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount> costAmounts = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsAssessmentData ContainerAppsAssessmentData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink ContainerAppsAssessmentInformationLink(string title = null, System.Uri uri = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage ContainerAppsAssessmentLinkage(string workloadName = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType? linkageType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind? kind = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind?), Azure.Core.ResourceIdentifier armId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails ContainerAppsAssessmentManagementDetails(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType? name = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount> readinessCounts = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup ContainerAppsAssessmentOptionsOutboundEdgeGroup(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku> skus = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType> workloadProfileTypes = null, System.Collections.Generic.IEnumerable<Azure.Core.AzureLocation> targetLocations = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency> currencies = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption> savingsOptions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram> licensingPrograms = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration ContainerAppsAssessmentPerformanceConfiguration(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile? percentile = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange? timeRange = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange?), System.DateTimeOffset? performanceDataStartsOn = default(System.DateTimeOffset?), System.DateTimeOffset? performanceDataEndsOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties ContainerAppsAssessmentProperties(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope scope = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings settings = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails details = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount ContainerAppsAssessmentReadinessCount(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness? name = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness?), int? value = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation ContainerAppsAssessmentRecommendation(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration configuration = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType> recommendedForStrategies = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform? migrationPlatform = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform?), float? confidenceScore = default(float?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness? migrationSuitabilityReadiness = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness? securitySuitabilityReadiness = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails> totalCosts = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails> totalSavings = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues> migrationIssues = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku> skus = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration ContainerAppsAssessmentRecommendationConfiguration(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget? azureTarget = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion? sizingCriterion = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult ContainerAppsAssessmentRecommendationResult(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements request = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements limit = null, string environmentName = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType workloadProfileType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType), int minReplicas = 0, int maxReplicas = 0) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult ContainerAppsAssessmentReportDownloadResult(System.Uri assessmentReportUri = null, System.DateTimeOffset expiresOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount ContainerAppsAssessmentSavingsAmount(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType? name = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType?), float? value = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails ContainerAppsAssessmentSavingsDetails(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption? savingsOption = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount> savingsAmounts = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings ContainerAppsAssessmentSavingsSettings(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption? savingsOption = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer? azureOfferCode = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope ContainerAppsAssessmentScope(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType? scopeType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType?), Azure.Core.ResourceIdentifier serverGroupId = null, string azureResourceGraphQuery = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings ContainerAppsAssessmentSettings(Azure.Core.AzureLocation? azureLocation = default(Azure.Core.AzureLocation?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency? currency = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency?), float? scalingFactor = default(float?), float? discountPercentage = default(float?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion? sizingCriterion = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration performanceConfiguration = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings savingsSettings = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings billingSettings = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType? environmentType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku sku = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType workloadProfileType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku ContainerAppsAssessmentSku(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind? kind = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind?), string resourceUri = null, string displayName = null, string id = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType? type = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation> sources = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails details = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability ContainerAppsAssessmentSkuCapability(string name = null, string value = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails ContainerAppsAssessmentSkuDetails(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType? skuType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType?), string skuName = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability> capabilities = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails> totalCosts = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails> totalSavings = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails ContainerAppsAssessmentSourceDetails(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource? sourceName = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType? sourceType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform? platform = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform?), int? count = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation ContainerAppsAssessmentSourceRecommendation(string name = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness? migrationSuitabilityReadiness = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails ContainerAppsAssessmentTargetDetails(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget? targetName = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType? targetType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform? platform = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform?), int? count = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping ContainerAppsAssessmentTargetSourceMapping(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource? source = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget? target = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget?), int? sourceCount = default(int?), int? targetCount = default(int?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails migrationDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails> managementDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails> costDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails> savingsDetails = null, double? confidenceScore = default(double?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements ContainerAppsComputeRequirements(float cores = 0f, float memory = 0f) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail ContainerAppsCostDetail(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties ContainerAppsCostDetailProperties(Azure.Core.ResourceIdentifier containerAppId = null, string containerAppName = null, string environmentName = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType? workloadProfileType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku? sku = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku?), double? cores = default(double?), double? memoryInGib = default(double?), double? monthlyCost = default(double?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsManagedEnvironmentData ContainerAppsManagedEnvironmentData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties ContainerAppsManagedEnvironmentProperties(Azure.Core.AzureLocation? region = default(Azure.Core.AzureLocation?), Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType? workloadProfileType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType?), double? cores = default(double?), double? memoryInGib = default(double?), int? numberOfContainerApps = default(int?), double? monthlyCost = default(double?), double? managementFeeMonthlyCost = default(double?), System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp> containerApps = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.ContainerAppsSummaryData ContainerAppsSummaryData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties ContainerAppsSummaryProperties(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType? summaryType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType?), string summaryName = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails> sources = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails> targets = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping> targetSourceMappings = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails> costComponents = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails> savingsComponents = null, int webAppCount = 0, int webServerCount = 0, int machineCount = 0) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails MigrationDetails(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount> readinessCounts = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType? migrationType = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType?)) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues MigrationIssues(string issueCode = null, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory? issueCategory = default(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory?), string issueDescription = null, string possibleCause = null, System.Collections.Generic.IEnumerable<string> recommendedActions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink> informationLinks = null) { throw null; }
    }
    public partial class AssessedWebApplicationProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties>
    {
        internal AssessedWebApplicationProperties() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage> Linkages { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult RecommendationResult { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation> Recommendations { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType WebAppType { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType? WorkloadType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessedWebApplicationProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessmentDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails>
    {
        public AssessmentDetails() { }
        public float? ConfidenceRatingInPercentage { get { throw null; } }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public System.DateTimeOffset? PricesOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus? Status { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AssessmentSource : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AssessmentSource(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource Iis { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource MySqlServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource OracleDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource OracleServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource SapInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource SpringbootApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource SqlDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource SqlInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource TomCat { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource WebApps { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AssessmentStatus : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AssessmentStatus(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus Completed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus Created { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus Deleted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus Invalid { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus OutDated { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus OutOfSync { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus Running { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus Updated { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureCurrency : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureCurrency(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Ars { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Aud { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Brl { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Cad { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Chf { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Cny { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Dkk { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Eur { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Gbp { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Hkd { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Idr { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Inr { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Jpy { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Krw { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Mxn { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Myr { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Nok { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Nzd { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Rub { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Sar { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Sek { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Try { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Twd { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Usd { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency Zar { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureManagementOfferingType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureManagementOfferingType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType AzureBackup { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType AzureMonitor { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType AzureUpdateManager { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType No { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType ScomManagedInstance { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureOffer : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureOffer(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer EA { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer Msazr0003P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer Msazr0023P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer Msazrusgov0003P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer Msmcazr0044P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer Msmcazr0059P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer Msmcazr0060P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer Msmcazr0063P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer SavingsPlan1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer SavingsPlan3Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureTarget : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureTarget(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget Aks { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget Avs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget AzureAppService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget AzureAppServiceContainer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget AzureSpringApps { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget AzureSqlVm { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget AzureVm { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget ContainerApps { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget MySqlFlexibleServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget OracleIaasVm { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget PostgreSqlFlexibleServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget SapAzureInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget SqlDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget SqlManagedInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerApp : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp>
    {
        internal ContainerApp() { }
        public Azure.Core.ResourceIdentifier ContainerAppId { get { throw null; } }
        public string ContainerAppName { get { throw null; } }
        public double? Cores { get { throw null; } }
        public string EnvironmentName { get { throw null; } }
        public double? MemoryInGib { get { throw null; } }
        public double? MonthlyCost { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku? Sku { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType? WorkloadProfileType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentBillingSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings>
    {
        public ContainerAppsAssessmentBillingSettings() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram? LicensingProgram { get { throw null; } set { } }
        public string SubscriptionId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentCostAmount : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount>
    {
        internal ContainerAppsAssessmentCostAmount() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentCostDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails>
    {
        internal ContainerAppsAssessmentCostDetails() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostAmount> CostAmounts { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption? SavingsOption { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentCostType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentCostType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType DataProtectionService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonitoringService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyAvsExternalStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyAvsNetworkCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyAvsNodeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyAzureHybridCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyBandwidthCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyComputeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyLicensingCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyLinuxAzureHybridCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyManagementCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyPremiumStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyPremiumV2StorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlySecurityCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyStandardHddStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyStandardSsdStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyUltraDiskCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType MonthlyUltraStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType PatchingService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType TotalMonthlyCost { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentEnvironmentType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentEnvironmentType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType DevTest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType Production { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentInformationLink : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink>
    {
        internal ContainerAppsAssessmentInformationLink() { }
        public string Title { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentLicensingProgram : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentLicensingProgram(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram EA { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram Mca { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram Retail { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentLinkage : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage>
    {
        internal ContainerAppsAssessmentLinkage() { }
        public Azure.Core.ResourceIdentifier ArmId { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind? Kind { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType? LinkageType { get { throw null; } }
        public string WorkloadName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkage>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentLinkageKind : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentLinkageKind(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind Database { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind Instance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind Server { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind WebApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind WebServer { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentLinkageType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentLinkageType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType Parent { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType Source { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLinkageType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentManagementDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails>
    {
        internal ContainerAppsAssessmentManagementDetails() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureManagementOfferingType? Name { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount> ReadinessCounts { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentOptionsOutboundEdgeGroup : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup>
    {
        internal ContainerAppsAssessmentOptionsOutboundEdgeGroup() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency> Currencies { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentLicensingProgram> LicensingPrograms { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption> SavingsOptions { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku> Skus { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Core.AzureLocation> TargetLocations { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType> WorkloadProfileTypes { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentOptionsOutboundEdgeGroup>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentPercentile : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentPercentile(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile Percentile50 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile Percentile90 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile Percentile95 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile Percentile99 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile PercentileUnknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentPerformanceConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration>
    {
        public ContainerAppsAssessmentPerformanceConfiguration() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPercentile? Percentile { get { throw null; } set { } }
        public System.DateTimeOffset? PerformanceDataEndsOn { get { throw null; } set { } }
        public System.DateTimeOffset? PerformanceDataStartsOn { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange? TimeRange { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties>
    {
        public ContainerAppsAssessmentProperties() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentDetails Details { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope Scope { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings Settings { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentReadiness : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentReadiness(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness ConditionallySuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness NotSuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness ReadinessUnknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness Suitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness SuitableWithWarnings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentReadinessCount : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount>
    {
        internal ContainerAppsAssessmentReadinessCount() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness? Name { get { throw null; } }
        public int? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentRecommendation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation>
    {
        internal ContainerAppsAssessmentRecommendation() { }
        public float? ConfidenceScore { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration Configuration { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues> MigrationIssues { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform? MigrationPlatform { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness? MigrationSuitabilityReadiness { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType> RecommendedForStrategies { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness? SecuritySuitabilityReadiness { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku> Skus { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails> TotalCosts { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails> TotalSavings { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentRecommendationConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration>
    {
        internal ContainerAppsAssessmentRecommendationConfiguration() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget? AzureTarget { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion? SizingCriterion { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentRecommendationResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult>
    {
        internal ContainerAppsAssessmentRecommendationResult() { }
        public string EnvironmentName { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements Limit { get { throw null; } }
        public int MaxReplicas { get { throw null; } }
        public int MinReplicas { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements Request { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType WorkloadProfileType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentRecommendationResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentReportDownloadResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult>
    {
        internal ContainerAppsAssessmentReportDownloadResult() { }
        public System.Uri AssessmentReportUri { get { throw null; } }
        public System.DateTimeOffset ExpiresOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReportDownloadResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentSavingsAmount : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount>
    {
        internal ContainerAppsAssessmentSavingsAmount() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentSavingsDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails>
    {
        internal ContainerAppsAssessmentSavingsDetails() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsAmount> SavingsAmounts { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption? SavingsOption { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentSavingsOption : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentSavingsOption(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption CustomAzureOfferCode { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption None { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption RI1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption RI3Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption SavingsPlan1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption SavingsPlan3Year { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentSavingsSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings>
    {
        public ContainerAppsAssessmentSavingsSettings() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureOffer? AzureOfferCode { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsOption? SavingsOption { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentSavingsType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentSavingsType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType MonthlyAhubSqlCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType MonthlyAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType MonthlyLinuxAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType MonthlyVcfByolCostDifference { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentScope : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope>
    {
        public ContainerAppsAssessmentScope() { }
        public string AzureResourceGraphQuery { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType? ScopeType { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ServerGroupId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScope>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentScopeType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentScopeType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType AzureResourceGraphQuery { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType ServerGroupId { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentScopeType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings>
    {
        public ContainerAppsAssessmentSettings(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku sku, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType workloadProfileType) { }
        public Azure.Core.AzureLocation? AzureLocation { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentBillingSettings BillingSettings { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureCurrency? Currency { get { throw null; } set { } }
        public float? DiscountPercentage { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentEnvironmentType? EnvironmentType { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentPerformanceConfiguration PerformanceConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsSettings SavingsSettings { get { throw null; } set { } }
        public float? ScalingFactor { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion? SizingCriterion { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku Sku { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType WorkloadProfileType { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentSizingCriterion : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentSizingCriterion(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion AsOnPremises { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion PerformanceBased { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSizingCriterion right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentSku : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku>
    {
        internal ContainerAppsAssessmentSku() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails Details { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public string Id { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind? Kind { get { throw null; } }
        public string ResourceUri { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation> Sources { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType? Type { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSku>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentSkuCapability : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability>
    {
        internal ContainerAppsAssessmentSkuCapability() { }
        public string Name { get { throw null; } }
        public string Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentSkuDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails>
    {
        internal ContainerAppsAssessmentSkuDetails() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuCapability> Capabilities { get { throw null; } }
        public string SkuName { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType? SkuType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails> TotalCosts { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails> TotalSavings { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentSkuKind : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentSkuKind(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind Details { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind Endpoint { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentSkuType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentSkuType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType AppServicePlan { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType AzureSpringApps { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType Compute { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType Network { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType Storage { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSkuType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentSourceDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails>
    {
        internal ContainerAppsAssessmentSourceDetails() { }
        public int? Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform? Platform { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource? SourceName { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType? SourceType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentSourceRecommendation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation>
    {
        internal ContainerAppsAssessmentSourceRecommendation() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadiness? MigrationSuitabilityReadiness { get { throw null; } }
        public string Name { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceRecommendation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentStrategyType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentStrategyType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType CostOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType EffortOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType PaasPreferred { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentStrategyType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentSummaryType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentSummaryType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType Strategy { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType Target { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsAssessmentTargetDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails>
    {
        internal ContainerAppsAssessmentTargetDetails() { }
        public int? Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform? Platform { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget? TargetName { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType? TargetType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsAssessmentTargetSourceMapping : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping>
    {
        internal ContainerAppsAssessmentTargetSourceMapping() { }
        public double? ConfidenceScore { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails> CostDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentManagementDetails> ManagementDetails { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails MigrationDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails> SavingsDetails { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AssessmentSource? Source { get { throw null; } }
        public int? SourceCount { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.AzureTarget? Target { get { throw null; } }
        public int? TargetCount { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsAssessmentTimeRange : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsAssessmentTimeRange(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange Custom { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange Day { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange Month { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange Week { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTimeRange right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ContainerAppsComputeRequirements : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements>
    {
        internal ContainerAppsComputeRequirements() { }
        public float Cores { get { throw null; } }
        public float Memory { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsComputeRequirements>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsCostDetail : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail>
    {
        internal ContainerAppsCostDetail() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetail>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsCostDetailProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties>
    {
        internal ContainerAppsCostDetailProperties() { }
        public Azure.Core.ResourceIdentifier ContainerAppId { get { throw null; } }
        public string ContainerAppName { get { throw null; } }
        public double? Cores { get { throw null; } }
        public string EnvironmentName { get { throw null; } }
        public double? MemoryInGib { get { throw null; } }
        public double? MonthlyCost { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku? Sku { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType? WorkloadProfileType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsCostDetailProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsManagedEnvironmentProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties>
    {
        internal ContainerAppsManagedEnvironmentProperties() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerApp> ContainerApps { get { throw null; } }
        public double? Cores { get { throw null; } }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public double? ManagementFeeMonthlyCost { get { throw null; } }
        public double? MemoryInGib { get { throw null; } }
        public double? MonthlyCost { get { throw null; } }
        public int? NumberOfContainerApps { get { throw null; } }
        public Azure.Core.AzureLocation? Region { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType? WorkloadProfileType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsManagedEnvironmentProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ContainerAppsSummaryProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties>
    {
        internal ContainerAppsSummaryProperties() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentCostDetails> CostComponents { get { throw null; } }
        public int MachineCount { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSavingsDetails> SavingsComponents { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSourceDetails> Sources { get { throw null; } }
        public string SummaryName { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentSummaryType? SummaryType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetDetails> Targets { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentTargetSourceMapping> TargetSourceMappings { get { throw null; } }
        public int WebAppCount { get { throw null; } }
        public int WebServerCount { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsSummaryProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsWorkloadProfileSku : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsWorkloadProfileSku(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku Consumption { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku ConsumptionGpuNC24A100 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku ConsumptionGpuNC8asT4 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedD16 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedD32 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedD4 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedD8 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedE16 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedE32 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedE4 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedE8 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedNC24A100 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedNC48A100 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku DedicatedNC96A100 { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileSku right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ContainerAppsWorkloadProfileType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ContainerAppsWorkloadProfileType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType Any { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType Consumption { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType Dedicated { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsWorkloadProfileType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrateWorkloadType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrateWorkloadType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType Database { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType Host { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType Instance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType ManagementServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType Server { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType WebApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType WebServer { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrateWorkloadType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class MigrationDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails>
    {
        internal MigrationDetails() { }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType? MigrationType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentReadinessCount> ReadinessCounts { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationIssues : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues>
    {
        internal MigrationIssues() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.ContainerAppsAssessmentInformationLink> InformationLinks { get { throw null; } }
        public Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory? IssueCategory { get { throw null; } }
        public string IssueCode { get { throw null; } }
        public string IssueDescription { get { throw null; } }
        public string PossibleCause { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RecommendedActions { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssues>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrationIssuesCategory : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrationIssuesCategory(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory Internal { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory Issue { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory Warning { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationIssuesCategory right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrationPlatform : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrationPlatform(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform Iaas { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform Paas { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform Saas { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationPlatform right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrationType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrationType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType Rearchitect { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType Rehost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType Replatform { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType Retain { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.MigrationType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebServerType : System.IEquatable<Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebServerType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType Iis { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType Tomcat { get { throw null; } }
        public static Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType left, Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models.WebServerType right) { throw null; }
        public override string ToString() { throw null; }
    }
}

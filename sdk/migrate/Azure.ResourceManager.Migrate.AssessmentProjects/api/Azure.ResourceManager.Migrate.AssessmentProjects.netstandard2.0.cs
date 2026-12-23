namespace Azure.ResourceManager.Migrate.AssessmentProjects
{
    public partial class AssessmentProjectCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>, System.Collections.IEnumerable
    {
        protected AssessmentProjectCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> Get(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> GetAsync(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> GetIfExists(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> GetIfExistsAsync(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AssessmentProjectData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>
    {
        public AssessmentProjectData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessmentProjectResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AssessmentProjectResource() { }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryCollection GetAssessmentProjectSummaries() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource> GetAssessmentProjectSummary(string projectSummaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource>> GetAssessmentProjectSummaryAsync(string projectSummaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> GetPrivateEndpointConnection(string privateEndpointConnectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>> GetPrivateEndpointConnectionAsync(string privateEndpointConnectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionCollection GetPrivateEndpointConnections() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource> GetPrivateLinkResource(string privateLinkResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource>> GetPrivateLinkResourceAsync(string privateLinkResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResourceCollection GetPrivateLinkResources() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class AssessmentProjectSummaryCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource>, System.Collections.IEnumerable
    {
        protected AssessmentProjectSummaryCollection() { }
        public virtual Azure.Response<bool> Exists(string projectSummaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string projectSummaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource> Get(string projectSummaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource>> GetAsync(string projectSummaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource> GetIfExists(string projectSummaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource>> GetIfExistsAsync(string projectSummaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AssessmentProjectSummaryData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>
    {
        internal AssessmentProjectSummaryData() { }
        public Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessmentProjectSummaryResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AssessmentProjectSummaryResource() { }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string projectSummaryName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AzureResourceManagerMigrateAssessmentProjectsContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerMigrateAssessmentProjectsContext() { }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.AzureResourceManagerMigrateAssessmentProjectsContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class MigrateAssessmentProjectsExtensions
    {
        public static Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> GetAssessmentProject(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> GetAssessmentProjectAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource GetAssessmentProjectResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectCollection GetAssessmentProjects(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> GetAssessmentProjects(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> GetAssessmentProjectsAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource GetAssessmentProjectSummaryResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource GetPrivateEndpointConnectionResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource GetPrivateLinkResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MigrateAssessmentProjectsPrivateEndpointConnectionData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>
    {
        public MigrateAssessmentProjectsPrivateEndpointConnectionData() { }
        public Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrateAssessmentProjectsPrivateLinkResourceData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>
    {
        internal MigrateAssessmentProjectsPrivateLinkResourceData() { }
        public Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PrivateEndpointConnectionCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>, System.Collections.IEnumerable
    {
        protected PrivateEndpointConnectionCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string privateEndpointConnectionName, Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string privateEndpointConnectionName, Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string privateEndpointConnectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string privateEndpointConnectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> Get(string privateEndpointConnectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>> GetAsync(string privateEndpointConnectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> GetIfExists(string privateEndpointConnectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>> GetIfExistsAsync(string privateEndpointConnectionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class PrivateEndpointConnectionResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected PrivateEndpointConnectionResource() { }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string privateEndpointConnectionName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class PrivateLinkResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected PrivateLinkResource() { }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string privateLinkResourceName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PrivateLinkResourceCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource>, System.Collections.IEnumerable
    {
        protected PrivateLinkResourceCollection() { }
        public virtual Azure.Response<bool> Exists(string privateLinkResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string privateLinkResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource> Get(string privateLinkResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource>> GetAsync(string privateLinkResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource> GetIfExists(string privateLinkResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource>> GetIfExistsAsync(string privateLinkResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.AssessmentProjects.Mocking
{
    public partial class MockableMigrateAssessmentProjectsArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateAssessmentProjectsArmClient() { }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource GetAssessmentProjectResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryResource GetAssessmentProjectSummaryResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.PrivateEndpointConnectionResource GetPrivateEndpointConnectionResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.PrivateLinkResource GetPrivateLinkResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableMigrateAssessmentProjectsResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateAssessmentProjectsResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> GetAssessmentProject(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource>> GetAssessmentProjectAsync(string projectName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectCollection GetAssessmentProjects() { throw null; }
    }
    public partial class MockableMigrateAssessmentProjectsSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateAssessmentProjectsSubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> GetAssessmentProjects(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectResource> GetAssessmentProjectsAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.AssessmentProjects.Models
{
    public static partial class ArmMigrateAssessmentProjectsModelFactory
    {
        public static Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectData AssessmentProjectData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.AssessmentProjectSummaryData AssessmentProjectSummaryData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties AssessmentProjectSummaryProperties(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary> errorSummaryAffectedEntities = null, int? numberOfPrivateEndpointConnections = default(int?), int? numberOfGroups = default(int?), int? numberOfMachines = default(int?), int? numberOfImportMachines = default(int?), int? numberOfAssessments = default(int?), System.DateTimeOffset? lastAssessmentOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary ErrorSummary(string assessmentType = null, int? count = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData MigrateAssessmentProjectsPrivateEndpointConnectionData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateLinkResourceData MigrateAssessmentProjectsPrivateLinkResourceData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties MigrateAssessmentProjectsPrivateLinkResourceProperties(string groupId = null, System.Collections.Generic.IEnumerable<string> requiredMembers = null, System.Collections.Generic.IEnumerable<string> requiredZoneNames = null) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState MigrateAssessmentProjectsPrivateLinkServiceConnectionState(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus? status = default(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus?), string description = null, string actionsRequired = null) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties PrivateEndpointConnectionProperties(System.Collections.Generic.IEnumerable<string> groupIds = null, Azure.Core.ResourceIdentifier privateEndpointId = null, Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState privateLinkServiceConnectionState = null, Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties ProjectProperties(Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState?), System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?), string serviceEndpoint = null, string assessmentSolutionId = null, Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus? projectStatus = default(Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus?), string customerWorkspaceId = null, string customerWorkspaceLocation = null, string publicNetworkAccess = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData> privateEndpointConnections = null, string customerStorageAccountArmId = null) { throw null; }
    }
    public partial class AssessmentProjectSummaryProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties>
    {
        internal AssessmentProjectSummaryProperties() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary> ErrorSummaryAffectedEntities { get { throw null; } }
        public System.DateTimeOffset? LastAssessmentOn { get { throw null; } }
        public int? NumberOfAssessments { get { throw null; } }
        public int? NumberOfGroups { get { throw null; } }
        public int? NumberOfImportMachines { get { throw null; } }
        public int? NumberOfMachines { get { throw null; } }
        public int? NumberOfPrivateEndpointConnections { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.AssessmentProjectSummaryProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ErrorSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary>
    {
        internal ErrorSummary() { }
        public string AssessmentType { get { throw null; } }
        public int? Count { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ErrorSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState Creating { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState left, Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState left, Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus : System.IEquatable<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus Approved { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus Pending { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus Rejected { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus left, Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus left, Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class MigrateAssessmentProjectsPrivateLinkResourceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties>
    {
        internal MigrateAssessmentProjectsPrivateLinkResourceProperties() { }
        public string GroupId { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RequiredMembers { get { throw null; } }
        public System.Collections.Generic.IList<string> RequiredZoneNames { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrateAssessmentProjectsPrivateLinkServiceConnectionState : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState>
    {
        public MigrateAssessmentProjectsPrivateLinkServiceConnectionState() { }
        public string ActionsRequired { get { throw null; } set { } }
        public string Description { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointServiceConnectionStatus? Status { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class PrivateEndpointConnectionProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties>
    {
        public PrivateEndpointConnectionProperties(Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState privateLinkServiceConnectionState) { }
        public System.Collections.Generic.IReadOnlyList<string> GroupIds { get { throw null; } }
        public Azure.Core.ResourceIdentifier PrivateEndpointId { get { throw null; } }
        public Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateLinkServiceConnectionState PrivateLinkServiceConnectionState { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.AssessmentProjects.Models.MigrateAssessmentProjectsPrivateEndpointConnectionProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.PrivateEndpointConnectionProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ProjectProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties>
    {
        public ProjectProperties() { }
        public string AssessmentSolutionId { get { throw null; } set { } }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public string CustomerStorageAccountArmId { get { throw null; } set { } }
        public string CustomerWorkspaceId { get { throw null; } set { } }
        public string CustomerWorkspaceLocation { get { throw null; } set { } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.AssessmentProjects.MigrateAssessmentProjectsPrivateEndpointConnectionData> PrivateEndpointConnections { get { throw null; } }
        public Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus? ProjectStatus { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public string PublicNetworkAccess { get { throw null; } set { } }
        public string ServiceEndpoint { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ProjectStatus : System.IEquatable<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ProjectStatus(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus Active { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus Inactive { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus left, Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus left, Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProjectStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState left, Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState left, Azure.ResourceManager.Migrate.AssessmentProjects.Models.ProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
}

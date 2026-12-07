namespace Azure.ResourceManager.Migrate
{
    public partial class AzureResourceManagerMigrateContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerMigrateContext() { }
        public static Azure.ResourceManager.Migrate.AzureResourceManagerMigrateContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class MigrateExtensions
    {
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult> CreateWavesFromPlan(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult>> CreateWavesFromPlanAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Models.FetchSasUriResult> FetchSasUri(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Models.FetchSasUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.FetchSasUriResult>> FetchSasUriAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Models.FetchSasUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult> GenerateWavePlan(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult>> GenerateWavePlanAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.MigrationEntityCollection GetMigrationEntities(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityResource> GetMigrationEntity(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityResource>> GetMigrationEntityAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> GetMigrationEntityGroup(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>> GetMigrationEntityGroupAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.MigrationEntityGroupResource GetMigrationEntityGroupResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.MigrationEntityGroupCollection GetMigrationEntityGroups(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.MigrationEntityResource GetMigrationEntityResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.RunbookResource> GetRunbook(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.RunbookResource>> GetRunbookAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.RunbookExecutionResource GetRunbookExecutionResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.RunbookResource GetRunbookResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.RunbookCollection GetRunbooks(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Models.TaskSummaryResult> GetSummary(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Models.TaskSummaryContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.TaskSummaryResult>> GetSummaryAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Models.TaskSummaryContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.TaskResource> GetTask(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.TaskResource>> GetTaskAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.TaskResource GetTaskResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.TaskCollection GetTasks(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.WaveResource> GetWave(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WaveResource>> GetWaveAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Models.GetWavePlansResult> GetWavePlans(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Models.GetWavePlansContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.GetWavePlansResult>> GetWavePlansAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Models.GetWavePlansContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.WaveResource GetWaveResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.WaveCollection GetWaves(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult> ImportWavePlan(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.ImportWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult>> ImportWavePlanAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.ImportWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult> RefreshEntities(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult>> RefreshEntitiesAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class MigrationEntityCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.MigrationEntityResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.MigrationEntityResource>, System.Collections.IEnumerable
    {
        protected MigrationEntityCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.MigrationEntityResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string migrationEntityName, Azure.ResourceManager.Migrate.MigrationEntityData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.MigrationEntityResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string migrationEntityName, Azure.ResourceManager.Migrate.MigrationEntityData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityResource> Get(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.MigrationEntityResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.MigrationEntityResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityResource>> GetAsync(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.MigrationEntityResource> GetIfExists(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.MigrationEntityResource>> GetIfExistsAsync(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.MigrationEntityResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.MigrationEntityResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.MigrationEntityResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.MigrationEntityResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class MigrationEntityData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityData>
    {
        public MigrationEntityData() { }
        public string ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.MigrationEntityProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.MigrationEntityData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.MigrationEntityData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationEntityGroupCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>, System.Collections.IEnumerable
    {
        protected MigrationEntityGroupCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string migrationEntityGroupName, Azure.ResourceManager.Migrate.MigrationEntityGroupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string migrationEntityGroupName, Azure.ResourceManager.Migrate.MigrationEntityGroupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> Get(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>> GetAsync(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> GetIfExists(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>> GetIfExistsAsync(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class MigrationEntityGroupData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>
    {
        public MigrationEntityGroupData() { }
        public string ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.MigrationEntityGroupData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.MigrationEntityGroupData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationEntityGroupResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected MigrationEntityGroupResource() { }
        public virtual Azure.ResourceManager.Migrate.MigrationEntityGroupData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string migrationEntityGroupName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.MigrationEntityGroupData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.MigrationEntityGroupData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityGroupData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.MigrationEntityGroupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.MigrationEntityGroupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class MigrationEntityResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected MigrationEntityResource() { }
        public virtual Azure.ResourceManager.Migrate.MigrationEntityData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string migrationEntityName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.MigrationEntityData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.MigrationEntityData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.MigrationEntityData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.MigrationEntityData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.MigrationEntityResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.MigrationEntityPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.MigrationEntityResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.MigrationEntityPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class RunbookCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.RunbookResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.RunbookResource>, System.Collections.IEnumerable
    {
        protected RunbookCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string runbookName, Azure.ResourceManager.Migrate.RunbookData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string runbookName, Azure.ResourceManager.Migrate.RunbookData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.RunbookResource> Get(string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.RunbookResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.RunbookResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.RunbookResource>> GetAsync(string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.RunbookResource> GetIfExists(string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.RunbookResource>> GetIfExistsAsync(string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.RunbookResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.RunbookResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.RunbookResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.RunbookResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class RunbookData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookData>
    {
        public RunbookData() { }
        public string ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.RunbookProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.RunbookData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.RunbookData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RunbookExecutionCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.RunbookExecutionResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.RunbookExecutionResource>, System.Collections.IEnumerable
    {
        protected RunbookExecutionCollection() { }
        public virtual Azure.Response<bool> Exists(string runbookExecutionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string runbookExecutionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.RunbookExecutionResource> Get(string runbookExecutionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.RunbookExecutionResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.RunbookExecutionResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.RunbookExecutionResource>> GetAsync(string runbookExecutionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.RunbookExecutionResource> GetIfExists(string runbookExecutionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.RunbookExecutionResource>> GetIfExistsAsync(string runbookExecutionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.RunbookExecutionResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.RunbookExecutionResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.RunbookExecutionResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.RunbookExecutionResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class RunbookExecutionData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookExecutionData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookExecutionData>
    {
        internal RunbookExecutionData() { }
        public string ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.RunbookExecutionData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.RunbookExecutionData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RunbookExecutionResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookExecutionData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookExecutionData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected RunbookExecutionResource() { }
        public virtual Azure.ResourceManager.Migrate.RunbookExecutionData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string runbookName, string runbookExecutionName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult> GenerateDownloadUri(Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult>> GenerateDownloadUriAsync(Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult> GenerateUploadUri(Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult>> GenerateUploadUriAsync(Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.RunbookExecutionResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.RunbookExecutionResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource> PerformAction(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource>> PerformActionAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource> ProvideApproval(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource>> ProvideApprovalAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.RunbookExecutionData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.RunbookExecutionData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookExecutionData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource> UpdateStepStatus(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource>> UpdateStepStatusAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class RunbookResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected RunbookResource() { }
        public virtual Azure.ResourceManager.Migrate.RunbookData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource> AddStep(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.AddRunbookStepContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource>> AddStepAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.AddRunbookStepContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string runbookName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource> DeleteStep(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource>> DeleteStepAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource> Execute(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookExecutionResource>> ExecuteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult> GenerateDownloadUri(Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult>> GenerateDownloadUriAsync(Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult> GenerateUploadUri(Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult>> GenerateUploadUriAsync(Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.RunbookResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.RunbookResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.RunbookExecutionResource> GetRunbookExecution(string runbookExecutionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.RunbookExecutionResource>> GetRunbookExecutionAsync(string runbookExecutionName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.RunbookExecutionCollection GetRunbookExecutions() { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource> MergeWorkstreams(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource>> MergeWorkstreamsAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource> Regenerate(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource>> RegenerateAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource> SplitWorkstream(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource>> SplitWorkstreamAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.RunbookData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.RunbookData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.RunbookData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.RunbookData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.RunbookData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.RunbookData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource> UpdateStep(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource>> UpdateStepAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource> ValidateInput(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.RunbookResource>> ValidateInputAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class TaskCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.TaskResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.TaskResource>, System.Collections.IEnumerable
    {
        protected TaskCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.TaskResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string taskName, Azure.ResourceManager.Migrate.TaskData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.TaskResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string taskName, Azure.ResourceManager.Migrate.TaskData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.TaskResource> Get(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.TaskResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.TaskResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.TaskResource>> GetAsync(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.TaskResource> GetIfExists(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.TaskResource>> GetIfExistsAsync(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.TaskResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.TaskResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.TaskResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.TaskResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class TaskData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.TaskData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.TaskData>
    {
        public TaskData() { }
        public string ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.TaskProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.TaskData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.TaskData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.TaskData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.TaskData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.TaskData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.TaskData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.TaskData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TaskResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.TaskData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.TaskData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected TaskResource() { }
        public virtual Azure.ResourceManager.Migrate.TaskData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string taskName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.TaskResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.TaskResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.TaskData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.TaskData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.TaskData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.TaskData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.TaskData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.TaskData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.TaskData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.TaskResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.TaskData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.TaskResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.TaskData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class WaveCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WaveResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WaveResource>, System.Collections.IEnumerable
    {
        protected WaveCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WaveResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string waveName, Azure.ResourceManager.Migrate.WaveData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WaveResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string waveName, Azure.ResourceManager.Migrate.WaveData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WaveResource> Get(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.WaveResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.WaveResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WaveResource>> GetAsync(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.WaveResource> GetIfExists(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.WaveResource>> GetIfExistsAsync(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.WaveResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WaveResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.WaveResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WaveResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class WaveData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WaveData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WaveData>
    {
        public WaveData() { }
        public string ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.WaveProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WaveData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WaveData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WaveData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WaveData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WaveData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WaveData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WaveData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WaveResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WaveData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WaveData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected WaveResource() { }
        public virtual Azure.ResourceManager.Migrate.WaveData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string waveName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WaveResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WaveResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.WaveData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WaveData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WaveData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WaveData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WaveData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WaveData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WaveData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Models.WaveProperties> TriggerRefresh(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.WaveProperties>> TriggerRefreshAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WaveResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WaveData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WaveResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WaveData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.Mocking
{
    public partial class MockableMigrateArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateArmClient() { }
        public virtual Azure.ResourceManager.Migrate.MigrationEntityGroupResource GetMigrationEntityGroupResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.MigrationEntityResource GetMigrationEntityResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.RunbookExecutionResource GetRunbookExecutionResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.RunbookResource GetRunbookResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.TaskResource GetTaskResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WaveResource GetWaveResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableMigrateResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateResourceGroupResource() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult> CreateWavesFromPlan(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult>> CreateWavesFromPlanAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Models.FetchSasUriResult> FetchSasUri(string projectName, Azure.ResourceManager.Migrate.Models.FetchSasUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.FetchSasUriResult>> FetchSasUriAsync(string projectName, Azure.ResourceManager.Migrate.Models.FetchSasUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult> GenerateWavePlan(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult>> GenerateWavePlanAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.MigrationEntityCollection GetMigrationEntities(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityResource> GetMigrationEntity(string projectName, string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityResource>> GetMigrationEntityAsync(string projectName, string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityGroupResource> GetMigrationEntityGroup(string projectName, string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.MigrationEntityGroupResource>> GetMigrationEntityGroupAsync(string projectName, string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.MigrationEntityGroupCollection GetMigrationEntityGroups(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.RunbookResource> GetRunbook(string projectName, string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.RunbookResource>> GetRunbookAsync(string projectName, string runbookName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.RunbookCollection GetRunbooks(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Models.TaskSummaryResult> GetSummary(string projectName, Azure.ResourceManager.Migrate.Models.TaskSummaryContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.TaskSummaryResult>> GetSummaryAsync(string projectName, Azure.ResourceManager.Migrate.Models.TaskSummaryContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.TaskResource> GetTask(string projectName, string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.TaskResource>> GetTaskAsync(string projectName, string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.TaskCollection GetTasks(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WaveResource> GetWave(string projectName, string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WaveResource>> GetWaveAsync(string projectName, string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Models.GetWavePlansResult> GetWavePlans(string projectName, Azure.ResourceManager.Migrate.Models.GetWavePlansContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Models.GetWavePlansResult>> GetWavePlansAsync(string projectName, Azure.ResourceManager.Migrate.Models.GetWavePlansContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WaveCollection GetWaves(string projectName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult> ImportWavePlan(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.ImportWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult>> ImportWavePlanAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.ImportWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult> RefreshEntities(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult>> RefreshEntitiesAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.Models
{
    public partial class AddRunbookStepContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.AddRunbookStepContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.AddRunbookStepContent>
    {
        public AddRunbookStepContent(Azure.ResourceManager.Migrate.Models.RunbookStepRef stepRef, string workstreamId, string displayName) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Models.RunbookStepDependency> DependsOn { get { throw null; } }
        public string Description { get { throw null; } set { } }
        public string DisplayName { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.RunbookStepRef StepRef { get { throw null; } }
        public string WorkstreamId { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.AddRunbookStepContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.AddRunbookStepContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.AddRunbookStepContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.AddRunbookStepContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.AddRunbookStepContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.AddRunbookStepContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.AddRunbookStepContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.AddRunbookStepContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.AddRunbookStepContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class ArmMigrateModelFactory
    {
        public static Azure.ResourceManager.Migrate.Models.AddRunbookStepContent AddRunbookStepContent(Azure.ResourceManager.Migrate.Models.RunbookStepRef stepRef = default(Azure.ResourceManager.Migrate.Models.RunbookStepRef), string workstreamId = null, string displayName = null, string description = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Models.RunbookStepDependency> dependsOn = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.ArtifactProperties ArtifactProperties(string artifactId = null, string versionId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent CreateWavesFromPlanContent(string assessmentArmId = null, string migrationPath = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Models.WaveSelectionItem> waveSelection = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult CreateWavesFromPlanResult(int totalWaves = 0, int succeededWaves = 0, int failedWaves = 0, int skippedWaves = 0, string sasUri = null, System.DateTimeOffset? expiresOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent DeleteRunbookStepContent(string stepId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.FetchSasUriContent FetchSasUriContent(string assessmentArmId = null, string migrationPath = null, string sasVersionId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.FetchSasUriResult FetchSasUriResult(string sasUri = null, System.DateTimeOffset expiresOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent GenerateDownloadUriContent(Azure.ResourceManager.Migrate.Models.RunbookDownloadMode mode = default(Azure.ResourceManager.Migrate.Models.RunbookDownloadMode)) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult GenerateDownloadUriResult(Azure.ResourceManager.Migrate.Models.RunbookDownloadMode mode = default(Azure.ResourceManager.Migrate.Models.RunbookDownloadMode), string artifactName = null, string path = null, string downloadUri = null, System.DateTimeOffset expiresOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent GenerateUploadUriContent(string path = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult GenerateUploadUriResult(string path = null, string uploadUri = null, System.DateTimeOffset expiresOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent GenerateWavePlanContent(string assessmentArmId = null, string migrationPath = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult GenerateWavePlanResult(string wavePlanName = null, Azure.ResourceManager.Migrate.Models.ProvisioningState provisioningState = default(Azure.ResourceManager.Migrate.Models.ProvisioningState), Azure.ResourceManager.Migrate.Models.PlanSource planSource = default(Azure.ResourceManager.Migrate.Models.PlanSource), string assessmentArmId = null, string migrationPath = null, Azure.ResourceManager.Migrate.Models.ArtifactProperties artifactProperties = null, Azure.ResourceManager.Migrate.Models.WavePlanSummary summary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.GetWavePlansContent GetWavePlansContent(string assessmentArmId = null, string migrationPath = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.GetWavePlansResult GetWavePlansResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Models.WavePlanListItem> value = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.ImportWavePlanContent ImportWavePlanContent(string assessmentArmId = null, string migrationPath = null, string sasVersionId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.ImportWavePlanResult ImportWavePlanResult(string wavePlanName = null, string assessmentArmId = null, string migrationPath = null, Azure.ResourceManager.Migrate.Models.ProvisioningState provisioningState = default(Azure.ResourceManager.Migrate.Models.ProvisioningState), Azure.ResourceManager.Migrate.Models.PlanSource planSource = default(Azure.ResourceManager.Migrate.Models.PlanSource), Azure.ResourceManager.Migrate.Models.ArtifactProperties artifactProperties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent MergeRunbookWorkstreamsContent(System.Collections.Generic.IEnumerable<string> workstreamIds = null, string displayName = null) { throw null; }
        public static Azure.ResourceManager.Migrate.MigrationEntityData MigrationEntityData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Models.MigrationEntityProperties properties = null, string eTag = null) { throw null; }
        public static Azure.ResourceManager.Migrate.MigrationEntityGroupData MigrationEntityGroupData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties properties = null, string eTag = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties MigrationEntityGroupProperties(Azure.ResourceManager.Migrate.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Models.ProvisioningState?), string applicationId = null, string applicationDisplayName = null, Azure.Core.ResourceIdentifier associatedAssessmentId = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> associatedWaveIds = null, string executionStatus = null, System.DateTimeOffset? executionStartsOn = default(System.DateTimeOffset?), string migrationPath = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.MigrationEntityPatch MigrationEntityPatch(Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.MigrationEntityProperties MigrationEntityProperties(Azure.ResourceManager.Migrate.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Models.ProvisioningState?), string partnerResourceArmId = null, string targetAzureResourceArmId = null, string associatedInventoryResourceId = null, string inventoryDisplayName = null, Azure.Core.ResourceIdentifier associatedAssessmentId = null, Azure.Core.ResourceIdentifier associatedWaveId = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> associatedMigrationEntityGroupIds = null, System.DateTimeOffset? executionStartsOn = default(System.DateTimeOffset?), string target = null, Azure.ResourceManager.Migrate.Models.Strategy? migrationStrategy = default(Azure.ResourceManager.Migrate.Models.Strategy?), string executionStage = null, string executionStatus = null, string executionReadiness = null, Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase migrationSpecificProperties = null, string migrationTool = null, string migrationPath = null, string assessedEntityArmId = null, string toolReportedMigrationStatus = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties MigrationEntityUpdateProperties(string executionStage = null, string executionStatus = null, string toolReportedMigrationStatus = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase MigrationSpecificPropertiesBase(string instanceType = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent RefreshEntitiesContent(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> migrationEntityIds = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> migrationEntityGroupIds = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult RefreshEntitiesResult(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> migrationEntityIds = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> migrationEntityGroupIds = null) { throw null; }
        public static Azure.ResourceManager.Migrate.RunbookData RunbookData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Models.RunbookProperties properties = null, string eTag = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookEntityPair RunbookEntityPair(string dependentEntity = null, string waitsFor = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent RunbookExecutionActionContent(Azure.ResourceManager.Migrate.Models.RunbookExecutionAction action = default(Azure.ResourceManager.Migrate.Models.RunbookExecutionAction), string comment = null, string targetId = null, System.Collections.Generic.IEnumerable<string> entities = null) { throw null; }
        public static Azure.ResourceManager.Migrate.RunbookExecutionData RunbookExecutionData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties properties = null, string eTag = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch RunbookExecutionPatch(string runbookExecutionUpdateStatus = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties RunbookExecutionProperties(Azure.ResourceManager.Migrate.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Models.ProvisioningState?), string runbookArtifactVersionId = null, Azure.Core.ResourceIdentifier executionArtifactId = null, string status = null, System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookProperties RunbookProperties(Azure.ResourceManager.Migrate.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Models.ProvisioningState?), Azure.ResourceManager.Migrate.Models.RunbookScopeType scopeType = default(Azure.ResourceManager.Migrate.Models.RunbookScopeType), Azure.Core.ResourceIdentifier artifactId = null, string state = null, string description = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookStepDependency RunbookStepDependency(Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor waitFor = default(Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor), string stepId = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Models.RunbookEntityPair> entityPairs = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties ServerMigrationSpecificProperties(Azure.Core.ResourceIdentifier drApplianceInventoryId = null, Azure.Core.ResourceIdentifier currentJobId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent SplitRunbookWorkstreamContent(string sourceWorkstreamId = null, System.Collections.Generic.IEnumerable<string> stepIds = null, string displayName = null) { throw null; }
        public static Azure.ResourceManager.Migrate.TaskData TaskData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Models.TaskProperties properties = null, string eTag = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.TaskProperties TaskProperties(Azure.ResourceManager.Migrate.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Models.ProvisioningState?), Azure.Core.ResourceIdentifier scopeId = null, string stage = null, Azure.ResourceManager.Migrate.Models.TaskType taskType = default(Azure.ResourceManager.Migrate.Models.TaskType), string displayName = null, bool isEditable = false, string status = null, Azure.ResourceManager.Migrate.Models.TaskScope scope = default(Azure.ResourceManager.Migrate.Models.TaskScope), string description = null, System.DateTimeOffset? completionOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.TaskStatusCountMap TaskStatusCountMap(string status = null, int count = 0) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.TaskSummaryContent TaskSummaryContent(Azure.Core.ResourceIdentifier scopeId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.TaskSummaryItem TaskSummaryItem(string stage = null, string aggregatedStatus = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Models.TaskStatusCountMap> statusCounts = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.TaskData> tasks = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.TaskSummaryResult TaskSummaryResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Models.TaskSummaryItem> items = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent UpdateRunbookStepContent(string stepId = null, string displayName = null, string description = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Models.RunbookStepDependency> dependsOn = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WaveData WaveData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Models.WaveProperties properties = null, string eTag = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.WavePlanListItem WavePlanListItem(string wavePlanName = null, string assessmentArmId = null, string migrationPath = null, Azure.ResourceManager.Migrate.Models.ProvisioningState provisioningState = default(Azure.ResourceManager.Migrate.Models.ProvisioningState), Azure.ResourceManager.Migrate.Models.PlanSource planSource = default(Azure.ResourceManager.Migrate.Models.PlanSource), Azure.ResourceManager.Migrate.Models.ArtifactProperties artifactProperties = null, Azure.ResourceManager.Migrate.Models.WavePlanSummary summary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.WavePlanSummary WavePlanSummary(int numberOfWaves = 0, string risk = null, string confidence = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.WaveProperties WaveProperties(Azure.ResourceManager.Migrate.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Models.ProvisioningState?), string description = null, string displayName = null, string argQuery = null, string status = null, System.DateTimeOffset plannedStartsOn = default(System.DateTimeOffset), System.DateTimeOffset? plannedCompletionOn = default(System.DateTimeOffset?), System.DateTimeOffset? actualStartsOn = default(System.DateTimeOffset?), string stage = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.WaveSelectionItem WaveSelectionItem(string waveName = null, string waveDisplayName = null) { throw null; }
    }
    public partial class ArtifactProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ArtifactProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ArtifactProperties>
    {
        internal ArtifactProperties() { }
        public string ArtifactId { get { throw null; } }
        public string VersionId { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.ArtifactProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.ArtifactProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.ArtifactProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ArtifactProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ArtifactProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.ArtifactProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ArtifactProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ArtifactProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ArtifactProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CreateWavesFromPlanContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent>
    {
        public CreateWavesFromPlanContent(string assessmentArmId, string migrationPath) { }
        public string AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Models.WaveSelectionItem> WaveSelection { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CreateWavesFromPlanResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult>
    {
        internal CreateWavesFromPlanResult() { }
        public System.DateTimeOffset? ExpiresOn { get { throw null; } }
        public int FailedWaves { get { throw null; } }
        public string SasUri { get { throw null; } }
        public int SkippedWaves { get { throw null; } }
        public int SucceededWaves { get { throw null; } }
        public int TotalWaves { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.CreateWavesFromPlanResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DeleteRunbookStepContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent>
    {
        public DeleteRunbookStepContent(string stepId) { }
        public string StepId { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.DeleteRunbookStepContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FetchSasUriContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.FetchSasUriContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.FetchSasUriContent>
    {
        public FetchSasUriContent(string assessmentArmId, string migrationPath) { }
        public string AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public string SasVersionId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Models.FetchSasUriContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.FetchSasUriContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.FetchSasUriContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.FetchSasUriContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.FetchSasUriContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.FetchSasUriContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.FetchSasUriContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.FetchSasUriContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.FetchSasUriContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FetchSasUriResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.FetchSasUriResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.FetchSasUriResult>
    {
        internal FetchSasUriResult() { }
        public System.DateTimeOffset ExpiresOn { get { throw null; } }
        public string SasUri { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.FetchSasUriResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.FetchSasUriResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.FetchSasUriResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.FetchSasUriResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.FetchSasUriResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.FetchSasUriResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.FetchSasUriResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.FetchSasUriResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.FetchSasUriResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GenerateDownloadUriContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent>
    {
        public GenerateDownloadUriContent(Azure.ResourceManager.Migrate.Models.RunbookDownloadMode mode) { }
        public Azure.ResourceManager.Migrate.Models.RunbookDownloadMode Mode { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GenerateDownloadUriResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult>
    {
        internal GenerateDownloadUriResult() { }
        public string ArtifactName { get { throw null; } }
        public string DownloadUri { get { throw null; } }
        public System.DateTimeOffset ExpiresOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.RunbookDownloadMode Mode { get { throw null; } }
        public string Path { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateDownloadUriResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GenerateUploadUriContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent>
    {
        public GenerateUploadUriContent(string path) { }
        public string Path { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GenerateUploadUriResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult>
    {
        internal GenerateUploadUriResult() { }
        public System.DateTimeOffset ExpiresOn { get { throw null; } }
        public string Path { get { throw null; } }
        public string UploadUri { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateUploadUriResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GenerateWavePlanContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent>
    {
        public GenerateWavePlanContent() { }
        public string AssessmentArmId { get { throw null; } set { } }
        public string MigrationPath { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GenerateWavePlanResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult>
    {
        internal GenerateWavePlanResult() { }
        public Azure.ResourceManager.Migrate.Models.ArtifactProperties ArtifactProperties { get { throw null; } }
        public string AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.PlanSource PlanSource { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.ProvisioningState ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.WavePlanSummary Summary { get { throw null; } }
        public string WavePlanName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GenerateWavePlanResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GetWavePlansContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GetWavePlansContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GetWavePlansContent>
    {
        public GetWavePlansContent(string assessmentArmId) { }
        public string AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Models.GetWavePlansContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.GetWavePlansContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.GetWavePlansContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GetWavePlansContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GetWavePlansContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.GetWavePlansContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GetWavePlansContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GetWavePlansContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GetWavePlansContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GetWavePlansResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GetWavePlansResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GetWavePlansResult>
    {
        internal GetWavePlansResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Models.WavePlanListItem> Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.GetWavePlansResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.GetWavePlansResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.GetWavePlansResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GetWavePlansResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.GetWavePlansResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.GetWavePlansResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GetWavePlansResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GetWavePlansResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.GetWavePlansResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ImportWavePlanContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanContent>
    {
        public ImportWavePlanContent(string assessmentArmId, string migrationPath) { }
        public string AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public string SasVersionId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Models.ImportWavePlanContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.ImportWavePlanContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.ImportWavePlanContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.ImportWavePlanContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ImportWavePlanResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult>
    {
        internal ImportWavePlanResult() { }
        public Azure.ResourceManager.Migrate.Models.ArtifactProperties ArtifactProperties { get { throw null; } }
        public string AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.PlanSource PlanSource { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.ProvisioningState ProvisioningState { get { throw null; } }
        public string WavePlanName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.ImportWavePlanResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.ImportWavePlanResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.ImportWavePlanResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.ImportWavePlanResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ImportWavePlanResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MergeRunbookWorkstreamsContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent>
    {
        public MergeRunbookWorkstreamsContent(System.Collections.Generic.IEnumerable<string> workstreamIds, string displayName) { }
        public string DisplayName { get { throw null; } }
        public System.Collections.Generic.IList<string> WorkstreamIds { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MergeRunbookWorkstreamsContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationEntityGroupProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties>
    {
        public MigrationEntityGroupProperties(string applicationId, string applicationDisplayName) { }
        public string ApplicationDisplayName { get { throw null; } set { } }
        public string ApplicationId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier AssociatedAssessmentId { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> AssociatedWaveIds { get { throw null; } }
        public System.DateTimeOffset? ExecutionStartsOn { get { throw null; } }
        public string ExecutionStatus { get { throw null; } }
        public string MigrationPath { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityGroupProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationEntityPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityPatch>
    {
        public MigrationEntityPatch() { }
        public Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationEntityPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationEntityPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.MigrationEntityPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.MigrationEntityPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationEntityProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityProperties>
    {
        public MigrationEntityProperties(string associatedInventoryResourceId, string inventoryDisplayName) { }
        public string AssessedEntityArmId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier AssociatedAssessmentId { get { throw null; } set { } }
        public string AssociatedInventoryResourceId { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> AssociatedMigrationEntityGroupIds { get { throw null; } }
        public Azure.Core.ResourceIdentifier AssociatedWaveId { get { throw null; } set { } }
        public string ExecutionReadiness { get { throw null; } }
        public string ExecutionStage { get { throw null; } set { } }
        public System.DateTimeOffset? ExecutionStartsOn { get { throw null; } }
        public string ExecutionStatus { get { throw null; } set { } }
        public string InventoryDisplayName { get { throw null; } set { } }
        public string MigrationPath { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase MigrationSpecificProperties { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Models.Strategy? MigrationStrategy { get { throw null; } }
        public string MigrationTool { get { throw null; } set { } }
        public string PartnerResourceArmId { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public string Target { get { throw null; } set { } }
        public string TargetAzureResourceArmId { get { throw null; } set { } }
        public string ToolReportedMigrationStatus { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationEntityProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationEntityProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.MigrationEntityProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.MigrationEntityProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationEntityUpdateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties>
    {
        public MigrationEntityUpdateProperties() { }
        public string ExecutionStage { get { throw null; } set { } }
        public string ExecutionStatus { get { throw null; } set { } }
        public string ToolReportedMigrationStatus { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationEntityUpdateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class MigrationSpecificPropertiesBase : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase>
    {
        internal MigrationSpecificPropertiesBase() { }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct PlanSource : System.IEquatable<Azure.ResourceManager.Migrate.Models.PlanSource>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public PlanSource(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.PlanSource Imported { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.PlanSource SystemGenerated { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.PlanSource other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.PlanSource left, Azure.ResourceManager.Migrate.Models.PlanSource right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.PlanSource (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.PlanSource? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.PlanSource left, Azure.ResourceManager.Migrate.Models.PlanSource right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.Models.ProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.ProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.ProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.ProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.ProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.ProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.ProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.ProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.ProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.ProvisioningState left, Azure.ResourceManager.Migrate.Models.ProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.ProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.ProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.ProvisioningState left, Azure.ResourceManager.Migrate.Models.ProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RefreshEntitiesContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent>
    {
        public RefreshEntitiesContent() { }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> MigrationEntityGroupIds { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> MigrationEntityIds { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RefreshEntitiesResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult>
    {
        internal RefreshEntitiesResult() { }
        public System.Collections.Generic.IReadOnlyList<Azure.Core.ResourceIdentifier> MigrationEntityGroupIds { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Core.ResourceIdentifier> MigrationEntityIds { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RefreshEntitiesResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RunbookDependencyWaitFor : System.IEquatable<Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RunbookDependencyWaitFor(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor Entity { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor MappedEntities { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor Step { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor left, Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor left, Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RunbookDownloadMode : System.IEquatable<Azure.ResourceManager.Migrate.Models.RunbookDownloadMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RunbookDownloadMode(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookDownloadMode Directory { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookDownloadMode File { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.RunbookDownloadMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.RunbookDownloadMode left, Azure.ResourceManager.Migrate.Models.RunbookDownloadMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookDownloadMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookDownloadMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.RunbookDownloadMode left, Azure.ResourceManager.Migrate.Models.RunbookDownloadMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RunbookEntityPair : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookEntityPair>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookEntityPair>
    {
        public RunbookEntityPair(string dependentEntity, string waitsFor) { }
        public string DependentEntity { get { throw null; } }
        public string WaitsFor { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookEntityPair JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookEntityPair PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.RunbookEntityPair System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookEntityPair>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookEntityPair>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.RunbookEntityPair System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookEntityPair>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookEntityPair>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookEntityPair>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RunbookExecutionAction : System.IEquatable<Azure.ResourceManager.Migrate.Models.RunbookExecutionAction>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RunbookExecutionAction(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionAction Approve { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionAction Cancel { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionAction Complete { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionAction Pause { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionAction Resume { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionAction Retry { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookExecutionAction Start { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.RunbookExecutionAction other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.RunbookExecutionAction left, Azure.ResourceManager.Migrate.Models.RunbookExecutionAction right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookExecutionAction (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookExecutionAction? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.RunbookExecutionAction left, Azure.ResourceManager.Migrate.Models.RunbookExecutionAction right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RunbookExecutionActionContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent>
    {
        public RunbookExecutionActionContent(Azure.ResourceManager.Migrate.Models.RunbookExecutionAction action) { }
        public Azure.ResourceManager.Migrate.Models.RunbookExecutionAction Action { get { throw null; } }
        public string Comment { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> Entities { get { throw null; } }
        public string TargetId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionActionContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RunbookExecutionPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch>
    {
        public RunbookExecutionPatch() { }
        public string RunbookExecutionUpdateStatus { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RunbookExecutionProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties>
    {
        internal RunbookExecutionProperties() { }
        public System.DateTimeOffset? EndsOn { get { throw null; } }
        public Azure.Core.ResourceIdentifier ExecutionArtifactId { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public string RunbookArtifactVersionId { get { throw null; } }
        public System.DateTimeOffset? StartsOn { get { throw null; } }
        public string Status { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookExecutionProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RunbookProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookProperties>
    {
        public RunbookProperties(Azure.ResourceManager.Migrate.Models.RunbookScopeType scopeType) { }
        public Azure.Core.ResourceIdentifier ArtifactId { get { throw null; } }
        public string Description { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.RunbookScopeType ScopeType { get { throw null; } set { } }
        public string State { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.RunbookProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.RunbookProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RunbookScopeType : System.IEquatable<Azure.ResourceManager.Migrate.Models.RunbookScopeType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RunbookScopeType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookScopeType Wave { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.RunbookScopeType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.RunbookScopeType left, Azure.ResourceManager.Migrate.Models.RunbookScopeType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookScopeType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookScopeType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.RunbookScopeType left, Azure.ResourceManager.Migrate.Models.RunbookScopeType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RunbookStepDependency : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookStepDependency>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookStepDependency>
    {
        public RunbookStepDependency(Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor waitFor, string stepId) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Models.RunbookEntityPair> EntityPairs { get { throw null; } }
        public string StepId { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.RunbookDependencyWaitFor WaitFor { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookStepDependency JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.RunbookStepDependency PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.RunbookStepDependency System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookStepDependency>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.RunbookStepDependency>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.RunbookStepDependency System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookStepDependency>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookStepDependency>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.RunbookStepDependency>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RunbookStepRef : System.IEquatable<Azure.ResourceManager.Migrate.Models.RunbookStepRef>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RunbookStepRef(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.RunbookStepRef CommonApproval { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookStepRef CommonManual { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.RunbookStepRef CommonScript { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.RunbookStepRef other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.RunbookStepRef left, Azure.ResourceManager.Migrate.Models.RunbookStepRef right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookStepRef (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.RunbookStepRef? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.RunbookStepRef left, Azure.ResourceManager.Migrate.Models.RunbookStepRef right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ServerMigrationSpecificProperties : Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties>
    {
        public ServerMigrationSpecificProperties() { }
        public Azure.Core.ResourceIdentifier CurrentJobId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier DrApplianceInventoryId { get { throw null; } set { } }
        protected override Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.Migrate.Models.MigrationSpecificPropertiesBase PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.ServerMigrationSpecificProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SplitRunbookWorkstreamContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent>
    {
        public SplitRunbookWorkstreamContent(string sourceWorkstreamId, System.Collections.Generic.IEnumerable<string> stepIds, string displayName) { }
        public string DisplayName { get { throw null; } }
        public string SourceWorkstreamId { get { throw null; } }
        public System.Collections.Generic.IList<string> StepIds { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.SplitRunbookWorkstreamContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct Strategy : System.IEquatable<Azure.ResourceManager.Migrate.Models.Strategy>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public Strategy(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.Strategy None { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.Strategy Rearchitect { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.Strategy Rebuild { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.Strategy Refactor { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.Strategy Rehost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.Strategy Replace { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.Strategy Replatform { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.Strategy Retain { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.Strategy Retire { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.Strategy other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.Strategy left, Azure.ResourceManager.Migrate.Models.Strategy right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.Strategy (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.Strategy? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.Strategy left, Azure.ResourceManager.Migrate.Models.Strategy right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class TaskProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskProperties>
    {
        public TaskProperties(Azure.Core.ResourceIdentifier scopeId, string displayName, string status, Azure.ResourceManager.Migrate.Models.TaskScope scope) { }
        public System.DateTimeOffset? CompletionOn { get { throw null; } }
        public string Description { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public bool IsEditable { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.TaskScope Scope { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ScopeId { get { throw null; } set { } }
        public string Stage { get { throw null; } set { } }
        public string Status { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Models.TaskType TaskType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.TaskProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.TaskProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TaskScope : System.IEquatable<Azure.ResourceManager.Migrate.Models.TaskScope>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TaskScope(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.TaskScope MigrationEntity { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.TaskScope MigrationEntityGroup { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.TaskScope Wave { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.TaskScope other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.TaskScope left, Azure.ResourceManager.Migrate.Models.TaskScope right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.TaskScope (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.TaskScope? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.TaskScope left, Azure.ResourceManager.Migrate.Models.TaskScope right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class TaskStatusCountMap : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskStatusCountMap>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskStatusCountMap>
    {
        internal TaskStatusCountMap() { }
        public int Count { get { throw null; } }
        public string Status { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskStatusCountMap JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskStatusCountMap PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.TaskStatusCountMap System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskStatusCountMap>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskStatusCountMap>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.TaskStatusCountMap System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskStatusCountMap>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskStatusCountMap>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskStatusCountMap>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TaskSummaryContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskSummaryContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryContent>
    {
        public TaskSummaryContent(Azure.Core.ResourceIdentifier scopeId) { }
        public Azure.Core.ResourceIdentifier ScopeId { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskSummaryContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskSummaryContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.TaskSummaryContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskSummaryContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskSummaryContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.TaskSummaryContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TaskSummaryItem : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskSummaryItem>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryItem>
    {
        internal TaskSummaryItem() { }
        public string AggregatedStatus { get { throw null; } }
        public string Stage { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Models.TaskStatusCountMap> StatusCounts { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.TaskData> Tasks { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskSummaryItem JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskSummaryItem PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.TaskSummaryItem System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskSummaryItem>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskSummaryItem>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.TaskSummaryItem System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryItem>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryItem>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryItem>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TaskSummaryResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskSummaryResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryResult>
    {
        internal TaskSummaryResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Models.TaskSummaryItem> Items { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskSummaryResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.TaskSummaryResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.TaskSummaryResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskSummaryResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.TaskSummaryResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.TaskSummaryResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.TaskSummaryResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TaskType : System.IEquatable<Azure.ResourceManager.Migrate.Models.TaskType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TaskType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Models.TaskType SystemDefined { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Models.TaskType UserDefined { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Models.TaskType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Models.TaskType left, Azure.ResourceManager.Migrate.Models.TaskType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.TaskType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Models.TaskType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Models.TaskType left, Azure.ResourceManager.Migrate.Models.TaskType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class UpdateRunbookStepContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent>
    {
        public UpdateRunbookStepContent(string stepId) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Models.RunbookStepDependency> DependsOn { get { throw null; } }
        public string Description { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public string StepId { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.UpdateRunbookStepContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WavePlanListItem : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WavePlanListItem>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WavePlanListItem>
    {
        internal WavePlanListItem() { }
        public Azure.ResourceManager.Migrate.Models.ArtifactProperties ArtifactProperties { get { throw null; } }
        public string AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.PlanSource PlanSource { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.ProvisioningState ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.Models.WavePlanSummary Summary { get { throw null; } }
        public string WavePlanName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.WavePlanListItem JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.WavePlanListItem PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.WavePlanListItem System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WavePlanListItem>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WavePlanListItem>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.WavePlanListItem System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WavePlanListItem>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WavePlanListItem>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WavePlanListItem>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WavePlanSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WavePlanSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WavePlanSummary>
    {
        internal WavePlanSummary() { }
        public string Confidence { get { throw null; } }
        public int NumberOfWaves { get { throw null; } }
        public string Risk { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.WavePlanSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.WavePlanSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.WavePlanSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WavePlanSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WavePlanSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.WavePlanSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WavePlanSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WavePlanSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WavePlanSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WaveProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WaveProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WaveProperties>
    {
        public WaveProperties(string displayName, string argQuery, System.DateTimeOffset plannedStartsOn) { }
        public System.DateTimeOffset? ActualStartsOn { get { throw null; } }
        public string ArgQuery { get { throw null; } set { } }
        public string Description { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public System.DateTimeOffset? PlannedCompletionOn { get { throw null; } set { } }
        public System.DateTimeOffset PlannedStartsOn { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public string Stage { get { throw null; } }
        public string Status { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.WaveProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.WaveProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.WaveProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WaveProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WaveProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.WaveProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WaveProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WaveProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WaveProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WaveSelectionItem : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WaveSelectionItem>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WaveSelectionItem>
    {
        public WaveSelectionItem(string waveName) { }
        public string WaveDisplayName { get { throw null; } set { } }
        public string WaveName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Models.WaveSelectionItem JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Models.WaveSelectionItem PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Models.WaveSelectionItem System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WaveSelectionItem>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Models.WaveSelectionItem>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Models.WaveSelectionItem System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WaveSelectionItem>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WaveSelectionItem>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Models.WaveSelectionItem>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

namespace Azure.ResourceManager.Migrate.Waves
{
    public partial class AzureResourceManagerMigrateWavesContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerMigrateWavesContext() { }
        public static Azure.ResourceManager.Migrate.Waves.AzureResourceManagerMigrateWavesContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class MigrateTaskCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>, System.Collections.IEnumerable
    {
        protected MigrateTaskCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string taskName, Azure.ResourceManager.Migrate.Waves.MigrateTaskData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string taskName, Azure.ResourceManager.Migrate.Waves.MigrateTaskData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> Get(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>> GetAsync(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> GetIfExists(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>> GetIfExistsAsync(string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class MigrateTaskData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>
    {
        public MigrateTaskData() { }
        public Azure.ETag? ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.MigrateTaskData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.MigrateTaskData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrateTaskResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected MigrateTaskResource() { }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrateTaskData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string taskName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Waves.MigrateTaskData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.MigrateTaskData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateTaskData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Waves.MigrateTaskData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Waves.MigrateTaskData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class MigrateWaveCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>, System.Collections.IEnumerable
    {
        protected MigrateWaveCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string waveName, Azure.ResourceManager.Migrate.Waves.MigrateWaveData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string waveName, Azure.ResourceManager.Migrate.Waves.MigrateWaveData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> Get(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>> GetAsync(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> GetIfExists(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>> GetIfExistsAsync(string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class MigrateWaveData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>
    {
        public MigrateWaveData() { }
        public Azure.ETag? ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.MigrateWaveData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.MigrateWaveData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrateWaveResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected MigrateWaveResource() { }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrateWaveData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string waveName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Waves.MigrateWaveData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.MigrateWaveData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrateWaveData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties> TriggerRefresh(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties>> TriggerRefreshAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Waves.MigrateWaveData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Waves.MigrateWaveData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public static partial class MigrateWavesExtensions
    {
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult> CreateWavesFromPlan(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult>> CreateWavesFromPlanAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult> GenerateWavePlan(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult>> GenerateWavePlanAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult> GenerateWavePlanUploadUri(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult>> GenerateWavePlanUploadUriAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> GetMigrateTask(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>> GetMigrateTaskAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrateTaskResource GetMigrateTaskResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrateTaskCollection GetMigrateTasks(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult> GetMigrateTaskSummary(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult>> GetMigrateTaskSummaryAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> GetMigrateWave(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>> GetMigrateWaveAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrateWaveResource GetMigrateWaveResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrateWaveCollection GetMigrateWaves(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrationEntityCollection GetMigrationEntities(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> GetMigrationEntity(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>> GetMigrationEntityAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> GetMigrationEntityGroup(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>> GetMigrationEntityGroupAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource GetMigrationEntityGroupResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupCollection GetMigrationEntityGroups(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrationEntityResource GetMigrationEntityResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult> GetWavePlans(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult>> GetWavePlansAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult> ImportWavePlan(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult>> ImportWavePlanAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult> RefreshMigrationEntities(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult>> RefreshMigrationEntitiesAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class MigrationEntityCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>, System.Collections.IEnumerable
    {
        protected MigrationEntityCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string migrationEntityName, Azure.ResourceManager.Migrate.Waves.MigrationEntityData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string migrationEntityName, Azure.ResourceManager.Migrate.Waves.MigrationEntityData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> Get(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>> GetAsync(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> GetIfExists(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>> GetIfExistsAsync(string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class MigrationEntityData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>
    {
        public MigrationEntityData() { }
        public Azure.ETag? ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.MigrationEntityData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.MigrationEntityData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationEntityGroupCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>, System.Collections.IEnumerable
    {
        protected MigrationEntityGroupCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string migrationEntityGroupName, Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string migrationEntityGroupName, Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> Get(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>> GetAsync(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> GetIfExists(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>> GetIfExistsAsync(string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class MigrationEntityGroupData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>
    {
        public MigrationEntityGroupData() { }
        public Azure.ETag? ETag { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationEntityGroupResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected MigrationEntityGroupResource() { }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string migrationEntityGroupName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class MigrationEntityResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected MigrationEntityResource() { }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrationEntityData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string migrationEntityName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.Waves.MigrationEntityData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.MigrationEntityData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.MigrationEntityData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Waves.MigrationEntityData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.Waves.MigrationEntityData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.Waves.Mocking
{
    public partial class MockableMigrateWavesArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateWavesArmClient() { }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrateTaskResource GetMigrateTaskResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrateWaveResource GetMigrateWaveResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource GetMigrationEntityGroupResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrationEntityResource GetMigrationEntityResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableMigrateWavesResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateWavesResourceGroupResource() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult> CreateWavesFromPlan(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult>> CreateWavesFromPlanAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult> GenerateWavePlan(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult>> GenerateWavePlanAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult> GenerateWavePlanUploadUri(string projectName, Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult>> GenerateWavePlanUploadUriAsync(string projectName, Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource> GetMigrateTask(string projectName, string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateTaskResource>> GetMigrateTaskAsync(string projectName, string taskName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrateTaskCollection GetMigrateTasks(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult> GetMigrateTaskSummary(string projectName, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult>> GetMigrateTaskSummaryAsync(string projectName, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource> GetMigrateWave(string projectName, string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrateWaveResource>> GetMigrateWaveAsync(string projectName, string waveName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrateWaveCollection GetMigrateWaves(string projectName) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrationEntityCollection GetMigrationEntities(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource> GetMigrationEntity(string projectName, string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityResource>> GetMigrationEntityAsync(string projectName, string migrationEntityName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource> GetMigrationEntityGroup(string projectName, string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupResource>> GetMigrationEntityGroupAsync(string projectName, string migrationEntityGroupName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupCollection GetMigrationEntityGroups(string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult> GetWavePlans(string projectName, Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult>> GetWavePlansAsync(string projectName, Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult> ImportWavePlan(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult>> ImportWavePlanAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult> RefreshMigrationEntities(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult>> RefreshMigrationEntitiesAsync(Azure.WaitUntil waitUntil, string projectName, Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.Waves.Models
{
    public static partial class ArmMigrateWavesModelFactory
    {
        public static Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties ArtifactProperties(Azure.Core.ResourceIdentifier artifactId = null, string versionId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent CreateWavesFromPlanContent(Azure.Core.ResourceIdentifier assessmentArmId = null, string migrationPath = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem> waveSelection = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult CreateWavesFromPlanResult(int totalWaves = 0, int succeededWaves = 0, int failedWaves = 0, int skippedWaves = 0, System.Uri sasUri = null, System.DateTimeOffset? expiresOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent GenerateWavePlanContent(Azure.Core.ResourceIdentifier assessmentArmId = null, string migrationPath = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult GenerateWavePlanResult(string wavePlanName = null, Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState provisioningState = default(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState), Azure.ResourceManager.Migrate.Waves.Models.PlanSource planSource = default(Azure.ResourceManager.Migrate.Waves.Models.PlanSource), Azure.Core.ResourceIdentifier assessmentArmId = null, string migrationPath = null, Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties artifactProperties = null, Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary summary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent GetWavePlansContent(Azure.Core.ResourceIdentifier assessmentArmId = null, string migrationPath = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult GetWavePlansResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem> value = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent ImportWavePlanContent(Azure.Core.ResourceIdentifier assessmentArmId = null, string migrationPath = null, string sasVersionId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult ImportWavePlanResult(string wavePlanName = null, Azure.Core.ResourceIdentifier assessmentArmId = null, string migrationPath = null, Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState provisioningState = default(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState), Azure.ResourceManager.Migrate.Waves.Models.PlanSource planSource = default(Azure.ResourceManager.Migrate.Waves.Models.PlanSource), Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties artifactProperties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrateTaskData MigrateTaskData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties properties = null, Azure.ETag? eTag = default(Azure.ETag?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties MigrateTaskProperties(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState?), Azure.Core.ResourceIdentifier scopeId = null, string stage = null, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType taskType = default(Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType), string displayName = null, bool isEditable = false, string status = null, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope scope = default(Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope), string description = null, System.DateTimeOffset? completedOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap MigrateTaskStatusCountMap(string status = null, int count = 0) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent MigrateTaskSummaryContent(Azure.Core.ResourceIdentifier scopeId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem MigrateTaskSummaryItem(string stage = null, string aggregatedStatus = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap> statusCounts = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.MigrateTaskData> tasks = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult MigrateTaskSummaryResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem> items = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrateWaveData MigrateWaveData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties properties = null, Azure.ETag? eTag = default(Azure.ETag?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties MigrateWaveProperties(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState?), string description = null, string displayName = null, string resourceGraphQuery = null, string status = null, System.DateTimeOffset plannedStartsOn = default(System.DateTimeOffset), System.DateTimeOffset? plannedEndsOn = default(System.DateTimeOffset?), System.DateTimeOffset? actualStartedOn = default(System.DateTimeOffset?), string stage = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrationEntityData MigrationEntityData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties properties = null, Azure.ETag? eTag = default(Azure.ETag?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.MigrationEntityGroupData MigrationEntityGroupData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties properties = null, Azure.ETag? eTag = default(Azure.ETag?)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties MigrationEntityGroupProperties(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState?), string applicationId = null, string applicationDisplayName = null, Azure.Core.ResourceIdentifier associatedAssessmentId = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> associatedWaveIds = null, string executionStatus = null, System.DateTimeOffset? executionStartedOn = default(System.DateTimeOffset?), string migrationPath = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties MigrationEntityProperties(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState?), Azure.Core.ResourceIdentifier partnerResourceArmId = null, Azure.Core.ResourceIdentifier targetAzureResourceArmId = null, string associatedInventoryResourceId = null, string inventoryDisplayName = null, Azure.Core.ResourceIdentifier associatedAssessmentId = null, Azure.Core.ResourceIdentifier associatedWaveId = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> associatedMigrationEntityGroupIds = null, System.DateTimeOffset? executionStartedOn = default(System.DateTimeOffset?), string target = null, Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy? migrationStrategy = default(Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy?), string executionStage = null, string executionStatus = null, string executionReadiness = null, Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties migrationSpecificProperties = null, string migrationTool = null, string migrationPath = null, Azure.Core.ResourceIdentifier assessedEntityArmId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties MigrationSpecificProperties(string instanceType = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent RefreshEntitiesContent(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> migrationEntityIds = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> migrationEntityGroupIds = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult RefreshEntitiesResult(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> migrationEntityIds = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> migrationEntityGroupIds = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties ServerMigrationSpecificProperties(Azure.Core.ResourceIdentifier drApplianceInventoryId = null, Azure.Core.ResourceIdentifier currentJobId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem WavePlanListItem(string wavePlanName = null, Azure.Core.ResourceIdentifier assessmentArmId = null, string migrationPath = null, Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState provisioningState = default(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState), Azure.ResourceManager.Migrate.Waves.Models.PlanSource planSource = default(Azure.ResourceManager.Migrate.Waves.Models.PlanSource), Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties artifactProperties = null, Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary summary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary WavePlanSummary(int numberOfWaves = 0, string risk = null, string confidence = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent WavePlanUploadUriContent(Azure.Core.ResourceIdentifier assessmentArmId = null, string migrationPath = null, string sasVersionId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult WavePlanUploadUriResult(System.Uri sasUri = null, System.DateTimeOffset expiresOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem WaveSelectionItem(string waveName = null, string waveDisplayName = null) { throw null; }
    }
    public partial class ArtifactProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties>
    {
        internal ArtifactProperties() { }
        public Azure.Core.ResourceIdentifier ArtifactId { get { throw null; } }
        public string VersionId { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CreateWavesFromPlanContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent>
    {
        public CreateWavesFromPlanContent(Azure.Core.ResourceIdentifier assessmentArmId, string migrationPath) { }
        public Azure.Core.ResourceIdentifier AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem> WaveSelection { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CreateWavesFromPlanResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult>
    {
        internal CreateWavesFromPlanResult() { }
        public System.DateTimeOffset? ExpiresOn { get { throw null; } }
        public int FailedWaves { get { throw null; } }
        public System.Uri SasUri { get { throw null; } }
        public int SkippedWaves { get { throw null; } }
        public int SucceededWaves { get { throw null; } }
        public int TotalWaves { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.CreateWavesFromPlanResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GenerateWavePlanContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent>
    {
        public GenerateWavePlanContent() { }
        public Azure.Core.ResourceIdentifier AssessmentArmId { get { throw null; } set { } }
        public string MigrationPath { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GenerateWavePlanResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult>
    {
        internal GenerateWavePlanResult() { }
        public Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties ArtifactProperties { get { throw null; } }
        public Azure.Core.ResourceIdentifier AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.PlanSource PlanSource { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary Summary { get { throw null; } }
        public string WavePlanName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GenerateWavePlanResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GetWavePlansContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent>
    {
        public GetWavePlansContent(Azure.Core.ResourceIdentifier assessmentArmId) { }
        public Azure.Core.ResourceIdentifier AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GetWavePlansResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult>
    {
        internal GetWavePlansResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem> Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.GetWavePlansResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ImportWavePlanContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent>
    {
        public ImportWavePlanContent(Azure.Core.ResourceIdentifier assessmentArmId, string migrationPath) { }
        public Azure.Core.ResourceIdentifier AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public string SasVersionId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ImportWavePlanResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult>
    {
        internal ImportWavePlanResult() { }
        public Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties ArtifactProperties { get { throw null; } }
        public Azure.Core.ResourceIdentifier AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.PlanSource PlanSource { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState ProvisioningState { get { throw null; } }
        public string WavePlanName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ImportWavePlanResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrateTaskProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties>
    {
        public MigrateTaskProperties(Azure.Core.ResourceIdentifier scopeId, string displayName, string status, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope scope) { }
        public System.DateTimeOffset? CompletedOn { get { throw null; } }
        public string Description { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public bool IsEditable { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope Scope { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ScopeId { get { throw null; } set { } }
        public string Stage { get { throw null; } set { } }
        public string Status { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType TaskType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrateTaskScope : System.IEquatable<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrateTaskScope(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope MigrationEntity { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope MigrationEntityGroup { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope Wave { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope left, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope left, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskScope right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class MigrateTaskStatusCountMap : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap>
    {
        internal MigrateTaskStatusCountMap() { }
        public int Count { get { throw null; } }
        public string Status { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrateTaskSummaryContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent>
    {
        public MigrateTaskSummaryContent(Azure.Core.ResourceIdentifier scopeId) { }
        public Azure.Core.ResourceIdentifier ScopeId { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrateTaskSummaryItem : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem>
    {
        internal MigrateTaskSummaryItem() { }
        public string AggregatedStatus { get { throw null; } }
        public string Stage { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskStatusCountMap> StatusCounts { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Waves.MigrateTaskData> Tasks { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrateTaskSummaryResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult>
    {
        internal MigrateTaskSummaryResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryItem> Items { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskSummaryResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrateTaskType : System.IEquatable<Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrateTaskType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType SystemDefined { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType UserDefined { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType left, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType left, Azure.ResourceManager.Migrate.Waves.Models.MigrateTaskType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class MigrateWaveProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties>
    {
        public MigrateWaveProperties(string displayName, string resourceGraphQuery, System.DateTimeOffset plannedStartsOn) { }
        public System.DateTimeOffset? ActualStartedOn { get { throw null; } }
        public string Description { get { throw null; } set { } }
        public string DisplayName { get { throw null; } set { } }
        public System.DateTimeOffset? PlannedEndsOn { get { throw null; } set { } }
        public System.DateTimeOffset PlannedStartsOn { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState? ProvisioningState { get { throw null; } }
        public string ResourceGraphQuery { get { throw null; } set { } }
        public string Stage { get { throw null; } }
        public string Status { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrateWaveProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrateWavesProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrateWavesProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState left, Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState left, Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class MigrationEntityGroupProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties>
    {
        public MigrationEntityGroupProperties(string applicationId, string applicationDisplayName) { }
        public string ApplicationDisplayName { get { throw null; } set { } }
        public string ApplicationId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier AssociatedAssessmentId { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> AssociatedWaveIds { get { throw null; } }
        public System.DateTimeOffset? ExecutionStartedOn { get { throw null; } }
        public string ExecutionStatus { get { throw null; } }
        public string MigrationPath { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityGroupProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationEntityProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties>
    {
        public MigrationEntityProperties(string associatedInventoryResourceId, string inventoryDisplayName) { }
        public Azure.Core.ResourceIdentifier AssessedEntityArmId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier AssociatedAssessmentId { get { throw null; } set { } }
        public string AssociatedInventoryResourceId { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> AssociatedMigrationEntityGroupIds { get { throw null; } }
        public Azure.Core.ResourceIdentifier AssociatedWaveId { get { throw null; } set { } }
        public string ExecutionReadiness { get { throw null; } }
        public string ExecutionStage { get { throw null; } }
        public System.DateTimeOffset? ExecutionStartedOn { get { throw null; } }
        public string ExecutionStatus { get { throw null; } }
        public string InventoryDisplayName { get { throw null; } set { } }
        public string MigrationPath { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties MigrationSpecificProperties { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy? MigrationStrategy { get { throw null; } }
        public string MigrationTool { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier PartnerResourceArmId { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState? ProvisioningState { get { throw null; } }
        public string Target { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier TargetAzureResourceArmId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationEntityProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class MigrationSpecificProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties>
    {
        internal MigrationSpecificProperties() { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MigrationStrategy : System.IEquatable<Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MigrationStrategy(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy None { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy Rearchitect { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy Rebuild { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy Refactor { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy Rehost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy Replace { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy Replatform { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy Retain { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy Retire { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy left, Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy left, Azure.ResourceManager.Migrate.Waves.Models.MigrationStrategy right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct PlanSource : System.IEquatable<Azure.ResourceManager.Migrate.Waves.Models.PlanSource>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public PlanSource(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.Waves.Models.PlanSource Imported { get { throw null; } }
        public static Azure.ResourceManager.Migrate.Waves.Models.PlanSource SystemGenerated { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.Waves.Models.PlanSource other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.Waves.Models.PlanSource left, Azure.ResourceManager.Migrate.Waves.Models.PlanSource right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.PlanSource (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.Waves.Models.PlanSource? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.Waves.Models.PlanSource left, Azure.ResourceManager.Migrate.Waves.Models.PlanSource right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RefreshEntitiesContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent>
    {
        public RefreshEntitiesContent() { }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> MigrationEntityGroupIds { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> MigrationEntityIds { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RefreshEntitiesResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult>
    {
        internal RefreshEntitiesResult() { }
        public System.Collections.Generic.IReadOnlyList<Azure.Core.ResourceIdentifier> MigrationEntityGroupIds { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Core.ResourceIdentifier> MigrationEntityIds { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.RefreshEntitiesResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ServerMigrationSpecificProperties : Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties>
    {
        public ServerMigrationSpecificProperties() { }
        public Azure.Core.ResourceIdentifier CurrentJobId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier DrApplianceInventoryId { get { throw null; } set { } }
        protected override Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.Migrate.Waves.Models.MigrationSpecificProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.ServerMigrationSpecificProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WavePlanListItem : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem>
    {
        internal WavePlanListItem() { }
        public Azure.ResourceManager.Migrate.Waves.Models.ArtifactProperties ArtifactProperties { get { throw null; } }
        public Azure.Core.ResourceIdentifier AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.PlanSource PlanSource { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.MigrateWavesProvisioningState ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary Summary { get { throw null; } }
        public string WavePlanName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanListItem>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WavePlanSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary>
    {
        internal WavePlanSummary() { }
        public string Confidence { get { throw null; } }
        public int NumberOfWaves { get { throw null; } }
        public string Risk { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WavePlanUploadUriContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent>
    {
        public WavePlanUploadUriContent(Azure.Core.ResourceIdentifier assessmentArmId, string migrationPath) { }
        public Azure.Core.ResourceIdentifier AssessmentArmId { get { throw null; } }
        public string MigrationPath { get { throw null; } }
        public string SasVersionId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WavePlanUploadUriResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult>
    {
        internal WavePlanUploadUriResult() { }
        public System.DateTimeOffset ExpiresOn { get { throw null; } }
        public System.Uri SasUri { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WavePlanUploadUriResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WaveSelectionItem : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem>
    {
        public WaveSelectionItem(string waveName) { }
        public string WaveDisplayName { get { throw null; } set { } }
        public string WaveName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.Waves.Models.WaveSelectionItem>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}

namespace Azure.ResourceManager.Migrate.SqlAssessments
{
    public partial class AssessedSqlDatabaseV3Collection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource>, System.Collections.IEnumerable
    {
        protected AssessedSqlDatabaseV3Collection() { }
        public virtual Azure.Response<bool> Exists(string assessedSqlDatabaseName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessedSqlDatabaseName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource> Get(string assessedSqlDatabaseName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource> GetAll(string filter = null, int? pageSize = default(int?), string continuationToken = null, int? totalRecordCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource> GetAllAsync(string filter = null, int? pageSize = default(int?), string continuationToken = null, int? totalRecordCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource>> GetAsync(string assessedSqlDatabaseName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource> GetIfExists(string assessedSqlDatabaseName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource>> GetIfExistsAsync(string assessedSqlDatabaseName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AssessedSqlDatabaseV3Data : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>
    {
        internal AssessedSqlDatabaseV3Data() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlDatabaseV3Resource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AssessedSqlDatabaseV3Resource() { }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string assessedSqlDatabaseName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlInstanceV3Collection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource>, System.Collections.IEnumerable
    {
        protected AssessedSqlInstanceV3Collection() { }
        public virtual Azure.Response<bool> Exists(string assessedSqlInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessedSqlInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource> Get(string assessedSqlInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource> GetAll(string filter = null, int? pageSize = default(int?), string continuationToken = null, int? totalRecordCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource> GetAllAsync(string filter = null, int? pageSize = default(int?), string continuationToken = null, int? totalRecordCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource>> GetAsync(string assessedSqlInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource> GetIfExists(string assessedSqlInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource>> GetIfExistsAsync(string assessedSqlInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AssessedSqlInstanceV3Data : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>
    {
        internal AssessedSqlInstanceV3Data() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlInstanceV3Resource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AssessedSqlInstanceV3Resource() { }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string assessedSqlInstanceName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlMachineV3Collection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource>, System.Collections.IEnumerable
    {
        protected AssessedSqlMachineV3Collection() { }
        public virtual Azure.Response<bool> Exists(string assessedSqlMachineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessedSqlMachineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource> Get(string assessedSqlMachineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource> GetAll(string filter = null, int? pageSize = default(int?), string continuationToken = null, int? totalRecordCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource> GetAllAsync(string filter = null, int? pageSize = default(int?), string continuationToken = null, int? totalRecordCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource>> GetAsync(string assessedSqlMachineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource> GetIfExists(string assessedSqlMachineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource>> GetIfExistsAsync(string assessedSqlMachineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AssessedSqlMachineV3Data : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>
    {
        internal AssessedSqlMachineV3Data() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlMachineV3Resource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AssessedSqlMachineV3Resource() { }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string assessedSqlMachineName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AzureResourceManagerMigrateSqlAssessmentsContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerMigrateSqlAssessmentsContext() { }
        public static Azure.ResourceManager.Migrate.SqlAssessments.AzureResourceManagerMigrateSqlAssessmentsContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class MigrateSqlAssessmentsExtensions
    {
        public static Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource GetAssessedSqlDatabaseV3Resource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource GetAssessedSqlInstanceV3Resource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource GetAssessedSqlMachineV3Resource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> GetSqlAssessmentV3(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>> GetSqlAssessmentV3Async(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource GetSqlAssessmentV3Resource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Collection GetSqlAssessmentV3s(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource GetSqlAssessmentV3SummaryResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsResource GetSqlGraphAssessmentOptions(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsResource GetSqlGraphAssessmentOptionsResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class SqlAssessmentV3Collection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>, System.Collections.IEnumerable
    {
        protected SqlAssessmentV3Collection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> CreateOrUpdate(Azure.WaitUntil waitUntil, string assessmentName, Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string assessmentName, Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> Get(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>> GetAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> GetIfExists(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>> GetIfExistsAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class SqlAssessmentV3Data : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>
    {
        public SqlAssessmentV3Data() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlAssessmentV3Resource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected SqlAssessmentV3Resource() { }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri> DownloadUri(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri>> DownloadUriAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource> GetAssessedSqlDatabaseV3(string assessedSqlDatabaseName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource>> GetAssessedSqlDatabaseV3Async(string assessedSqlDatabaseName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Collection GetAssessedSqlDatabaseV3s() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource> GetAssessedSqlInstanceV3(string assessedSqlInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource>> GetAssessedSqlInstanceV3Async(string assessedSqlInstanceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Collection GetAssessedSqlInstanceV3s() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource> GetAssessedSqlMachineV3(string assessedSqlMachineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource>> GetAssessedSqlMachineV3Async(string assessedSqlMachineName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Collection GetAssessedSqlMachineV3s() { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryCollection GetSqlAssessmentV3Summaries() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource> GetSqlAssessmentV3Summary(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource>> GetSqlAssessmentV3SummaryAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class SqlAssessmentV3SummaryCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource>, System.Collections.IEnumerable
    {
        protected SqlAssessmentV3SummaryCollection() { }
        public virtual Azure.Response<bool> Exists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource> Get(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource>> GetAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource> GetIfExists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource>> GetIfExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class SqlAssessmentV3SummaryData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>
    {
        internal SqlAssessmentV3SummaryData() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlAssessmentV3SummaryResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected SqlAssessmentV3SummaryResource() { }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string summaryName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlGraphAssessmentOptionsData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>
    {
        internal SqlGraphAssessmentOptionsData() { }
        public System.Collections.Generic.IDictionary<string, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup> SqlGraphAssessmentOptionsEdges { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlGraphAssessmentOptionsResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected SqlGraphAssessmentOptionsResource() { }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.SqlAssessments.Mocking
{
    public partial class MockableMigrateSqlAssessmentsArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateSqlAssessmentsArmClient() { }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Resource GetAssessedSqlDatabaseV3Resource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Resource GetAssessedSqlInstanceV3Resource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Resource GetAssessedSqlMachineV3Resource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource GetSqlAssessmentV3Resource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryResource GetSqlAssessmentV3SummaryResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsResource GetSqlGraphAssessmentOptionsResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableMigrateSqlAssessmentsResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateSqlAssessmentsResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource> GetSqlAssessmentV3(string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Resource>> GetSqlAssessmentV3Async(string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Collection GetSqlAssessmentV3s(string projectName) { throw null; }
        public virtual Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsResource GetSqlGraphAssessmentOptions(string projectName) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.SqlAssessments.Models
{
    public static partial class ArmMigrateSqlAssessmentsModelFactory
    {
        public static Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlDatabaseV3Data AssessedSqlDatabaseV3Data(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties AssessedSqlDatabaseV3Properties(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? workloadType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages> linkages = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations> recommendations = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails extendedDetails = null, System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3 AssessedSqlDiskDataV3(string name = null, string displayName = null, float? gigabytesProvisioned = default(float?), float? megabytesPerSecondOfRead = default(float?), float? megabytesPerSecondOfWrite = default(float?), float? numberOfReadOperationsPerSecond = default(float?), float? numberOfWriteOperationsPerSecond = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary AssessedSqlInstanceDatabaseSummary(int? numberOfUserDatabases = default(int?), float? totalDatabaseSizeInMB = default(float?), float? largestDatabaseSizeInMB = default(float?), int? totalDiscoveredUserDatabases = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails AssessedSqlInstanceDiskDetails(string diskId = null, float? diskSizeInMB = default(float?), float? megabytesPerSecondOfRead = default(float?), float? megabytesPerSecondOfWrite = default(float?), float? numberOfReadOperationsPerSecond = default(float?), float? numberOfWriteOperationsPerSecond = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails AssessedSqlInstanceStorageDetails(string storageType = null, float? diskSizeInMB = default(float?), float? megabytesPerSecondOfRead = default(float?), float? megabytesPerSecondOfWrite = default(float?), float? numberOfReadOperationsPerSecond = default(float?), float? numberOfWriteOperationsPerSecond = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlInstanceV3Data AssessedSqlInstanceV3Data(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties AssessedSqlInstanceV3Properties(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? workloadType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages> linkages = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations> recommendations = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails extendedDetails = null, System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.AssessedSqlMachineV3Data AssessedSqlMachineV3Data(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties AssessedSqlMachineV3Properties(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? workloadType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages> linkages = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations> recommendations = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails extendedDetails = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType? assessedMachineType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType?), System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3 AssessedSqlNetworkAdaptersV3(string name = null, float? netGigabytesTransmittedPerMonth = default(float?), string macAddress = null, System.Collections.Generic.IEnumerable<string> ipAddresses = null, float? megabytesPerSecondReceived = default(float?), float? megabytesPerSecondTransmitted = default(float?), string displayName = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings BillingSettings(Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram? licensingProgram = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram?), string subscriptionId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration Configuration(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget? azureTarget = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget?), Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion? sizingCriterion = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon CostDetailsCommon(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions? savingOptions = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType> costDetail = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri DownloadUri(System.Uri assessmentReportUri = null, System.DateTimeOffset expiresOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent DownloadUrlContent() { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime EntityUptime(int? daysPerMonth = default(int?), int? hoursPerDay = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject ImpactedAssessmentObject(string objectName = null, string objectType = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages Linkages(string workloadName = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType? linkageType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType?), Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind? kind = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind?), Azure.Core.ResourceIdentifier armId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails ManagementDetails(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType? name = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon> readinessSummary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext MigrationGuidelineContext(string contextKey = null, string contextValue = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation MoreInformation(string title = null, System.Uri uri = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair NameValuePair(string name = null, string value = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon NameValuePairCloudSuitabilityCommon(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? name = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon?), int? value = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType NameValuePairCostType(Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType? name = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType?), float? value = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType NameValuePairSavingsType(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType? name = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType?), float? value = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus ProductSupportStatus(string currentVersion = null, string servicePackStatus = null, string esuStatus = null, string supportStatus = null, int? eta = default(int?), string currentEsuYear = null, System.DateTimeOffset? mainstreamEndsOn = default(System.DateTimeOffset?), System.DateTimeOffset? extendedSupportEndsOn = default(System.DateTimeOffset?), System.DateTimeOffset? extendedSecurityUpdateYear1EndsOn = default(System.DateTimeOffset?), System.DateTimeOffset? extendedSecurityUpdateYear2EndsOn = default(System.DateTimeOffset?), System.DateTimeOffset? extendedSecurityUpdateYear3EndsOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon SavingsDetailsCommon(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions? savingOptions = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType> savingsDetail = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings SavingsSettings(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions? savingsOptions = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer? azureOfferCode = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope Scope(Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType? scopeType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType?), Azure.Core.ResourceIdentifier serverGroupId = null, string azureResourceGraphQuery = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails SkuDetails(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType? skuType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType?), string skuName = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair> capabilities = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> totalCost = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> totalSavings = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability SkusMigrationSuitability(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind? kind = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind?), string resourceUri = null, string displayName = null, string id = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType? type = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability> sources = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails details = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails SourceDetails(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource? sourceName = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? sourceType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform? platform = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform?), int? count = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability SourceRecommendationMigrationSuitability(string name = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? migrationSuitabilityReadiness = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails SqlAssessmentDetails(float? confidenceRatingInPercentage = default(float?), System.DateTimeOffset? pricesOn = default(System.DateTimeOffset?), System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus? status = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails SqlAssessmentMigrationDetails(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon> readinessSummary = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType? migrationType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue SqlAssessmentMigrationIssue(string issueCode = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory? issueCategory = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory?), string issueDescription = null, string possibleCause = null, System.Collections.Generic.IEnumerable<string> recommendedActions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation> moreInformation = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject> impactedObjects = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup SqlAssessmentOptionsOutboundEdgeGroup(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation> targetLocations = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency> currencies = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions> savingsOptions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram> licensingProgram = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier> computeTiers = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration> hardwareGenerations = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType> targetTypes = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier> serviceTiers = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily> azureVmFamilies = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem> azureVmFamilyCategories = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport> premiumDiskSupport = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer> azureOfferCode = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer> azureOfferCodeForVm = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration SqlAssessmentPerformanceConfiguration(Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile? percentile = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile?), Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange? timeRange = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange?), System.DateTimeOffset? perfDataStartsOn = default(System.DateTimeOffset?), System.DateTimeOffset? perfDataEndsOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings SqlAssessmentSettings(Azure.Core.AzureLocation? azureLocation = default(Azure.Core.AzureLocation?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency? currency = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency?), float? scalingFactor = default(float?), float? discountPercentage = default(float?), Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion? sizingCriterion = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration performanceData = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings savingsSettings = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings billingSettings = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType? environmentType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType?), Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense? osLicense = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense?), Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime entityUptime = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget> preferredTargets = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3 azureSqlManagedInstanceSettings = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3 azureSqlDatabaseSettings = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily> azureSqlVmInstanceSeries = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent? multiSubnetIntent = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent?), Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent? asyncCommitModeIntent = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent?), bool? isInternetAccessAvailable = default(bool?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation? disasterRecoveryLocation = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation?), bool? enableHadrAssessment = default(bool?), Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType? azureSecurityOfferingType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense? sqlServerLicense = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3Data SqlAssessmentV3Data(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties SqlAssessmentV3Properties(Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState?), Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope scope = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings settings = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails details = null, Azure.Core.ResourceIdentifier fallbackMachineAssessmentArmId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.SqlAssessmentV3SummaryData SqlAssessmentV3SummaryData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview SqlAvailabilityGroupDataOverview(string availabilityGroupId = null, string availabilityGroupName = null, Azure.Core.ResourceIdentifier sqlAvailabilityGroupSdsArmId = null, string sqlAvailabilityGroupEntityId = null, string sqlAvailabilityReplicaId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary SqlAvailabilityReplicaSummary(int? numberOfSynchronousReadReplicas = default(int?), int? numberOfSynchronousNonReadReplicas = default(int?), int? numberOfAsynchronousReadReplicas = default(int?), int? numberOfAsynchronousNonReadReplicas = default(int?), int? numberOfPrimaryReplicas = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails SqlDBExtendedDetails(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview linkedAvailabilityGroupOverview = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus productSupportStatus = null, float? bufferCacheSizeInMB = default(float?), bool? isDatabaseHighlyAvailable = default(bool?), float? databaseSizeInMB = default(float?), Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel? compatibilityLevel = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel?), float? percentageCoresUtilization = default(float?), float? megabytesPerSecondOfRead = default(float?), float? megabytesPerSecondOfWrite = default(float?), float? numberOfReadOperationsPerSecond = default(float?), float? numberOfWriteOperationsPerSecond = default(float?), string sqlVersion = null, string sqlEdition = null, bool? isClustered = default(bool?), bool? isHighAvailabilityEnabled = default(bool?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3 SqlDBSettingsV3(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3? azureSqlServiceTier = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3?), Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType? azureSqlDataBaseType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType?), Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier? azureSqlComputeTier = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier?), Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel? azureSqlPurchaseModel = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations SqlEntityRecommendations(Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration configuration = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType> recommendedForStrategies = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform? migrationPlatform = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform?), float? confidenceScore = default(float?), Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? migrationSuitabilityReadiness = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon?), Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? securitySuitabilityReadiness = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> totalCost = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> totalSavings = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue> migrationIssues = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability> skus = null, bool? shouldProvisionReplicas = default(bool?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode? skuReplicationMode = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline> migrationGuidelines = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning> recommendationReasonings = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType? migrationTargetPlatform = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType?), Azure.Core.ResourceIdentifier fallbackMachineAssessmentArmId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata SqlFCIMetadata(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState? state = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState?), bool? isMultiSubnet = default(bool?), int? fciSharedDiskCount = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.SqlGraphAssessmentOptionsData SqlGraphAssessmentOptionsData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup> sqlGraphAssessmentOptionsEdges = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails SqlInstanceExtendedDetails(float? memoryInUseInMB = default(float?), bool? hasScanOccurred = default(bool?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails> storageTypeBasedDetails = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus productSupportStatus = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata fciMetadata = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary availabilityReplicaSummary = null, bool? isClustered = default(bool?), bool? isHighAvailabilityEnabled = default(bool?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning> recommendedTargetReasonings = null, string sqlEdition = null, string sqlVersion = null, int? numberOfCoresAllocated = default(int?), float? percentageCoresUtilization = default(float?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails> logicalDisks = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary databaseSummary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails SqlMachineExtendedDetails(string displayName = null, string biosGuid = null, string fqdn = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus productSupportStatus = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3> disks = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3> networkAdapters = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType? bootType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType?), string operatingSystemType = null, string operatingSystemName = null, string operatingSystemVersion = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture? operatingSystemArchitecture = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture?), string description = null, float? megabytesOfMemory = default(float?), int? numberOfCores = default(int?), float? percentageCoresUtilization = default(float?), float? percentageMemoryUtilization = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations SqlMachineRecommendations(Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration configuration = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType> recommendedForStrategies = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform? migrationPlatform = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform?), float? confidenceScore = default(float?), Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? migrationSuitabilityReadiness = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon?), Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? securitySuitabilityReadiness = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> totalCost = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> totalSavings = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue> migrationIssues = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability> skus = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline> migrationGuidelines = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline SqlMigrationGuideline(string guidelineId = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory? migrationGuidelineCategory = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext> migrationGuidelineContext = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue SqlMigrationIssue(string issueCode = null, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory? issueCategory = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory?), string issueDescription = null, string possibleCause = null, System.Collections.Generic.IEnumerable<string> recommendedActions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation> moreInformation = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3 SqlMiSettingsV3(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3? azureSqlServiceTier = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3?), Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType? azureSqlInstanceType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning SqlRecommendationReasoning(string reasoningId = null, string reasoningString = null, string reasoningCategory = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext> contextParameters = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext SqlRecommendationReasoningContext(string contextKey = null, string contextValue = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties SummaryProperties(Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType? summaryType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType?), string summaryName = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails> sources = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails> targets = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair> targetSourceMapping = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> costComponents = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> savingsComponents = null) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails TargetDetails(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget? targetName = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? targetType = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform? platform = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform?), int? count = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair TargetSourcePair(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource? sourceRef = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget? targetRef = default(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget?), int? sourceCount = default(int?), int? targetCount = default(int?), Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails migrationDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails> managementDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> costDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> savingsDetails = null, double? confidenceScore = default(double?)) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AssessedMachineType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AssessedMachineType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType AssessedMachine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType AvsAssessedMachine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType SqlAssessedMachine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class AssessedSqlDatabaseV3Properties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties>
    {
        internal AssessedSqlDatabaseV3Properties() { }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails ExtendedDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages> Linkages { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations> Recommendations { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? WorkloadType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDatabaseV3Properties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlDiskDataV3 : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3>
    {
        internal AssessedSqlDiskDataV3() { }
        public string DisplayName { get { throw null; } }
        public float? GigabytesProvisioned { get { throw null; } }
        public float? MegabytesPerSecondOfRead { get { throw null; } }
        public float? MegabytesPerSecondOfWrite { get { throw null; } }
        public string Name { get { throw null; } }
        public float? NumberOfReadOperationsPerSecond { get { throw null; } }
        public float? NumberOfWriteOperationsPerSecond { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3 JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3 PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3 System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3 System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlInstanceDatabaseSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary>
    {
        internal AssessedSqlInstanceDatabaseSummary() { }
        public float? LargestDatabaseSizeInMB { get { throw null; } }
        public int? NumberOfUserDatabases { get { throw null; } }
        public float? TotalDatabaseSizeInMB { get { throw null; } }
        public int? TotalDiscoveredUserDatabases { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlInstanceDiskDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails>
    {
        internal AssessedSqlInstanceDiskDetails() { }
        public string DiskId { get { throw null; } }
        public float? DiskSizeInMB { get { throw null; } }
        public float? MegabytesPerSecondOfRead { get { throw null; } }
        public float? MegabytesPerSecondOfWrite { get { throw null; } }
        public float? NumberOfReadOperationsPerSecond { get { throw null; } }
        public float? NumberOfWriteOperationsPerSecond { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlInstanceStorageDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails>
    {
        internal AssessedSqlInstanceStorageDetails() { }
        public float? DiskSizeInMB { get { throw null; } }
        public float? MegabytesPerSecondOfRead { get { throw null; } }
        public float? MegabytesPerSecondOfWrite { get { throw null; } }
        public float? NumberOfReadOperationsPerSecond { get { throw null; } }
        public float? NumberOfWriteOperationsPerSecond { get { throw null; } }
        public string StorageType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlInstanceV3Properties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties>
    {
        internal AssessedSqlInstanceV3Properties() { }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails ExtendedDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages> Linkages { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations> Recommendations { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? WorkloadType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceV3Properties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlMachineV3Properties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties>
    {
        internal AssessedSqlMachineV3Properties() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedMachineType? AssessedMachineType { get { throw null; } }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails ExtendedDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages> Linkages { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations> Recommendations { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? WorkloadType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlMachineV3Properties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedSqlNetworkAdaptersV3 : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3>
    {
        internal AssessedSqlNetworkAdaptersV3() { }
        public string DisplayName { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> IPAddresses { get { throw null; } }
        public string MacAddress { get { throw null; } }
        public float? MegabytesPerSecondReceived { get { throw null; } }
        public float? MegabytesPerSecondTransmitted { get { throw null; } }
        public string Name { get { throw null; } }
        public float? NetGigabytesTransmittedPerMonth { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3 JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3 PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3 System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3 System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AssessmentSizingCriterion : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AssessmentSizingCriterion(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion AsOnPremises { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion PerformanceBased { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AsyncCommitModeIntent : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AsyncCommitModeIntent(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent DisasterRecovery { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent HighAvailability { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent None { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureSecurityOfferingType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureSecurityOfferingType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType MDC { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType NO { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureSqlDataBaseType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureSqlDataBaseType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType Automatic { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType ElasticPool { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType SingleDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureSqlInstanceType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureSqlInstanceType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType Automatic { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType InstancePools { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType SingleInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureSqlPurchaseModel : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureSqlPurchaseModel(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel DTU { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel VCore { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureSqlServiceTier : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureSqlServiceTier(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier Automatic { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier BusinessCritical { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier GeneralPurpose { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier HyperScale { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureSqlServiceTierV3 : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureSqlServiceTierV3(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 SqlServiceAutomatic { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 SqlServiceBusinessCritical { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 SqlServiceGeneralPurpose { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 SqlServiceHyperScale { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 SqlServiceUnknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3 right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureVmFamily : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureVmFamily(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Av2Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily BasicA0A4 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dadsv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dasv4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dasv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dav4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily DCSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Ddsv4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Ddsv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Ddv4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Ddv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily DSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily DSSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily DSv2Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dsv3Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dsv4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dsv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dv2Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dv3Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dv4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Dv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Eadsv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Easv4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Easv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Eav4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Ebdsv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Ebsv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Edsv4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Edsv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Edv4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Edv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Esv3Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Esv4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Esv5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Ev3Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Ev4Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Ev5Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily FSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily FsSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Fsv2Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily GSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily GSSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily HSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily LsSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Lsv2Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Mdsv2Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily MSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Msv2Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Mv2Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily StandardA0A7 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily StandardA8A11 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily left, Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BillingSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings>
    {
        public BillingSettings() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram? LicensingProgram { get { throw null; } set { } }
        public string SubscriptionId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CloudSuitabilityCommon : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CloudSuitabilityCommon(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon ConditionallySuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon NotSuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon ReadinessUnknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon Suitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon SuitableWithWarnings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon left, Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon left, Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CompatibilityLevel : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CompatibilityLevel(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel CompatLevel100 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel CompatLevel110 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel CompatLevel120 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel CompatLevel130 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel CompatLevel140 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel CompatLevel150 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel CompatLevel80 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel CompatLevel90 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel left, Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel left, Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ComputeTier : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ComputeTier(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier Automatic { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier Provisioned { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier Serverless { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier left, Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier left, Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class Configuration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration>
    {
        internal Configuration() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget? AzureTarget { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion? SizingCriterion { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CostDetailsCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon>
    {
        internal CostDetailsCommon() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType> CostDetail { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions? SavingOptions { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CostType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CostType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType DataProtectionService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonitoringService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyAvsExternalStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyAvsNetworkCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyAvsNodeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyAzureHybridCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyBandwidthCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyComputeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyLicensingCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyLinuxAzureHybridCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyManagementCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyPremiumStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyPremiumV2StorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlySecurityCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyStandardHddStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyStandardSsdStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyUltraDiskCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType MonthlyUltraStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType PatchingService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType TotalMonthlyCost { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DownloadUri : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri>
    {
        internal DownloadUri() { }
        public System.Uri AssessmentReportUri { get { throw null; } }
        public System.DateTimeOffset ExpiresOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUri>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DownloadUrlContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent>
    {
        public DownloadUrlContent() { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.DownloadUrlContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class EntityUptime : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime>
    {
        public EntityUptime() { }
        public int? DaysPerMonth { get { throw null; } set { } }
        public int? HoursPerDay { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EnvironmentType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EnvironmentType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType DevTest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType Production { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct GuestOperatingSystemArchitecture : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public GuestOperatingSystemArchitecture(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture X64 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture X86 { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture left, Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture left, Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct HardwareGeneration : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public HardwareGeneration(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration Automatic { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration DCSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration Fsv2Series { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration Gen5 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration MSeries { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration left, Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration left, Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ImpactedAssessmentObject : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject>
    {
        internal ImpactedAssessmentObject() { }
        public string ObjectName { get { throw null; } }
        public string ObjectType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct LicensingProgram : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public LicensingProgram(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram EA { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram MCA { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram Retail { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram left, Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram left, Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct LinkageKind : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public LinkageKind(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind Database { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind Instance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind Server { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind WebApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind WebServer { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind left, Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind left, Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class Linkages : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages>
    {
        internal Linkages() { }
        public Azure.Core.ResourceIdentifier ArmId { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageKind? Kind { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType? LinkageType { get { throw null; } }
        public string WorkloadName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Linkages>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct LinkageType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public LinkageType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType Parent { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType Source { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.LinkageType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MachineBootType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MachineBootType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType Bios { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType EFI { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType NotSpecified { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ManagementDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails>
    {
        internal ManagementDetails() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType? Name { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon> ReadinessSummary { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MigrationGuidelineContext : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext>
    {
        internal MigrationGuidelineContext() { }
        public string ContextKey { get { throw null; } }
        public string ContextValue { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MoreInformation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation>
    {
        internal MoreInformation() { }
        public string Title { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct MultiSubnetIntent : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public MultiSubnetIntent(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent DisasterRecovery { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent HighAvailability { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent None { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent left, Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent left, Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class NameValuePair : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair>
    {
        internal NameValuePair() { }
        public string Name { get { throw null; } }
        public string Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePairCloudSuitabilityCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon>
    {
        internal NameValuePairCloudSuitabilityCommon() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? Name { get { throw null; } }
        public int? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePairCostType : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType>
    {
        internal NameValuePairCostType() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.CostType? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCostType>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePairSavingsType : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType>
    {
        internal NameValuePairSavingsType() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct OSLicense : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public OSLicense(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense No { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense Yes { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense left, Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense left, Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct Percentile : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public Percentile(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile Percentile50 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile Percentile90 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile Percentile95 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile Percentile99 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile PercentileUnknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile left, Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile left, Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct PremiumDiskSupport : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public PremiumDiskSupport(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport PremiumDiskNotSupported { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport PremiumDiskSupported { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport left, Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport left, Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ProductSupportStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus>
    {
        internal ProductSupportStatus() { }
        public string CurrentEsuYear { get { throw null; } }
        public string CurrentVersion { get { throw null; } }
        public string EsuStatus { get { throw null; } }
        public int? Eta { get { throw null; } }
        public System.DateTimeOffset? ExtendedSecurityUpdateYear1EndsOn { get { throw null; } }
        public System.DateTimeOffset? ExtendedSecurityUpdateYear2EndsOn { get { throw null; } }
        public System.DateTimeOffset? ExtendedSecurityUpdateYear3EndsOn { get { throw null; } }
        public System.DateTimeOffset? ExtendedSupportEndsOn { get { throw null; } }
        public System.DateTimeOffset? MainstreamEndsOn { get { throw null; } }
        public string ServicePackStatus { get { throw null; } }
        public string SupportStatus { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState left, Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState left, Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SavingsDetailsCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon>
    {
        internal SavingsDetailsCommon() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions? SavingOptions { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairSavingsType> SavingsDetail { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SavingsOptions : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SavingsOptions(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions CustomAzureOfferCode { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions None { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions RI1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions RI3Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions SavingsPlan1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions SavingsPlan3Year { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SavingsSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings>
    {
        public SavingsSettings() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer? AzureOfferCode { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions? SavingsOptions { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SavingsType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SavingsType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType MonthlyAhubSqlCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType MonthlyAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType MonthlyLinuxAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType MonthlyVcfByolCostDifference { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class Scope : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope>
    {
        public Scope() { }
        public string AzureResourceGraphQuery { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType? ScopeType { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ServerGroupId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ScopeType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ScopeType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType AzureResourceGraphQuery { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType ServerGroupId { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.ScopeType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SkuDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails>
    {
        internal SkuDetails() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePair> Capabilities { get { throw null; } }
        public string SkuName { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType? SkuType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> TotalCost { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> TotalSavings { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SkuKind : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SkuKind(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind Details { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind Endpoint { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SkuReplicationMode : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SkuReplicationMode(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode ActiveGeoReplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode FailoverGroupInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode NotApplicable { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SkusMigrationSuitability : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability>
    {
        internal SkusMigrationSuitability() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuDetails Details { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public string Id { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuKind? Kind { get { throw null; } }
        public string ResourceUri { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability> Sources { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType? Type { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SkuType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SkuType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType AppServicePlan { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType AzureSpringApps { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType Compute { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType Network { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType Storage { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SourceDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails>
    {
        internal SourceDetails() { }
        public int? Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform? Platform { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource? SourceName { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? SourceType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SourceRecommendationMigrationSuitability : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability>
    {
        internal SourceRecommendationMigrationSuitability() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? MigrationSuitabilityReadiness { get { throw null; } }
        public string Name { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceRecommendationMigrationSuitability>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentCurrency : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentCurrency(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency ARS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency AUD { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency BRL { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency CAD { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency CHF { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency CNY { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency DKK { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency EUR { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency GBP { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency HKD { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency IDR { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency INR { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency JPY { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency KRW { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency MXN { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency MYR { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency NOK { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency NZD { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency RUB { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency SAR { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency SEK { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency TRY { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency TWD { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency USD { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency ZAR { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SqlAssessmentDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails>
    {
        public SqlAssessmentDetails() { }
        public float? ConfidenceRatingInPercentage { get { throw null; } }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public System.DateTimeOffset? PricesOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus? Status { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentLocation : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentLocation(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation AustraliaCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation AustraliaCentral2 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation AustraliaEast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation AustraliaSoutheast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation BrazilSouth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation CanadaCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation CanadaEast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation CentralIndia { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation CentralUs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation ChinaEast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation ChinaEast2 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation ChinaNorth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation ChinaNorth2 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation EastAsia { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation EastUs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation EastUs2 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation FranceCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation FranceSouth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation GermanyCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation GermanyNorth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation GermanyNortheast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation GermanyWestCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation IsraelCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation ItalyNorth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation JapanEast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation JapanWest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation JioIndiaWest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation KoreaCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation KoreaSouth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation MexicoCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation NewZealandNorth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation NorthCentralUs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation NorthEurope { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation NorwayEast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation NorwayWest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation PolandCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation QatarCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation SouthAfricaNorth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation SouthAfricaWest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation SouthCentralUs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation SoutheastAsia { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation SouthIndia { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation SpainCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation SwedenCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation SwitzerlandNorth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation SwitzerlandWest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation UAECentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation UAENorth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation UkSouth { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation UkWest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation USDoDCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation USDoDEast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation USGovArizona { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation USGovIowa { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation USGovTexas { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation USGovVirginia { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation UsNatEast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation UsNatWest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation UsSecCentral { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation UsSecEast { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation UsSecWest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation WestCentralUs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation WestEurope { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation WestIndia { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation WestUs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation WestUs2 { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentManagementOfferingType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentManagementOfferingType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType AUM { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType AzMon { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType AzureBackup { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType No { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType SCOMMI { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentManagementOfferingType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SqlAssessmentMigrationDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails>
    {
        internal SqlAssessmentMigrationDetails() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType? MigrationType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.NameValuePairCloudSuitabilityCommon> ReadinessSummary { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlAssessmentMigrationIssue : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue>
    {
        internal SqlAssessmentMigrationIssue() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.ImpactedAssessmentObject> ImpactedObjects { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory? IssueCategory { get { throw null; } }
        public string IssueCode { get { throw null; } }
        public string IssueDescription { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation> MoreInformation { get { throw null; } }
        public string PossibleCause { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RecommendedActions { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentMigrationPlatform : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentMigrationPlatform(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform IaaS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform PaaS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform SaaS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentMigrationType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentMigrationType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType Rearchitect { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType Rehost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType Replatform { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType Retain { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentOffer : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentOffer(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer EA { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer Msazr0003P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer Msazr0023P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer Msazrusgov0003P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer Msmcazr0044P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer Msmcazr0059P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer Msmcazr0060P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer Msmcazr0063P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer SavingsPlan1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer SavingsPlan3Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SqlAssessmentOptionsOutboundEdgeGroup : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup>
    {
        internal SqlAssessmentOptionsOutboundEdgeGroup() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer> AzureOfferCode { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOffer> AzureOfferCodeForVm { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily> AzureVmFamilies { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem> AzureVmFamilyCategories { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier> ComputeTiers { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency> Currencies { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.HardwareGeneration> HardwareGenerations { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.LicensingProgram> LicensingProgram { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.PremiumDiskSupport> PremiumDiskSupport { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsOptions> SavingsOptions { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTier> ServiceTiers { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation> TargetLocations { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType> TargetTypes { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentOptionsOutboundEdgeGroup>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlAssessmentPerformanceConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration>
    {
        public SqlAssessmentPerformanceConfiguration() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.Percentile? Percentile { get { throw null; } set { } }
        public System.DateTimeOffset? PerfDataEndsOn { get { throw null; } set { } }
        public System.DateTimeOffset? PerfDataStartsOn { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange? TimeRange { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlAssessmentSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings>
    {
        public SqlAssessmentSettings() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AsyncCommitModeIntent? AsyncCommitModeIntent { get { throw null; } set { } }
        public Azure.Core.AzureLocation? AzureLocation { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSecurityOfferingType? AzureSecurityOfferingType { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3 AzureSqlDatabaseSettings { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3 AzureSqlManagedInstanceSettings { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureVmFamily> AzureSqlVmInstanceSeries { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.BillingSettings BillingSettings { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentCurrency? Currency { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentLocation? DisasterRecoveryLocation { get { throw null; } set { } }
        public float? DiscountPercentage { get { throw null; } set { } }
        public bool? EnableHadrAssessment { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.EntityUptime EntityUptime { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.EnvironmentType? EnvironmentType { get { throw null; } set { } }
        public bool? IsInternetAccessAvailable { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.MultiSubnetIntent? MultiSubnetIntent { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.OSLicense? OSLicense { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentPerformanceConfiguration PerformanceData { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget> PreferredTargets { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsSettings SavingsSettings { get { throw null; } set { } }
        public float? ScalingFactor { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessmentSizingCriterion? SizingCriterion { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense? SqlServerLicense { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentSource : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentSource(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource IIS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource MySQLServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource OracleDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource OracleServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource SAPInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource SpringbootApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource SqlDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource SqlInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource TomCat { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource WebApps { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentStatus : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentStatus(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus Completed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus Created { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus Deleted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus Invalid { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus OutDated { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus OutOfSync { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus Running { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus Updated { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentTarget : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentTarget(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget AKS { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget Avs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget AzureAppService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget AzureAppServiceContainer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget AzureSpringApps { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget AzureSQLVM { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget AzureVM { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget FlexServerPG { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget MySQLAzureFlexServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget OracleIaasVM { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget SAPAzureInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget SqlDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget SqlMI { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SqlAssessmentV3Properties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties>
    {
        public SqlAssessmentV3Properties() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentDetails Details { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier FallbackMachineAssessmentArmId { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.Scope Scope { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSettings Settings { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentV3Properties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlAssessmentWorkloadType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlAssessmentWorkloadType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType Database { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType Host { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType Instance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType ManagementServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType Server { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType WebApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType WebServer { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SqlAvailabilityGroupDataOverview : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview>
    {
        internal SqlAvailabilityGroupDataOverview() { }
        public string AvailabilityGroupId { get { throw null; } }
        public string AvailabilityGroupName { get { throw null; } }
        public string SqlAvailabilityGroupEntityId { get { throw null; } }
        public Azure.Core.ResourceIdentifier SqlAvailabilityGroupSdsArmId { get { throw null; } }
        public string SqlAvailabilityReplicaId { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlAvailabilityReplicaSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary>
    {
        internal SqlAvailabilityReplicaSummary() { }
        public int? NumberOfAsynchronousNonReadReplicas { get { throw null; } }
        public int? NumberOfAsynchronousReadReplicas { get { throw null; } }
        public int? NumberOfPrimaryReplicas { get { throw null; } }
        public int? NumberOfSynchronousNonReadReplicas { get { throw null; } }
        public int? NumberOfSynchronousReadReplicas { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlDBExtendedDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails>
    {
        internal SqlDBExtendedDetails() { }
        public float? BufferCacheSizeInMB { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.CompatibilityLevel? CompatibilityLevel { get { throw null; } }
        public float? DatabaseSizeInMB { get { throw null; } }
        public bool? IsClustered { get { throw null; } }
        public bool? IsDatabaseHighlyAvailable { get { throw null; } }
        public bool? IsHighAvailabilityEnabled { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityGroupDataOverview LinkedAvailabilityGroupOverview { get { throw null; } }
        public float? MegabytesPerSecondOfRead { get { throw null; } }
        public float? MegabytesPerSecondOfWrite { get { throw null; } }
        public float? NumberOfReadOperationsPerSecond { get { throw null; } }
        public float? NumberOfWriteOperationsPerSecond { get { throw null; } }
        public float? PercentageCoresUtilization { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus ProductSupportStatus { get { throw null; } }
        public string SqlEdition { get { throw null; } }
        public string SqlVersion { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBExtendedDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlDBSettingsV3 : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3>
    {
        public SqlDBSettingsV3() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.ComputeTier? AzureSqlComputeTier { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlDataBaseType? AzureSqlDataBaseType { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlPurchaseModel? AzureSqlPurchaseModel { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3? AzureSqlServiceTier { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3 JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3 PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3 System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3 System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlDBSettingsV3>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlEntityRecommendations : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations>
    {
        internal SqlEntityRecommendations() { }
        public float? ConfidenceScore { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration Configuration { get { throw null; } }
        public Azure.Core.ResourceIdentifier FallbackMachineAssessmentArmId { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline> MigrationGuidelines { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationIssue> MigrationIssues { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform? MigrationPlatform { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? MigrationSuitabilityReadiness { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType? MigrationTargetPlatform { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning> RecommendationReasonings { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType> RecommendedForStrategies { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? SecuritySuitabilityReadiness { get { throw null; } }
        public bool? ShouldProvisionReplicas { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SkuReplicationMode? SkuReplicationMode { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability> Skus { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> TotalCost { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> TotalSavings { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlEntityRecommendations>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlFCIMetadata : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata>
    {
        internal SqlFCIMetadata() { }
        public int? FciSharedDiskCount { get { throw null; } }
        public bool? IsMultiSubnet { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState? State { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlFCIMetadataState : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlFCIMetadataState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState Inherited { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState Initializing { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState Offline { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState OfflinePending { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState Online { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState OnlinePending { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState Pending { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadataState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SqlInstanceExtendedDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails>
    {
        internal SqlInstanceExtendedDetails() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAvailabilityReplicaSummary AvailabilityReplicaSummary { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDatabaseSummary DatabaseSummary { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlFCIMetadata FciMetadata { get { throw null; } }
        public bool? HasScanOccurred { get { throw null; } }
        public bool? IsClustered { get { throw null; } }
        public bool? IsHighAvailabilityEnabled { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceDiskDetails> LogicalDisks { get { throw null; } }
        public float? MemoryInUseInMB { get { throw null; } }
        public int? NumberOfCoresAllocated { get { throw null; } }
        public float? PercentageCoresUtilization { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus ProductSupportStatus { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning> RecommendedTargetReasonings { get { throw null; } }
        public string SqlEdition { get { throw null; } }
        public string SqlVersion { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlInstanceStorageDetails> StorageTypeBasedDetails { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlInstanceExtendedDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlMachineExtendedDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails>
    {
        internal SqlMachineExtendedDetails() { }
        public string BiosGuid { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.MachineBootType? BootType { get { throw null; } }
        public string Description { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlDiskDataV3> Disks { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public string Fqdn { get { throw null; } }
        public float? MegabytesOfMemory { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.AssessedSqlNetworkAdaptersV3> NetworkAdapters { get { throw null; } }
        public int? NumberOfCores { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.GuestOperatingSystemArchitecture? OperatingSystemArchitecture { get { throw null; } }
        public string OperatingSystemName { get { throw null; } }
        public string OperatingSystemType { get { throw null; } }
        public string OperatingSystemVersion { get { throw null; } }
        public float? PercentageCoresUtilization { get { throw null; } }
        public float? PercentageMemoryUtilization { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.ProductSupportStatus ProductSupportStatus { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineExtendedDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlMachineRecommendations : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations>
    {
        internal SqlMachineRecommendations() { }
        public float? ConfidenceScore { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.Configuration Configuration { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline> MigrationGuidelines { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue> MigrationIssues { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform? MigrationPlatform { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? MigrationSuitabilityReadiness { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType> RecommendedForStrategies { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.CloudSuitabilityCommon? SecuritySuitabilityReadiness { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SkusMigrationSuitability> Skus { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> TotalCost { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> TotalSavings { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMachineRecommendations>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlMigrationGuideline : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline>
    {
        internal SqlMigrationGuideline() { }
        public string GuidelineId { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory? MigrationGuidelineCategory { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.MigrationGuidelineContext> MigrationGuidelineContext { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuideline>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlMigrationGuidelineCategory : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlMigrationGuidelineCategory(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory AvailabilityGroupGuideline { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory FailoverClusterInstanceGuideline { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory General { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationGuidelineCategory right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SqlMigrationIssue : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue>
    {
        internal SqlMigrationIssue() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory? IssueCategory { get { throw null; } }
        public string IssueCode { get { throw null; } }
        public string IssueDescription { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.MoreInformation> MoreInformation { get { throw null; } }
        public string PossibleCause { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RecommendedActions { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssue>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlMigrationIssueCategory : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlMigrationIssueCategory(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory Internal { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory Issue { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory Warning { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMigrationIssueCategory right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SqlMiSettingsV3 : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3>
    {
        public SqlMiSettingsV3() { }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlInstanceType? AzureSqlInstanceType { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.AzureSqlServiceTierV3? AzureSqlServiceTier { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3 JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3 PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3 System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3 System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlMiSettingsV3>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlRecommendationReasoning : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning>
    {
        internal SqlRecommendationReasoning() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext> ContextParameters { get { throw null; } }
        public string ReasoningCategory { get { throw null; } }
        public string ReasoningId { get { throw null; } }
        public string ReasoningString { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoning>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SqlRecommendationReasoningContext : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext>
    {
        internal SqlRecommendationReasoningContext() { }
        public string ContextKey { get { throw null; } }
        public string ContextValue { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlRecommendationReasoningContext>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SqlServerLicense : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SqlServerLicense(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense No { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense Yes { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlServerLicense right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct StrategyType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public StrategyType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType CostOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType EffortOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType PaaSPreferred { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.StrategyType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SummaryProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties>
    {
        internal SummaryProperties() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> CostComponents { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> SavingsComponents { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SourceDetails> Sources { get { throw null; } }
        public string SummaryName { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType? SummaryType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails> Targets { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair> TargetSourceMapping { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SummaryType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SummaryType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType Strategy { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType Target { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.SummaryType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class TargetDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails>
    {
        internal TargetDetails() { }
        public int? Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationPlatform? Platform { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget? TargetName { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentWorkloadType? TargetType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TargetSourcePair : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair>
    {
        internal TargetSourcePair() { }
        public double? ConfidenceScore { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.CostDetailsCommon> CostDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.ManagementDetails> ManagementDetails { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentMigrationDetails MigrationDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.SqlAssessments.Models.SavingsDetailsCommon> SavingsDetails { get { throw null; } }
        public int? SourceCount { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentSource? SourceRef { get { throw null; } }
        public int? TargetCount { get { throw null; } }
        public Azure.ResourceManager.Migrate.SqlAssessments.Models.SqlAssessmentTarget? TargetRef { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetSourcePair>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TargetType : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TargetType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType AzureSqlDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType AzureSqlManagedInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType AzureSqlVirtualMachine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType AzureVirtualMachine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType Recommended { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType left, Azure.ResourceManager.Migrate.SqlAssessments.Models.TargetType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TimeRange : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TimeRange(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange Custom { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange Day { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange Month { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange Week { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange left, Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange left, Azure.ResourceManager.Migrate.SqlAssessments.Models.TimeRange right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct VmFamilyCategoryItem : System.IEquatable<Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public VmFamilyCategoryItem(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem ComputeOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem Confidential { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem GeneralPurpose { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem GpuOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem HighPerformanceCompute { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem MemoryOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem StorageOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem SupportsPremiumStorage { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem SupportsUltraDiskStorage { get { throw null; } }
        public static Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem left, Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem left, Azure.ResourceManager.Migrate.SqlAssessments.Models.VmFamilyCategoryItem right) { throw null; }
        public override string ToString() { throw null; }
    }
}

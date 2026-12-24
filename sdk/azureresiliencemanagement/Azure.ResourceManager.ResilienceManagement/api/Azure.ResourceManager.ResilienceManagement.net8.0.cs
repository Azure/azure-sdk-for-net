namespace Azure.ResourceManager.ResilienceManagement
{
    public partial class AzureResourceManagerResilienceManagementContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerResilienceManagementContext() { }
        public static Azure.ResourceManager.ResilienceManagement.AzureResourceManagerResilienceManagementContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public partial class DrillRunCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.DrillRunResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.DrillRunResource>, System.Collections.IEnumerable
    {
        protected DrillRunCollection() { }
        public virtual Azure.Response<bool> Exists(string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource> Get(string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.DrillRunResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.DrillRunResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource>> GetAsync(string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.DrillRunResource> GetIfExists(string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.DrillRunResource>> GetIfExistsAsync(string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.DrillRunResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.DrillRunResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.DrillRunResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.DrillRunResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class DrillRunData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>
    {
        internal DrillRunData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.DrillRunData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.DrillRunData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillRunResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected DrillRunResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillRunData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.ResourceManager.ArmOperation AddNotes(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> AddNotesAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string drillName, string drillRunName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation FailOver(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> FailOverAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary> GenerateReport(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary>> GenerateReportAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> GetDrillRunTarget(string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>> GetDrillRunTargetAsync(string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillRunTargetCollection GetDrillRunTargets() { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult> GetReportDownloadUri(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult>> GetReportDownloadUriAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation MarkAsComplete(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> MarkAsCompleteAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Reprotect(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> ReprotectAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Resume(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> ResumeAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.DrillRunData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.DrillRunData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillRunTargetCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>, System.Collections.IEnumerable
    {
        protected DrillRunTargetCollection() { }
        public virtual Azure.Response<bool> Exists(string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> Get(string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>> GetAsync(string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> GetIfExists(string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>> GetIfExistsAsync(string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class DrillRunTargetData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>
    {
        internal DrillRunTargetData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.DrillRunTargetData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.DrillRunTargetData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillRunTargetResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected DrillRunTargetResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillRunTargetData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string drillName, string drillRunName, string drillRunResourceName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.DrillRunTargetData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.DrillRunTargetData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillRunTargetData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillTargetCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>, System.Collections.IEnumerable
    {
        protected DrillTargetCollection() { }
        public virtual Azure.Response<bool> Exists(string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> Get(string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> GetAll(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> GetAllAsync(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>> GetAsync(string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> GetIfExists(string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>> GetIfExistsAsync(string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class DrillTargetData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>
    {
        internal DrillTargetData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.DrillTargetData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.DrillTargetData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillTargetResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected DrillTargetResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillTargetData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string drillName, string drillResourceName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.DrillTargetData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.DrillTargetData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.DrillTargetData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GoalAssignmentCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource>, System.Collections.IEnumerable
    {
        protected GoalAssignmentCollection() { }
        public virtual Azure.ResourceManager.ArmOperation CreateOrUpdate(Azure.WaitUntil waitUntil, string goalAssignmentName, Azure.ResourceManager.ResilienceManagement.GoalAssignmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string goalAssignmentName, Azure.ResourceManager.ResilienceManagement.GoalAssignmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource> Get(string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource> GetAll(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource> GetAllAsync(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource>> GetAsync(string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource> GetIfExists(string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource>> GetIfExistsAsync(string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class GoalAssignmentData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>
    {
        public GoalAssignmentData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.GoalAssignmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.GoalAssignmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GoalAssignmentResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected GoalAssignmentResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.GoalAssignmentData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string goalAssignmentName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.GoalMembersCollection GetAllGoalMembers() { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> GetGoalMembers(string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>> GetGoalMembersAsync(string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation RecommendCapacity(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> RecommendCapacityAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation RefreshGoalResources(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> RefreshGoalResourcesAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.GoalAssignmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.GoalAssignmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalAssignmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.GoalAssignmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.GoalAssignmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation UpdateGoalResources(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> UpdateGoalResourcesAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class GoalMembersCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>, System.Collections.IEnumerable
    {
        protected GoalMembersCollection() { }
        public virtual Azure.Response<bool> Exists(string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> Get(string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> GetAll(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> GetAllAsync(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>> GetAsync(string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> GetIfExists(string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>> GetIfExistsAsync(string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class GoalMembersData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>
    {
        public GoalMembersData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.GoalMembersData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.GoalMembersData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GoalMembersResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected GoalMembersResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.GoalMembersData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string goalAssignmentName, string goalResourceName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.GoalMembersData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.GoalMembersData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.GoalMembersData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryConfigurationProfileCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>, System.Collections.IEnumerable
    {
        protected RecoveryConfigurationProfileCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string recoveryConfigurationProfileName, Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string recoveryConfigurationProfileName, Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> Get(string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>> GetAsync(string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> GetIfExists(string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>> GetIfExistsAsync(string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class RecoveryConfigurationProfileData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>
    {
        public RecoveryConfigurationProfileData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryConfigurationProfileResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected RecoveryConfigurationProfileResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string recoveryPlanName, string recoveryConfigurationProfileName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class RecoveryJobCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>, System.Collections.IEnumerable
    {
        protected RecoveryJobCollection() { }
        public virtual Azure.Response<bool> Exists(string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> Get(string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>> GetAsync(string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> GetIfExists(string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>> GetIfExistsAsync(string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class RecoveryJobData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>
    {
        internal RecoveryJobData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryJobData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryJobData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryJobResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected RecoveryJobResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryJobData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult> Cancel(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>> CancelAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string recoveryPlanName, string recoveryJobName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> GetRecoveryJobTarget(string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>> GetRecoveryJobTargetAsync(string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetCollection GetRecoveryJobTargets() { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult> Resume(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>> ResumeAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult> Retry(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>> RetryAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryJobData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryJobData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryJobTargetCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>, System.Collections.IEnumerable
    {
        protected RecoveryJobTargetCollection() { }
        public virtual Azure.Response<bool> Exists(string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> Get(string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>> GetAsync(string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> GetIfExists(string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>> GetIfExistsAsync(string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class RecoveryJobTargetData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>
    {
        internal RecoveryJobTargetData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryJobTargetResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected RecoveryJobTargetResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string recoveryPlanName, string recoveryJobName, string recoveryJobResourceName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryMembersCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>, System.Collections.IEnumerable
    {
        protected RecoveryMembersCollection() { }
        public virtual Azure.Response<bool> Exists(string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> Get(string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>> GetAsync(string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> GetIfExists(string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>> GetIfExistsAsync(string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class RecoveryMembersData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>
    {
        public RecoveryMembersData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryMembersData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryMembersData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryMembersResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected RecoveryMembersResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryMembersData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string recoveryPlanName, string recoveryResourceName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryMembersData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryMembersData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryPlanCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>, System.Collections.IEnumerable
    {
        protected RecoveryPlanCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string recoveryPlanName, Azure.ResourceManager.ResilienceManagement.RecoveryPlanData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string recoveryPlanName, Azure.ResourceManager.ResilienceManagement.RecoveryPlanData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> Get(string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> GetAll(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> GetAllAsync(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>> GetAsync(string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> GetIfExists(string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>> GetIfExistsAsync(string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class RecoveryPlanData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>
    {
        public RecoveryPlanData() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryPlanData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryPlanData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryPlanResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected RecoveryPlanResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryPlanData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.ResourceManager.ArmOperation CheckReadiness(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> CheckReadinessAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string recoveryPlanName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult> Failover(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>> FailoverAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult> FailoverCommit(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>> FailoverCommitAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult> FetchRecoveryPoints(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult>> FetchRecoveryPointsAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult> Finalize(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>> FinalizeAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryMembersCollection GetAllRecoveryMembers() { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> GetRecoveryConfigurationProfile(string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>> GetRecoveryConfigurationProfileAsync(string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileCollection GetRecoveryConfigurationProfiles() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> GetRecoveryJob(string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>> GetRecoveryJobAsync(string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryJobCollection GetRecoveryJobs() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> GetRecoveryMembers(string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>> GetRecoveryMembersAsync(string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult> Reprotect(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>> ReprotectAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult> Restore(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>> RestoreAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.RecoveryPlanData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.RecoveryPlanData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.RecoveryPlanData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult> TestFailover(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>> TestFailoverAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult> TestFailoverCleanup(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>> TestFailoverCleanupAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.RecoveryPlanData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.RecoveryPlanData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult> UpdateResources(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult>> UpdateResourcesAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult> ValidateForFailover(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>> ValidateForFailoverAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult> ValidateForFailoverCommit(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>> ValidateForFailoverCommitAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult> ValidateForOperation(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>> ValidateForOperationAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult> ValidateForReprotect(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>> ValidateForReprotectAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult> ValidateForRestore(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>> ValidateForRestoreAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent content = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult> ValidateForTestFailover(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>> ValidateForTestFailoverAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult> ValidateForTestFailoverCleanup(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>> ValidateForTestFailoverCleanupAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class ResilienceManagementDrillCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>, System.Collections.IEnumerable
    {
        protected ResilienceManagementDrillCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string drillName, Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string drillName, Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> Get(string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> GetAll(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> GetAllAsync(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>> GetAsync(string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> GetIfExists(string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>> GetIfExistsAsync(string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class ResilienceManagementDrillData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>
    {
        public ResilienceManagementDrillData() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResilienceManagementDrillResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected ResilienceManagementDrillResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.ResourceManager.ArmOperation AddOrUpdateResources(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> AddOrUpdateResourcesAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string drillName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation End(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> EndAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource> GetDrillRun(string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource>> GetDrillRunAsync(string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillRunCollection GetDrillRuns() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> GetDrillTarget(string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>> GetDrillTargetAsync(string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillTargetCollection GetDrillTargets() { throw null; }
        public virtual Azure.ResourceManager.ArmOperation ResyncReadinessCheck(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> ResyncReadinessCheckAsync(Azure.WaitUntil waitUntil, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Start(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> StartAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation ValidateForExecution(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> ValidateForExecutionAsync(Azure.WaitUntil waitUntil, string operationId, Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public static partial class ResilienceManagementExtensions
    {
        public static Azure.Response<Azure.ResourceManager.Models.OperationStatusResult> Get(this Azure.ResourceManager.Resources.TenantResource tenantResource, string location, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.GoalMembersCollection GetAllGoalMembers(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryMembersCollection GetAllRecoveryMembers(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Models.OperationStatusResult>> GetAsync(this Azure.ResourceManager.Resources.TenantResource tenantResource, string location, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource> GetDrillRun(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource>> GetDrillRunAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.DrillRunResource GetDrillRunResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.DrillRunCollection GetDrillRuns(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> GetDrillRunTarget(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>> GetDrillRunTargetAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource GetDrillRunTargetResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.DrillRunTargetCollection GetDrillRunTargets(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> GetDrillTarget(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>> GetDrillTargetAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.DrillTargetResource GetDrillTargetResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.DrillTargetCollection GetDrillTargets(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource> GetGoalAssignment(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource>> GetGoalAssignmentAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource GetGoalAssignmentResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.GoalAssignmentCollection GetGoalAssignments(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> GetGoalMembers(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>> GetGoalMembersAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.GoalMembersResource GetGoalMembersResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> GetRecoveryConfigurationProfile(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>> GetRecoveryConfigurationProfileAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource GetRecoveryConfigurationProfileResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileCollection GetRecoveryConfigurationProfiles(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> GetRecoveryJob(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>> GetRecoveryJobAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryJobResource GetRecoveryJobResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryJobCollection GetRecoveryJobs(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> GetRecoveryJobTarget(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>> GetRecoveryJobTargetAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource GetRecoveryJobTargetResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetCollection GetRecoveryJobTargets(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> GetRecoveryMembers(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>> GetRecoveryMembersAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource GetRecoveryMembersResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> GetRecoveryPlan(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>> GetRecoveryPlanAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource GetRecoveryPlanResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryPlanCollection GetRecoveryPlans(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> GetResilienceManagementDrill(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>> GetResilienceManagementDrillAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource GetResilienceManagementDrillResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillCollection GetResilienceManagementDrills(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource> GetUnifiedResilienceItem(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource>> GetUnifiedResilienceItemAsync(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope, string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource GetUnifiedResilienceItemResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemCollection GetUnifiedResilienceItems(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier scope) { throw null; }
        public static Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> GetUsagePlan(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> GetUsagePlanAsync(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource GetUsagePlanEnrollmentResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.UsagePlanResource GetUsagePlanResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.UsagePlanCollection GetUsagePlans(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource) { throw null; }
        public static Azure.Pageable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> GetUsagePlans(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> GetUsagePlansAsync(this Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class UnifiedResilienceItemCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource>, System.Collections.IEnumerable
    {
        protected UnifiedResilienceItemCollection() { }
        public virtual Azure.Response<bool> Exists(string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource> Get(string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource> GetAll(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource> GetAllAsync(string skipToken = null, int? maxCount = default(int?), System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource>> GetAsync(string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource> GetIfExists(string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource>> GetIfExistsAsync(string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class UnifiedResilienceItemData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>
    {
        internal UnifiedResilienceItemData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UnifiedResilienceItemResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected UnifiedResilienceItemResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string serviceGroupName, string unifiedResilienceItemName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UsagePlanCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>, System.Collections.IEnumerable
    {
        protected UsagePlanCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string usagePlanName, Azure.ResourceManager.ResilienceManagement.UsagePlanData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string usagePlanName, Azure.ResourceManager.ResilienceManagement.UsagePlanData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> Get(string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> GetAsync(string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> GetIfExists(string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> GetIfExistsAsync(string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class UsagePlanData : Azure.ResourceManager.Models.TrackedResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>
    {
        public UsagePlanData(Azure.Core.AzureLocation location) { }
        public Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.UsagePlanData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.UsagePlanData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UsagePlanEnrollmentCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>, System.Collections.IEnumerable
    {
        protected UsagePlanEnrollmentCollection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> CreateOrUpdate(Azure.WaitUntil waitUntil, string enrollmentName, Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string enrollmentName, Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string enrollmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string enrollmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> Get(string enrollmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>> GetAsync(string enrollmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> GetIfExists(string enrollmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>> GetIfExistsAsync(string enrollmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class UsagePlanEnrollmentData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>
    {
        public UsagePlanEnrollmentData() { }
        public Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UsagePlanEnrollmentResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected UsagePlanEnrollmentResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string usagePlanName, string enrollmentName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class UsagePlanResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected UsagePlanResource() { }
        public virtual Azure.ResourceManager.ResilienceManagement.UsagePlanData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> AddTag(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> AddTagAsync(string key, string value, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string usagePlanName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource> GetUsagePlanEnrollment(string enrollmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource>> GetUsagePlanEnrollmentAsync(string enrollmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentCollection GetUsagePlanEnrollments() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> RemoveTag(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> RemoveTagAsync(string key, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> SetTags(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> SetTagsAsync(System.Collections.Generic.IDictionary<string, string> tags, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.ResilienceManagement.UsagePlanData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.UsagePlanData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.UsagePlanData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch patch, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.ResilienceManagement.Mocking
{
    public partial class MockableResilienceManagementArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableResilienceManagementArmClient() { }
        public virtual Azure.ResourceManager.ResilienceManagement.GoalMembersCollection GetAllGoalMembers(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryMembersCollection GetAllRecoveryMembers(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource> GetDrillRun(Azure.Core.ResourceIdentifier scope, string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunResource>> GetDrillRunAsync(Azure.Core.ResourceIdentifier scope, string drillRunName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillRunResource GetDrillRunResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillRunCollection GetDrillRuns(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource> GetDrillRunTarget(Azure.Core.ResourceIdentifier scope, string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource>> GetDrillRunTargetAsync(Azure.Core.ResourceIdentifier scope, string drillRunResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillRunTargetResource GetDrillRunTargetResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillRunTargetCollection GetDrillRunTargets(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource> GetDrillTarget(Azure.Core.ResourceIdentifier scope, string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.DrillTargetResource>> GetDrillTargetAsync(Azure.Core.ResourceIdentifier scope, string drillResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillTargetResource GetDrillTargetResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.DrillTargetCollection GetDrillTargets(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource> GetGoalAssignment(Azure.Core.ResourceIdentifier scope, string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource>> GetGoalAssignmentAsync(Azure.Core.ResourceIdentifier scope, string goalAssignmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.GoalAssignmentResource GetGoalAssignmentResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.GoalAssignmentCollection GetGoalAssignments(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource> GetGoalMembers(Azure.Core.ResourceIdentifier scope, string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.GoalMembersResource>> GetGoalMembersAsync(Azure.Core.ResourceIdentifier scope, string goalResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.GoalMembersResource GetGoalMembersResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource> GetRecoveryConfigurationProfile(Azure.Core.ResourceIdentifier scope, string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource>> GetRecoveryConfigurationProfileAsync(Azure.Core.ResourceIdentifier scope, string recoveryConfigurationProfileName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileResource GetRecoveryConfigurationProfileResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileCollection GetRecoveryConfigurationProfiles(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource> GetRecoveryJob(Azure.Core.ResourceIdentifier scope, string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobResource>> GetRecoveryJobAsync(Azure.Core.ResourceIdentifier scope, string recoveryJobName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryJobResource GetRecoveryJobResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryJobCollection GetRecoveryJobs(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource> GetRecoveryJobTarget(Azure.Core.ResourceIdentifier scope, string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource>> GetRecoveryJobTargetAsync(Azure.Core.ResourceIdentifier scope, string recoveryJobResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetResource GetRecoveryJobTargetResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetCollection GetRecoveryJobTargets(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource> GetRecoveryMembers(Azure.Core.ResourceIdentifier scope, string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource>> GetRecoveryMembersAsync(Azure.Core.ResourceIdentifier scope, string recoveryResourceName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryMembersResource GetRecoveryMembersResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource> GetRecoveryPlan(Azure.Core.ResourceIdentifier scope, string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource>> GetRecoveryPlanAsync(Azure.Core.ResourceIdentifier scope, string recoveryPlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryPlanResource GetRecoveryPlanResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.RecoveryPlanCollection GetRecoveryPlans(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource> GetResilienceManagementDrill(Azure.Core.ResourceIdentifier scope, string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource>> GetResilienceManagementDrillAsync(Azure.Core.ResourceIdentifier scope, string drillName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillResource GetResilienceManagementDrillResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillCollection GetResilienceManagementDrills(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource> GetUnifiedResilienceItem(Azure.Core.ResourceIdentifier scope, string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource>> GetUnifiedResilienceItemAsync(Azure.Core.ResourceIdentifier scope, string unifiedResilienceItemName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemResource GetUnifiedResilienceItemResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemCollection GetUnifiedResilienceItems(Azure.Core.ResourceIdentifier scope) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentResource GetUsagePlanEnrollmentResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.UsagePlanResource GetUsagePlanResource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableResilienceManagementResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableResilienceManagementResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> GetUsagePlan(string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.ResilienceManagement.UsagePlanResource>> GetUsagePlanAsync(string usagePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ResilienceManagement.UsagePlanCollection GetUsagePlans() { throw null; }
    }
    public partial class MockableResilienceManagementSubscriptionResource : Azure.ResourceManager.ArmResource
    {
        protected MockableResilienceManagementSubscriptionResource() { }
        public virtual Azure.Pageable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> GetUsagePlans(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.ResilienceManagement.UsagePlanResource> GetUsagePlansAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class MockableResilienceManagementTenantResource : Azure.ResourceManager.ArmResource
    {
        protected MockableResilienceManagementTenantResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Models.OperationStatusResult> Get(string location, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Models.OperationStatusResult>> GetAsync(string location, string operationId, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
}
namespace Azure.ResourceManager.ResilienceManagement.Models
{
    public partial class AddOrUpdateResourcesContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent>
    {
        public AddOrUpdateResourcesContent(int faultDurationInMin) { }
        public int FaultDurationInMin { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? ForceInclusionAndUpdate { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList ResourceLists { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public static partial class ArmResilienceManagementModelFactory
    {
        public static Azure.ResourceManager.ResilienceManagement.Models.AddOrUpdateResourcesContent AddOrUpdateResourcesContent(int faultDurationInMin = 0, Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList resourceLists = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? forceInclusionAndUpdate = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult ArmResponseErrorResponseResult(Azure.ResponseError bodyError = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill AssetPropertiesOfDrill(string subscription = null, string region = null, string resourceGroup = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill ChaosResourcePropertiesOfDrill(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity chaosResourceIdentityForFaults = null, Azure.Core.ResourceIdentifier chaosResourceId = null, int? faultDurationInMin = default(int?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails CustomFaultDetails(string faultName = null, Azure.Core.ResourceIdentifier scriptResourceId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus CyberRecoveryRestoreReadinessStatus(System.DateTimeOffset? lastExecutedOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus? operationStatus = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus?), Azure.ResponseError errorDetails = null, Azure.Core.ResourceIdentifier jobId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy? triggeredBy = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties CyberResiliencyGroupProperties(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation> recoveryConfigurationProfileAssociations = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties CyberResiliencyPlanProperties(Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment targetEnvironment = null, Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus latestRestoreReadinessStatus = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties CyberResiliencyResourceProperties(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType? workloadType = default(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails> protectedItemDetails = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> membershipThroughServiceGroupMembers = null, Azure.Core.ResourceIdentifier recoveryConfigurationProfileId = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility? inclusionEligibility = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails DiskReprotectInputDetails(Azure.Core.ResourceIdentifier diskResourceId = null, Azure.Core.ResourceIdentifier stagingStorageAccountResourceId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason DrillAttentionReason(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? drillRbacOnChaosResource = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), System.Collections.Generic.IEnumerable<string> rbacNeededForDrillOnChaosResource = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? drillRbacOnRecoveryPlan = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), System.Collections.Generic.IEnumerable<string> rbacNeededForDrillOnRecoveryPlan = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState? roReadiness = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? rbacOnTargetResources = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? runbookFaultRbacOnTargets = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? chaosResource = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), System.Collections.Generic.IEnumerable<string> chaosResourceCreationFailureReasons = null, Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState? recoveryPlanAndDrillResourcesState = default(Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState?), Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState? serviceGroupAndDrillResourcesState = default(Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? drillUserMsi = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? chaosResourceUserMsi = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? includedResourceInDrill = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? drillRbacOnMonitoringResources = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail> drillMonitoringErrors = null, Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? drillMonitoringResources = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? monitoringRbacOnDrillResources = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), System.Collections.Generic.IEnumerable<string> rbacNeededForDrillOnDrillMonitoringResources = null, System.Collections.Generic.IEnumerable<string> rbacNeededForDrillOnDrillResources = null, System.Collections.Generic.IEnumerable<string> missingRequiredResourceProviders = null, bool? isMonitoringSourceNotConfigured = default(bool?), Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? healthModelExists = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? discoveryRuleExists = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? drillRbacOnHealthModel = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), System.Collections.Generic.IEnumerable<string> rbacNeededForDrillOnHealthModel = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? drillRbacOnSli = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus> sliAttentionStatuses = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? drillRbacOnGoalAssignment = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), System.Collections.Generic.IEnumerable<string> rbacNeededForDrillOnGoalAssignment = null, Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? goalAssignment = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? recoveryPlan = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? healthModelAssociatedWithServiceGroup = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent DrillEndContent(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation attestation = default(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation), string attestationNotes = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties DrillLastRunProperties(System.DateTimeOffset? lastRunOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? lastRunState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.TimeSpan? lastRunDuration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation? lastRunAttestation = default(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties DrillLastRunPropertiesWithRecoveryTimeActual(System.DateTimeOffset? lastRunOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? lastRunState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.TimeSpan? lastRunDuration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation? lastRunAttestation = default(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation?), System.TimeSpan? lastRunRecoveryTimeActual = default(System.TimeSpan?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillProperties DrillProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.Core.ResourceIdentifier serviceGroupId = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill recoveryPlanProperties = null, Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill goalAssignmentProperties = null, Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill drillAssetProperties = null, Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill chaosResourceProperties = null, Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState? executionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState? executionReadinessState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode? rbacSetupMode = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode?), Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason attentionReason = null, Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata systemMetadata = null, Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties lastRunProperties = null, System.DateTimeOffset? lastSyncOn = default(System.DateTimeOffset?), System.DateTimeOffset? lastResyncReadinessCheckOn = default(System.DateTimeOffset?), string drillType = null, Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill monitoringProperties = null, Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties healthModelMonitoringProperties = null, Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties sliMonitoringProperties = null, Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus DrillReportStageStatus(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage drillRunStage = default(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage), Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus? generationStatus = default(Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus?), System.DateTimeOffset? lastAttemptOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail lastError = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary DrillReportSummary(Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus? generationStatus = default(Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus> stageStatuses = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat> availableFormats = null, System.DateTimeOffset? lastGeneratedOn = default(System.DateTimeOffset?), string schemaVersion = null, Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState? finalizationState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail lastError = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason DrillResourceAttentionReason(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? faultRbacOnTargetResource = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? runbookFaultRbacOnTargets = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? monitoringRbacOnTargets = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState> resourceState = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties DrillResourceProperties(Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), System.Collections.Generic.IEnumerable<string> activeLocations = null, System.Collections.Generic.IEnumerable<string> recoveryLocations = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState? inclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? recoveryPlanInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? resourceProtectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState? readinessState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState? faultState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState?), Azure.ResourceManager.ResilienceManagement.Models.FaultProperties faultProperties = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? forceInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason attentionReason = null, string advisorRecommendationTypeId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail rbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail monitoringRbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), string drillType = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties DrillResourcePropertiesWithFaultEligibility(Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), System.Collections.Generic.IEnumerable<string> activeLocations = null, System.Collections.Generic.IEnumerable<string> recoveryLocations = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState? inclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? recoveryPlanInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? resourceProtectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState? readinessState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState? faultState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState?), Azure.ResourceManager.ResilienceManagement.Models.FaultProperties faultProperties = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? forceInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason attentionReason = null, string advisorRecommendationTypeId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail rbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail monitoringRbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), string drillType = null, Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility? faultEligibility = default(Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility?), Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason? faultIneligibleReason = default(Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList DrillResourcesList(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent> includeResources = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> excludeResources = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent> updateResources = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent DrillRunAddNotesContent(string notes = null, System.DateTimeOffset? recordedOn = default(System.DateTimeOffset?), string author = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.DrillRunData DrillRunData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent DrillRunFailoverContent(Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover autoFailover = default(Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent failoverProperties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties DrillRunProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, Azure.Core.ResourceIdentifier resourceId = null, string operation = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> retryDetails = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo jobExtendedInfo = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent? executionConfigurationsUserConsent = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy? triggeredBy = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy?), Azure.Core.ResourceIdentifier drillId = null, Azure.ResourceManager.ResilienceManagement.Models.DrillMode? drillMode = default(Azure.ResourceManager.ResilienceManagement.Models.DrillMode?), Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation? attestation = default(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation?), System.Collections.Generic.IEnumerable<string> notes = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs> supportedVerbsForStage = null, string currentActiveOperationId = null, Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary report = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties DrillRunPropertiesWithRecoveryTimeObjective(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, Azure.Core.ResourceIdentifier resourceId = null, string operation = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> retryDetails = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo jobExtendedInfo = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent? executionConfigurationsUserConsent = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy? triggeredBy = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy?), Azure.Core.ResourceIdentifier drillId = null, Azure.ResourceManager.ResilienceManagement.Models.DrillMode? drillMode = default(Azure.ResourceManager.ResilienceManagement.Models.DrillMode?), Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation? attestation = default(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation?), System.Collections.Generic.IEnumerable<string> notes = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs> supportedVerbsForStage = null, string currentActiveOperationId = null, Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary report = null, Azure.ResourceManager.ResilienceManagement.Models.IsoDuration? recoveryTimeObjective = default(Azure.ResourceManager.ResilienceManagement.Models.IsoDuration?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent DrillRunReprotectContent(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> reprotectRequestSelectedResourceIds = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties DrillRunResourceProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, Azure.Core.ResourceIdentifier resourceId = null, string operation = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> retryDetails = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo jobExtendedInfo = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null, string jobId = null, string taskId = null, string taskName = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs DrillRunStageSupportedVerbs(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage drillRunStage = default(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb> supportedVerbs = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.DrillRunTargetData DrillRunTargetData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent DrillStartContent(Azure.ResourceManager.ResilienceManagement.Models.DrillMode mode = default(Azure.ResourceManager.ResilienceManagement.Models.DrillMode)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata DrillSystemMetadata(Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig initialConfig = default(Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory> resourceTypeCategories = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.DrillTargetData DrillTargetData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties DrillUpdateProperties(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill recoveryPlanProperties = null, Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill goalAssignmentProperties = null, Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill drillAssetProperties = null, Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill chaosResourceProperties = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode? rbacSetupMode = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode?), Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill monitoringProperties = null, Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties healthModelMonitoringProperties = null, Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties sliMonitoringProperties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.FaultDetails FaultDetails(string faultUrn = null, string faultName = null, Azure.Core.ResourceIdentifier targetResourceId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.FaultProperties FaultProperties(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.FaultDetails> availableFaults = null, Azure.ResourceManager.ResilienceManagement.Models.FaultDetails defaultFault = null, Azure.ResourceManager.ResilienceManagement.Models.FaultDetails overriddenDefaultFault = null, Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails customFault = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent FetchRecoveryPointsContent(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy recoveryPointPolicy = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection> recoveryGroups = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet> recoveryResources = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult FetchRecoveryPointsResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails> recoveryPoints = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration FileShareRecoveryConfiguration(string targetNamePrefix = null, Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification storageAccount = null, string targetFolderPath = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption? copyOption = default(Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.GoalAssignmentData GoalAssignmentData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties GoalAssignmentProperties(bool isZonalResiliencyRequired = false, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget> serviceLevelResources = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill GoalAssignmentPropertiesOfDrill(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity = null, Azure.Core.ResourceIdentifier goalAssignmentId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties GoalAssignmentPropertiesWithRegionalResiliency(bool isZonalResiliencyRequired = false, bool? isRegionalResiliencyRequired = default(bool?), Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives regionalObjectives = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget> serviceLevelResources = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.GoalMembersData GoalMembersData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties GoalResourceProperties(Azure.Core.ResourceIdentifier resourceArmId = null, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties zonalResiliency = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties GoalResourcePropertiesWithRegionalResiliency(Azure.Core.ResourceIdentifier resourceArmId = null, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties zonalResiliency = null, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties regionalResiliency = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties GoalResourceResiliencyProperties(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState? goalParticipation = default(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState?), Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState? attestationStatus = default(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState?), Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason? exclusionReason = default(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation> userConfirmation = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation GoalResourceUserConfirmation(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName solutionDisplayName = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName), Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus confirmationStatus = default(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus), Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason? reasonForRequestingConfirmation = default(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties HealthModelMonitoringProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity = null, Azure.Core.ResourceIdentifier healthModelId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent IncludeOrUpdateContent(Azure.Core.ResourceIdentifier id = null, Azure.ResourceManager.ResilienceManagement.Models.FaultProperties faultProperties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties InfrastructureResiliencyGroupProperties() { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties InfrastructureResiliencyPlanProperties() { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties InfrastructureResiliencyResourceProperties() { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent ListReportDownloadUrlContent(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat? format = default(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult ListReportDownloadUrlResult(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat? format = default(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat?), System.Uri downloadUri = null, System.DateTimeOffset? expiryOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent MarkAsCompleteContent(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage drillRunStage = default(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill MonitoringPropertiesOfDrill(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity = null, Azure.Core.ResourceIdentifier logAnalyticsWorkspaceId = null, Azure.Core.ResourceIdentifier rawMetricsDataCollectionRuleId = null, Azure.Core.ResourceIdentifier serviceGroupMetricsDataCollectionRuleId = null, Azure.Core.ResourceIdentifier dataCollectionEndpointId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration OracleInAzureVmRecoveryConfiguration(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType? recoveryType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType?), string targetNamePrefix = null, string targetDirectoryForFileRestore = null, Azure.Core.ResourceIdentifier targetVirtualMachineId = null, Azure.Core.ResourceIdentifier targetVaultId = null, Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption? overwriteOption = default(Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption?), string instanceName = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails ProtectedItemDetails(Azure.Core.ResourceIdentifier vaultResourceId = null, Azure.Core.ResourceIdentifier containerResourceId = null, Azure.Core.ResourceIdentifier protectedItemId = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState? protectionState = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState?), Azure.Core.AzureLocation? location = default(Azure.Core.AzureLocation?), System.Collections.Generic.IEnumerable<Azure.Core.AzureLocation> recoveryLocations = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent RecommendCapacityContent(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> resourceIds = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent RecoveryActionContent(string description = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation RecoveryConfigurationProfileAssociation(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType workloadType = default(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType), Azure.Core.ResourceIdentifier recoveryConfigurationProfileId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryConfigurationProfileData RecoveryConfigurationProfileData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch RecoveryConfigurationProfilePatch(Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties RecoveryConfigurationProfileProperties(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType? workloadType = default(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType?), Azure.ResourceManager.ResilienceManagement.Models.TargetScope targetScope = null, Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration workloadConfiguration = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy recoveryPointPolicy = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), bool? isAttentionRequired = default(bool?), System.Collections.Generic.IEnumerable<string> attentionReasons = null, Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration effectiveWorkloadConfiguration = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties RecoveryConfigurationProfileUpdateProperties(Azure.ResourceManager.ResilienceManagement.Models.TargetScope targetScope = null, Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration workloadConfiguration = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy recoveryPointPolicy = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup RecoveryGroup(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings RecoveryGroupActionSettings(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask? actionTask = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask?), int? actionSequence = default(int?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType? recoveryGroupActionType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType?), string actionName = null, string actionDescription = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction RecoveryGroupBaseAction(string name = null, string description = null, string type = null, int timeoutInMinutes = 0) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction RecoveryGroupCustomRunbookAction(string name = null, string description = null, int timeoutInMinutes = 0, Azure.Core.ResourceIdentifier actionResourceId = null, System.Collections.Generic.IDictionary<string, string> parameters = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity associatedIdentity = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction RecoveryGroupManualAction(string name = null, string description = null, int timeoutInMinutes = 0) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties RecoveryGroupProperties(string groupUniqueId = null, int orderId = 0, string description = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction> preActions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction> postActions = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties RecoveryGroupPropertiesWithResiliency(string groupUniqueId = null, int orderId = 0, string description = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction> preActions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction> postActions = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties resiliencyGroupProperties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties RecoveryGroupResiliencyProperties(string resiliencyType = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection RecoveryGroupSelection(System.Guid recoveryGroupId = default(System.Guid), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy recoveryPointPolicy = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting RecoveryGroupsSetting(Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup defaultGroup = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup> additionalGroups = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryJobData RecoveryJobData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties RecoveryJobProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, Azure.Core.ResourceIdentifier resourceId = null, string operation = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> retryDetails = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo jobExtendedInfo = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent? executionConfigurationsUserConsent = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy? triggeredBy = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties RecoveryJobResourceProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, Azure.Core.ResourceIdentifier resourceId = null, string operation = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> retryDetails = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo jobExtendedInfo = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null, string jobId = null, string taskId = null, string taskName = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? protectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings recoveryGroupActionSettings = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties RecoveryJobResourcePropertiesWithRecoveryGroup(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, Azure.Core.ResourceIdentifier resourceId = null, string operation = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> retryDetails = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo jobExtendedInfo = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null, string jobId = null, string taskId = null, string taskName = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? protectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings recoveryGroupActionSettings = null, string recoveryGroupId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryJobTargetData RecoveryJobTargetData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryMembersData RecoveryMembersData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails RecoveryOperationQualificationDetails(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState qualificationState = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState), System.Collections.Generic.IEnumerable<string> notQualifiedReasons = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview> resourceFeasibilityReviews = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult RecoveryPlanActionBaseResult(string jobId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.RecoveryPlanData RecoveryPlanData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus RecoveryPlanFailoverOperationStatus(System.DateTimeOffset? lastExecutedOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus? operationStatus = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus?), Azure.ResponseError errorDetails = null, System.TimeSpan? recoveryTimeActual = default(System.TimeSpan?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus RecoveryPlanOperationStatus(System.DateTimeOffset? lastExecutedOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus? operationStatus = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus?), Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties RecoveryPlanProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType planType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState? planState = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState?), string planDescription = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting recoveryGroupsSetting = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus latestFailoverStatus = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus latestValidationStatus = null, Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill RecoveryPlanPropertiesOfDrill(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity = null, Azure.Core.ResourceIdentifier recoveryPlanId = null, int? recoveryPlanResourceExcludedCount = default(int?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties RecoveryPlanPropertiesWithResiliency(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType planType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState? planState = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState?), string planDescription = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting recoveryGroupsSetting = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties resiliencyPlanProperties = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus latestFailoverStatus = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus latestValidationStatus = null, Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties RecoveryPlanResiliencyProperties(string resiliencyType = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent RecoveryPlanRestoreContent(Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter resourceFilter = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy recoveryPointPolicy = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails RecoveryPointDetails(System.Guid? recoveryResourceId = default(System.Guid?), System.Guid? recoveryGroupId = default(System.Guid?), string recoveryPointId = null, System.DateTimeOffset? recoveryPointOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType? recoveryPointType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType? backupType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType?), string threatStatus = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy RecoveryPointPolicy(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType type = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? lookbackDuration = default(System.TimeSpan?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType> backupTypes = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus? recoveryPointHealthStatus = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet RecoveryResourcePolicySet(System.Collections.Generic.IEnumerable<System.Guid> recoveryResourceIds = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy recoveryPointPolicy = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties RecoveryResourceProperties(string recoveryResourceUniqueId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.AzureLocation? resourceLocation = default(Azure.Core.AzureLocation?), System.Collections.Generic.IEnumerable<string> resourcePhysicalZones = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? inclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState?), bool? isAttentionRequired = default(bool?), System.Collections.Generic.IEnumerable<string> attentionReasons = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus? protectionStatus = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings> resourceProtectionSolutions = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? selectedProtectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting selectedProtectionSolutionSetting = null, string recoveryGroupId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity associatedIdentity = null, Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties RecoveryResourcePropertiesWithResiliency(string recoveryResourceUniqueId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.AzureLocation? resourceLocation = default(Azure.Core.AzureLocation?), System.Collections.Generic.IEnumerable<string> resourcePhysicalZones = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? inclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason> inclusionDisabledReasons = null, bool? isAttentionRequired = default(bool?), System.Collections.Generic.IEnumerable<string> attentionReasons = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus? protectionStatus = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings> resourceProtectionSolutions = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? selectedProtectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting selectedProtectionSolutionSetting = null, string recoveryGroupId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity associatedIdentity = null, Azure.ResponseError errorDetails = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties resiliencyResourceProperties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification RecoveryResourceQualification(Azure.ResourceManager.ResilienceManagement.RecoveryMembersData recoveryResource = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails operationQualificationDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties RecoveryResourceResiliencyProperties(string resiliencyType = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection RecoveryResourceSelection(System.Guid recoveryResourceId = default(System.Guid), string recoveryPointId = null, System.DateTimeOffset? recoveryPointOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties RegionalDrillProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.Core.ResourceIdentifier serviceGroupId = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill recoveryPlanProperties = null, Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill goalAssignmentProperties = null, Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill drillAssetProperties = null, Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill chaosResourceProperties = null, Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState? executionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState? executionReadinessState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode? rbacSetupMode = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode?), Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason attentionReason = null, Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata systemMetadata = null, Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties lastRunProperties = null, System.DateTimeOffset? lastSyncOn = default(System.DateTimeOffset?), System.DateTimeOffset? lastResyncReadinessCheckOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill monitoringProperties = null, Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties healthModelMonitoringProperties = null, Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties sliMonitoringProperties = null, Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties RegionalDrillResourceProperties(Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), System.Collections.Generic.IEnumerable<string> activeLocations = null, System.Collections.Generic.IEnumerable<string> recoveryLocations = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState? inclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? recoveryPlanInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? resourceProtectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState? readinessState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState? faultState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState?), Azure.ResourceManager.ResilienceManagement.Models.FaultProperties faultProperties = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? forceInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason attentionReason = null, string advisorRecommendationTypeId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail rbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail monitoringRbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties RegionalDrillResourcePropertiesWithRegionalResiliency(Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), System.Collections.Generic.IEnumerable<string> activeLocations = null, System.Collections.Generic.IEnumerable<string> recoveryLocations = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState? inclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? recoveryPlanInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? resourceProtectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState? readinessState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState? faultState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState?), Azure.ResourceManager.ResilienceManagement.Models.FaultProperties faultProperties = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? forceInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason attentionReason = null, string advisorRecommendationTypeId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail rbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail monitoringRbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility? faultEligibility = default(Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility?), Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason? faultIneligibleReason = default(Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason?), Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus? regionalResiliencyStatus = default(Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus?), Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode? replicationMode = default(Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode?), Azure.Core.ResourceIdentifier advisorRegionalRecommendationId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives RegionalObjectives(Azure.ResourceManager.ResilienceManagement.Models.IsoDuration targetRecoveryPointObjective = default(Azure.ResourceManager.ResilienceManagement.Models.IsoDuration), Azure.ResourceManager.ResilienceManagement.Models.IsoDuration targetRecoveryTimeObjective = default(Azure.ResourceManager.ResilienceManagement.Models.IsoDuration)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent ReprotectContent(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> reprotectRequestSelectedResourceIds = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity ResilienceManagementAssociatedIdentity(Azure.ResourceManager.Models.ManagedServiceIdentityType type = default(Azure.ResourceManager.Models.ManagedServiceIdentityType), Azure.Core.ResourceIdentifier userAssignedIdentity = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.ResilienceManagementDrillData ResilienceManagementDrillData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.DrillProperties properties = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch ResilienceManagementDrillPatch(Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail ResilienceManagementErrorDetail(string code = null, string message = null, System.Collections.Generic.IEnumerable<string> recommendations = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent ResilienceManagementFailoverContent(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection failoverDirection = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties failoverRequestProperties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties ResilienceManagementFailoverProperties(System.Collections.Generic.IEnumerable<string> sourceLocations = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> selectedResourceIds = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent? executionConfigurationsUserConsent = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo ResilienceManagementGoalsInfo(Azure.Core.ResourceIdentifier assignmentId = null, bool? isZonalResiliencyRequired = default(bool?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo ResilienceManagementGoalsInfoWithRequirements(Azure.Core.ResourceIdentifier assignmentId = null, Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement zonalResiliency = null, Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement regionalResiliency = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail ResilienceManagementJobAdditionalDetail(string name = null, string value = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo ResilienceManagementJobErrorInfo(string errorCode = null, string errorMessage = null, System.Collections.Generic.IEnumerable<string> recommendations = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo ResilienceManagementJobErrorInfoWithAdditionalErrors(string errorCode = null, string errorMessage = null, System.Collections.Generic.IEnumerable<string> recommendations = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo> additionalErrorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo ResilienceManagementJobExtendedInfo(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail> tasksList = null, string dynamicErrorMessage = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo ResilienceManagementJobExtendedInfoWithAdditionalDetails(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail> tasksList = null, string dynamicErrorMessage = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail> additionalDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties ResilienceManagementJobProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, Azure.Core.ResourceIdentifier resourceId = null, string operation = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> retryDetails = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo jobExtendedInfo = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null, string jobType = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent? executionConfigurationsUserConsent = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy? triggeredBy = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties ResilienceManagementJobResourceProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, Azure.Core.ResourceIdentifier resourceId = null, string operation = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> retryDetails = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo jobExtendedInfo = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null, string jobId = null, string taskId = null, string taskName = null, string jobResourceType = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails ResilienceManagementJobRetryDetails(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, int retryAttempt = 0, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail ResilienceManagementJobTaskDetail(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? status = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus?), System.DateTimeOffset? startsOn = default(System.DateTimeOffset?), System.DateTimeOffset? endsOn = default(System.DateTimeOffset?), System.TimeSpan? duration = default(System.TimeSpan?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo errorDetails = null, string taskId = null, string taskName = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> linkedJobIds = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> userComments = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail> subTasksList = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> retryDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment ResilienceManagementJobUserComment(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType? commentType = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType?), System.DateTimeOffset? commentOn = default(System.DateTimeOffset?), string comments = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting ResourceAzureTemplateProtectionSetting(Azure.Core.ResourceIdentifier templateSpecVersionId = null, Azure.Core.ResourceIdentifier deploymentScope = null, Azure.Core.AzureLocation? deploymentLocation = default(Azure.Core.AzureLocation?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting ResourceBaseProtectionSolutionSetting(string protectionSolutionType = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting ResourceCosmosDBProtectionSetting() { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting ResourceCrossZoneVmRecoveryProtectionSetting(string targetZone = null, Azure.Core.ResourceIdentifier capacityReservationGroupId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting ResourceCustomProtectionSetting(Azure.Core.ResourceIdentifier failoverActionResourceId = null, Azure.Core.ResourceIdentifier failoverCommitActionResourceId = null, Azure.Core.ResourceIdentifier testFailoverActionResourceId = null, Azure.Core.ResourceIdentifier testFailoverCleanupActionResourceId = null, Azure.Core.ResourceIdentifier reprotectActionResourceId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview ResourceFeasibilityReview(Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType feasibilityType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType), Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails currentTargetSku = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus status = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails> recommendedTargetSkus = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails ResourceFeasibilitySkuDetails(string sku = null, int? vCpu = default(int?), int? ram = default(int?), double? monthlyPrice = default(double?), string currency = null, string offeringId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting ResourceNativeProtectionSolutionSetting() { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting ResourceNetAppFilesProtectionSetting() { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings ResourceProtectionSolutionSettings(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? protectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus? protectionStatus = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus?), Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.AzureLocation? activeLocation = default(Azure.Core.AzureLocation?), System.Collections.Generic.IEnumerable<Azure.Core.AzureLocation> activeLocations = null, System.Collections.Generic.IEnumerable<string> activePhysicalZones = null, System.Collections.Generic.IEnumerable<string> recoveryLocations = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole? replicationRole = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole?), Azure.Core.ResourceIdentifier primaryResource = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> replicaResources = null, bool isAutoFailover = false, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState? failoverState = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState?), Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState? testFailoverState = default(Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings ResourceProtectionSolutionSettingsWithReplicationMode(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? protectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode? replicationMode = default(Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus? protectionStatus = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus?), Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.AzureLocation? activeLocation = default(Azure.Core.AzureLocation?), System.Collections.Generic.IEnumerable<Azure.Core.AzureLocation> activeLocations = null, System.Collections.Generic.IEnumerable<string> activePhysicalZones = null, System.Collections.Generic.IEnumerable<string> recoveryLocations = null, Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole? replicationRole = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole?), Azure.Core.ResourceIdentifier primaryResource = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> replicaResources = null, bool isAutoFailover = false, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState? failoverState = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState?), Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState? testFailoverState = default(Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting ResourceServiceBusProtectionSetting() { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting ResourceSiteRecoveryProtectionSetting(Azure.Core.ResourceIdentifier testFailoverParamsNetworkResourceId = null, string testFailoverCleanupParamsComments = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails> diskReprotectInputDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting ResourceStorageAccountProtectionSetting() { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter RestoreResourceFilter(Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType filterType = default(Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType), System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection> recoveryResources = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.WorkloadType> workloadTypes = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection> recoveryGroups = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration SapAseInAzureVmRecoveryConfiguration(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType? recoveryType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType?), string targetNamePrefix = null, string targetDirectoryForFileRestore = null, Azure.Core.ResourceIdentifier targetVirtualMachineId = null, Azure.Core.ResourceIdentifier targetVaultId = null, Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption? overwriteOption = default(Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption?), string instanceName = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration SapHanaInAzureVmRecoveryConfiguration(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType? recoveryType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType?), string targetNamePrefix = null, string targetDirectoryForFileRestore = null, Azure.Core.ResourceIdentifier targetVirtualMachineId = null, Azure.Core.ResourceIdentifier targetVaultId = null, Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption? overwriteOption = default(Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption?), string instanceName = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget ServiceLevelTarget(Azure.Core.ResourceIdentifier serviceLevelIndicatorResourceId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus SliAttentionStatus(Azure.Core.ResourceIdentifier sliId = null, Azure.ResourceManager.ResilienceManagement.Models.SliType type = default(Azure.ResourceManager.ResilienceManagement.Models.SliType), Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? exists = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState?), Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState? typeMatch = default(Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? drillRbacOnDestinationAmw = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState?), System.Collections.Generic.IEnumerable<string> rbacNeededOnDestinationAmws = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties SliMonitoringProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.SliSelection> slis = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.SliSelection SliSelection(Azure.Core.ResourceIdentifier sliId = null, Azure.ResourceManager.ResilienceManagement.Models.SliType type = default(Azure.ResourceManager.ResilienceManagement.Models.SliType)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration SqlDatabaseInAzureVmRecoveryConfiguration(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType? recoveryType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType?), string targetNamePrefix = null, string targetDirectoryForFileRestore = null, Azure.Core.ResourceIdentifier targetVirtualMachineId = null, Azure.Core.ResourceIdentifier targetVaultId = null, Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption? overwriteOption = default(Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption?), string instanceName = null, bool? isNonRecoverable = default(bool?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration SqlDatabaseInAzureVmRecoveryConfiguration(string workloadType, Azure.ResourceManager.ResilienceManagement.Models.RecoveryType? recoveryType, string targetNamePrefix, string targetDirectoryForFileRestore, Azure.Core.ResourceIdentifier targetVirtualMachineId, Azure.Core.ResourceIdentifier targetVaultId, Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption? overwriteOption, string instanceName, bool? isNonRecoverable, string targetPhysicalPath = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment TargetEnvironment(System.Collections.Generic.IEnumerable<System.Guid> targetSubscriptionIds = null, System.Collections.Generic.IEnumerable<Azure.Core.AzureLocation> targetLocations = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification TargetResourceSpecification(Azure.Core.ResourceType armResourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode? provisioningMode = default(Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode?), Azure.Core.ResourceIdentifier resourceId = null, System.Collections.Generic.IEnumerable<string> dependsOn = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.TargetScope TargetScope(System.Guid subscriptionId = default(System.Guid), Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent TestFailoverCleanupContent(string comments = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo UnifiedResilienceItemBillingInfo(Azure.Core.ResourceIdentifier usagePlanArmId = null, Azure.Core.ResourceIdentifier usagePlanEnrollmentArmId = null, System.DateTimeOffset? usagePlanEnrollmentCreatedOn = default(System.DateTimeOffset?), System.DateTimeOffset? usagePlanEnrollmentLastUpdatedOn = default(System.DateTimeOffset?), Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.UnifiedResilienceItemData UnifiedResilienceItemData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement UnifiedResilienceItemGoalRequirement(bool isRequired = false) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties UnifiedResilienceItemProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo goals = null, Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture zonalResiliency = null, Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo billingInfo = null, System.DateTimeOffset lastModifiedOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties UnifiedResilienceItemPropertiesWithResiliencyPosture(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo goals = null, Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture resiliencyPosture = null, Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo billingInfo = null, System.DateTimeOffset lastModifiedOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture UnifiedResilienceItemRegionalResiliencyPosture(long? enabledResourceCount = default(long?), long? notEnabledResourceCount = default(long?), long? notEvaluatedResourceCount = default(long?), long? userConfirmationNeededCount = default(long?), System.DateTimeOffset? evaluationOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.IsoDuration? estimatedRecoveryPointObjective = default(Azure.ResourceManager.ResilienceManagement.Models.IsoDuration?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture UnifiedResilienceItemResiliencyPosture(Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture zonalResiliency = null, Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture regionalResiliency = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture UnifiedResilienceItemZonalResiliencyPosture(long? enabledResourceCount = default(long?), long? notEnabledResourceCount = default(long?), long? notEvaluatedResourceCount = default(long?), long? userConfirmationNeededCount = default(long?), System.DateTimeOffset? evaluationOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent UpdateGoalResourceContent(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.GoalMembersData> resources = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent UpdateRecoveryResourcesContent(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData> resourcesToUpdate = null, System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> resourcesToRemove = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult UpdateRecoveryResourcesResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData> failedResources = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.UsagePlanData UsagePlanData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, string> tags = null, Azure.Core.AzureLocation location = default(Azure.Core.AzureLocation), Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.UsagePlanEnrollmentData UsagePlanEnrollmentData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties properties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties UsagePlanEnrollmentProperties(Azure.Core.ResourceIdentifier serviceGroupId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch UsagePlanPatch(System.Collections.Generic.IDictionary<string, string> tags = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties UsagePlanProperties(Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType? planType = default(Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResponseError errorDetails = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent ValidateForExecutionContent(Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties validateForExecutionProperties = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties ValidateForExecutionProperties(Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask? operationName = default(Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask?), System.Collections.Generic.IEnumerable<string> sourceLocations = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent ValidateForOperationContent(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName operationName = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult ValidateForRecoveryOperationBaseResult(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification> recoveryResourceQualifications = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration VmRecoveryConfiguration(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType? recoveryType = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType?), string targetNamePrefix = null, Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification resourceGroup = null, Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification virtualNetwork = null, Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification subnet = null, Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification storageAccount = null, Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification diskEncryptionSet = null, Azure.ResourceManager.Models.ManagedServiceIdentity identity = null, System.Collections.Generic.IEnumerable<string> zones = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration WorkloadConfiguration(string workloadType = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties ZonalDrillProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.Core.ResourceIdentifier serviceGroupId = null, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill recoveryPlanProperties = null, Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill goalAssignmentProperties = null, Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill drillAssetProperties = null, Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill chaosResourceProperties = null, Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState? executionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState? executionReadinessState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState?), Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode? rbacSetupMode = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode?), Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason attentionReason = null, Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata systemMetadata = null, Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties lastRunProperties = null, System.DateTimeOffset? lastSyncOn = default(System.DateTimeOffset?), System.DateTimeOffset? lastResyncReadinessCheckOn = default(System.DateTimeOffset?), Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill monitoringProperties = null, Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties healthModelMonitoringProperties = null, Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties sliMonitoringProperties = null, Azure.ResponseError errorDetails = null, Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence? vmsPresent = default(Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence?)) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties ZonalDrillResourceProperties(Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), System.Collections.Generic.IEnumerable<string> activeLocations = null, System.Collections.Generic.IEnumerable<string> recoveryLocations = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState? inclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? recoveryPlanInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? resourceProtectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState? readinessState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState? faultState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState?), Azure.ResourceManager.ResilienceManagement.Models.FaultProperties faultProperties = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? forceInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason attentionReason = null, string advisorRecommendationTypeId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail rbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail monitoringRbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), System.Collections.Generic.IEnumerable<string> activePhysicalZones = null, System.Collections.Generic.IEnumerable<string> recoveryPhysicalZones = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus? haStatus = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus?), Azure.Core.ResourceIdentifier advisorHaRecommendationId = null) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties ZonalDrillResourcePropertiesWithFaultEligibility(Azure.Core.ResourceIdentifier resourceId = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), System.Collections.Generic.IEnumerable<string> activeLocations = null, System.Collections.Generic.IEnumerable<string> recoveryLocations = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState? inclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? recoveryPlanInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason?), Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? resourceProtectionSolutionType = default(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState? readinessState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState? faultState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState?), Azure.ResourceManager.ResilienceManagement.Models.FaultProperties faultProperties = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? forceInclusionState = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState?), Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason attentionReason = null, string advisorRecommendationTypeId = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail rbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail monitoringRbacAssignmentError = null, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? provisioningState = default(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState?), Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility? faultEligibility = default(Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility?), Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason? faultIneligibleReason = default(Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason?), System.Collections.Generic.IEnumerable<string> activePhysicalZones = null, System.Collections.Generic.IEnumerable<string> recoveryPhysicalZones = null, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus? haStatus = default(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus?), Azure.Core.ResourceIdentifier advisorHaRecommendationId = null) { throw null; }
    }
    public partial class ArmResponseErrorResponseResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>
    {
        internal ArmResponseErrorResponseResult() { }
        public Azure.ResponseError BodyError { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ArmResponseErrorResponseResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssetPropertiesOfDrill : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill>
    {
        public AssetPropertiesOfDrill(string subscription, string region) { }
        public string Region { get { throw null; } set { } }
        public string ResourceGroup { get { throw null; } set { } }
        public string Subscription { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ChaosResourcePropertiesOfDrill : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill>
    {
        public ChaosResourcePropertiesOfDrill(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity chaosResourceIdentityForFaults) { }
        public Azure.Core.ResourceIdentifier ChaosResourceId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity ChaosResourceIdentityForFaults { get { throw null; } set { } }
        public int? FaultDurationInMin { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity Identity { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CustomFaultDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails>
    {
        public CustomFaultDetails(string faultName, Azure.Core.ResourceIdentifier scriptResourceId) { }
        public string FaultName { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ScriptResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CyberRecoveryRestoreReadinessStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus>
    {
        internal CyberRecoveryRestoreReadinessStatus() { }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public Azure.Core.ResourceIdentifier JobId { get { throw null; } }
        public System.DateTimeOffset? LastExecutedOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus? OperationStatus { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy? TriggeredBy { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CyberResiliencyGroupProperties : Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties>
    {
        public CyberResiliencyGroupProperties() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation> RecoveryConfigurationProfileAssociations { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyGroupProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CyberResiliencyPlanProperties : Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties>
    {
        public CyberResiliencyPlanProperties(Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment targetEnvironment) { }
        public Azure.ResourceManager.ResilienceManagement.Models.CyberRecoveryRestoreReadinessStatus LatestRestoreReadinessStatus { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment TargetEnvironment { get { throw null; } set { } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyPlanProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class CyberResiliencyResourceProperties : Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties>
    {
        public CyberResiliencyResourceProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility? InclusionEligibility { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Core.ResourceIdentifier> MembershipThroughServiceGroupMembers { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails> ProtectedItemDetails { get { throw null; } }
        public Azure.Core.ResourceIdentifier RecoveryConfigurationProfileId { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.WorkloadType? WorkloadType { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.CyberResiliencyResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DatabaseOverwriteOption : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption>
    {
        private readonly int _dummyPrimitive;
        public DatabaseOverwriteOption(int value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption FailOnConflict { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption Invalid { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption Overwrite { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption left, Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption (int value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption left, Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    public abstract partial class DatabaseRecoveryConfiguration : Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration>
    {
        internal DatabaseRecoveryConfiguration() { }
        public string InstanceName { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.DatabaseOverwriteOption? OverwriteOption { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryType? RecoveryType { get { throw null; } set { } }
        public string TargetDirectoryForFileRestore { get { throw null; } set { } }
        public string TargetNamePrefix { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier TargetVaultId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier TargetVirtualMachineId { get { throw null; } set { } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DiskReprotectInputDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails>
    {
        public DiskReprotectInputDetails() { }
        public Azure.Core.ResourceIdentifier DiskResourceId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier StagingStorageAccountResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillAttentionReason : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason>
    {
        internal DrillAttentionReason() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? ChaosResource { get { throw null; } }
        public System.Collections.Generic.IList<string> ChaosResourceCreationFailureReasons { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? ChaosResourceUserMsi { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? DiscoveryRuleExists { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail> DrillMonitoringErrors { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? DrillMonitoringResources { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? DrillRbacOnChaosResource { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? DrillRbacOnGoalAssignment { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? DrillRbacOnHealthModel { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? DrillRbacOnMonitoringResources { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? DrillRbacOnRecoveryPlan { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? DrillRbacOnSli { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? DrillUserMsi { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? GoalAssignment { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? HealthModelAssociatedWithServiceGroup { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? HealthModelExists { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? IncludedResourceInDrill { get { throw null; } }
        public bool? IsMonitoringSourceNotConfigured { get { throw null; } }
        public System.Collections.Generic.IList<string> MissingRequiredResourceProviders { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? MonitoringRbacOnDrillResources { get { throw null; } }
        public System.Collections.Generic.IList<string> RbacNeededForDrillOnChaosResource { get { throw null; } }
        public System.Collections.Generic.IList<string> RbacNeededForDrillOnDrillMonitoringResources { get { throw null; } }
        public System.Collections.Generic.IList<string> RbacNeededForDrillOnDrillResources { get { throw null; } }
        public System.Collections.Generic.IList<string> RbacNeededForDrillOnGoalAssignment { get { throw null; } }
        public System.Collections.Generic.IList<string> RbacNeededForDrillOnHealthModel { get { throw null; } }
        public System.Collections.Generic.IList<string> RbacNeededForDrillOnRecoveryPlan { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? RbacOnTargetResources { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? RecoveryPlan { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState? RecoveryPlanAndDrillResourcesState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState? RoReadiness { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? RunbookFaultRbacOnTargets { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState? ServiceGroupAndDrillResourcesState { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus> SliAttentionStatuses { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillAttestation : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillAttestation(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation AttestedFailed { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation AttestedSuccess { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation left, Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation left, Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DrillEndContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent>
    {
        public DrillEndContent(Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation attestation, string attestationNotes) { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation Attestation { get { throw null; } }
        public string AttestationNotes { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillEndContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillExecutionReadinessState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillExecutionReadinessState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState NeedsAttention { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState Ready { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState left, Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState left, Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillExecutionState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillExecutionState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState NotRunning { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState Paused { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState Running { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState left, Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState left, Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillExtensionObjectState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillExtensionObjectState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState Exists { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState NotExists { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState left, Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState left, Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillInitialConfig : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillInitialConfig(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig Complete { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig Pending { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig left, Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig left, Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DrillLastRunProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties>
    {
        internal DrillLastRunProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation? LastRunAttestation { get { throw null; } }
        public System.TimeSpan? LastRunDuration { get { throw null; } }
        public System.DateTimeOffset? LastRunOn { get { throw null; } }
        public System.TimeSpan? LastRunRecoveryTimeActual { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? LastRunState { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillMode : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillMode(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillMode Failover { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillMode left, Azure.ResourceManager.ResilienceManagement.Models.DrillMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillMode left, Azure.ResourceManager.ResilienceManagement.Models.DrillMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public abstract partial class DrillProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillProperties>
    {
        internal DrillProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillAttentionReason AttentionReason { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill ChaosResourceProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill DrillAssetProperties { get { throw null; } set { } }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionReadinessState? ExecutionReadinessState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExecutionState? ExecutionState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill GoalAssignmentProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties HealthModelMonitoringProperties { get { throw null; } set { } }
        public System.DateTimeOffset? LastResyncReadinessCheckOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillLastRunProperties LastRunProperties { get { throw null; } }
        public System.DateTimeOffset? LastSyncOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill MonitoringProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode? RbacSetupMode { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill RecoveryPlanProperties { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ServiceGroupId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties SliMonitoringProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata SystemMetadata { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillReportFinalizationState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillReportFinalizationState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState Finalized { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState NotFinalized { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState left, Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState left, Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillReportFormat : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillReportFormat(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat Html { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat left, Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat left, Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillReportGenerationStatus : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillReportGenerationStatus(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus InProgress { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus NotStarted { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus Succeeded { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus left, Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus left, Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DrillReportStageStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus>
    {
        internal DrillReportStageStatus() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage DrillRunStage { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus? GenerationStatus { get { throw null; } }
        public System.DateTimeOffset? LastAttemptOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail LastError { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillReportSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary>
    {
        internal DrillReportSummary() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat> AvailableFormats { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillReportFinalizationState? FinalizationState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillReportGenerationStatus? GenerationStatus { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail LastError { get { throw null; } }
        public System.DateTimeOffset? LastGeneratedOn { get { throw null; } }
        public string SchemaVersion { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.DrillReportStageStatus> StageStatuses { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillResourceAttentionReason : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason>
    {
        internal DrillResourceAttentionReason() { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? FaultRbacOnTargetResource { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? MonitoringRbacOnTargets { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState> ResourceState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? RunbookFaultRbacOnTargets { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillResourceFaultState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillResourceFaultState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState CustomScript { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState NotDefined { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState SystemNative { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillResourceForceInclusionState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillResourceForceInclusionState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState Disable { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState Enable { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillResourceHighAvailabilityStatus : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillResourceHighAvailabilityStatus(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus Enabled { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus NotEnabled { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillResourceInclusionState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillResourceInclusionState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState Excluded { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState Included { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public abstract partial class DrillResourceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties>
    {
        internal DrillResourceProperties() { }
        public System.Collections.Generic.IReadOnlyList<string> ActiveLocations { get { throw null; } }
        public string AdvisorRecommendationTypeId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillResourceAttentionReason AttentionReason { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility? FaultEligibility { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason? FaultIneligibleReason { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.FaultProperties FaultProperties { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillResourceFaultState? FaultState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillResourceForceInclusionState? ForceInclusionState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillResourceInclusionState? InclusionState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail MonitoringRbacAssignmentError { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail RbacAssignmentError { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState? ReadinessState { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RecoveryLocations { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason? RecoveryPlanExclusionReason { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? RecoveryPlanInclusionState { get { throw null; } }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? ResourceProtectionSolutionType { get { throw null; } }
        public Azure.Core.ResourceType ResourceType { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillResourceReadinessState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillResourceReadinessState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState NeedsAttention { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState Ready { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceReadinessState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DrillResourcesList : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList>
    {
        public DrillResourcesList() { }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> ExcludeResources { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent> IncludeResources { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent> UpdateResources { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillResourcesList>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillResourceState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillResourceState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState InDrillNotInRecoveryPlan { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState InDrillNotInServiceGroup { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState InRecoveryPlanNotInDrill { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState InServiceGroupNotInDrill { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState ResourceStateIncompatibleWithFault { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillResourceTypeCategory : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillResourceTypeCategory(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory AzureSiteRecoveryVmsPresent { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory left, Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DrillRunAddNotesContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent>
    {
        public DrillRunAddNotesContent() { }
        public string Author { get { throw null; } }
        public string Notes { get { throw null; } set { } }
        public System.DateTimeOffset? RecordedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunAddNotesContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillRunAutoFailover : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillRunAutoFailover(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover Disable { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover Enable { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover left, Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover left, Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DrillRunFailoverContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent>
    {
        public DrillRunFailoverContent(Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover autoFailover, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent failoverProperties) { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillRunAutoFailover AutoFailover { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent FailoverProperties { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunFailoverContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillRunOperationVerb : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillRunOperationVerb(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb Cancel { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb MarkAsComplete { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb Retry { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb Start { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb left, Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb left, Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DrillRunProperties : Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties>
    {
        internal DrillRunProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillAttestation? Attestation { get { throw null; } }
        public string CurrentActiveOperationId { get { throw null; } }
        public Azure.Core.ResourceIdentifier DrillId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillMode? DrillMode { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> Notes { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.IsoDuration? RecoveryTimeObjective { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillReportSummary Report { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs> SupportedVerbsForStage { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillRunReprotectContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent>
    {
        public DrillRunReprotectContent() { }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> ReprotectRequestSelectedResourceIds { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunReprotectContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillRunResourceProperties : Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties>
    {
        internal DrillRunResourceProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillRunStage : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillRunStage(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage Failover { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage FailoverReverse { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage FaultInjection { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage Reprotect { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage ReprotectReverse { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage left, Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage left, Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DrillRunStageSupportedVerbs : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs>
    {
        internal DrillRunStageSupportedVerbs() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage DrillRunStage { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.DrillRunOperationVerb> SupportedVerbs { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillRunStageSupportedVerbs>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct DrillRunTask : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public DrillRunTask(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask Failover { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask FailoverReverse { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask Reprotect { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask ReprotectReverse { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask left, Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask left, Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DrillStartContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent>
    {
        public DrillStartContent(Azure.ResourceManager.ResilienceManagement.Models.DrillMode mode) { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillMode Mode { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillStartContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillSystemMetadata : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata>
    {
        internal DrillSystemMetadata() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillInitialConfig InitialConfig { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.DrillResourceTypeCategory> ResourceTypeCategories { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillSystemMetadata>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DrillUpdateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties>
    {
        public DrillUpdateProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.ChaosResourcePropertiesOfDrill ChaosResourceProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.AssetPropertiesOfDrill DrillAssetProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill GoalAssignmentProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties HealthModelMonitoringProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill MonitoringProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode? RbacSetupMode { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill RecoveryPlanProperties { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties SliMonitoringProperties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FaultDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FaultDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FaultDetails>
    {
        public FaultDetails(string faultUrn, string faultName, Azure.Core.ResourceIdentifier targetResourceId) { }
        public string FaultName { get { throw null; } set { } }
        public string FaultUrn { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier TargetResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.FaultDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.FaultDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.FaultDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FaultDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FaultDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.FaultDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FaultDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FaultDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FaultDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct FaultEligibility : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public FaultEligibility(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility Eligible { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility Ineligible { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility left, Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility left, Azure.ResourceManager.ResilienceManagement.Models.FaultEligibility right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct FaultIneligibleReason : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public FaultIneligibleReason(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason RecoveryPlanNotConfigured { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason ResourceNotIncludedInRecoveryPlan { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason left, Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason left, Azure.ResourceManager.ResilienceManagement.Models.FaultIneligibleReason right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class FaultProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FaultProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FaultProperties>
    {
        public FaultProperties() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.FaultDetails> AvailableFaults { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.CustomFaultDetails CustomFault { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.FaultDetails DefaultFault { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.FaultDetails OverriddenDefaultFault { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.FaultProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.FaultProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.FaultProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FaultProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FaultProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.FaultProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FaultProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FaultProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FaultProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FetchRecoveryPointsContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent>
    {
        public FetchRecoveryPointsContent() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection> RecoveryGroups { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy RecoveryPointPolicy { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet> RecoveryResources { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FetchRecoveryPointsResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult>
    {
        internal FetchRecoveryPointsResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails> RecoveryPoints { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FetchRecoveryPointsResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class FileShareRecoveryConfiguration : Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration>
    {
        public FileShareRecoveryConfiguration(Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification storageAccount) { }
        public Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption? CopyOption { get { throw null; } set { } }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification StorageAccount { get { throw null; } set { } }
        public string TargetFolderPath { get { throw null; } set { } }
        public string TargetNamePrefix { get { throw null; } set { } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct FileShareRecoveryCopyOption : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public FileShareRecoveryCopyOption(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption Overwrite { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption Skip { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption left, Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption left, Azure.ResourceManager.ResilienceManagement.Models.FileShareRecoveryCopyOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class GoalAssignmentProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties>
    {
        public GoalAssignmentProperties(bool isZonalResiliencyRequired) { }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public bool? IsRegionalResiliencyRequired { get { throw null; } set { } }
        public bool IsZonalResiliencyRequired { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives RegionalObjectives { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget> ServiceLevelResources { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GoalAssignmentPropertiesOfDrill : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill>
    {
        public GoalAssignmentPropertiesOfDrill(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity) { }
        public Azure.Core.ResourceIdentifier GoalAssignmentId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity Identity { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalAssignmentPropertiesOfDrill>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct GoalResourceAttestationState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public GoalResourceAttestationState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState ManuallyAttested { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState NotAttested { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct GoalResourceConfirmationReason : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public GoalResourceConfirmationReason(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason VmInMultiZoneScaleSetStatelessOnly { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason ZonePinnedZrsDataDisksConditional { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct GoalResourceConfirmationStatus : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public GoalResourceConfirmationStatus(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus ApprovalNotNeeded { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus ApprovalPending { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus ApprovedByUser { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus RejectedByUser { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct GoalResourceExclusionReason : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public GoalResourceExclusionReason(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason FailedOverResource { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason UnsupportedResource { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason UserSelectedExclusion { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct GoalResourceExclusionState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public GoalResourceExclusionState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState Excluded { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState Included { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState left, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class GoalResourceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties>
    {
        public GoalResourceProperties(Azure.Core.ResourceIdentifier resourceArmId) { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties RegionalResiliency { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ResourceArmId { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties ZonalResiliency { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GoalResourceResiliencyProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties>
    {
        public GoalResourceResiliencyProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalResourceAttestationState? AttestationStatus { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionReason? ExclusionReason { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalResourceExclusionState? GoalParticipation { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation> UserConfirmation { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceResiliencyProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class GoalResourceUserConfirmation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation>
    {
        public GoalResourceUserConfirmation(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName solutionDisplayName, Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus confirmationStatus) { }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationStatus ConfirmationStatus { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.GoalResourceConfirmationReason? ReasonForRequestingConfirmation { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName SolutionDisplayName { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.GoalResourceUserConfirmation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class HealthModelMonitoringProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties>
    {
        public HealthModelMonitoringProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity, Azure.Core.ResourceIdentifier healthModelId) { }
        public Azure.Core.ResourceIdentifier HealthModelId { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity Identity { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.HealthModelMonitoringProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class IncludeOrUpdateContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent>
    {
        public IncludeOrUpdateContent(Azure.Core.ResourceIdentifier id) { }
        public Azure.ResourceManager.ResilienceManagement.Models.FaultProperties FaultProperties { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier Id { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.IncludeOrUpdateContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class InfrastructureResiliencyGroupProperties : Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties>
    {
        public InfrastructureResiliencyGroupProperties() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyGroupProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class InfrastructureResiliencyPlanProperties : Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties>
    {
        public InfrastructureResiliencyPlanProperties() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyPlanProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class InfrastructureResiliencyResourceProperties : Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties>
    {
        public InfrastructureResiliencyResourceProperties() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.InfrastructureResiliencyResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct IsoDuration : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.IsoDuration>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public IsoDuration(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.IsoDuration PT15M { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.IsoDuration PT1H { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.IsoDuration PT24H { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.IsoDuration PT4H { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.IsoDuration other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.IsoDuration left, Azure.ResourceManager.ResilienceManagement.Models.IsoDuration right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.IsoDuration (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.IsoDuration? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.IsoDuration left, Azure.ResourceManager.ResilienceManagement.Models.IsoDuration right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ListReportDownloadUrlContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent>
    {
        public ListReportDownloadUrlContent() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat? Format { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ListReportDownloadUrlResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult>
    {
        internal ListReportDownloadUrlResult() { }
        public System.Uri DownloadUri { get { throw null; } }
        public System.DateTimeOffset? ExpiryOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillReportFormat? Format { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ListReportDownloadUrlResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MarkAsCompleteContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent>
    {
        public MarkAsCompleteContent(Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage drillRunStage) { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillRunStage DrillRunStage { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.MarkAsCompleteContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MonitoringPropertiesOfDrill : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill>
    {
        public MonitoringPropertiesOfDrill() { }
        public Azure.Core.ResourceIdentifier DataCollectionEndpointId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity Identity { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier LogAnalyticsWorkspaceId { get { throw null; } }
        public Azure.Core.ResourceIdentifier RawMetricsDataCollectionRuleId { get { throw null; } }
        public Azure.Core.ResourceIdentifier ServiceGroupMetricsDataCollectionRuleId { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.MonitoringPropertiesOfDrill>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class OracleInAzureVmRecoveryConfiguration : Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration>
    {
        public OracleInAzureVmRecoveryConfiguration() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.OracleInAzureVmRecoveryConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ProtectedItemDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails>
    {
        internal ProtectedItemDetails() { }
        public Azure.Core.ResourceIdentifier ContainerResourceId { get { throw null; } }
        public Azure.Core.AzureLocation? Location { get { throw null; } }
        public Azure.Core.ResourceIdentifier ProtectedItemId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState? ProtectionState { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Core.AzureLocation> RecoveryLocations { get { throw null; } }
        public Azure.Core.ResourceIdentifier VaultResourceId { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ProtectedItemDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecommendCapacityContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent>
    {
        public RecommendCapacityContent(System.Collections.Generic.IEnumerable<Azure.Core.ResourceIdentifier> resourceIds) { }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> ResourceIds { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecommendCapacityContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryActionContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent>
    {
        public RecoveryActionContent() { }
        public string Description { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryActionUserConsent : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryActionUserConsent(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent Allowed { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent Unspecified { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RecoveryConfigurationProfileAssociation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation>
    {
        public RecoveryConfigurationProfileAssociation(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType workloadType, Azure.Core.ResourceIdentifier recoveryConfigurationProfileId) { }
        public Azure.Core.ResourceIdentifier RecoveryConfigurationProfileId { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.WorkloadType WorkloadType { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileAssociation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryConfigurationProfilePatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch>
    {
        public RecoveryConfigurationProfilePatch() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfilePatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryConfigurationProfileProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties>
    {
        public RecoveryConfigurationProfileProperties(Azure.ResourceManager.ResilienceManagement.Models.TargetScope targetScope, Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration workloadConfiguration) { }
        public System.Collections.Generic.IReadOnlyList<string> AttentionReasons { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration EffectiveWorkloadConfiguration { get { throw null; } }
        public bool? IsAttentionRequired { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy RecoveryPointPolicy { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetScope TargetScope { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration WorkloadConfiguration { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.WorkloadType? WorkloadType { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryConfigurationProfileUpdateProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties>
    {
        public RecoveryConfigurationProfileUpdateProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy RecoveryPointPolicy { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetScope TargetScope { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration WorkloadConfiguration { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryConfigurationProfileUpdateProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryGroup : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup>
    {
        public RecoveryGroup() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryGroupActionSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings>
    {
        internal RecoveryGroupActionSettings() { }
        public string ActionDescription { get { throw null; } }
        public string ActionName { get { throw null; } }
        public int? ActionSequence { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask? ActionTask { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType? RecoveryGroupActionType { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryGroupActionType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryGroupActionType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType CustomRunbook { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType ManualAction { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public abstract partial class RecoveryGroupBaseAction : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction>
    {
        internal RecoveryGroupBaseAction() { }
        public string Description { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public int TimeoutInMinutes { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryGroupCustomRunbookAction : Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction>
    {
        public RecoveryGroupCustomRunbookAction(string name, int timeoutInMinutes) { }
        public Azure.Core.ResourceIdentifier ActionResourceId { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity AssociatedIdentity { get { throw null; } set { } }
        public System.Collections.Generic.IDictionary<string, string> Parameters { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupCustomRunbookAction>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryGroupManualAction : Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction>
    {
        public RecoveryGroupManualAction(string name, int timeoutInMinutes) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupManualAction>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryGroupProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties>
    {
        public RecoveryGroupProperties(string groupUniqueId, int orderId, string description) { }
        public string Description { get { throw null; } set { } }
        public string GroupUniqueId { get { throw null; } set { } }
        public int OrderId { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction> PostActions { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupBaseAction> PreActions { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties ResiliencyGroupProperties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class RecoveryGroupResiliencyProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties>
    {
        internal RecoveryGroupResiliencyProperties() { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupResiliencyProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryGroupSelection : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection>
    {
        public RecoveryGroupSelection(System.Guid recoveryGroupId) { }
        public System.Guid RecoveryGroupId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy RecoveryPointPolicy { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryGroupsSetting : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting>
    {
        public RecoveryGroupsSetting(Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup defaultGroup) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup> AdditionalGroups { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroup DefaultGroup { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryJobProperties : Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties>
    {
        internal RecoveryJobProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryJobResourceProperties : Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties>
    {
        internal RecoveryJobResourceProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? ProtectionSolutionType { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupActionSettings RecoveryGroupActionSettings { get { throw null; } }
        public string RecoveryGroupId { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryJobResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryOperationName : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryOperationName(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName Failover { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName FailoverCommit { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName Reprotect { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName TestFailover { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName TestFailoverCleanup { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RecoveryOperationQualificationDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails>
    {
        internal RecoveryOperationQualificationDetails() { }
        public System.Collections.Generic.IList<string> NotQualifiedReasons { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState QualificationState { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview> ResourceFeasibilityReviews { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryOperationStatus : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryOperationStatus(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus Canceled { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus CompletedWithWarning { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus InProgress { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus NotStarted { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus Succeeded { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus ValidationFailed { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus ValidationInProgress { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RecoveryPlanActionBaseResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>
    {
        internal RecoveryPlanActionBaseResult() { }
        public string JobId { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanActionBaseResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryPlanExclusionReason : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryPlanExclusionReason(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason ExcludedFromRecoveryPlan { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason ProtectionStatus { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanExclusionReason right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RecoveryPlanFailoverOperationStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus>
    {
        internal RecoveryPlanFailoverOperationStatus() { }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public System.DateTimeOffset? LastExecutedOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus? OperationStatus { get { throw null; } }
        public System.TimeSpan? RecoveryTimeActual { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryPlanOperationStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus>
    {
        internal RecoveryPlanOperationStatus() { }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public System.DateTimeOffset? LastExecutedOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationStatus? OperationStatus { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryPlanProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties>
    {
        public RecoveryPlanProperties(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType planType, string planDescription, Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting recoveryGroupsSetting) { }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanFailoverOperationStatus LatestFailoverStatus { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanOperationStatus LatestValidationStatus { get { throw null; } }
        public string PlanDescription { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState? PlanState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType PlanType { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupsSetting RecoveryGroupsSetting { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties ResiliencyPlanProperties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryPlanPropertiesOfDrill : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill>
    {
        public RecoveryPlanPropertiesOfDrill(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity) { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity Identity { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier RecoveryPlanId { get { throw null; } }
        public int? RecoveryPlanResourceExcludedCount { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanPropertiesOfDrill>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class RecoveryPlanResiliencyProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties>
    {
        internal RecoveryPlanResiliencyProperties() { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanResiliencyProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryPlanRestoreContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent>
    {
        public RecoveryPlanRestoreContent() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy RecoveryPointPolicy { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter ResourceFilter { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanRestoreContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryPlanState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryPlanState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState Ready { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState UnderEdit { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState Warning { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryPlanType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryPlanType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType CyberRecovery { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType Regional { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType Zonal { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPlanType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryPointBackupType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryPointBackupType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType FullDifferential { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType FullDifferentialAndLog { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType Snapshot { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType SnapshotAndLog { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RecoveryPointDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails>
    {
        internal RecoveryPointDetails() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType? BackupType { get { throw null; } }
        public System.Guid? RecoveryGroupId { get { throw null; } }
        public string RecoveryPointId { get { throw null; } }
        public System.DateTimeOffset? RecoveryPointOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType? RecoveryPointType { get { throw null; } }
        public System.Guid? RecoveryResourceId { get { throw null; } }
        public string ThreatStatus { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryPointHealthStatus : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryPointHealthStatus(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus All { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus HealthyAndUnknown { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus HealthyOnly { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RecoveryPointPolicy : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy>
    {
        public RecoveryPointPolicy(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType type, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType> backupTypes) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointBackupType> BackupTypes { get { throw null; } }
        public System.DateTimeOffset? EndsOn { get { throw null; } set { } }
        public System.TimeSpan? LookbackDuration { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointHealthStatus? RecoveryPointHealthStatus { get { throw null; } set { } }
        public System.DateTimeOffset? StartsOn { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType Type { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryPointPolicyType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryPointPolicyType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType Latest { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType Random { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicyType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryPointType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryPointType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType AppConsistent { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType CrashConsistent { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType FileSystemConsistent { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryResourceFailoverState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryResourceFailoverState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState FailedOver { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState FailedOverCommitPending { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState FailedOverReprotectPending { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState None { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryResourceInclusionEligibility : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryResourceInclusionEligibility(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility CanBeIncluded { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility CannotBeIncluded { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility Unsupported { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceInclusionEligibility right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RecoveryResourcePolicySet : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet>
    {
        public RecoveryResourcePolicySet(System.Collections.Generic.IEnumerable<System.Guid> recoveryResourceIds) { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryPointPolicy RecoveryPointPolicy { get { throw null; } set { } }
        public System.Collections.Generic.IList<System.Guid> RecoveryResourceIds { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourcePolicySet>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryResourceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties>
    {
        public RecoveryResourceProperties(string recoveryResourceUniqueId) { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity AssociatedIdentity { get { throw null; } set { } }
        public System.Collections.Generic.IReadOnlyList<string> AttentionReasons { get { throw null; } }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason> InclusionDisabledReasons { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? InclusionState { get { throw null; } set { } }
        public bool? IsAttentionRequired { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus? ProtectionStatus { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public string RecoveryGroupId { get { throw null; } set { } }
        public string RecoveryResourceUniqueId { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties ResiliencyResourceProperties { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } }
        public Azure.Core.AzureLocation? ResourceLocation { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> ResourcePhysicalZones { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings> ResourceProtectionSolutions { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting SelectedProtectionSolutionSetting { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? SelectedProtectionSolutionType { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryResourceQualification : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification>
    {
        internal RecoveryResourceQualification() { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationQualificationDetails OperationQualificationDetails { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.RecoveryMembersData RecoveryResource { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryResourceQualificationState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryResourceQualificationState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState Excluded { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState NotQualified { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState Qualified { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualificationState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public abstract partial class RecoveryResourceResiliencyProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties>
    {
        internal RecoveryResourceResiliencyProperties() { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceResiliencyProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RecoveryResourceSelection : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection>
    {
        public RecoveryResourceSelection(System.Guid recoveryResourceId) { }
        public string RecoveryPointId { get { throw null; } set { } }
        public System.DateTimeOffset? RecoveryPointOn { get { throw null; } set { } }
        public System.Guid RecoveryResourceId { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RecoveryType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RecoveryType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RecoveryType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryType AlternateLocation { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryType CreateNewVm { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryType RestoreAsDisks { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RecoveryType RestoreAsFiles { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RecoveryType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RecoveryType left, Azure.ResourceManager.ResilienceManagement.Models.RecoveryType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RegionalDrillProperties : Azure.ResourceManager.ResilienceManagement.Models.DrillProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties>
    {
        public RegionalDrillProperties() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.DrillProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.DrillProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RegionalDrillResourceProperties : Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties>
    {
        internal RegionalDrillResourceProperties() { }
        public Azure.Core.ResourceIdentifier AdvisorRegionalRecommendationId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus? RegionalResiliencyStatus { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode? ReplicationMode { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalDrillResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class RegionalObjectives : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives>
    {
        public RegionalObjectives(Azure.ResourceManager.ResilienceManagement.Models.IsoDuration targetRecoveryPointObjective, Azure.ResourceManager.ResilienceManagement.Models.IsoDuration targetRecoveryTimeObjective) { }
        public Azure.ResourceManager.ResilienceManagement.Models.IsoDuration TargetRecoveryPointObjective { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.IsoDuration TargetRecoveryTimeObjective { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RegionalObjectives>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RegionalResiliencyStatus : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RegionalResiliencyStatus(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus NotResilient { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus Resilient { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus left, Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus left, Azure.ResourceManager.ResilienceManagement.Models.RegionalResiliencyStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RelativeResourceCompositionState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RelativeResourceCompositionState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState InSync { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState OutOfSync { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState left, Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState left, Azure.ResourceManager.ResilienceManagement.Models.RelativeResourceCompositionState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ReplicationMode : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ReplicationMode(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode ActiveActive { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode ActivePassive { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode None { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode left, Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode left, Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ReprotectContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent>
    {
        public ReprotectContent() { }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> ReprotectRequestSelectedResourceIds { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ReprotectContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResilienceManagementActionTask : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResilienceManagementActionTask(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask None { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask PostActionTask { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask PreActionTask { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementActionTask right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResilienceManagementAssociatedIdentity : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity>
    {
        public ResilienceManagementAssociatedIdentity(Azure.ResourceManager.Models.ManagedServiceIdentityType type) { }
        public Azure.ResourceManager.Models.ManagedServiceIdentityType Type { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier UserAssignedIdentity { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResilienceManagementDrillPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch>
    {
        public ResilienceManagementDrillPatch() { }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillUpdateProperties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementDrillPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResilienceManagementErrorDetail : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail>
    {
        internal ResilienceManagementErrorDetail() { }
        public string Code { get { throw null; } }
        public string Message { get { throw null; } }
        public System.Collections.Generic.IList<string> Recommendations { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementErrorDetail>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResilienceManagementFailoverContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent>
    {
        public ResilienceManagementFailoverContent(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection failoverDirection) { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection FailoverDirection { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties FailoverRequestProperties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResilienceManagementFailoverDirection : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResilienceManagementFailoverDirection(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection FromSpecificLocations { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverDirection right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResilienceManagementFailoverProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties>
    {
        public ResilienceManagementFailoverProperties(System.Collections.Generic.IEnumerable<string> sourceLocations) { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent? ExecutionConfigurationsUserConsent { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> SelectedResourceIds { get { throw null; } }
        public System.Collections.Generic.IList<string> SourceLocations { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementFailoverProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResilienceManagementGoalsInfo : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo>
    {
        internal ResilienceManagementGoalsInfo() { }
        public Azure.Core.ResourceIdentifier AssignmentId { get { throw null; } }
        public bool? IsZonalResiliencyRequired { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement RegionalResiliency { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement ZonalResiliency { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResilienceManagementJobAdditionalDetail : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail>
    {
        internal ResilienceManagementJobAdditionalDetail() { }
        public string Name { get { throw null; } }
        public string Value { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResilienceManagementJobCommentType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResilienceManagementJobCommentType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType Description { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType ResumeReason { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResilienceManagementJobErrorInfo : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo>
    {
        internal ResilienceManagementJobErrorInfo() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo> AdditionalErrorDetails { get { throw null; } }
        public string ErrorCode { get { throw null; } }
        public string ErrorMessage { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> Recommendations { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResilienceManagementJobExtendedInfo : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo>
    {
        internal ResilienceManagementJobExtendedInfo() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobAdditionalDetail> AdditionalDetails { get { throw null; } }
        public string DynamicErrorMessage { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail> TasksList { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class ResilienceManagementJobProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties>
    {
        internal ResilienceManagementJobProperties() { }
        public System.TimeSpan? Duration { get { throw null; } }
        public System.DateTimeOffset? EndsOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo ErrorDetails { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryActionUserConsent? ExecutionConfigurationsUserConsent { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo JobExtendedInfo { get { throw null; } }
        public string Operation { get { throw null; } }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> RetryDetails { get { throw null; } }
        public System.DateTimeOffset? StartsOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? Status { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy? TriggeredBy { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> UserComments { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class ResilienceManagementJobResourceProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties>
    {
        internal ResilienceManagementJobResourceProperties() { }
        public System.TimeSpan? Duration { get { throw null; } }
        public System.DateTimeOffset? EndsOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo ErrorDetails { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobExtendedInfo JobExtendedInfo { get { throw null; } }
        public string JobId { get { throw null; } }
        public string Operation { get { throw null; } }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> RetryDetails { get { throw null; } }
        public System.DateTimeOffset? StartsOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? Status { get { throw null; } }
        public string TaskId { get { throw null; } }
        public string TaskName { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> UserComments { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResilienceManagementJobRetryDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails>
    {
        internal ResilienceManagementJobRetryDetails() { }
        public System.TimeSpan? Duration { get { throw null; } }
        public System.DateTimeOffset? EndsOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo ErrorDetails { get { throw null; } }
        public int RetryAttempt { get { throw null; } }
        public System.DateTimeOffset? StartsOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? Status { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> UserComments { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResilienceManagementJobStatus : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResilienceManagementJobStatus(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus Cancelled { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus Cancelling { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus Completed { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus CompletedWithWarnings { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus InProgress { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus NotApplicable { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus NotStarted { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus Paused { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus Pending { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus Skipped { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResilienceManagementJobTaskDetail : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail>
    {
        internal ResilienceManagementJobTaskDetail() { }
        public System.TimeSpan? Duration { get { throw null; } }
        public System.DateTimeOffset? EndsOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobErrorInfo ErrorDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Core.ResourceIdentifier> LinkedJobIds { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobRetryDetails> RetryDetails { get { throw null; } }
        public System.DateTimeOffset? StartsOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobStatus? Status { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail> SubTasksList { get { throw null; } }
        public string TaskId { get { throw null; } }
        public string TaskName { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment> UserComments { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTaskDetail>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResilienceManagementJobTriggeredBy : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResilienceManagementJobTriggeredBy(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy System { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy User { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobTriggeredBy right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResilienceManagementJobUserComment : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment>
    {
        internal ResilienceManagementJobUserComment() { }
        public System.DateTimeOffset? CommentOn { get { throw null; } }
        public string Comments { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobCommentType? CommentType { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementJobUserComment>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResilienceManagementProvisioningState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResilienceManagementProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState NeedsAttention { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResilienceManagementRbacSetupMode : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResilienceManagementRbacSetupMode(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode AutomatedBuiltinRoles { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode AutomatedCustomRole { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode Manual { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacSetupMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResilienceManagementRbacState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResilienceManagementRbacState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState NotSet { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState Set { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResilienceManagementSolutionDisplayName : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResilienceManagementSolutionDisplayName(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName VmInMultiZoneVmss { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName ZonePinnedVmWithZrsDisk { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName left, Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementSolutionDisplayName right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResourceAzureTemplateProtectionSetting : Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting>
    {
        public ResourceAzureTemplateProtectionSetting(Azure.Core.ResourceIdentifier templateSpecVersionId, Azure.Core.ResourceIdentifier deploymentScope) { }
        public Azure.Core.AzureLocation? DeploymentLocation { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier DeploymentScope { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier TemplateSpecVersionId { get { throw null; } set { } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceAzureTemplateProtectionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class ResourceBaseProtectionSolutionSetting : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting>
    {
        internal ResourceBaseProtectionSolutionSetting() { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResourceCosmosDBProtectionSetting : Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting>
    {
        public ResourceCosmosDBProtectionSetting() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCosmosDBProtectionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResourceCrossZoneVmRecoveryProtectionSetting : Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting>
    {
        public ResourceCrossZoneVmRecoveryProtectionSetting() { }
        public Azure.Core.ResourceIdentifier CapacityReservationGroupId { get { throw null; } set { } }
        public string TargetZone { get { throw null; } set { } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCrossZoneVmRecoveryProtectionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResourceCustomProtectionSetting : Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting>
    {
        public ResourceCustomProtectionSetting() { }
        public Azure.Core.ResourceIdentifier FailoverActionResourceId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier FailoverCommitActionResourceId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ReprotectActionResourceId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier TestFailoverActionResourceId { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier TestFailoverCleanupActionResourceId { get { throw null; } set { } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceCustomProtectionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResourceFeasibilityReview : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview>
    {
        internal ResourceFeasibilityReview() { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails CurrentTargetSku { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType FeasibilityType { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails> RecommendedTargetSkus { get { throw null; } }
        public Azure.Core.ResourceType ResourceType { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus Status { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReview>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResourceFeasibilityReviewStatus : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResourceFeasibilityReviewStatus(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus Flagged { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus NotApplicable { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus Passed { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus Unavailable { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus left, Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus left, Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResourceFeasibilityReviewType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResourceFeasibilityReviewType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType SkuCapacity { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType left, Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType left, Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilityReviewType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResourceFeasibilitySkuDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails>
    {
        internal ResourceFeasibilitySkuDetails() { }
        public string Currency { get { throw null; } }
        public double? MonthlyPrice { get { throw null; } }
        public string OfferingId { get { throw null; } }
        public int? Ram { get { throw null; } }
        public string Sku { get { throw null; } }
        public int? VCpu { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceFeasibilitySkuDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResourceInclusionDisabledReason : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResourceInclusionDisabledReason(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason NotRecoverableInTargetLocations { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason ResourceActiveActiveProtection { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason ResourceHighlyAvailable { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason left, Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason left, Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionDisabledReason right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResourceInclusionState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResourceInclusionState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState Excluded { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState Included { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState left, Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState left, Azure.ResourceManager.ResilienceManagement.Models.ResourceInclusionState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResourceNativeProtectionSolutionSetting : Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting>
    {
        public ResourceNativeProtectionSolutionSetting() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNativeProtectionSolutionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResourceNetAppFilesProtectionSetting : Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting>
    {
        public ResourceNetAppFilesProtectionSetting() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceNetAppFilesProtectionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResourceProtectionSolutionSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings>
    {
        internal ResourceProtectionSolutionSettings() { }
        public Azure.Core.AzureLocation? ActiveLocation { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Core.AzureLocation> ActiveLocations { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> ActivePhysicalZones { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceFailoverState? FailoverState { get { throw null; } }
        public bool IsAutoFailover { get { throw null; } }
        public Azure.Core.ResourceIdentifier PrimaryResource { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? ProtectionSolutionType { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus? ProtectionStatus { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RecoveryLocations { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.Core.ResourceIdentifier> ReplicaResources { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ReplicationMode? ReplicationMode { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole? ReplicationRole { get { throw null; } }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState? TestFailoverState { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResourceProtectionSolutionType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResourceProtectionSolutionType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType AzureBackupDataProtection { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType AzureBackupRecoveryServices { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType AzureCosmosDB { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType AzureNative { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType AzureNetAppFiles { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType AzureServiceBus { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType AzureSiteRecovery { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType AzureStorageAccount { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType AzureTemplate { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType CrossZoneVMRecovery { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType CustomRunbook { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType None { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType left, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType left, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionSolutionType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResourceProtectionState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResourceProtectionState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState NotProtected { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState Protected { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState left, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState left, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionState right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResourceProtectionStatus : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResourceProtectionStatus(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus HighlyAvailable { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus NotProtected { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus Protected { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus left, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus left, Azure.ResourceManager.ResilienceManagement.Models.ResourceProtectionStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ResourceReplicationRole : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ResourceReplicationRole(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole Primary { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole Replica { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole left, Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole left, Azure.ResourceManager.ResilienceManagement.Models.ResourceReplicationRole right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ResourceServiceBusProtectionSetting : Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting>
    {
        public ResourceServiceBusProtectionSetting() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceServiceBusProtectionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResourceSiteRecoveryProtectionSetting : Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting>
    {
        public ResourceSiteRecoveryProtectionSetting() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.DiskReprotectInputDetails> DiskReprotectInputDetails { get { throw null; } }
        public string TestFailoverCleanupParamsComments { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier TestFailoverParamsNetworkResourceId { get { throw null; } set { } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceSiteRecoveryProtectionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ResourceStorageAccountProtectionSetting : Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting>
    {
        public ResourceStorageAccountProtectionSetting() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.ResourceBaseProtectionSolutionSetting PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ResourceStorageAccountProtectionSetting>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct RestoreFilterType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public RestoreFilterType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType Exclude { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType Include { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType left, Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType left, Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RestoreResourceFilter : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter>
    {
        public RestoreResourceFilter(Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType filterType) { }
        public Azure.ResourceManager.ResilienceManagement.Models.RestoreFilterType FilterType { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryGroupSelection> RecoveryGroups { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceSelection> RecoveryResources { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.WorkloadType> WorkloadTypes { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.RestoreResourceFilter>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SapAseInAzureVmRecoveryConfiguration : Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration>
    {
        public SapAseInAzureVmRecoveryConfiguration() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SapAseInAzureVmRecoveryConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SapHanaInAzureVmRecoveryConfiguration : Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration>
    {
        public SapHanaInAzureVmRecoveryConfiguration() { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SapHanaInAzureVmRecoveryConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ServiceLevelTarget : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget>
    {
        public ServiceLevelTarget(Azure.Core.ResourceIdentifier serviceLevelIndicatorResourceId) { }
        public Azure.Core.ResourceIdentifier ServiceLevelIndicatorResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ServiceLevelTarget>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SliAttentionStatus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus>
    {
        internal SliAttentionStatus() { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementRbacState? DrillRbacOnDestinationAmw { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillExtensionObjectState? Exists { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RbacNeededOnDestinationAmws { get { throw null; } }
        public Azure.Core.ResourceIdentifier SliId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.SliType Type { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState? TypeMatch { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliAttentionStatus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SliMonitoringProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties>
    {
        public SliMonitoringProperties(Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity identity, System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.Models.SliSelection> slis) { }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementAssociatedIdentity Identity { get { throw null; } set { } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.SliSelection> Slis { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliMonitoringProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SliSelection : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SliSelection>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliSelection>
    {
        public SliSelection(Azure.Core.ResourceIdentifier sliId, Azure.ResourceManager.ResilienceManagement.Models.SliType type) { }
        public Azure.Core.ResourceIdentifier SliId { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.SliType Type { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.SliSelection JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.SliSelection PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.SliSelection System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SliSelection>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SliSelection>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.SliSelection System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliSelection>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliSelection>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SliSelection>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SliType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.SliType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SliType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.SliType Availability { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.SliType Latency { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.SliType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.SliType left, Azure.ResourceManager.ResilienceManagement.Models.SliType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.SliType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.SliType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.SliType left, Azure.ResourceManager.ResilienceManagement.Models.SliType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SliTypeMatchState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SliTypeMatchState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState Matched { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState Mismatched { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState left, Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState left, Azure.ResourceManager.ResilienceManagement.Models.SliTypeMatchState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SqlDatabaseInAzureVmRecoveryConfiguration : Azure.ResourceManager.ResilienceManagement.Models.DatabaseRecoveryConfiguration, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration>
    {
        public SqlDatabaseInAzureVmRecoveryConfiguration() { }
        public bool? IsNonRecoverable { get { throw null; } set { } }
        public string TargetPhysicalPath { get { throw null; } set { } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.SqlDatabaseInAzureVmRecoveryConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TargetEnvironment : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment>
    {
        public TargetEnvironment(System.Collections.Generic.IEnumerable<System.Guid> targetSubscriptionIds, System.Collections.Generic.IEnumerable<Azure.Core.AzureLocation> targetLocations) { }
        public System.Collections.Generic.IList<Azure.Core.AzureLocation> TargetLocations { get { throw null; } }
        public System.Collections.Generic.IList<System.Guid> TargetSubscriptionIds { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetEnvironment>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TargetProvisioningMode : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TargetProvisioningMode(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode Existing { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode left, Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode left, Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class TargetResourceSpecification : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification>
    {
        public TargetResourceSpecification(Azure.Core.ResourceType armResourceType) { }
        public Azure.Core.ResourceType ArmResourceType { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> DependsOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetProvisioningMode? ProvisioningMode { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ResourceId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TargetScope : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TargetScope>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetScope>
    {
        public TargetScope(System.Guid subscriptionId, Azure.Core.AzureLocation location) { }
        public Azure.Core.AzureLocation Location { get { throw null; } set { } }
        public System.Guid SubscriptionId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.TargetScope JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.TargetScope PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.TargetScope System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TargetScope>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TargetScope>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.TargetScope System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetScope>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetScope>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TargetScope>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TestFailoverCleanupContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent>
    {
        public TestFailoverCleanupContent() { }
        public string Comments { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.TestFailoverCleanupContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TestFailoverState : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TestFailoverState(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState None { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState TestFailoverCleanupPending { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState left, Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState left, Azure.ResourceManager.ResilienceManagement.Models.TestFailoverState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class UnifiedResilienceItemBillingInfo : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo>
    {
        internal UnifiedResilienceItemBillingInfo() { }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public Azure.Core.ResourceIdentifier UsagePlanArmId { get { throw null; } }
        public Azure.Core.ResourceIdentifier UsagePlanEnrollmentArmId { get { throw null; } }
        public System.DateTimeOffset? UsagePlanEnrollmentCreatedOn { get { throw null; } }
        public System.DateTimeOffset? UsagePlanEnrollmentLastUpdatedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UnifiedResilienceItemGoalRequirement : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement>
    {
        internal UnifiedResilienceItemGoalRequirement() { }
        public bool IsRequired { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemGoalRequirement>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UnifiedResilienceItemProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties>
    {
        internal UnifiedResilienceItemProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemBillingInfo BillingInfo { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementGoalsInfo Goals { get { throw null; } }
        public System.DateTimeOffset LastModifiedOn { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture ResiliencyPosture { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture ZonalResiliency { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UnifiedResilienceItemRegionalResiliencyPosture : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture>
    {
        internal UnifiedResilienceItemRegionalResiliencyPosture() { }
        public long? EnabledResourceCount { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.IsoDuration? EstimatedRecoveryPointObjective { get { throw null; } }
        public System.DateTimeOffset? EvaluationOn { get { throw null; } }
        public long? NotEnabledResourceCount { get { throw null; } }
        public long? NotEvaluatedResourceCount { get { throw null; } }
        public long? UserConfirmationNeededCount { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UnifiedResilienceItemResiliencyPosture : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture>
    {
        internal UnifiedResilienceItemResiliencyPosture() { }
        public Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemRegionalResiliencyPosture RegionalResiliency { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture ZonalResiliency { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemResiliencyPosture>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UnifiedResilienceItemZonalResiliencyPosture : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture>
    {
        internal UnifiedResilienceItemZonalResiliencyPosture() { }
        public long? EnabledResourceCount { get { throw null; } }
        public System.DateTimeOffset? EvaluationOn { get { throw null; } }
        public long? NotEnabledResourceCount { get { throw null; } }
        public long? NotEvaluatedResourceCount { get { throw null; } }
        public long? UserConfirmationNeededCount { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UnifiedResilienceItemZonalResiliencyPosture>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UpdateGoalResourceContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent>
    {
        public UpdateGoalResourceContent(System.Collections.Generic.IEnumerable<Azure.ResourceManager.ResilienceManagement.GoalMembersData> resources) { }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.GoalMembersData> Resources { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateGoalResourceContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UpdateRecoveryResourcesContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent>
    {
        public UpdateRecoveryResourcesContent() { }
        public System.Collections.Generic.IList<Azure.Core.ResourceIdentifier> ResourcesToRemove { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData> ResourcesToUpdate { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UpdateRecoveryResourcesResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult>
    {
        internal UpdateRecoveryResourcesResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.RecoveryMembersData> FailedResources { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UpdateRecoveryResourcesResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UsagePlanEnrollmentProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties>
    {
        public UsagePlanEnrollmentProperties(Azure.Core.ResourceIdentifier serviceGroupId) { }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.Core.ResourceIdentifier ServiceGroupId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanEnrollmentProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UsagePlanPatch : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch>
    {
        public UsagePlanPatch() { }
        public System.Collections.Generic.IDictionary<string, string> Tags { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanPatch>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class UsagePlanProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties>
    {
        public UsagePlanProperties() { }
        public Azure.ResponseError ErrorDetails { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType? PlanType { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.ResilienceManagementProvisioningState? ProvisioningState { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct UsagePlanType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public UsagePlanType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType Standard { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType left, Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType left, Azure.ResourceManager.ResilienceManagement.Models.UsagePlanType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ValidateForExecutionContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent>
    {
        public ValidateForExecutionContent() { }
        public Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties ValidateForExecutionProperties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ValidateForExecutionProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties>
    {
        public ValidateForExecutionProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillRunTask? OperationName { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> SourceLocations { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForExecutionProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ValidateForOperationContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent>
    {
        public ValidateForOperationContent(Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName operationName) { }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryOperationName OperationName { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForOperationContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ValidateForRecoveryOperationBaseResult : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>
    {
        internal ValidateForRecoveryOperationBaseResult() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.ResilienceManagement.Models.RecoveryResourceQualification> RecoveryResourceQualifications { get { throw null; } }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ValidateForRecoveryOperationBaseResult>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class VmRecoveryConfiguration : Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration>
    {
        public VmRecoveryConfiguration() { }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification DiskEncryptionSet { get { throw null; } set { } }
        public Azure.ResourceManager.Models.ManagedServiceIdentity Identity { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.RecoveryType? RecoveryType { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification ResourceGroup { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification StorageAccount { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification Subnet { get { throw null; } set { } }
        public string TargetNamePrefix { get { throw null; } set { } }
        public Azure.ResourceManager.ResilienceManagement.Models.TargetResourceSpecification VirtualNetwork { get { throw null; } set { } }
        public System.Collections.Generic.IList<string> Zones { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.VmRecoveryConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public abstract partial class WorkloadConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration>
    {
        internal WorkloadConfiguration() { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.WorkloadConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WorkloadType : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.WorkloadType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WorkloadType(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.WorkloadType AzureFileShare { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.WorkloadType AzureVm { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.WorkloadType OracleInAzureVm { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.WorkloadType SapAseInAzureVm { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.WorkloadType SapHanaInAzureVm { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.WorkloadType SqlDatabaseInAzureVm { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType left, Azure.ResourceManager.ResilienceManagement.Models.WorkloadType right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.WorkloadType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.WorkloadType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.WorkloadType left, Azure.ResourceManager.ResilienceManagement.Models.WorkloadType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ZonalDrillProperties : Azure.ResourceManager.ResilienceManagement.Models.DrillProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties>
    {
        public ZonalDrillProperties() { }
        public Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence? VmsPresent { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.DrillProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.DrillProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class ZonalDrillResourceProperties : Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties>
    {
        internal ZonalDrillResourceProperties() { }
        public System.Collections.Generic.IReadOnlyList<string> ActivePhysicalZones { get { throw null; } }
        public Azure.Core.ResourceIdentifier AdvisorHaRecommendationId { get { throw null; } }
        public Azure.ResourceManager.ResilienceManagement.Models.DrillResourceHighAvailabilityStatus? HaStatus { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RecoveryPhysicalZones { get { throw null; } }
        protected override Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected override Azure.ResourceManager.ResilienceManagement.Models.DrillResourceProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillResourceProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ZonalDrillVmPresence : System.IEquatable<Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ZonalDrillVmPresence(string value) { throw null; }
        public static Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence Absent { get { throw null; } }
        public static Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence Present { get { throw null; } }
        public bool Equals(Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence left, Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence right) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence left, Azure.ResourceManager.ResilienceManagement.Models.ZonalDrillVmPresence right) { throw null; }
        public override string ToString() { throw null; }
    }
}

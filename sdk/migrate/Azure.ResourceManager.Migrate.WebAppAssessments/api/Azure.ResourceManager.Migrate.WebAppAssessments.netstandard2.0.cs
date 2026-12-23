namespace Azure.ResourceManager.Migrate.WebAppAssessments
{
    public partial class AssessedWebAppV3Collection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource>, System.Collections.IEnumerable
    {
        protected AssessedWebAppV3Collection() { }
        public virtual Azure.Response<bool> Exists(string assessedWebAppName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessedWebAppName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource> Get(string assessedWebAppName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource>> GetAsync(string assessedWebAppName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource> GetIfExists(string assessedWebAppName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource>> GetIfExistsAsync(string assessedWebAppName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class AssessedWebAppV3Data : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>
    {
        internal AssessedWebAppV3Data() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AssessedWebAppV3Resource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected AssessedWebAppV3Resource() { }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string assessedWebAppName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class AzureResourceManagerMigrateWebAppAssessmentsContext : System.ClientModel.Primitives.ModelReaderWriterContext
    {
        internal AzureResourceManagerMigrateWebAppAssessmentsContext() { }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.AzureResourceManagerMigrateWebAppAssessmentsContext Default { get { throw null; } }
        protected override bool TryGetTypeBuilderCore(System.Type type, out System.ClientModel.Primitives.ModelReaderWriterTypeBuilder builder) { throw null; }
    }
    public static partial class MigrateWebAppAssessmentsExtensions
    {
        public static Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource GetAssessedWebAppV3Resource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> GetWebAppAssessmentV3(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>> GetWebAppAssessmentV3Async(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource GetWebAppAssessmentV3Resource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Collection GetWebAppAssessmentV3s(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource GetWebAppAssessmentV3SummaryResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsResource GetWebAppGraphAssessmentOptions(this Azure.ResourceManager.Resources.ResourceGroupResource resourceGroupResource, string projectName) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsResource GetWebAppGraphAssessmentOptionsResource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource GetWebAppServicePlanV3Resource(this Azure.ResourceManager.ArmClient client, Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class WebAppAssessmentV3Collection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>, System.Collections.IEnumerable
    {
        protected WebAppAssessmentV3Collection() { }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> CreateOrUpdate(Azure.WaitUntil waitUntil, string assessmentName, Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>> CreateOrUpdateAsync(Azure.WaitUntil waitUntil, string assessmentName, Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<bool> Exists(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> Get(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>> GetAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> GetIfExists(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>> GetIfExistsAsync(string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class WebAppAssessmentV3Data : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>
    {
        public WebAppAssessmentV3Data() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties Properties { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppAssessmentV3Resource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected WebAppAssessmentV3Resource() { }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation Delete(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation> DeleteAsync(Azure.WaitUntil waitUntil, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri> DownloadUri(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri>> DownloadUriAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent content, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource> GetAssessedWebAppV3(string assessedWebAppName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource>> GetAssessedWebAppV3Async(string assessedWebAppName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Collection GetAssessedWebAppV3s() { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryCollection GetWebAppAssessmentV3Summaries() { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource> GetWebAppAssessmentV3Summary(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource>> GetWebAppAssessmentV3SummaryAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource> GetWebAppServicePlanV3(string servicePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource>> GetWebAppServicePlanV3Async(string servicePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Collection GetWebAppServicePlanV3s() { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        public virtual Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> Update(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.ResourceManager.ArmOperation<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>> UpdateAsync(Azure.WaitUntil waitUntil, Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data data, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
    }
    public partial class WebAppAssessmentV3SummaryCollection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource>, System.Collections.IEnumerable
    {
        protected WebAppAssessmentV3SummaryCollection() { }
        public virtual Azure.Response<bool> Exists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource> Get(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource>> GetAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource> GetIfExists(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource>> GetIfExistsAsync(string summaryName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class WebAppAssessmentV3SummaryData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>
    {
        internal WebAppAssessmentV3SummaryData() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppAssessmentV3SummaryResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected WebAppAssessmentV3SummaryResource() { }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string summaryName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppGraphAssessmentOptionsData : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>
    {
        internal WebAppGraphAssessmentOptionsData() { }
        public System.Collections.Generic.IDictionary<string, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup> WebAppGraphAssessmentOptionsEdges { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppGraphAssessmentOptionsResource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected WebAppGraphAssessmentOptionsResource() { }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsResource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsResource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppServicePlanV3Collection : Azure.ResourceManager.ArmCollection, System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource>, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource>, System.Collections.IEnumerable
    {
        protected WebAppServicePlanV3Collection() { }
        public virtual Azure.Response<bool> Exists(string servicePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<bool>> ExistsAsync(string servicePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource> Get(string servicePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.Pageable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource> GetAll(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.AsyncPageable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource> GetAllAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource>> GetAsync(string servicePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource> GetIfExists(string servicePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.NullableResponse<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource>> GetIfExistsAsync(string servicePlanName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        System.Collections.Generic.IAsyncEnumerator<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource> System.Collections.Generic.IAsyncEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken) { throw null; }
        System.Collections.Generic.IEnumerator<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource> System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource>.GetEnumerator() { throw null; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { throw null; }
    }
    public partial class WebAppServicePlanV3Data : Azure.ResourceManager.Models.ResourceData, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>
    {
        internal WebAppServicePlanV3Data() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties Properties { get { throw null; } }
        protected virtual Azure.ResourceManager.Models.ResourceData JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected override void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Models.ResourceData PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppServicePlanV3Resource : Azure.ResourceManager.ArmResource, System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>
    {
        public static readonly Azure.Core.ResourceType ResourceType;
        protected WebAppServicePlanV3Resource() { }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data Data { get { throw null; } }
        public virtual bool HasData { get { throw null; } }
        public static Azure.Core.ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string projectName, string assessmentName, string servicePlanName) { throw null; }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource> Get(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource>> GetAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.WebAppAssessments.Mocking
{
    public partial class MockableMigrateWebAppAssessmentsArmClient : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateWebAppAssessmentsArmClient() { }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Resource GetAssessedWebAppV3Resource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource GetWebAppAssessmentV3Resource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryResource GetWebAppAssessmentV3SummaryResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsResource GetWebAppGraphAssessmentOptionsResource(Azure.Core.ResourceIdentifier id) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Resource GetWebAppServicePlanV3Resource(Azure.Core.ResourceIdentifier id) { throw null; }
    }
    public partial class MockableMigrateWebAppAssessmentsResourceGroupResource : Azure.ResourceManager.ArmResource
    {
        protected MockableMigrateWebAppAssessmentsResourceGroupResource() { }
        public virtual Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource> GetWebAppAssessmentV3(string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual System.Threading.Tasks.Task<Azure.Response<Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Resource>> GetWebAppAssessmentV3Async(string projectName, string assessmentName, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Collection GetWebAppAssessmentV3s(string projectName) { throw null; }
        public virtual Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsResource GetWebAppGraphAssessmentOptions(string projectName) { throw null; }
    }
}
namespace Azure.ResourceManager.Migrate.WebAppAssessments.Models
{
    public static partial class ArmMigrateWebAppAssessmentsModelFactory
    {
        public static Azure.ResourceManager.Migrate.WebAppAssessments.AssessedWebAppV3Data AssessedWebAppV3Data(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties AssessedWebAppV3Properties(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType? workloadType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages> linkages = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus> recommendations = null, string createdTimestamp = null, string updatedTimestamp = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType webAppType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings BillingSettings(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram? licensingProgram = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram?), string subscriptionId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent CostComponent(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName? name = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName?), float? value = default(float?), string description = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon CostDetailsCommon(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption? savingOptions = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType> costDetail = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary DiscoveredEntityLightSummary(int numberOfServers = 0, int numberOfWebApps = 0, int numberOfMachines = 0) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri DownloadUri(System.Uri assessmentReportUri = null, System.DateTimeOffset expiresOn = default(System.DateTimeOffset)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent DownloadUriContent() { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages Linkages(string workloadName = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType? linkageType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind? kind = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind?), Azure.Core.ResourceIdentifier armId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails ManagementDetails(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType? name = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon> readinessSummary = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation MoreInformation(string title = null, System.Uri uri = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair NameValuePair(string name = null, string value = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon NameValuePairCloudSuitabilityCommon(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon? name = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon?), int? value = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType NameValuePairCostType(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType? name = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType?), float? value = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType NameValuePairSavingsType(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType? name = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType?), float? value = default(float?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus RecommendationsMigrationIssuesMigrationSuitabilitySkus(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration configuration = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType> recommendedForStrategies = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform? migrationPlatform = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform?), float? confidenceScore = default(float?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon? migrationSuitabilityReadiness = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon? securitySuitabilityReadiness = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon> totalCost = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon> totalSavings = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues> migrationIssues = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability> skus = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon SavingsDetailsCommon(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption? savingOptions = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType> savingsDetail = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings SavingsSettings(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption? savingsOptions = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer? azureOfferCode = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails SkuDetails(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType? skuType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType?), string skuName = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair> capabilities = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon> totalCost = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon> totalSavings = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability SkusMigrationSuitability(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind? kind = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind?), string resourceUri = null, string displayName = null, string id = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType? type = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType?), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability> sources = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails details = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails SourceDetails(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource? sourceName = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType? sourceType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform? platform = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform?), int? count = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability SourceRecommendationMigrationSuitability(string name = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon? migrationSuitabilityReadiness = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails TargetDetails(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget? targetName = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType? targetType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform? platform = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform?), int? count = default(int?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair TargetSourcePair(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource? sourceRef = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget? targetRef = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget?), int? sourceCount = default(int?), int? targetCount = default(int?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails migrationDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails> managementDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon> costDetails = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon> savingsDetails = null, double? confidenceScore = default(double?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration WebAppAssessmentConfiguration(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget? azureTarget = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion? sizingCriterion = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails WebAppAssessmentDetails(float? confidenceRatingInPercentage = default(float?), System.DateTimeOffset? pricesOn = default(System.DateTimeOffset?), System.DateTimeOffset? createdOn = default(System.DateTimeOffset?), System.DateTimeOffset? updatedOn = default(System.DateTimeOffset?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus? status = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails WebAppAssessmentMigrationDetails(System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon> readinessSummary = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType? migrationType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues WebAppAssessmentMigrationIssues(string issueCode = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory? issueCategory = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory?), string issueDescription = null, string possibleCause = null, System.Collections.Generic.IEnumerable<string> recommendedActions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation> moreInformation = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup WebAppAssessmentOptionsOutboundEdgeGroup(System.Collections.Generic.IEnumerable<Azure.Core.AzureLocation> targetLocations = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency> currencies = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption> savingsOptions = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram> licensingProgram = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier> webAppTier = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings WebAppAssessmentPerformanceSettings(Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile? percentile = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange? timeRange = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange?), System.DateTimeOffset? perfDataStartsOn = default(System.DateTimeOffset?), System.DateTimeOffset? perfDataEndsOn = default(System.DateTimeOffset?)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope WebAppAssessmentScope(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType? scopeType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType?), Azure.Core.ResourceIdentifier serverGroupId = null, string azureResourceGraphQuery = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings WebAppAssessmentSettings(Azure.Core.AzureLocation? azureLocation = default(Azure.Core.AzureLocation?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency? currency = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency?), float? scalingFactor = default(float?), float? discountPercentage = default(float?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion? sizingCriterion = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings performanceData = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings savingsSettings = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings billingSettings = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType? environmentType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType?), bool nativeIsolationRequired = false, bool containerIsolationRequired = false, Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType azureSecurityOfferingType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType)) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3Data WebAppAssessmentV3Data(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties WebAppAssessmentV3Properties(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState? provisioningState = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState?), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope scope = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings settings = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails details = null, Azure.Core.ResourceIdentifier fallbackMachineAssessmentArmId = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppAssessmentV3SummaryData WebAppAssessmentV3SummaryData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppGraphAssessmentOptionsData WebAppGraphAssessmentOptionsData(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, System.Collections.Generic.IDictionary<string, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup> webAppGraphAssessmentOptionsEdges = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.WebAppServicePlanV3Data WebAppServicePlanV3Data(Azure.Core.ResourceIdentifier id = null, string name = null, Azure.Core.ResourceType resourceType = default(Azure.Core.ResourceType), Azure.ResourceManager.Models.SystemData systemData = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties properties = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties WebAppServicePlanV3Properties(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType webAppTargetType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType), Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType webAppType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType), string webAppServicePlanName = null, int numberOfWebApps = 0, double monthlyCost = 0, double storage = 0, int scaleOutInstances = 0, int cores = 0, double ram = 0, string webAppSkuName = null, string webAppSkuSize = null, System.DateTimeOffset createdOn = default(System.DateTimeOffset), System.DateTimeOffset updatedOn = default(System.DateTimeOffset), System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent> costComponents = null) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties WebAppSummaryProperties(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType? summaryType = default(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType?), string summaryName = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails> sources = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails> targets = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair> targetSourceMapping = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon> costComponents = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon> savingsComponents = null, Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary discoveredEntityLightSummary = null) { throw null; }
    }
    public partial class AssessedWebAppV3Properties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties>
    {
        internal AssessedWebAppV3Properties() { }
        public string CreatedTimestamp { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages> Linkages { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus> Recommendations { get { throw null; } }
        public string UpdatedTimestamp { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType WebAppType { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType? WorkloadType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessedWebAppV3Properties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AssessmentSizingCriterion : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AssessmentSizingCriterion(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion AsOnPremises { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion PerformanceBased { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureSecurityOfferingType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureSecurityOfferingType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType Mdc { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType NO { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct AzureWebAppTier : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public AzureWebAppTier(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier Basic { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier Free { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier Isolated { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier Premium { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier PremiumV2 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier Shared { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier Standard { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class BillingSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings>
    {
        public BillingSettings() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram? LicensingProgram { get { throw null; } set { } }
        public string SubscriptionId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CloudSuitabilityCommon : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CloudSuitabilityCommon(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon ConditionallySuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon NotSuitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon ReadinessUnknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon Suitable { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon SuitableWithWarnings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CostComponent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent>
    {
        internal CostComponent() { }
        public string Description { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CostComponentName : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CostComponentName(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName MonthlyAvsNodeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName MonthlyAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName MonthlyExternalStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName MonthlyLinuxAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName MonthlyNetworkCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName MonthlyPremiumV2StorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName MonthlySecurityCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName MonthlyVcfByolCostDifference { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponentName right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class CostDetailsCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon>
    {
        internal CostDetailsCommon() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType> CostDetail { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption? SavingOptions { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct CostType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public CostType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType DataProtectionService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonitoringService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyAvsExternalStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyAvsNetworkCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyAvsNodeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyAzureHybridCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyBandwidthCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyComputeCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyLicensingCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyLinuxAzureHybridCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyManagementCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyPremiumStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyPremiumV2StorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlySecurityCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyStandardHddStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyStandardSsdStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyUltraDiskCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType MonthlyUltraStorageCost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType PatchingService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType TotalMonthlyCost { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class DiscoveredEntityLightSummary : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary>
    {
        internal DiscoveredEntityLightSummary() { }
        public int NumberOfMachines { get { throw null; } }
        public int NumberOfServers { get { throw null; } }
        public int NumberOfWebApps { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DownloadUri : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri>
    {
        internal DownloadUri() { }
        public System.Uri AssessmentReportUri { get { throw null; } }
        public System.DateTimeOffset ExpiresOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUri>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class DownloadUriContent : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent>
    {
        public DownloadUriContent() { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.DownloadUriContent>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct EnvironmentType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public EnvironmentType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType DevTest { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType Production { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct LicensingProgram : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public LicensingProgram(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram EA { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram Mca { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram Retail { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct LinkageKind : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public LinkageKind(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind Database { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind Instance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind Server { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind WebApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind WebServer { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class Linkages : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages>
    {
        internal Linkages() { }
        public Azure.Core.ResourceIdentifier ArmId { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageKind? Kind { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType? LinkageType { get { throw null; } }
        public string WorkloadName { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Linkages>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct LinkageType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public LinkageType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType Parent { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType Source { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.LinkageType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class ManagementDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails>
    {
        internal ManagementDetails() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType? Name { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon> ReadinessSummary { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class MoreInformation : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation>
    {
        internal MoreInformation() { }
        public string Title { get { throw null; } }
        public System.Uri Uri { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePair : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair>
    {
        internal NameValuePair() { }
        public string Name { get { throw null; } }
        public string Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePairCloudSuitabilityCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon>
    {
        internal NameValuePairCloudSuitabilityCommon() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon? Name { get { throw null; } }
        public int? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePairCostType : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType>
    {
        internal NameValuePairCostType() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostType? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCostType>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class NameValuePairSavingsType : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType>
    {
        internal NameValuePairSavingsType() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType? Name { get { throw null; } }
        public float? Value { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct Percentile : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public Percentile(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile Percentile50 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile Percentile90 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile Percentile95 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile Percentile99 { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile PercentileUnknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ProvisioningState : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ProvisioningState(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState Accepted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState Canceled { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState Deleting { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState Provisioning { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState Succeeded { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState Updating { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class RecommendationsMigrationIssuesMigrationSuitabilitySkus : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus>
    {
        internal RecommendationsMigrationIssuesMigrationSuitabilitySkus() { }
        public float? ConfidenceScore { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration Configuration { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues> MigrationIssues { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform? MigrationPlatform { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon? MigrationSuitabilityReadiness { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType> RecommendedForStrategies { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon? SecuritySuitabilityReadiness { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability> Skus { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon> TotalCost { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon> TotalSavings { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.RecommendationsMigrationIssuesMigrationSuitabilitySkus>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SavingsDetailsCommon : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon>
    {
        internal SavingsDetailsCommon() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption? SavingOptions { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairSavingsType> SavingsDetail { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SavingsSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings>
    {
        public SavingsSettings() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer? AzureOfferCode { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption? SavingsOptions { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SavingsType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SavingsType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType MonthlyAhubSqlCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType MonthlyAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType MonthlyLinuxAzureHybridCostSavings { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType MonthlyVcfByolCostDifference { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct ScopeType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public ScopeType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType AzureResourceGraphQuery { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType ServerGroupId { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SkuDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails>
    {
        internal SkuDetails() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePair> Capabilities { get { throw null; } }
        public string SkuName { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType? SkuType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon> TotalCost { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon> TotalSavings { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SkuKind : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SkuKind(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind Details { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind Endpoint { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SkusMigrationSuitability : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability>
    {
        internal SkusMigrationSuitability() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuDetails Details { get { throw null; } }
        public string DisplayName { get { throw null; } }
        public string Id { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuKind? Kind { get { throw null; } }
        public string ResourceUri { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability> Sources { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType? Type { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkusMigrationSuitability>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SkuType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SkuType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType AppServicePlan { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType AzureSpringApps { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType Compute { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType Network { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType Storage { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SkuType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class SourceDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails>
    {
        internal SourceDetails() { }
        public int? Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform? Platform { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource? SourceName { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType? SourceType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class SourceRecommendationMigrationSuitability : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability>
    {
        internal SourceRecommendationMigrationSuitability() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.CloudSuitabilityCommon? MigrationSuitabilityReadiness { get { throw null; } }
        public string Name { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceRecommendationMigrationSuitability>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct StrategyType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public StrategyType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType CostOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType EffortOptimized { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType PaasPreferred { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.StrategyType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct SummaryType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public SummaryType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType Strategy { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType Target { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class TargetDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails>
    {
        internal TargetDetails() { }
        public int? Count { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform? Platform { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget? TargetName { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType? TargetType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class TargetSourcePair : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair>
    {
        internal TargetSourcePair() { }
        public double? ConfidenceScore { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon> CostDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.ManagementDetails> ManagementDetails { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails MigrationDetails { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon> SavingsDetails { get { throw null; } }
        public int? SourceCount { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource? SourceRef { get { throw null; } }
        public int? TargetCount { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget? TargetRef { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct TimeRange : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public TimeRange(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange Custom { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange Day { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange Month { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange Week { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentAzureOffer : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentAzureOffer(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer EA { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer Msazr0003P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer Msazr0023P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer Msazrusgov0003P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer Msmcazr0044P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer Msmcazr0059P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer Msmcazr0060P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer Msmcazr0063P { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer SavingsPlan1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer SavingsPlan3Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureOffer right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentAzureTarget : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentAzureTarget(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget Aks { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget Avs { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget AzureAppService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget AzureAppServiceContainer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget AzureSpringApps { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget AzureSqlVm { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget AzureVm { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget MySqlFlexibleServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget OracleIaasVm { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget PostgreSqlFlexibleServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget SapAzureInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget SqlDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget SqlManagedInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WebAppAssessmentConfiguration : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration>
    {
        internal WebAppAssessmentConfiguration() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentAzureTarget? AzureTarget { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion? SizingCriterion { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentConfiguration>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentCurrency : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentCurrency(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Ars { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Aud { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Brl { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Cad { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Chf { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Cny { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Dkk { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Eur { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Gbp { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Hkd { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Idr { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Inr { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Jpy { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Krw { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Mxn { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Myr { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Nok { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Nzd { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Rub { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Sar { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Sek { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Try { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Twd { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Usd { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency Zar { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WebAppAssessmentDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails>
    {
        public WebAppAssessmentDetails() { }
        public float? ConfidenceRatingInPercentage { get { throw null; } }
        public System.DateTimeOffset? CreatedOn { get { throw null; } }
        public System.DateTimeOffset? PricesOn { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus? Status { get { throw null; } }
        public System.DateTimeOffset? UpdatedOn { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentManagementOfferingType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentManagementOfferingType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType AzureBackup { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType AzureMonitor { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType AzureUpdateManager { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType No { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType ScomManagedInstance { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentManagementOfferingType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WebAppAssessmentMigrationDetails : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails>
    {
        internal WebAppAssessmentMigrationDetails() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType? MigrationType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.NameValuePairCloudSuitabilityCommon> ReadinessSummary { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationDetails>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppAssessmentMigrationIssues : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues>
    {
        internal WebAppAssessmentMigrationIssues() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory? IssueCategory { get { throw null; } }
        public string IssueCode { get { throw null; } }
        public string IssueDescription { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.MoreInformation> MoreInformation { get { throw null; } }
        public string PossibleCause { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<string> RecommendedActions { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssues>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentMigrationIssuesCategory : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentMigrationIssuesCategory(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory Internal { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory Issue { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory Warning { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationIssuesCategory right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentMigrationPlatform : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentMigrationPlatform(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform Iaas { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform Paas { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform Saas { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationPlatform right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentMigrationType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentMigrationType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType Rearchitect { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType Rehost { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType Replatform { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType Retain { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentMigrationType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WebAppAssessmentOptionsOutboundEdgeGroup : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup>
    {
        internal WebAppAssessmentOptionsOutboundEdgeGroup() { }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency> Currencies { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.LicensingProgram> LicensingProgram { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption> SavingsOptions { get { throw null; } }
        public System.Collections.Generic.IList<Azure.Core.AzureLocation> TargetLocations { get { throw null; } }
        public System.Collections.Generic.IList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureWebAppTier> WebAppTier { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentOptionsOutboundEdgeGroup>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppAssessmentPerformanceSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings>
    {
        public WebAppAssessmentPerformanceSettings() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.Percentile? Percentile { get { throw null; } set { } }
        public System.DateTimeOffset? PerfDataEndsOn { get { throw null; } set { } }
        public System.DateTimeOffset? PerfDataStartsOn { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.TimeRange? TimeRange { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentSavingsOption : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentSavingsOption(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption CustomAzureOfferCode { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption None { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption RI1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption RI3Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption SavingsPlan1Year { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption SavingsPlan3Year { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSavingsOption right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WebAppAssessmentScope : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope>
    {
        public WebAppAssessmentScope() { }
        public string AzureResourceGraphQuery { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.ScopeType? ScopeType { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier ServerGroupId { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppAssessmentSettings : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings>
    {
        public WebAppAssessmentSettings(bool nativeIsolationRequired, bool containerIsolationRequired, Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType azureSecurityOfferingType) { }
        public Azure.Core.AzureLocation? AzureLocation { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.AzureSecurityOfferingType AzureSecurityOfferingType { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.BillingSettings BillingSettings { get { throw null; } set { } }
        public bool ContainerIsolationRequired { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentCurrency? Currency { get { throw null; } set { } }
        public float? DiscountPercentage { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.EnvironmentType? EnvironmentType { get { throw null; } set { } }
        public bool NativeIsolationRequired { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentPerformanceSettings PerformanceData { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsSettings SavingsSettings { get { throw null; } set { } }
        public float? ScalingFactor { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.AssessmentSizingCriterion? SizingCriterion { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentSource : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentSource(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource Iis { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource MySqlServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource OracleDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource OracleServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource SapInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource SpringbootApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource SqlDatabase { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource SqlInstance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource TomCat { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource WebApps { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSource right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentStatus : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentStatus(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus Completed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus Created { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus Deleted { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus Failed { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus Invalid { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus OutDated { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus OutOfSync { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus Running { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus Updated { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentStatus right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WebAppAssessmentV3Properties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties>
    {
        public WebAppAssessmentV3Properties() { }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentDetails Details { get { throw null; } set { } }
        public Azure.Core.ResourceIdentifier FallbackMachineAssessmentArmId { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.ProvisioningState? ProvisioningState { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentScope Scope { get { throw null; } set { } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentSettings Settings { get { throw null; } set { } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentV3Properties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentWebServerType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentWebServerType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType Iis { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType Tomcat { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType right) { throw null; }
        public override string ToString() { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppAssessmentWorkloadType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppAssessmentWorkloadType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType Database { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType Host { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType Instance { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType Machine { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType ManagementServer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType Server { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType Unknown { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType WebApplication { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType WebServer { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWorkloadType right) { throw null; }
        public override string ToString() { throw null; }
    }
    public partial class WebAppServicePlanV3Properties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties>
    {
        internal WebAppServicePlanV3Properties() { }
        public int Cores { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostComponent> CostComponents { get { throw null; } }
        public System.DateTimeOffset CreatedOn { get { throw null; } }
        public double MonthlyCost { get { throw null; } }
        public int NumberOfWebApps { get { throw null; } }
        public double Ram { get { throw null; } }
        public int ScaleOutInstances { get { throw null; } }
        public double Storage { get { throw null; } }
        public System.DateTimeOffset UpdatedOn { get { throw null; } }
        public string WebAppServicePlanName { get { throw null; } }
        public string WebAppSkuName { get { throw null; } }
        public string WebAppSkuSize { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType WebAppTargetType { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppAssessmentWebServerType WebAppType { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppServicePlanV3Properties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    public partial class WebAppSummaryProperties : System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties>, System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties>
    {
        internal WebAppSummaryProperties() { }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.CostDetailsCommon> CostComponents { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.DiscoveredEntityLightSummary DiscoveredEntityLightSummary { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SavingsDetailsCommon> SavingsComponents { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.SourceDetails> Sources { get { throw null; } }
        public string SummaryName { get { throw null; } }
        public Azure.ResourceManager.Migrate.WebAppAssessments.Models.SummaryType? SummaryType { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetDetails> Targets { get { throw null; } }
        public System.Collections.Generic.IReadOnlyList<Azure.ResourceManager.Migrate.WebAppAssessments.Models.TargetSourcePair> TargetSourceMapping { get { throw null; } }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties JsonModelCreateCore(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual void JsonModelWriteCore(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        protected virtual Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties PersistableModelCreateCore(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        protected virtual System.BinaryData PersistableModelWriteCore(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties>.Create(ref System.Text.Json.Utf8JsonReader reader, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        void System.ClientModel.Primitives.IJsonModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties>.Write(System.Text.Json.Utf8JsonWriter writer, System.ClientModel.Primitives.ModelReaderWriterOptions options) { }
        Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties>.Create(System.BinaryData data, System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        string System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties>.GetFormatFromOptions(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
        System.BinaryData System.ClientModel.Primitives.IPersistableModel<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppSummaryProperties>.Write(System.ClientModel.Primitives.ModelReaderWriterOptions options) { throw null; }
    }
    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public readonly partial struct WebAppTargetType : System.IEquatable<Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType>
    {
        private readonly object _dummy;
        private readonly int _dummyPrimitive;
        public WebAppTargetType(string value) { throw null; }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType AzureAppService { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType AzureAppServiceContainer { get { throw null; } }
        public static Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType Unknown { get { throw null; } }
        public bool Equals(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType other) { throw null; }
        public override bool Equals(object obj) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType right) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType (string value) { throw null; }
        public static implicit operator Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType? (string value) { throw null; }
        public static bool operator !=(Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType left, Azure.ResourceManager.Migrate.WebAppAssessments.Models.WebAppTargetType right) { throw null; }
        public override string ToString() { throw null; }
    }
}
